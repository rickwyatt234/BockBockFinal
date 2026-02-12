using System.Collections.Generic;
using UnityEngine;

using BockBock.Core.Databases.Events;
using BockBock.UI.HUD.Alerts;

namespace BockBock.Chicken.Data
{
    public class Chicken : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private string chickenId;
        [SerializeField] private string displayName = "Chicken";

        private bool hasShownStarvationAlert = false;
        private bool hasShownOvereatingAlert = false;
        private bool hasShownStressAlert = false;

        [Header("Runtime Stats (authoritative in-scene)")]
        [Range(0f, 1.3f)][SerializeField] private float fullness = 0.5f;
        [Range(0f, 1f)][SerializeField] private float health = 0.5f;
        [Range(0f, 1f)][SerializeField] private float stress = 0.25f;
        [Range(0f, 1f)][SerializeField] private float entropy = 0f;
        [Range(-1f, 2f)][SerializeField] private float luck = 0f;

        [Header("Tinting")]
        [SerializeField] private bool enableTinting = true;
        [SerializeField] private Color healthyColor = Color.white;
        [SerializeField] private Color lowHealthColor = new Color(1f, 0.2f, 0.2f); // Red
        [SerializeField] private Color stressedColor = new Color(0.2f, 0.2f, 1f); // Blue 
        [SerializeField] private Color hungryColor = new Color(0.5f, 0.5f, 0.5f); // Grey
        [SerializeField] private Color entropicColor = new Color(0.8f, 0.5f, 0.2f); // Purple

        [Header("Runtime History/Tags")]
        [SerializeField] private List<string> itemsEatenIds = new();
        [SerializeField] private List<string> visualTags = new();
        [SerializeField] private bool isDead;

        private Renderer chickenRenderer;

        public string ChickenId => chickenId;
        public string DisplayName => displayName;

        public float Fullness => fullness;
        public float Health => health;
        public float Stress => stress;
        public float Entropy => entropy;

        //Luck only affects egg production quantity
        //Higher luck = higher chance of multiple eggs
        public float Luck => luck; // -1 to 2. (-1 eggs per day to +2 eggs per day)

        public IReadOnlyList<string> ItemsEatenIds => itemsEatenIds;
        public IReadOnlyList<string> VisualTags => visualTags;

        [SerializeField] private WorldEventDatabase worldEventDatabase; 
        [SerializeField] private AlertDatabase alertDatabase;
        public bool IsDead => isDead;

        private void Awake()
        {
            if (string.IsNullOrWhiteSpace(chickenId))
                chickenId = System.Guid.NewGuid().ToString();

            chickenRenderer = GetComponent<Renderer>();
            if (chickenRenderer == null)
                chickenRenderer = GetComponentInChildren<Renderer>();
        }

        private void Update()
        {
            TickPassive(Time.deltaTime);
            UpdateTint();
        }

        /// <summary>
        /// Used by ChickenSave to load values into the runtime chicken.
        /// Keeps setters centralized and avoids exposing public fields.
        /// </summary>
        public void SetRuntime(
            string id,
            string name,
            float fullness01,
            float health01,
            float stress01,
            float entropy01,
            float luck,
            List<string> eatenIds,
            List<string> tags,
            bool dead
        )
        {
            if (!string.IsNullOrWhiteSpace(id))
                chickenId = id;

            displayName = string.IsNullOrWhiteSpace(name) ? "Chicken" : name;

            fullness = Mathf.Clamp(fullness01, 0f, 1.3f);
            health = Mathf.Clamp01(health01);
            stress = Mathf.Clamp01(stress01);
            entropy = Mathf.Clamp01(entropy01);
            luck = Mathf.Clamp(luck, -1f, 2f);

            itemsEatenIds = eatenIds != null ? new List<string>(eatenIds) : new List<string>();
            visualTags = tags != null ? new List<string>(tags) : new List<string>();

            isDead = dead;
            if (isDead) gameObject.SetActive(false);
        }

        public void ApplyItem(BockBock.Core.Databases.Items.ItemData item)
        {
            if (isDead || item == null) return;

            fullness = Mathf.Clamp(fullness + item.fullnessDelta, 0f, 1.3f);
            health = Mathf.Clamp01(health + item.healthDelta);
            stress = Mathf.Clamp01(stress + item.stressDelta);
            entropy = Mathf.Clamp01(entropy + item.entropyDelta);

            if (!string.IsNullOrWhiteSpace(item.id))
                itemsEatenIds.Add(item.id);

            if (health <= 0f)
                Die();
        }

        public void TickPassive(float deltaTime)
        {
            if (isDead) return;

            fullness = Mathf.Clamp(fullness - 0.001f * deltaTime, 0f, 1.3f);
            stress = Mathf.Clamp01(stress + 0.001f * deltaTime);

            if (fullness >= 1f)
            {
                health = Mathf.Clamp01(health - 0.01f * deltaTime);
                if (!hasShownOvereatingAlert)
                {
                    AlertManager.Instance.AddAlert(alertDatabase.GetEventByID(212));
                    hasShownOvereatingAlert = true;
                }
            }
            else
            {
                hasShownOvereatingAlert = false; // Reset when condition becomes false
            }


            if (fullness <= 0f)
            {
                health = Mathf.Clamp01(health - 0.01f * deltaTime);
                if (!hasShownStarvationAlert)
                {
                    AlertManager.Instance.AddAlert(alertDatabase.GetEventByID(213));
                    hasShownStarvationAlert = true;
                }
            }
            else
            {
                hasShownStarvationAlert = false; // Reset when condition becomes false
            }


            if (stress >= 1f)
            {
                entropy = Mathf.Clamp01(entropy + 0.001f * deltaTime);
                health = Mathf.Clamp01(health - 0.005f * deltaTime);  
                if (!hasShownStressAlert)
                {
                    AlertManager.Instance.AddAlert(alertDatabase.GetEventByID(214)); //High stress alert event ID
                    hasShownStressAlert = true;
                }
            }
            else
            {
                hasShownStressAlert = false; // Reset when condition becomes false
            }


            if (health <= 0f)
                Die();
        }



        public void AddStress(float amount)
        {
            if (isDead) return;
            stress = Mathf.Clamp01(stress + amount);
        }

        public void ReduceStress(float amount)
        {
            if (isDead) return;
            stress = Mathf.Clamp01(stress - amount);
        }

        private void UpdateTint()
        {
            if (!enableTinting || chickenRenderer == null) return;

            // Start with healthy color
            Color tintColor = healthyColor;

            // Blend towards red if health is low (0.35 or below)
            if (health < 0.35f)
            {
                float healthLerpFactor = 1f - (health / 0.35f); // 0 at 0.35, 1 at 0
                tintColor = Color.Lerp(tintColor, lowHealthColor, healthLerpFactor); // More aggressive (was 0.8f)
            }

            // Blend towards orange if stress is high (0.65 or above)
            if (stress > 0.65f)
            {
                float stressLerpFactor = (stress - 0.65f) / 0.35f; // 0 at 0.65, 1 at 1.0
                tintColor = Color.Lerp(tintColor, stressedColor, stressLerpFactor); // More aggressive (was 0.7f)
            }

            // Blend towards pale if hungry (fullness below 0.35)
            if (fullness < 0.35f)
            {
                float hungryLerpFactor = 1f - (fullness / 0.35f); // 0 at 0.35, 1 at 0
                tintColor = Color.Lerp(tintColor, hungryColor, hungryLerpFactor); // More aggressive (was 0.6f)
            }

            if (entropy > 0.5f)
            {
                float entropicLerpFactor = (entropy - 0.5f) / 0.5f; // 0 at 0.5, 1 at 1.0
                tintColor = Color.Lerp(tintColor, entropicColor, entropicLerpFactor); // More aggressive (was 0.6f)
            }
            ApplyTint(tintColor);
        }

        private void ApplyTint(Color color)
        {
            if (chickenRenderer == null) return;

            // Set the color on the material
            foreach (var mat in chickenRenderer.materials)
            {
                mat.color = color;
            }
        }
        
        public void Die()
        {
            if (isDead) return;
            isDead = true;
            gameObject.SetActive(false);
            AlertManager.Instance.AddAlert(alertDatabase.GetEventByID(211)); //Chicken death event ID
        }
    }
}
