namespace TabsStudioDecorator
{
    public class Decorator : TabsStudioExt.ITabsStudioAddin, TabsStudioExt.IStyler
    {
        public Decorator()
        {
            tabProjects = new System.Collections.Generic.Dictionary<System.Windows.Controls.TabItem, EnvDTE.Project>();
        }

        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
        {
            engine = engine_;
            engine.TabCreated += OnTabCreated;
            engine.TabDestroyed += OnTabDestroyed;
        }

        public void OnDisconnection()
        {
            engine.TabCreated -= OnTabCreated;
            engine.TabDestroyed -= OnTabDestroyed;
        }

        public string GetNamespacesForResourceDictionary()
        {
            return "xmlns:TabsStudioDecorator=\"clr-namespace:TabsStudioDecorator;assembly=Decorator\"";
        }

        private void OnTabCreated(object sender, TabsStudioExt.TabEventArgs e)
        {
            Update(e.Tabs, null);
        }

        private void OnTabDestroyed(object sender, TabsStudioExt.TabEventArgs e)
        {
            Update(e.Tabs, e.Tab);
        }

        private void Update(TabsStudioExt.Tabs tabs, TabsStudioExt.Tab destroyedTab)
        {
            System.Collections.Generic.Dictionary<EnvDTE.Project, uint> tabCount = 
                new System.Collections.Generic.Dictionary<EnvDTE.Project, uint>();
            foreach (TabsStudioExt.Tab tab in tabs.TabList)
            {
                if (destroyedTab != null && tab.TabItem == destroyedTab.TabItem)
                    continue;

                EnvDTE.Project project = GetTabProject(tab);
                if (project != null)
                {
                    uint count;
                    tabCount.TryGetValue(project, out count);
                    tabCount[project] = count + 1;
                }
            }

            EnvDTE.Project topProject = null;
            uint topCount = 0;
            foreach (System.Collections.Generic.KeyValuePair<EnvDTE.Project, uint> i in tabCount)
            {
                if (i.Value > topCount)
                {
                    topProject = i.Key;
                    topCount = i.Value;
                }
            }

            foreach (TabsStudioExt.Tab tab in tabs.TabList)
            {
                bool isTopProject = GetTabProject(tab) == topProject && topCount > 3;
                Properties.SetIsTopProject(tab.TabItem, isTopProject);
            }            
        }

        private EnvDTE.Project GetTabProject(TabsStudioExt.Tab tab)
        {
            EnvDTE.Project result = null;
            System.Windows.Controls.TabItem key = tab.TabItem;

            if (!tabProjects.TryGetValue(key, out result))
            {
                try
                {
                    result = tab.TabExtensions[0].Window.Document.ProjectItem.ContainingProject;
                }
                catch (System.Exception)
                {
                    result = null;
                }
                tabProjects.Add(key, result);
            }
            return result;
        }

        private System.Collections.Generic.Dictionary<System.Windows.Controls.TabItem, EnvDTE.Project> tabProjects;
        private TabsStudioExt.ITabsStudioEngine engine;
    }
}
