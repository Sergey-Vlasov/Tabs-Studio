namespace TabsStudioOpenView
{
    public class OpenView : TabsStudioExt.ITabsStudioAddin
    {
        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
        {
            engine = engine_;
            shellHelper = new ShellHelper(dte);

            viewCodeMenuItem = new System.Windows.Controls.MenuItem();
            viewCodeMenuItem.Header = "View Code";
            viewCodeMenuItem.Click += ViewCode;

            viewDesignerMenuItem = new System.Windows.Controls.MenuItem();
            viewDesignerMenuItem.Header = "View Designer";
            viewDesignerMenuItem.Click += ViewDesigner;
 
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
            OpeningMenuImpl(e.TabExtension, e.ContextMenu);
        }

        private void OpeningTabContextMenu(object sender, 
            TabsStudioExt.OpeningTabContextMenuEventArgs e)
        {
            foreach (TabsStudioExt.TabExtension ext in e.Tab.TabExtensions)
            {
                if (ext.IsExtensionActive)
                {
                    OpeningMenuImpl(ext, e.ContextMenu);
                    break;
                }
            }
        }

        private void OpeningMenuImpl(TabsStudioExt.TabExtension ext, System.Windows.Controls.ContextMenu menu)
        {
            try
            {
                storedDocumentPath = ext.Window.Document.FullName;
            }
            catch (System.Exception)
            {
                return;
            }
            
            if (shellHelper.IsCommandEnabled(ext.Window, Microsoft.VisualStudio.VSConstants.VSStd97CmdID.ViewForm) &&
                !shellHelper.IsViewOpen(ext.Window, Microsoft.VisualStudio.VSConstants.LOGVIEWID_Designer))
            {
                menu.Items.Insert(0, viewDesignerMenuItem);
            }
            if (shellHelper.IsCommandEnabled(ext.Window, Microsoft.VisualStudio.VSConstants.VSStd97CmdID.ViewCode) &&
                !shellHelper.IsViewOpen(ext.Window, Microsoft.VisualStudio.VSConstants.LOGVIEWID_Code))
            {
                menu.Items.Insert(0, viewCodeMenuItem);
            }
        }
        
        private void ViewCode(object sender, System.Windows.RoutedEventArgs e)
        {
            shellHelper.OpenDocument(Microsoft.VisualStudio.VSConstants.LOGVIEWID_Code, storedDocumentPath);
        }

        private void ViewDesigner(object sender, System.Windows.RoutedEventArgs e)
        {
            shellHelper.OpenDocument(Microsoft.VisualStudio.VSConstants.LOGVIEWID_Designer, storedDocumentPath);
        }

        private TabsStudioExt.ITabsStudioEngine engine;
        private ShellHelper shellHelper;
        private System.Windows.Controls.MenuItem viewCodeMenuItem, viewDesignerMenuItem;
        private string storedDocumentPath;
     }
}