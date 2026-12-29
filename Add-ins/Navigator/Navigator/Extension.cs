namespace TabsStudioNavigator
{
    class Extension
    {
        public Extension(TabsStudioExt.TabExtension ext_)
        {
            ext = ext_;
        }

        public void Activate()
        {
            ext.Window.Activate();
        }

        public bool IsEqual(System.Windows.Controls.Label label)
        {
            return ext.Label == label;
        }

        private TabsStudioExt.TabExtension ext;
    }
}
