using System.Collections.Generic;
using UnityEngine;

namespace BockBock.Core.Databases.Eggs
{
    [CreateAssetMenu(menuName = "Egg Archetype")]
    public class EggArchetypeData : ScriptableObject
    {
        [Header("Identity")]
        public string id;                 // unique stable id
        public string displayName;

        public string description;

        [Header("Economy")]
        public float baseWorth = 10f;

        [Header("Presentation")]
        public Sprite icon;

        [Header("Default Tags")]
        public List<string> tags = new();
    }
}
