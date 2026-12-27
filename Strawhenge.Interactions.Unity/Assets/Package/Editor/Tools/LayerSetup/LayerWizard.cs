using Strawhenge.Common.Unity.Editor.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

namespace Strawhenge.Interactions.Unity.Editor
{
    /// <summary>
    /// Creates a layer, or updates one picked from the controller's layers that have the
    /// <typeparamref name="TStateMachine"/>.
    /// </summary>
    public abstract class LayerWizard<TStateMachine> : ScriptableWizard where TStateMachine : StateMachineBehaviour
    {
        protected const string CreateButton = "Create";
        const string UpdateButton = "Update";

        AnimatorController _animatorController;
        IReadOnlyList<string> _layerNames = Array.Empty<string>();
        int _selectedLayerIndex;
        bool _isUpdating;

        internal abstract LayerSetup<TStateMachine> Setup { get; }

        protected abstract string NewLayerName { get; }

        protected virtual AvatarMask NewLayerAvatarMask => null;

        protected void OnEnable()
        {
            _animatorController = LastUsed.AnimatorController;
        }

        protected override bool DrawWizardGUI()
        {
            var result = base.DrawWizardGUI();

            DrawAnimatorController();

            _layerNames = _animatorController != null
                ? Setup.GetLayerNames(_animatorController)
                : Array.Empty<string>();

            _isUpdating = DrawIsUpdating(hasExistingLayers: _layerNames.Any());

            if (_isUpdating)
                DrawLayerSelection();
            else
                DrawNewLayerFields();

            createButtonName = _isUpdating ? UpdateButton : CreateButton;
            errorString = GetError();
            isValid = _animatorController != null &&
                      string.IsNullOrEmpty(errorString) &&
                      (_isUpdating || !string.IsNullOrWhiteSpace(NewLayerName));

            return result;
        }

        /// <returns>True to update an existing layer, false to create a new one.</returns>
        protected abstract bool DrawIsUpdating(bool hasExistingLayers);

        protected virtual void DrawNewLayerFields()
        {
        }

        void DrawAnimatorController()
        {
            var animatorController = EditorGUILayout.ObjectField(
                label: "Animator Controller",
                obj: _animatorController,
                objType: typeof(AnimatorController),
                allowSceneObjects: false) as AnimatorController;

            if (_animatorController == animatorController)
                return;

            _animatorController = animatorController;
            _selectedLayerIndex = 0;
            LastUsed.AnimatorController = animatorController;
        }

        void DrawLayerSelection()
        {
            _selectedLayerIndex = EditorGUILayout.Popup(
                label: "Layer",
                selectedIndex: Mathf.Clamp(_selectedLayerIndex, 0, Mathf.Max(0, _layerNames.Count - 1)),
                displayedOptions: _layerNames.ToArray());
        }

        string GetError()
        {
            if (_animatorController == null)
                return string.Empty;

            if (_isUpdating)
            {
                return _layerNames.Any()
                    ? string.Empty
                    : $"No layers with '{typeof(TStateMachine).Name}' found.";
            }

            return _animatorController.layers.Any(layer => layer.name == NewLayerName)
                ? $"Layer '{NewLayerName}' already exists."
                : string.Empty;
        }

        // Not private, as Unity wouldn't find it on a base class.
        protected void OnWizardCreate()
        {
            if (_isUpdating)
                Setup.Update(_animatorController, _layerNames[_selectedLayerIndex]);
            else
                Setup.Create(_animatorController, NewLayerName, NewLayerAvatarMask);
        }
    }
}
