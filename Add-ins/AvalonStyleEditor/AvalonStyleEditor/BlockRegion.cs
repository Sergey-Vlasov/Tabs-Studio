namespace TabsStudioAvalonStyleEditor
{
    class BlockRegion
    {
        public int StartOffset { get; private set; }
        public int EndOffset { get; private set; }

        public BlockRegion(int startOffset, int endOffset)
        {
            this.StartOffset = startOffset;
            this.EndOffset = endOffset;
        }
    }
}
