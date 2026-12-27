namespace TabsStudioSync
{
    public class ColorIcons : TabsStudioExt.ITabsStudioAddin
    {
        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte_)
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
            UpdateIcons(e.ContextMenu);
        }

        private void OpeningTabContextMenu(object sender, TabsStudioExt.OpeningTabContextMenuEventArgs e)
        {
            UpdateIcons(e.ContextMenu);
        }

        private void UpdateIcons(System.Windows.Controls.ContextMenu menu)
        {
            foreach (object o in menu.Items)
            {
                if (o is System.Windows.Controls.MenuItem)
                {
                    System.Windows.Controls.MenuItem item = o as System.Windows.Controls.MenuItem;
                    UpdateIcon(item, "OpenContainingFolder", "folder.png");
                    UpdateIcon(item, "CloseAllButThis", "close_all_but_this.png");
                    UpdateIcon(item, "CloseAllDocuments", "close_all_documents.png");
                    UpdateIcon(item, "Close", "close_tab.png");
                    UpdateIcon(item, "MoveToNextTabGroup", "move_next.png");
                    UpdateIcon(item, "MoveToPreviousTabGroup", "move_previous.png");
                }
            }
        }

        private void UpdateIcon(System.Windows.Controls.MenuItem item, string name, string icon)
        {
            if (item.Name.Equals(name))
            {
                System.Windows.Controls.Image image = new System.Windows.Controls.Image();
                image.Source = new System.Windows.Media.Imaging.BitmapImage(
                    new System.Uri("pack://application:,,,/ColorIcons;component/icons/" + icon));
                item.Icon = image;
            }
        }

        private TabsStudioExt.ITabsStudioEngine engine;
    }
}
