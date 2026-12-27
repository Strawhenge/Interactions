using Strawhenge.Common.Unity.Animation;
using Strawhenge.Common.Unity.Editor.Helpers;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Editor
{
    /// <summary>
    /// Creates the Animator layers for a type of interaction, and updates existing ones with anything they are missing.
    /// </summary>
    class LayerSetup<TStateMachine> where TStateMachine : StateMachineBehaviour
    {
        const string DefaultStateName = "Default";

        readonly string _stateMachineName;
        readonly AnimatorParameter _interrupt;
        readonly AnimatorParameterDefinition[] _parameters;

        public LayerSetup(
            string stateMachineName,
            AnimatorParameter interrupt,
            params AnimatorParameterDefinition[] parameters)
        {
            _stateMachineName = stateMachineName;
            _interrupt = interrupt;
            _parameters = parameters
                .Append(AnimatorParameterDefinition.Trigger(interrupt))
                .ToArray();
        }

        public IReadOnlyList<AnimatorControllerLayer> FindLayers(AnimatorController animatorController)
        {
            return animatorController.layers
                .Where(layer => layer.stateMachine != null &&
                                (HasBehaviour(layer.stateMachine) || IsMissingBehaviour(layer.stateMachine)))
                .ToArray();
        }

        public void Create(AnimatorController animatorController, string layerName, AvatarMask avatarMask = null)
        {
            EnsureParameters(animatorController);

            var layer = animatorController.CreateLayer(layerName, avatarMask);
            EnsureComplete(layer.stateMachine);

            Save(animatorController);
        }

        /// <summary>
        /// Adds anything missing from the existing layers. Nothing is removed, and emotes, sit types and sleep types are
        /// left as they are.
        /// </summary>
        public void Update(AnimatorController animatorController)
        {
            var addedParameters = EnsureParameters(animatorController);

            if (addedParameters.Any())
                Debug.Log($"Added parameters: {string.Join(", ", addedParameters)}.", animatorController);

            foreach (var layer in FindLayers(animatorController))
            {
                var changes = EnsureComplete(layer.stateMachine);

                Debug.Log(
                    changes.Any()
                        ? $"Updated layer '{layer.name}': {string.Join(", ", changes)}."
                        : $"Layer '{layer.name}' is not missing anything.",
                    animatorController);
            }

            Save(animatorController);
        }

        IReadOnlyList<string> EnsureParameters(AnimatorController animatorController)
        {
            var result = animatorController.EnsureParameters(_parameters);

            foreach (var mismatch in result.TypeMismatches)
                Debug.LogWarning(mismatch.ToString(), animatorController);

            return result.Added;
        }

        IReadOnlyList<string> EnsureComplete(AnimatorStateMachine root)
        {
            var changes = new List<string>();

            if (root.defaultState == null)
            {
                root.defaultState = FindState(root, DefaultStateName) ?? root.AddState(DefaultStateName);
                changes.Add("set default state");
            }

            if (!HasBehaviour(root))
            {
                var stateMachine = FindStateMachine(root) ?? root.AddStateMachine(_stateMachineName);
                stateMachine.AddStateMachineBehaviour<TStateMachine>();
                changes.Add($"added '{typeof(TStateMachine).Name}'");
            }

            changes.AddRange(InterruptTransition.EnsureCorrect(root, _interrupt));

            return changes;
        }

        static bool HasBehaviour(AnimatorStateMachine root) =>
            AnimatorControllerWalker.StateMachines(root)
                .Any(stateMachine => stateMachine.behaviours.OfType<TStateMachine>().Any());

        // Still arranged as it was created, but without the behaviour.
        bool IsMissingBehaviour(AnimatorStateMachine root) =>
            FindState(root, DefaultStateName) != null && FindStateMachine(root) != null;

        AnimatorStateMachine FindStateMachine(AnimatorStateMachine root) =>
            root.stateMachines
                .Select(x => x.stateMachine)
                .FirstOrDefault(x => x.name == _stateMachineName);

        static AnimatorState FindState(AnimatorStateMachine root, string name) =>
            root.states
                .Select(x => x.state)
                .FirstOrDefault(x => x.name == name);

        static void Save(AnimatorController animatorController)
        {
            EditorUtility.SetDirty(animatorController);
            AssetDatabase.SaveAssets();
        }
    }
}
