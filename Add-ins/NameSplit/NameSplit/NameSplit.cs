namespace TabsStudioNameSplit
{
    public class NameSplit : TabsStudioExt.ITabsStudioAddin, TabsStudioExt.IStyler
    {
        public NameSplit()
        {
            timer = new System.Windows.Threading.DispatcherTimer();
        	timer.Interval = System.TimeSpan.FromMilliseconds(1);
	        timer.Tick += new System.EventHandler(TimerTick);
        }

        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
        {
            engine = engine_;
            tabsStudioAssembly = engine.GetType().Assembly;
            properties = new Properties(tabsStudioAssembly);
            engine.TabCreated += OnTabEvent;
            engine.TabExtensionDestroyed += OnTabExtensionDestroyed;
        }

        public void OnDisconnection()
        {
            engine.TabCreated -= OnTabEvent;
            engine.TabExtensionDestroyed -= OnTabExtensionDestroyed;
            engine = null;
        }

        public string GetNamespacesForResourceDictionary()
        {
            return "xmlns:TabsStudioNameSplit=\"clr-namespace:TabsStudioNameSplit;assembly=NameSplit\"";
        }

        private void OnTabExtensionDestroyed(object sender, TabsStudioExt.TabExtensionEventArgs e)
        {
            timer.Start();
        }

        private void TimerTick(object sender, System.EventArgs e)
        {
            timer.Stop();
            UpdateTabs();
        }

        private void UpdateTabs()
        {
            if (engine == null)
                return;

            foreach (TabsStudioExt.Tabs tabs in engine.GetTabs())
                foreach (TabsStudioExt.Tab tab in tabs.TabList)
                    SplitLabel(tab, tabs);
        }

        private void OnTabEvent(object sender, TabsStudioExt.TabEventArgs e)
        {
            SplitLabel(e.Tab, e.Tabs);
        }

        private void SplitLabel(TabsStudioExt.Tab tab, TabsStudioExt.Tabs tabs)
        {
            if (tab.TabExtensions.Count != 1)
                return;

            TabsStudioExt.ITitleManager nameTitleManager = tab.TitleManager;
            TabsStudioExt.ITitleManager extensionTitleManager = tab.TabExtensions[0].TitleManager;
            if (nameTitleManager.UntransformedTitle == extensionTitleManager.UntransformedTitle)
                return; // no extension

            if (nameTitleManager.Title.Length <= extensionTitleManager.Title.Length)
                return; // strange title transforms

            System.Windows.Controls.Panel tabNameGroup = (tab.TabItem.Header as 
                System.Windows.Controls.Panel).Children[0] as System.Windows.Controls.Panel;
            System.Windows.Controls.Label nameLabel = tabNameGroup.Children[0] as System.Windows.Controls.Label;
            if (nameLabel.Content is SplitName)
                return; // split already applied

            SplitName splitName = new SplitName();

            object name = tabsStudioAssembly.CreateInstance("TabsStudio.TabName");
            SetContentWithUnderscores(
                tab.TitleManager.Title.Substring(0, nameTitleManager.Title.Length - extensionTitleManager.Title.Length),
                name as System.Windows.Controls.Label);

            object extension = tabsStudioAssembly.CreateInstance("TabsStudio.TabExtension");
            (extension as System.Windows.Controls.Label).Content = extensionTitleManager.Title;
            properties.SetExtensionActive(extension);

            splitName.Children.Add(name as System.Windows.UIElement);
            splitName.Children.Add(extension as System.Windows.UIElement);
            nameLabel.Content = splitName;

            properties.UpdateTabsProperties(tabs.TabPanel2, tab.TabItem);
            properties.BindNamePropertiesToExtension(tabNameGroup, extension as System.Windows.FrameworkElement);
        }

        private void SetContentWithUnderscores(string title, System.Windows.Controls.Label label)
        {
	        label.Content = title.Replace("_", "__");  
        }

        private TabsStudioExt.ITabsStudioEngine engine;
        private System.Windows.Threading.DispatcherTimer timer;
        private System.Reflection.Assembly tabsStudioAssembly;
        private Properties properties;
    }
}
