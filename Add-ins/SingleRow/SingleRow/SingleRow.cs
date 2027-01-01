namespace TabsStudioSingleRow
{
    public class SingleRow : TabsStudioExt.ITabsStudioAddin, TabsStudioExt.IStyler, TabsStudioExt.IConfigurable
    {
        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
        {
            engine = engine_;
            storage = new OptionsStorage(engine.GetAddinSettingsDirectory());
            options = storage.Load();
            if (dte.Version.Equals("10.0"))
                stateSaver = new HiddenStateSaver();
            monitors = new System.Collections.Generic.List<TabsMonitor>();

            engine.Initialize += OnInitialize;
            engine.TabsCreated += OnTabsCreated;
            engine.TabsDestroyed += OnTabsDestroyed;
        }

        public void OnDisconnection()
        {
            engine.Initialize -= OnInitialize;
            engine.TabsCreated -= OnTabsCreated;
            engine.TabsDestroyed -= OnTabsDestroyed;

            foreach (TabsMonitor i in monitors)
                i.Close();

            if (stateSaver != null)
                stateSaver.Close();

            engine = null;
        }

        public string GetNamespacesForResourceDictionary()
        {
            return "xmlns:TabsStudioSingleRow=\"clr-namespace:TabsStudioSingleRow;assembly=SingleRow\"";
        }

        private void OnInitialize(object sender, System.EventArgs e)
        {
            UpdatePresentationStyle();
        }

        public void Configure(System.Windows.Window parent)
        {
            OptionsDialog dialog = new OptionsDialog(options);
            dialog.Owner = parent;
            dialog.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            if (dialog.ShowDialog().GetValueOrDefault())
            {
                storage.Save(options);
                foreach (TabsMonitor i in monitors)
                    i.UpdateOptions();
            }
        }

        private void OnTabsCreated(object sender, TabsStudioExt.TabsEventArgs e)
        {
            monitors.Add(new TabsMonitor(options, e.Tabs, stateSaver));
        }

        private void OnTabsDestroyed(object sender, TabsStudioExt.TabsEventArgs e)
        {
            foreach (TabsMonitor i in monitors)
            {
                if (i.GetPanel() == e.Tabs.TabPanel2)
                {
                    i.Close();
                    monitors.Remove(i);
                    break;
                }
            }
        }

        private void UpdatePresentationStyle()
        {
            TabsStudioExt.Presentation presentation = new TabsStudioExt.Presentation(
                LoadString("HiddenTabsStyle.xml"), LoadString("HiddenTabsUsage.xml"));
            {
                TabsStudioExt.PresentationStyle style = new TabsStudioExt.PresentationStyle();
                style.Triggers.Add(LoadString("TabTriggers.xml"));
                presentation.Styles.Add("TabsStudio:Tab", style);
            }
            {
                TabsStudioExt.PresentationStyle style = new TabsStudioExt.PresentationStyle();
                style.Setters.Add(LoadString("TabsAnimation.xml"));
                presentation.Styles.Add("TabsStudio:Tabs", style);
            }
            {
                TabsStudioExt.PresentationStyle style = new TabsStudioExt.PresentationStyle();
                style.Setters.Add(LoadString("TabsHostTemplate.xml"));
                presentation.Styles.Add("TabsStudio:TabsHost", style);
            }
            engine.UpdatePresentationStyles("SingleRow", presentation);
        }

        static public TabsStudioExt.ITabsStudioEngine GetEngine()
        {
            return engine;
        }

        private static string LoadString(string resource)
        {
            using (System.IO.Stream stream = System.Reflection.Assembly.GetExecutingAssembly().GetManifestResourceStream(
                "SingleRow.Resources." + resource))
            {
                using (System.IO.StreamReader reader = new System.IO.StreamReader(stream))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        static private TabsStudioExt.ITabsStudioEngine engine;
        private OptionsStorage storage;
        private Options options;
        private HiddenStateSaver stateSaver;
        private System.Collections.Generic.List<TabsMonitor> monitors;
    }
}
