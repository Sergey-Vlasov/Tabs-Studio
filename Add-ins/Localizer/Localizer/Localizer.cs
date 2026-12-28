namespace TabsStudioLocalizer
{
    public class Localizer : TabsStudioExt.ITabsStudioAddin
    {
        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte_)
        {
            engine = engine_;
            engine.OpeningTabExtensionContextMenu += OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu += OpeningTabContextMenu;

            // en - 1033
            // de - 1031
            // es - 3082
            System.Globalization.CultureInfo cultureInfo =
                System.Globalization.CultureInfo.GetCultureInfo(dte_.LocaleID);

            tabContextMenuResources = new System.Resources.ResourceManager(
                "Localizer.TabContextMenu(" + cultureInfo.TwoLetterISOLanguageName + ")",
                System.Reflection.Assembly.GetExecutingAssembly());
        }

        public void OnDisconnection()
        {
            engine.OpeningTabExtensionContextMenu -= OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu -= OpeningTabContextMenu;
        }

        private void OpeningTabExtensionContextMenu(object sender,
            TabsStudioExt.OpeningTabExtensionContextMenuEventArgs e)
        {
            LocalizeMenu(e.ContextMenu);
        }

        private void OpeningTabContextMenu(object sender, TabsStudioExt.OpeningTabContextMenuEventArgs e)
        {
            LocalizeMenu(e.ContextMenu);
        }

        private void LocalizeMenu(System.Windows.Controls.ContextMenu menu)
        {
            foreach (object o in menu.Items)
            {
                System.Windows.Controls.MenuItem item = o as System.Windows.Controls.MenuItem;
                if (item != null)
                {
                    string translation = null;
                    try
                    {
                        translation = tabContextMenuResources.GetString(item.Name);
                    }
                    catch (System.Resources.MissingManifestResourceException)
                    {
                        // No translation for this locale.
                        break;
                    }
                    if (translation != null)
                    {
                        if (item.Name.Equals("Open") || item.Name.Equals("Save"))
                            item.Header = System.String.Format(translation, GetFilePart(item.Header));
                        else
                            item.Header = translation;
                    }
                }
            }
        }

        private static string GetFilePart(object header)
        {
            string s = header as string;
            if (s == null)
                return "";
            int delimiter = s.IndexOf(" ");
            if (delimiter == -1)
                return "";
            return s.Substring(delimiter + 1);
        }

        private TabsStudioExt.ITabsStudioEngine engine;
        private System.Resources.ResourceManager tabContextMenuResources;
    }
}
