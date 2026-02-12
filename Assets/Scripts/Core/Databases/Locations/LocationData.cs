using System.Collections.Generic;
using UnityEngine;

namespace BockBock.Core.Databases.Locations
{
    [CreateAssetMenu(menuName = "Location")]
    public class LocationData : ScriptableObject
    {
        public string id;
        public string displayName;

        [Header("UI Layout")]
        public Vector2 uiAnchoredPosition;

        [Header("Shop Tags Sold Here")]
        public List<string> acceptedTags = new List<string> { "grocery", "hardware", "library" };
    }
}
