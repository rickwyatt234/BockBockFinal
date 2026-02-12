using TMPro;
using UnityEngine;
using UnityEngine.UI;

using BockBock.Core.Framework;
using BockBock.Chicken.Data;

namespace BockBock.Town.UI
{
    public class ChickenNamingPopupUI : MonoBehaviour
    {
        [Header("UI")]
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private TMP_InputField nameInput;
        [SerializeField] private Button confirmButton;
        [SerializeField] private Button skipAllButton;
        [SerializeField] private Button cancelButton;

        private void Awake()
        {
            if (confirmButton != null) confirmButton.onClick.AddListener(Confirm);
            if (skipAllButton != null) skipAllButton.onClick.AddListener(SkipAll);
            if (cancelButton != null) cancelButton.onClick.AddListener(CancelOne);
        }

        private void OnEnable()
        {
            Refresh();
        }

        public void Refresh()
        {
            var state = GameRoot.Instance != null ? GameRoot.Instance.State : null;
            if (state == null)
            {
                gameObject.SetActive(false);
                return;
            }

            var next = GetNext(state);
            if (next == null)
            {
                gameObject.SetActive(false);
                return;
            }

            if (promptText != null)
                promptText.text = "Name your chicken:";

            if (nameInput != null)
            {
                nameInput.text = "";
                nameInput.ActivateInputField();
            }
        }

        private ChickenSave GetNext(RunState state)
        {
            // Clean null/invalid ids defensively
            while (state.pendingChickenNameIds != null && state.pendingChickenNameIds.Count > 0)
            {
                var id = state.pendingChickenNameIds[0];
                var save = ChickenSaveUtils.FindById(state.chickens, id);
                if (save != null) return save;

                state.pendingChickenNameIds.RemoveAt(0);
            }

            return null;
        }

        private void Confirm()
        {
            var state = GameRoot.Instance.State;
            var save = GetNext(state);
            if (save == null) { gameObject.SetActive(false); return; }

            string proposed = nameInput != null ? nameInput.text : null;
            proposed = (proposed ?? "").Trim();

            if (!string.IsNullOrWhiteSpace(proposed))
                save.displayName = proposed;

            // remove current from queue
            state.pendingChickenNameIds.RemoveAt(0);
            GameRoot.Instance.Save();

            Refresh();
        }

        private void CancelOne()
        {
            // Keep default name for this one; just pop
            var state = GameRoot.Instance.State;
            if (state.pendingChickenNameIds != null && state.pendingChickenNameIds.Count > 0)
            {
                state.pendingChickenNameIds.RemoveAt(0);
                GameRoot.Instance.Save();
            }

            Refresh();
        }

        private void SkipAll()
        {
            var state = GameRoot.Instance.State;
            state.skipChickenNaming = true;

            // Clear remaining queue
            state.pendingChickenNameIds?.Clear();
            GameRoot.Instance.Save();

            gameObject.SetActive(false);
            state.skipChickenNaming = false;
        }
    }
}
