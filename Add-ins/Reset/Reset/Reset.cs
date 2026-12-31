namespace TabsStudioReset
{
    public class Reset : TabsStudioExt.ITabsStudioAddin
    {
        public Reset()
        {
            resetMenuItem = new System.Windows.Controls.MenuItem();
            resetMenuItem.Header = "Reset";
            resetMenuItem.Click += ReloadTabsStudio;
        }

        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte_)
        {
            engine = engine_;
            dte = dte_;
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
            PlaceMenuItem(resetMenuItem, e.ContextMenu);
        }

        private void OpeningTabContextMenu(object sender, TabsStudioExt.OpeningTabContextMenuEventArgs e)
        {
            PlaceMenuItem(resetMenuItem, e.ContextMenu);
        }

        private void ReloadTabsStudio(object sender, System.Windows.RoutedEventArgs e)
        {
            foreach(EnvDTE.AddIn a in dte.AddIns)
            {
                
                if (a.Name == "Tabs Studio")
                {
                    a.Connected = false;
                    a.Connected = true;
                    return;
                }
            }
        }

        private void PlaceMenuItem(System.Windows.Controls.MenuItem menuItem,
            System.Windows.Controls.ContextMenu menu)
        {
            foreach (object item in menu.Items)
            {
                if (item is System.Windows.Controls.Control)
                {
                    if ((item as System.Windows.Controls.Control).Name.Equals("OpenContainingFolder"))
                    {
                        menu.Items.Insert(menu.Items.IndexOf(item) + 1, menuItem);
                        break;
                    }
                }
            }
        }

        private TabsStudioExt.ITabsStudioEngine engine;
        private EnvDTE80.DTE2 dte;
        private System.Windows.Controls.MenuItem resetMenuItem;
     }
}