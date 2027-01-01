namespace TabsStudioSorter
{
    class TabInfo
    {
        public TabInfo(System.Windows.Controls.TabItem item_, System.EventHandler topChanged_)
        {
            item = item_;
            topChanged = topChanged_;
        }

        public System.Windows.Controls.TabItem item;
        public System.EventHandler topChanged;
    }
}
