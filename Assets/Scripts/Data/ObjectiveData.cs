using UnityEngine;

namespace EchoesBelow.Data
{
    [CreateAssetMenu(fileName = "NewObjective", menuName = "Echoes Below/Objective Data")]
    public class ObjectiveData : ScriptableObject
    {
        public string objectiveId;
        public string shortCode;
        public string title;
        [TextArea(2, 4)] public string description;
        public bool isCompleted;

        public static ObjectiveData CreateRuntime(string id, string code, string title, string desc)
        {
            var data = CreateInstance<ObjectiveData>();
            data.objectiveId = id;
            data.shortCode = code;
            data.title = title;
            data.description = desc;
            data.isCompleted = false;
            return data;
        }
    }
}
