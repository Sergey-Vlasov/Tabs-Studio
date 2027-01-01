namespace TabsStudioSorter
{
    class FixedTabInfo
    {
        public FixedTabInfo(string project_, string extension_, bool isDocument_, string paths_, string untransformedName)
        {
            project = project_;
            extension = extension_;
            isDocument = isDocument_;
            paths = paths_;
            this.untransformedName = untransformedName;
        }

        public string project, extension;
        public bool isDocument;
        public string paths;
        public string untransformedName;
    }
}
