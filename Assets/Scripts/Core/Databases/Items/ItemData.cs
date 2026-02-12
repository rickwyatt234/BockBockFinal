using UnityEngine;
using System.Collections.Generic;

namespace BockBock.Core.Databases.Items
{
    [CreateAssetMenu(menuName = "Item")]
    public class ItemData : ScriptableObject
    {
        public string id;              // unique stable id
        public string displayName;

        public string description;

        public Sprite icon;

        public int cost;
        
        public float fullnessDelta;
        public float healthDelta;
        public float stressDelta;
        public float entropyDelta;

        public List<string> tags = new(); //grocery, hardware, library
    }
}