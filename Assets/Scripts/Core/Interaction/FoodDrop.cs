using UnityEngine;

namespace BockBock.Core.Interaction
{
    public class FoodDrop : MonoBehaviour
    {
        [SerializeField] private string itemId;
        public string ItemId => itemId;

        private bool consumed;

        private FoodDropView view;

        private void Awake()
        {
            view = GetComponentInChildren<FoodDropView>();
        }

        public void Initialize(string id)
        {
            itemId = id;
            if (view != null) view.Apply(itemId);
        }
        public bool TryConsume()
        {
            if (consumed) return false;

            consumed = true;
            Destroy(gameObject);
            return true;
        }

    }
}
