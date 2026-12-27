namespace TabsStudioCloseRight
{
    public class CloseRight : TabsStudioExt.ITabsStudioAddin
    {
        public CloseRight()
        {
            menuItem = new System.Windows.Controls.MenuItem();
            menuItem.Header = "Close tabs to the right";
            menuItem.Click += OnCloseRight;
        }

        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
        {
            engine = engine_;
            engine.OpeningTabExtensionContextMenu += OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu += OpeningTabContextMenu;

            enumWindowFrames = new EnumWindowFrames(dte);
        }

        public void OnDisconnection()
        {
            engine.OpeningTabExtensionContextMenu -= OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu -= OpeningTabContextMenu;
        }

        private void OpeningTabExtensionContextMenu(object sender, TabsStudioExt.OpeningTabExtensionContextMenuEventArgs e)
        {
            storedTab = e.Tab;
            storedTabs = e.Tabs;
            PlaceMenuItem(e.ContextMenu);
        }

        private void OpeningTabContextMenu(object sender, TabsStudioExt.OpeningTabContextMenuEventArgs e)
        {
            storedTab = e.Tab;
            storedTabs = e.Tabs;
            PlaceMenuItem(e.ContextMenu);
        }

        private void PlaceMenuItem(System.Windows.Controls.ContextMenu menu)
        {
            foreach (object item in menu.Items)
            {
                if (item is System.Windows.Controls.Control)
                {
                    if ((item as System.Windows.Controls.Control).Name.Equals("CloseAllDocuments"))
                    {
                        menuItem.IsEnabled = HasTabsToTheRight();
                        menu.Items.Insert(menu.Items.IndexOf(item) + 1, menuItem);
                        break;
                    }
                }
            }
        }

        private bool HasTabsToTheRight()
        {
            return storedTabs.TabPanel2.Children.Count > 1 &&
                storedTabs.TabPanel2.Children.IndexOf(storedTab.TabItem) < storedTabs.TabPanel2.Children.Count - 1;
        }

        private void OnCloseRight(object sender, System.Windows.RoutedEventArgs e)
        {
            System.Collections.Generic.List<EnvDTE.Window> windows = new System.Collections.Generic.List<EnvDTE.Window>();
            for (int i = storedTabs.TabPanel2.Children.IndexOf(storedTab.TabItem) + 1;
                i < storedTabs.TabPanel2.Children.Count; ++i)
            {
                TabsStudioExt.Tab tab = 
                    FindTabByItem(storedTabs.TabPanel2.Children[i] as System.Windows.Controls.TabItem, storedTabs);
                if (tab != null)
                {
                    foreach (TabsStudioExt.TabExtension ext in tab.TabExtensions)
                        windows.Add(ext.Window);
                }
            }

            System.Collections.Generic.List<WindowFrame> frames = enumWindowFrames.GetWindowFrames();
            foreach (EnvDTE.Window w in windows)
            {
                foreach (WindowFrame frame in frames)
                {
                    if (frame.w == w)
                    {
                        bool userCancelled = frame.frame.CloseFrame(
                            (uint)Microsoft.VisualStudio.Shell.Interop.__FRAMECLOSE.FRAMECLOSE_PromptSave) != 
                                Microsoft.VisualStudio.VSConstants.S_OK;
                        if (userCancelled)
                            return;
                        break;
                    }
                }
            }
        }

        private TabsStudioExt.Tab FindTabByItem(System.Windows.Controls.TabItem tabItem, TabsStudioExt.Tabs tabs)
        {
            foreach (TabsStudioExt.Tab tab in tabs.TabList)
            {
                if (tab.TabItem == tabItem)
                    return tab;
            }
            return null;
        }

        private TabsStudioExt.ITabsStudioEngine engine;
        private TabsStudioExt.Tab storedTab;
        private TabsStudioExt.Tabs storedTabs;
        private System.Windows.Controls.MenuItem menuItem;
        private EnumWindowFrames enumWindowFrames;
    }
}