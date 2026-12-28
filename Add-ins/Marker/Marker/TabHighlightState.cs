namespace TabsStudioMarker
{
    public class TabHighlightState
    {
        public TabHighlightState()
        {
        }

        public TabHighlightState(System.Collections.Generic.List<string> extensions_, uint highlightIndex_)
        {
            extensions = extensions_;
            highlightIndex = highlightIndex_;
        }

        public System.Collections.Generic.List<string> extensions;
        public uint highlightIndex;
    }
}
