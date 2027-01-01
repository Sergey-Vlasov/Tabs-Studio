namespace SuperCommands
{
    public class SuperCommands : TabsStudioExt.ITabsStudioAddin
    {
        public SuperCommands()
        {
            menuItemCloseGroup = new System.Windows.Controls.MenuItem();
            menuItemCloseGroup.Header = "Close super group";
            menuItemCloseGroup.Click += OnCloseGroup;

            menuItemCloseAllButThis = new System.Windows.Controls.MenuItem();
            menuItemCloseAllButThis.Header = "Close all but this super group";
            menuItemCloseAllButThis.Click += OnCloseAllButThis;

            superGroupProperties = new TabsStudioExt.Util.SuperGroupProperties();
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
            if (superGroupProperties.GetName(e.Tab.TabItem) != null)
            {
                storedTab = e.Tab;
                storedTabs = e.Tabs;
                PlaceMenuItem(e.ContextMenu);
            }
        }

        private void OpeningTabContextMenu(object sender, TabsStudioExt.OpeningTabContextMenuEventArgs e)
        {
            if (superGroupProperties.GetName(e.Tab.TabItem) != null)
            {
                storedTab = e.Tab;
                storedTabs = e.Tabs;
                PlaceMenuItem(e.ContextMenu);
            }
        }

        private void PlaceMenuItem(System.Windows.Controls.ContextMenu menu)
        {
            foreach (object item in menu.Items)
            {
                if (item is System.Windows.Controls.Control)
                {
                    if ((item as System.Windows.Controls.Control).Name.Equals("CloseAllDocuments"))
                    {
                        int i = menu.Items.IndexOf(item);
                        menu.Items.Insert(++i, new System.Windows.Controls.Separator());
                        menu.Items.Insert(++i, menuItemCloseGroup);
                        menu.Items.Insert(++i, menuItemCloseAllButThis);
                        break;
                    }
                }
            }
        }

        private void OnCloseGroup(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                System.Collections.Generic.List<EnvDTE.Window> windows = new System.Collections.Generic.List<EnvDTE.Window>();
                AddRange(windows, FirstIndex(), LastIndex());
                CloseWindows(windows);
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message + System.Environment.NewLine + ex.StackTrace,
                    "SuperCommands (Unhandled exception)",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private void OnCloseAllButThis(object sender, System.Windows.RoutedEventArgs e)
        {
            try
            {
                System.Collections.Generic.List<EnvDTE.Window> windows = new System.Collections.Generic.List<EnvDTE.Window>();
                if (FirstIndex() > 0)
                    AddRange(windows, 0, FirstIndex() - 1);
                if (LastIndex() < storedTabs.TabPanel2.Children.Count - 1)
                    AddRange(windows, LastIndex() + 1, storedTabs.TabPanel2.Children.Count - 1);
                CloseWindows(windows);
            }
            catch (System.Exception ex)
            {
                System.Windows.MessageBox.Show(ex.Message + System.Environment.NewLine + ex.StackTrace,
                    "SuperCommands (Unhandled exception)",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        private int FirstIndex()
        {
            int result = storedTabs.TabPanel2.Children.IndexOf(storedTab.TabItem);
            if (result < 0)
                return -1;
            while (!superGroupProperties.IsFirstTab(storedTabs.TabPanel2.Children[result]))
                --result;
            return result;
        }

        private int LastIndex()
        {
            int result = storedTabs.TabPanel2.Children.IndexOf(storedTab.TabItem);
            if (result < 0)
                return -1;
            while (!superGroupProperties.IsLastTab(storedTabs.TabPanel2.Children[result]))
                ++result;
            return result;
        }

        private void AddRange(System.Collections.Generic.List<EnvDTE.Window> windows, int first, int last)
        {
            for (int i = first; i <= last; ++i)
            {
                TabsStudioExt.Tab tab =
                    FindTabByItem(storedTabs.TabPanel2.Children[i] as System.Windows.Controls.TabItem, storedTabs);
                if (tab != null)
                {
                    foreach (TabsStudioExt.TabExtension ext in tab.TabExtensions)
                        windows.Add(ext.Window);
                }
            }
        }

        private void CloseWindows(System.Collections.Generic.List<EnvDTE.Window> windows)
        {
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
        private System.Windows.Controls.MenuItem menuItemCloseGroup, menuItemCloseAllButThis;
        private EnumWindowFrames enumWindowFrames;
        private TabsStudioExt.Util.SuperGroupProperties superGroupProperties;
    }
}
