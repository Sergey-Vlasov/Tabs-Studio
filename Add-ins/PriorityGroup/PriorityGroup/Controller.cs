namespace TabsStudioPriorityGroup
{
    class Controller
    {
        public Controller(TabsStudioExt.ITabsStudioEngine engine_)
        {
            engine = engine_;
            storage = new OptionsStorage(engine.GetAddinSettingsDirectory());
            options = storage.Load();
            isPreviewTabProperty = new TabsStudioExt.Util.IsPreviewTabProperty();
            superGroupProperties = new TabsStudioExt.Util.SuperGroupProperties();
        }

        public void OnTabCreated(TabsStudioExt.TabEventArgs e)
        {
            SortTabAndUpdateProperties(e.Tab, e.Tabs);
        }

        public void OnTabDestroyed(TabsStudioExt.TabEventArgs e)
        {
            UpdateDeletedSuperGroupProperties(e.Tab, e.Tabs);
        }

        public void OnTabRenamed(TabsStudioExt.TabEventArgs e)
        {
            SortTabAndUpdateProperties(e.Tab, e.Tabs);
        }

        public void AddTabToPriorityGroup(TabsStudioExt.Tab tab)
        {
            PriorityRule rule = new PriorityRule();
            rule.tabNameFilter = GetTabName(tab);
            options.priorityRules.Add(rule);
            UpdateRules();
        }

        public void RemoveTabFromPriorityGroup(TabsStudioExt.Tab tab)
        {
            string name = GetTabName(tab);
            foreach (PriorityRule rule in options.priorityRules)
            {
                if (rule.IsMatch(name))
                {
                    options.priorityRules.Remove(rule);
                    break;
                }
            }
            UpdateRules();
        }

        public bool IsPriorityTab(TabsStudioExt.Tab tab)
        {
            string name = GetTabName(tab);
            if (name == null)
                return false;

            foreach (PriorityRule rule in options.priorityRules)
            {
                if (rule.IsMatch(name))
                    return true;
            }
            return false;
        }

        private void UpdateRules()
        {
            storage.Save(options);

            foreach (TabsStudioExt.Tabs tabs in engine.GetTabs())
            {
                SortTabs(tabs);
                UpdateProperties(tabs);
            }
        }

        private void SortTabs(TabsStudioExt.Tabs tabs)
        {
            System.Windows.Controls.Panel panel = tabs.TabPanel2;
            for (int a = 0; a < panel.Children.Count; ++a)
            {
                TabsStudioExt.Tab tab = TabFromIndex(a, tabs);
                if (IsPriorityTab(tab))
                {
                    for (int i = 0; i < panel.Children.IndexOf(tab.TabItem); ++i)
                    {
                        if (!IsPriorityTab(TabFromIndex(i, tabs)))
                        {
                            panel.Children.Remove(tab.TabItem);
                            panel.Children.Insert(i, tab.TabItem);
                            break;
                        }
                    }
                }
            }
        }

        private TabsStudioExt.Tab TabFromItem(System.Windows.Controls.TabItem tabItem, TabsStudioExt.Tabs tabs)
        {
            foreach (TabsStudioExt.Tab tab in tabs.TabList)
                if (tab.TabItem == tabItem)
                    return tab;

            return null;
        }

        private TabsStudioExt.Tab TabFromIndex(int i, TabsStudioExt.Tabs tabs)
        {
            System.Windows.Controls.TabItem tabItem = (System.Windows.Controls.TabItem)tabs.TabPanel2.Children[i];
            return TabFromItem(tabItem, tabs);
        }

        private void UpdateProperties(TabsStudioExt.Tabs tabs)
        {
            foreach (TabsStudioExt.Tab tab in tabs.TabList)
                Properties.SetTop(tab.TabItem, IsPriorityTab(tab));
            UpdateSuperGroupProperties(tabs);
        }

        private void SortTabAndUpdateProperties(TabsStudioExt.Tab tab, TabsStudioExt.Tabs tabs)
        {
            if (isPreviewTabProperty.IsPreviewTab(tab.TabItem))
                return;

            System.Windows.Controls.Panel panel = tabs.TabPanel2;
            bool isPriority = IsPriorityTab(tab);
            if (isPriority)
            {
                for (int i = 0; i < panel.Children.IndexOf(tab.TabItem); ++i)
                {
                    if (!IsPriorityTab(TabFromIndex(i, tabs)))
                    {
                        panel.Children.Remove(tab.TabItem);
                        panel.Children.Insert(i, tab.TabItem);
                        break;
                    }
                }
            }
            else
            {
                for (int i = panel.Children.Count - 1; i > panel.Children.IndexOf(tab.TabItem); --i)
                {
                    if (IsPriorityTab(TabFromIndex(i, tabs)))
                    {
                        panel.Children.Remove(tab.TabItem);
                        panel.Children.Insert(i, tab.TabItem);
                        break;
                    }
                }
            }
            Properties.SetTop(tab.TabItem, IsPriorityTab(tab));
            UpdateSuperGroupProperties(tabs);
        }

        private string GetTabName(TabsStudioExt.Tab tab)
        {
            if (tab.TitleManager.UntransformedSplitTitle != null && tab.TitleManager.UntransformedSplitTitle.Length > 0)
                return tab.TitleManager.UntransformedSplitTitle;

            return tab.TitleManager.UntransformedTitle;
        }

        private void UpdateSuperGroupProperties(TabsStudioExt.Tabs tabs)
        {
            System.Windows.Controls.Panel panel = tabs.TabPanel2;
            foreach (System.Windows.Controls.TabItem i in panel.Children)
            {
                if (IsPriorityTab(TabFromItem(i, tabs)))
                {
                    superGroupProperties.SetName(i, superGroupName);
                }
                else if (superGroupProperties.GetName(i) == superGroupName)
                {
                    superGroupProperties.SetName(i, null);
                    superGroupProperties.SetFirstTab(i, false);
                    superGroupProperties.SetLastTab(i, false);
                }
            }

            for (int i = 0; i < panel.Children.Count; ++i)
            {
                TabsStudioExt.Tab tab = TabFromIndex(i, tabs);
                if (IsPriorityTab(tab))
                {
                    superGroupProperties.SetFirstTab(tab.TabItem,
                        i == 0 || !IsPriorityTab(TabFromIndex(i - 1, tabs)));
                    superGroupProperties.SetLastTab(tab.TabItem,
                        i == panel.Children.Count - 1 || !IsPriorityTab(TabFromIndex(i + 1, tabs)));
                }
            }
        }

        private void UpdateDeletedSuperGroupProperties(TabsStudioExt.Tab deletedTab, TabsStudioExt.Tabs tabs)
        {
            System.Windows.Controls.Panel panel = tabs.TabPanel2;
            if (superGroupProperties.IsFirstTab(deletedTab.TabItem))
            {
                int nextTabIndex = panel.Children.IndexOf(deletedTab.TabItem) + 1;
                if (nextTabIndex < panel.Children.Count)
                {
                    TabsStudioExt.Tab tab = TabFromIndex(nextTabIndex, tabs);
                    if (IsPriorityTab(tab))
                        superGroupProperties.SetFirstTab(tab.TabItem, true);
                }
            }
            if (superGroupProperties.IsLastTab(deletedTab.TabItem))
            {
                int prevTabIndex = panel.Children.IndexOf(deletedTab.TabItem) - 1;
                if (prevTabIndex >= 0)
                {
                    TabsStudioExt.Tab tab = TabFromIndex(prevTabIndex, tabs);
                    if (IsPriorityTab(tab))
                        superGroupProperties.SetLastTab(tab.TabItem, true);
                }
            }
        }

        private TabsStudioExt.ITabsStudioEngine engine;
        private OptionsStorage storage;
        private Options options;
        private TabsStudioExt.Util.IsPreviewTabProperty isPreviewTabProperty;
        private TabsStudioExt.Util.SuperGroupProperties superGroupProperties;
        private readonly string superGroupName = "[PriorityGroup]";
    }
}
