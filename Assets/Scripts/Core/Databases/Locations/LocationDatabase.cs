using System.Collections.Generic;
using UnityEngine;

namespace BockBock.Core.Databases.Locations
{
    [CreateAssetMenu(menuName = "Town Database")]
    public class TownDatabase : ScriptableObject
    {
        public List<LocationData> locations = new();
    }
}
