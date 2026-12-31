namespace TabsStudioOpenDesigner
{
    public class OpenDesigner : TabsStudioExt.ITabsStudioAddin
    {
        public OpenDesigner()
        {
            openDesignerMenuItem = new System.Windows.Controls.MenuItem();
            openDesignerMenuItem.Header = "Open [Design]";
            openDesignerMenuItem.Click += OnOpenDesigner;
        }

        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine, EnvDTE80.DTE2 dte)
        {
            this.engine = engine;
            this.dte = dte;

            engine.OpeningTabExtensionContextMenu += OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu += OpeningTabContextMenu;
        }

        public void OnDisconnection()
        {
            engine.OpeningTabExtensionContextMenu -= OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu -= OpeningTabContextMenu;
        }

        private void OpeningTabExtensionContextMenu(object sender, TabsStudioExt.OpeningTabExtensionContextMenuEventArgs e)
        {
            OpeningContextMenu(e.ContextMenu, e.Tab);
        }

        private void OpeningTabContextMenu(object sender, TabsStudioExt.OpeningTabContextMenuEventArgs e)
        {
            OpeningContextMenu(e.ContextMenu, e.Tab);
        }

        private void OpeningContextMenu(System.Windows.Controls.ContextMenu menu, TabsStudioExt.Tab tab)
        {
            if (!IsDesignOpened(tab) && FindFormFile(tab))
                PlaceMenuItem(menu);
        }

        private bool IsDesignOpened(TabsStudioExt.Tab tab)
        {
            foreach (var ext in tab.TabExtensions)
            {
                if (ext.TitleManager.UntransformedTitle.EndsWith(" [Design]"))
                    return true;
            }

            return false;
        }

        private void PlaceMenuItem(System.Windows.Controls.ContextMenu menu)
        {
            System.Windows.Controls.Control separator = FindOpenSeparator(menu);
            if (separator == null)
            {
                separator = new System.Windows.Controls.Separator();
                separator.Name = "OpenSeparator";
                menu.Items.Insert(0, separator);
            }
            menu.Items.Insert(menu.Items.IndexOf(separator), openDesignerMenuItem);
        }

        private System.Windows.Controls.Control FindOpenSeparator(System.Windows.Controls.ContextMenu menu)
        {
            foreach (object item in menu.Items)
            {
                if (item is System.Windows.Controls.Control)
                {
                    if ((item as System.Windows.Controls.Control).Name.Equals("OpenSeparator"))
                    {
                        return item as System.Windows.Controls.Control;
                    }
                }
            }
            return null;
        }

        private bool FindFormFile(TabsStudioExt.Tab tab)
        {
            formFile = null;
            foreach (string file in GetAllPotentialDesignerFiles(tab))
            {
                formFile = CheckDesignerFile(file, "cs");
                if (formFile != null)
                    return true;

                formFile = CheckDesignerFile(file, "vb");
                if (formFile != null)
                    return true;
            }
            return false;
        }

        private string CheckDesignerFile(string file, string extension)
        {
            string designerExtension = ".Designer." + extension;
            if (file.EndsWith(designerExtension, System.StringComparison.CurrentCultureIgnoreCase))
                return file.Substring(0, file.Length - designerExtension.Length) + "." + extension;

            return null;
        }

        System.Collections.Generic.List<string> GetAllPotentialDesignerFiles(TabsStudioExt.Tab tab)
        {
            System.Collections.Generic.List<string> result = new System.Collections.Generic.List<string>();
            foreach (string file in engine.GetCorrespondingFiles(tab.TabItem))
                result.Add(file);

            foreach (var t in tab.TabExtensions)
            {
                try
                {
                    if (t.Window.Document != null && t.Window.Document.FullName != null)
                        result.Add(t.Window.Document.FullName);
                }
                catch (System.Exception)
                {
                }
            }

            return result;
        }

        private void OnOpenDesigner(object sender, System.Windows.RoutedEventArgs e)
        {
            if (formFile != null)
                dte.ItemOperations.OpenFile(formFile, "{" + Microsoft.VisualStudio.VSConstants.LOGVIEWID_Designer.ToString() + "}");
        }

        private TabsStudioExt.ITabsStudioEngine engine;
        private EnvDTE80.DTE2 dte;
        private System.Windows.Controls.MenuItem openDesignerMenuItem;
        private string formFile;
    }
}