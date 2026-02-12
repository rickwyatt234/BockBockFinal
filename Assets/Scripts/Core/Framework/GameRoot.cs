using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

using BockBock.Chicken.Data;
using BockBock.Core.DaySystem;
using BockBock.Core.SceneManagement;
using BockBock.UI.HUD.EggInventory;

namespace BockBock.Core.Framework
{
    public class GameRoot : MonoBehaviour
    {
        public static GameRoot Instance { get; private set; }

        public RunState State { get; private set; }

        [Header("Config")]
        [SerializeField] private GameConfig config;
        public GameConfig Config => config;

        [Header("Defaults")]
        [SerializeField] private int defaultDays = 30;

        private const string SaveKey = "CHICKEN_SAVE_V2";

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            if (config == null)
                Debug.LogError("[GameRoot] GameConfig is not assigned.");

            EnsureTransitionsExist();
            SceneManager.LoadScene("MainMenu");
            
            //Debug.Log($"[BootDebug] Awake in scene: {SceneManager.GetActiveScene().name}");

            //ClearSave(); // for testing
            //LoadOrNew();
        }

        private void Start()
        {
            //Debug.Log($"[BootDebug] Start in scene: {SceneManager.GetActiveScene().name}");
        }
        public void NewRun()
        {
            State = new RunState
            {
                daysRemaining = defaultDays,
                money = 150,
                inventory = new List<InventoryStack>(),
                chickens = new List<ChickenSave>(),
                eggs = new List<EggRecord>(),
                todaySummary = new DaySummary(),
                introPlayed = false,
            };
            Save();
            EnsureTransitionsExist();
            DayResolver.StartNewDay(State);
            SceneTransition.Instance.Load("Pen");
        }

        public void Save()
        {
            var json = JsonUtility.ToJson(State);
            PlayerPrefs.SetString(SaveKey, json);
            PlayerPrefs.Save();
        }

        public void LoadOrNew()
        {
            if (!PlayerPrefs.HasKey(SaveKey))
            {
                NewRun();
                return;
            }

            var json = PlayerPrefs.GetString(SaveKey);
            State = JsonUtility.FromJson<RunState>(json);

            if (State == null)
            {
                NewRun();
                return;
            }

            ValidateState();
        }

        private void ValidateState()
        {
            State.inventory ??= new List<InventoryStack>();
            State.chickens ??= new List<ChickenSave>();
            State.eggs ??= new List<EggRecord>();
            State.eggsToCollect ??= new List<EggRecord>();
            State.todaySummary ??= new DaySummary();
            EnsureTransitionsExist();
            SceneTransition.Instance.Load("Pen");
        }

        public void ClearSave()
        {
            PlayerPrefs.DeleteKey(SaveKey);
            PlayerPrefs.Save();
        }

        private void OnApplicationQuit()
        {
            SyncAllRuntimeToRunState();
            Save();
        }



        public void CollectAllEggs()
        {
            var s = State;
            if (s == null) return;

            s.eggs ??= new List<EggRecord>();
            s.eggsToCollect ??= new List<EggRecord>();

            if (s.eggsToCollect.Count == 0) return;

            s.eggs.AddRange(s.eggsToCollect);
            s.eggsToCollect.Clear();

            Save();
        }

        public int SellAllEggs()
        {
            var s = State;
            if (s == null) return 0;

            EggInventoryPanelUI eggInventoryPanelUI = Object.FindFirstObjectByType<EggInventoryPanelUI>();

            s.eggs ??= new List<EggRecord>();
            s.eggsToCollect ??= new List<EggRecord>();

            int totalEarned = 0;
            foreach (var egg in s.eggs)
            {
                totalEarned += Mathf.RoundToInt(egg.worth);
            }

            s.money += totalEarned;
            s.todaySummary.moneyEarnedToday = totalEarned;
            s.totalMoneyEarned += totalEarned;
            s.eggs.Clear();

            Save();
            eggInventoryPanelUI.Refresh();
            return totalEarned;
        }


        /// <summary>
        /// Pulls runtime Chicken components into RunState before any save-sensitive transition.
        /// Safe to call even if no chickens exist in the current scene.
        /// </summary>
        public void SyncAllRuntimeToRunState()
        {
            if (State == null) return;

            // If you only want to sync on Pen scene, you can gate it:
            // if (SceneManager.GetActiveScene().name != "Pen") return;

            var syncs = Object.FindObjectsByType<ChickenSynchronizer>(FindObjectsSortMode.None);
            for (int i = 0; i < syncs.Length; i++)
            {
                if (syncs[i] == null) continue;
                syncs[i].SaveToRunState();
            }
        }

        public void GoToTown()
        {
            EnsureTransitionsExist();
            SyncAllRuntimeToRunState();
            Save();
            SceneTransition.Instance.Load("Town");
        }

        public void GoToPen()
        {
            EnsureTransitionsExist();
            SyncAllRuntimeToRunState();
            Save();
            SceneTransition.Instance.Load("Pen");
        }

        public void GoToResults()
        {
            EnsureTransitionsExist();
            SyncAllRuntimeToRunState();
            Save();
            SceneTransition.Instance.Load("Results");
        }




        private void EnsureTransitionsExist()
        {
            if (SceneTransition.Instance == null)
            {
                var go = new GameObject("SceneTransition (Runtime)");
                go.AddComponent<SceneTransition>();
            }

            if (ScreenFader.Instance == null)
            {
                Debug.LogError("[Transitions] ScreenFader.Instance is null. Add ScreenFader prefab to the bootstrap scene (or to every scene when testing).");
                
            }
        }

    }
}
