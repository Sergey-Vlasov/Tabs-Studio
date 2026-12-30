namespace TabsStudioOpenAll
{
    public class OpenAll : TabsStudioExt.ITabsStudioAddin
    {
        public OpenAll()
        {
            storedMenuItems = new System.Collections.Generic.List<System.Windows.Controls.MenuItem>();

            openAllMenuItem = new System.Windows.Controls.MenuItem();
            openAllMenuItem.Header = "Open all";
            openAllMenuItem.Click += OpenAllItems;
        }

        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
        {
            engine = engine_;
            engine.OpeningTabExtensionContextMenu += OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu += OpeningTabContextMenu;
        }

        public void OnDisconnection()
        {
            engine.OpeningTabExtensionContextMenu -= OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu -= OpeningTabContextMenu;
        }

        private void OpeningTabExtensionContextMenu(object sender,
            TabsStudioExt.OpeningTabExtensionContextMenuEventArgs e)
        {
            OpeningContextMenu(e.ContextMenu);
        }

        private void OpeningTabContextMenu(object sender, TabsStudioExt.OpeningTabContextMenuEventArgs e)
        {
            OpeningContextMenu(e.ContextMenu);
        }

        private void OpeningContextMenu(System.Windows.Controls.ContextMenu menu)
        {
            FindOpenMenuItems(menu);
            if (storedMenuItems.Count > 1)
                PlaceMenuItem(openAllMenuItem, menu);
        }

        private void FindOpenMenuItems(System.Windows.Controls.ContextMenu menu)
        {
            storedMenuItems.Clear();
            foreach (object item in menu.Items)
            {
                System.Windows.Controls.MenuItem menuItem = item as System.Windows.Controls.MenuItem;
                if (menuItem != null && menuItem.Name.Equals("Open"))
                    storedMenuItems.Add(menuItem);
            }
        }

        private void PlaceMenuItem(System.Windows.Controls.MenuItem menuItem,
            System.Windows.Controls.ContextMenu menu)
        {
            foreach (object item in menu.Items)
            {
                if (item is System.Windows.Controls.Control)
                {
                    if ((item as System.Windows.Controls.Control).Name.Equals("Open"))
                    {
                        menu.Items.Insert(menu.Items.IndexOf(item), menuItem);
                        break;
                    }
                }
            }
        }

        private void OpenAllItems(object sender, System.Windows.RoutedEventArgs e)
        {
            foreach (System.Windows.Controls.MenuItem menuItem in storedMenuItems)
                SimulateMenuClick(menuItem);
        }

        private void SimulateMenuClick(System.Windows.Controls.MenuItem item) 
        {
            System.Reflection.MethodInfo mi = typeof(System.Windows.Controls.MenuItem).GetMethod("OnClick",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            mi.Invoke(item, System.Reflection.BindingFlags.NonPublic |
                System.Reflection.BindingFlags.Public |
                System.Reflection.BindingFlags.Instance, null, null,
                System.Globalization.CultureInfo.CurrentCulture);
        }

        private TabsStudioExt.ITabsStudioEngine engine;
        private System.Windows.Controls.MenuItem openAllMenuItem;
        private System.Collections.Generic.List<System.Windows.Controls.MenuItem> storedMenuItems;
    }
}