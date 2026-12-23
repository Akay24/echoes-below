using System.Collections.Generic;
using UnityEngine;
using EchoesBelow.Core;
using EchoesBelow.Data;

namespace EchoesBelow.Gameplay
{
    public class MissionSystem : MonoBehaviour
    {
        public static MissionSystem Instance { get; private set; }

        [SerializeField] private List<ObjectiveData> objectives = new List<ObjectiveData>();
        private int currentIndex;

        public IReadOnlyList<ObjectiveData> Objectives => objectives;
        public ObjectiveData ActiveObjective =>
            (objectives.Count > 0 && currentIndex >= 0 && currentIndex < objectives.Count) ? objectives[currentIndex] : null;
        public int CurrentIndex => currentIndex;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            EnsureDefaultObjectives();
        }

        private void Start()
        {
            BroadcastActive();
        }

        private void EnsureDefaultObjectives()
        {
            if (objectives.Count > 0) return;
            objectives.Add(ObjectiveData.CreateRuntime("obj_reach_station", "OBJECTIVE 01", "Reach the Research Station", "Follow the illuminated tether buoys down to Station Borealis-7."));
            objectives.Add(ObjectiveData.CreateRuntime("obj_restore_power", "OBJECTIVE 02", "Restore Emergency Power", "Locate the exterior relay breaker and restore station power."));
            objectives.Add(ObjectiveData.CreateRuntime("obj_find_archive", "OBJECTIVE 03", "Find the Research Archive", "Enter the lab through the unlocked bulkhead and recover the crew log."));
            objectives.Add(ObjectiveData.CreateRuntime("obj_recover_blackbox", "OBJECTIVE 04", "Recover the Black-Box Data", "Access the restricted discovery chamber and secure the black-box core."));
            objectives.Add(ObjectiveData.CreateRuntime("obj_extract", "OBJECTIVE 05", "Return to Extraction Zone", "Swim back to the ascending tether beacon to complete the mission."));
        }

        public void CompleteObjective(string objectiveId)
        {
            int idx = objectives.FindIndex(o => o.objectiveId == objectiveId);
            if (idx < 0 || objectives[idx].isCompleted) return;

            objectives[idx].isCompleted = true;
            EventBus.RaiseObjectiveCompleted(objectiveId);
            EventBus.RaiseNotification($"COMPLETED: {objectives[idx].title}");

            // Advance pointer to first uncompleted objective
            for (int i = 0; i < objectives.Count; i++)
            {
                if (!objectives[i].isCompleted)
                {
                    currentIndex = i;
                    BroadcastActive();
                    return;
                }
            }

            currentIndex = objectives.Count;
            EventBus.RaiseObjectiveUpdated("all_done", "All objectives complete.");
        }

        public bool IsObjectiveCompleted(string objectiveId)
        {
            var obj = objectives.Find(o => o.objectiveId == objectiveId);
            return obj != null && obj.isCompleted;
        }

        public List<string> GetCompletedObjectiveIds()
        {
            var list = new List<string>();
            foreach (var o in objectives)
            {
                if (o.isCompleted) list.Add(o.objectiveId);
            }
            return list;
        }

        public void RestoreCompletedObjectives(IEnumerable<string> completedIds)
        {
            if (completedIds == null) return;
            var set = new HashSet<string>(completedIds);
            currentIndex = 0;
            for (int i = 0; i < objectives.Count; i++)
            {
                objectives[i].isCompleted = set.Contains(objectives[i].objectiveId);
                if (!objectives[i].isCompleted && currentIndex == i)
                {
                    break;
                }
                if (objectives[i].isCompleted) currentIndex = i + 1;
            }
            BroadcastActive();
        }

        private void BroadcastActive()
        {
            var active = ActiveObjective;
            if (active != null)
            {
                EventBus.RaiseObjectiveUpdated(active.shortCode, active.title);
            }
        }
    }
}
