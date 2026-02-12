using System.Collections.Generic;

using BockBock.Core.Databases.Items;
using BockBock.Core.Databases.Locations;

    public static class ShopCatalogHelper
    {
        // Returns all items from the database that match any tag in location.shopTags.
        public static List<ItemData> GetItemsForLocation(ItemDatabase db, LocationData location)
        {
            var result = new List<ItemData>();
            if (db == null || location == null) return result;
            if (db.items == null || db.items.Count == 0) return result;
            if (location.acceptedTags == null || location.acceptedTags.Count == 0) return result;

            for (int i = 0; i < db.items.Count; i++)
            {
                var item = db.items[i];
                if (item == null) continue;
                if (item.tags == null || item.tags.Count == 0) continue;

                if (HasAnyMatchingTag(item.tags, location.acceptedTags))
                    result.Add(item);
            }

            return result;
        }

        private static bool HasAnyMatchingTag(List<string> itemTags, List<string> shopTags)
        {
            for (int i = 0; i < itemTags.Count; i++)
            {
                var t = itemTags[i];
                if (string.IsNullOrWhiteSpace(t)) continue;

                for (int j = 0; j < shopTags.Count; j++)
                {
                    if (t == shopTags[j])
                        return true;
                }
            }
            return false;
        }
    }

