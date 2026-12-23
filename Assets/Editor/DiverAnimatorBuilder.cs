#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace EchoesBelow.EditorTools
{
    /// <summary>
    /// Generates Assets/Animations/DiverAnimator.controller with all required
    /// third-person locomotion and interaction states/parameters.
    /// Assign your rigged Humanoid FBX clips to each state in the Animator window.
    /// </summary>
    public static class DiverAnimatorBuilder
    {
        [MenuItem("Echoes Below/Build Diver Animator Controller")]
        public static void BuildAnimator()
        {
            if (!AssetDatabase.IsValidFolder("Assets/Animations"))
            {
                AssetDatabase.CreateFolder("Assets", "Animations");
            }

            const string path = "Assets/Animations/DiverAnimator.controller";
            var controller = AnimatorController.CreateAnimatorControllerAtPath(path);

            controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
            controller.AddParameter("VerticalSpeed", AnimatorControllerParameterType.Float);
            controller.AddParameter("TurnRate", AnimatorControllerParameterType.Float);
            controller.AddParameter("IsGrounded", AnimatorControllerParameterType.Bool);
            controller.AddParameter("IsSprinting", AnimatorControllerParameterType.Bool);
            controller.AddParameter("TriggerInteract", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TriggerScan", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TriggerDiscovery", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TriggerDamage", AnimatorControllerParameterType.Trigger);
            controller.AddParameter("TriggerVictory", AnimatorControllerParameterType.Trigger);

            var sm = controller.layers[0].stateMachine;
            var idle = sm.AddState("Idle_Breathing");
            var swim = sm.AddState("Swim_Locomotion");
            var walk = sm.AddState("Walk_Run");
            var interact = sm.AddState("Interact_Reach");
            var scan = sm.AddState("Scan_Sonar");
            var discovery = sm.AddState("Discovery_Inspect");
            var damage = sm.AddState("Impact_Reaction");
            var victory = sm.AddState("Mission_Complete");

            sm.defaultState = idle;

            var tToSwim = idle.AddTransition(swim);
            tToSwim.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            tToSwim.AddCondition(AnimatorConditionMode.IfNot, 0, "IsGrounded");
            tToSwim.duration = 0.2f;

            var tToWalk = idle.AddTransition(walk);
            tToWalk.AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
            tToWalk.AddCondition(AnimatorConditionMode.If, 0, "IsGrounded");
            tToWalk.duration = 0.18f;

            var tSwimIdle = swim.AddTransition(idle);
            tSwimIdle.AddCondition(AnimatorConditionMode.Less, 0.08f, "Speed");
            tSwimIdle.duration = 0.25f;

            var tWalkIdle = walk.AddTransition(idle);
            tWalkIdle.AddCondition(AnimatorConditionMode.Less, 0.08f, "Speed");
            tWalkIdle.duration = 0.2f;

            sm.AddAnyStateTransition(interact).AddCondition(AnimatorConditionMode.If, 0, "TriggerInteract");
            sm.AddAnyStateTransition(scan).AddCondition(AnimatorConditionMode.If, 0, "TriggerScan");
            sm.AddAnyStateTransition(discovery).AddCondition(AnimatorConditionMode.If, 0, "TriggerDiscovery");
            sm.AddAnyStateTransition(damage).AddCondition(AnimatorConditionMode.If, 0, "TriggerDamage");
            sm.AddAnyStateTransition(victory).AddCondition(AnimatorConditionMode.If, 0, "TriggerVictory");

            AssetDatabase.SaveAssets();
            Debug.Log("[Echoes Below] Generated " + path);
        }
    }
}
#endif
