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
    /// Creates an Animator layer for a type of interaction, or updates an existing one with anything it is missing.
    /// A layer is for the interaction if it has its <typeparamref name="TStateMachine"/>.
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

        public IReadOnlyList<string> GetLayerNames(AnimatorController animatorController) =>
            animatorController.GetLayersContaining<TStateMachine>()
                .Select(layer => layer.name)
                .ToArray();

        public void Create(AnimatorController animatorController, string layerName, AvatarMask avatarMask = null)
        {
            EnsureParameters(animatorController);

            var root = animatorController.CreateLayer(layerName, avatarMask).stateMachine;
            EnsureComplete(root);

            root.AddStateMachine(_stateMachineName).AddStateMachineBehaviour<TStateMachine>();

            Save(animatorController);
        }

        /// <summary>
        /// Adds anything missing from the layer. Nothing is removed, and its emotes, sit types or sleep types are left
        /// as they are.
        /// </summary>
        public void Update(AnimatorController animatorController, string layerName)
        {
            var layer = animatorController.GetLayersContaining<TStateMachine>()
                .FirstOrDefault(x => x.name == layerName);

            if (layer == null)
            {
                Debug.LogError(
                    $"Layer '{layerName}' with '{typeof(TStateMachine).Name}' not found.", animatorController);
                return;
            }

            var changes = EnsureParameters(animatorController)
                .Select(parameter => $"added parameter '{parameter}'")
                .Concat(EnsureComplete(layer.stateMachine))
                .ToArray();

            Debug.Log(
                changes.Any()
                    ? $"Updated layer '{layerName}': {string.Join(", ", changes)}."
                    : $"Layer '{layerName}' is not missing anything.",
                animatorController);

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

            changes.AddRange(InterruptTransition.EnsureCorrect(root, _interrupt));

            return changes;
        }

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
