namespace SQLProperties
{
    public class SQLProperties : TabsStudioExt.ITabsStudioAddin, TabsStudioExt.IStyler
    {
        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
        {
            engine = engine_;

            engine.TabExtensionCreated += OnTabExtensionUpdated;
            engine.TabExtensionRenamed += OnTabExtensionUpdated;
        }

        public void OnDisconnection()
        {
            engine.TabExtensionCreated -= OnTabExtensionUpdated;
            engine.TabExtensionRenamed -= OnTabExtensionUpdated;
        }

        public string GetNamespacesForResourceDictionary()
        {
            return "xmlns:TabsStudioSQLProperties=\"clr-namespace:SQLProperties;assembly=SQLProperties\"";
        }

        private void OnTabExtensionUpdated(object sender, TabsStudioExt.TabExtensionEventArgs e)
        {
            Properties.SetDatabaseName(e.Tab.TabItem, GetDatabaseName(e.TabExtension.Window));
            Properties.SetServerName(e.Tab.TabItem, GetServerName(e.TabExtension.Window));
            Properties.SetUserName(e.Tab.TabItem, GetUserName(e.TabExtension.Window));
        }

        public static string GetDatabaseName(EnvDTE.Window w)
        {
            try
            {
                return Util.GetDatabaseName(w);
            }
            catch
            {
            }

            return null;
        }

        public static string GetServerName(EnvDTE.Window w)
        {
            try
            {
                return Util.GetServerName(w);
            }
            catch
            {
            }

            return null;
        }

        public static string GetUserName(EnvDTE.Window w)
        {
            try
            {
                return Util.GetUserName(w);
            }
            catch
            {
            }

            return null;
        }

        private TabsStudioExt.ITabsStudioEngine engine;
    }
}
