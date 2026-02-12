namespace BockBock.EggSystem
{
    // Minimal static payload for UI drag-drop.
    public static class EggDragContext
    {
        public static bool IsDragging { get; private set; }
        public static string ArchetypeId { get; private set; }
        public static int Count { get; private set; } // for future (sell multiple)

        public static void Begin(string archetypeId, int count)
        {
            IsDragging = true;
            ArchetypeId = archetypeId;
            Count = count;
        }

        public static void End()
        {
            IsDragging = false;
            ArchetypeId = null;
            Count = 0;
        }
    }
}
