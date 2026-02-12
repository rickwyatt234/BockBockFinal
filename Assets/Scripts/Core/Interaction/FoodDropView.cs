using TMPro;
using UnityEngine;

using BockBock.Core.Databases.Items;

namespace BockBock.Core.Interaction
{
    public class FoodDropView : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ItemDatabase itemDatabase;
        [SerializeField] private Transform modelRoot;

        [Header("Optional UI")]
        [SerializeField] private TMP_Text label;

        public void Apply(string itemId)
        {
            if (label != null)
                label.text = itemId;

            if (itemDatabase == null) return;

            var item = itemDatabase.GetById(itemId);
            if (item == null) return;

            if (label != null)
                label.text = item.displayName;
        }
    }
}
