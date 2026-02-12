using UnityEngine;
using UnityEngine.SceneManagement;

using BockBock.Core.Databases.Locations;
using BockBock.Core.SceneManagement;

namespace BockBock.Town.UI
{
    public class TownUIController : MonoBehaviour
    {
        [Header("Locations")]
        [SerializeField] private LocationData groceryLocation;
        [SerializeField] private LocationData hardwareLocation;
        [SerializeField] private LocationData libraryLocation;
        [SerializeField] private LocationData ranchLocation;

        [Header("Panels")]
        [SerializeField] private ShopPanelUI groceryPanel;
        [SerializeField] private ShopPanelUI hardwarePanel;
        [SerializeField] private ShopPanelUI libraryPanel;
        [SerializeField] private RanchPanelUI ranchPanel;

        private void Start()
        {
            CloseAll();
        }

        public void OpenGrocery() => Open(groceryPanel, groceryLocation);
        public void OpenHardware() => Open(hardwarePanel, hardwareLocation);
        public void OpenLibrary()  => Open(libraryPanel, libraryLocation);
        public void OpenRanch()
        {
            CloseAll();
            ranchPanel.Open("Ranch");
        }

        private void Open(ShopPanelUI panel, LocationData location)
        {
            CloseAll();
            if (panel == null) return;
            panel.Open(location);
        }

        public void CloseAll()
        {
            if (groceryPanel != null) groceryPanel.gameObject.SetActive(false);
            if (hardwarePanel != null) hardwarePanel.gameObject.SetActive(false);
            if (libraryPanel != null) libraryPanel.gameObject.SetActive(false);
            if (ranchPanel != null) ranchPanel.gameObject.SetActive(false);
        }

        public void ReturnToPen()
        {
            CloseAll();
            SceneTransition.Instance.Load("Pen");
        }
    }
}
