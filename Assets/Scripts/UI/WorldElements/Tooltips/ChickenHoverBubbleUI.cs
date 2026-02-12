using UnityEngine;
using UnityEngine.UI;
using TMPro;

using BockBock.Chicken.Data;

namespace BockBock.UI.WorldElements.Tooltips
{
// This class is currently a placeholder for future implementation of the chicken hover bubble UI.
// It can be expanded with functionality to display information when hovering mouse over chickens.
// Updates health/stress/entropy from hovered chicken's normalized values.
    public class ChickenHoverBubbleUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI chickenNameText;
        [SerializeField] private Image healthBar;
        [SerializeField] private Image stressBar;
        [SerializeField] private Image entropyBar;
        [SerializeField] private Image fullnessBar;

        [Header("Bubble Position Offsets")]
        private Vector3 bubbleOffset; //Offset to apply bubble's position at chicken origin
        [SerializeField] private Vector3 bubbleOffsetX = Vector3.zero;
        [SerializeField] private Vector3 bubbleOffsetY = Vector3.up * 2f; //Offset to apply bubble's position above chicken


        public void UpdateChickenInfo(BockBock.Chicken.Data.Chicken chicken)
        {
            if (chicken == null) return;

            Vector3 offset = bubbleOffsetX + bubbleOffsetY;
            Vector3 screenPos = Camera.main.WorldToScreenPoint(chicken.transform.position + offset);

            var rt = (RectTransform)transform;
            rt.position = screenPos;

            chickenNameText.text = "Name: " + chicken.DisplayName;
            healthBar.fillAmount = chicken.Health;
            stressBar.fillAmount = chicken.Stress;
            entropyBar.fillAmount = chicken.Entropy;
            fullnessBar.fillAmount = chicken.Fullness;
        }

    }

}
