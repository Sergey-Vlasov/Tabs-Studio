using System.Collections.Generic;

namespace TabsStudioITransform
{
    public class ITransform : TabsStudioExt.ITabsStudioAddin, TabsStudioExt.IConfigurable
    {
        public ITransform()
        {
            timer = new System.Windows.Threading.DispatcherTimer();
            timer.Interval = System.TimeSpan.FromMilliseconds(1);
            timer.Tick += new System.EventHandler(TimerTick);
        }

        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
        {
            engine = engine_;

            storage = new OptionsStorage(engine.GetAddinSettingsDirectory());
            options = storage.Load();
            UpdateInterfaceRegex();

            engine.TabCreated += OnTabChanged;
            engine.TabRenamed += OnTabChanged;
            engine.TabExtensionCreated += OnTabExtensionsChanged;
            engine.TabExtensionDestroyed += OnTabExtensionDestroyed;
            engine.TabExtensionRenamed += OnTabExtensionsChanged;
        }

        public void OnDisconnection()
        {
            engine.TabCreated -= OnTabChanged;
            engine.TabRenamed -= OnTabChanged;
            engine.TabExtensionCreated -= OnTabExtensionsChanged;
            engine.TabExtensionDestroyed -= OnTabExtensionDestroyed;
            engine.TabExtensionRenamed -= OnTabExtensionsChanged;

            timer.Stop();
        }

        public void Configure(System.Windows.Window parent)
        {
            OptionsDialog dialog = new OptionsDialog(options);
            dialog.Owner = parent;
            dialog.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            if (dialog.ShowDialog().GetValueOrDefault())
            {
                UpdateInterfaceRegex();
                UpdateAllTabs();
                storage.Save(options);
            }
        }

        private void OnTabExtensionsChanged(object sender, TabsStudioExt.TabExtensionEventArgs e)
        {
            UpdateTab(e.Tab);
        }

        private void OnTabChanged(object sender, TabsStudioExt.TabEventArgs e)
        {
            UpdateTab(e.Tab);
        }

        private void OnTabExtensionDestroyed(object sender, TabsStudioExt.TabExtensionEventArgs e)
        {
            timer.Start();
        }

        private void UpdateInterfaceRegex()
        {
            interfaceRegex = new System.Text.RegularExpressions.Regex(options.interfaceRegex);
        }

        private void UpdateAllTabs()
        {
            foreach (TabsStudioExt.Tabs tabs in engine.GetTabs())
            {
                foreach (TabsStudioExt.Tab tab in tabs.TabList)
                {
                    UpdateTab(tab);
                }
            }
        }

        private void UpdateTab(TabsStudioExt.Tab tab)
        {
            RemoveTransforms(tab);

            if (tab.TabExtensions.Count > 1)
            {
                foreach (TabsStudioExt.TabExtension ext in tab.TabExtensions)
                {
                    if (!string.IsNullOrEmpty(options.renameRegex))
                    {
                        foreach (string i in options.renameRegex.Split(';'))
                        {
                            string[] renameRule = i.Split('/');
                            if (renameRule.Length == 2)
                                ext.TitleManager.Transforms.Add(new TabsStudioExt.TitleTransform(renameRule[0], renameRule[1], transformRenameTag));
                        }
                        ext.TitleManager.ApplyTransforms();
                    }

                    if (IsInterfaceWindow(ext.Window))
                    {
                        string newTitle = System.Text.RegularExpressions.Regex.Replace(GetWindowCaption(ext.Window),
                            options.interfaceRegex, options.replacementRegex);
                        ext.TitleManager.Transforms.Add(
                            new TabsStudioExt.TitleTransform("^.*$", newTitle, transformTag)
                            );
                        ext.TitleManager.ApplyTransforms();
                    }
                }
            }
            else
            {
                TabsStudioExt.TabExtension ext = tab.TabExtensions[0];
                if (IsInterfaceWindow(ext.Window))
                {
                    tab.TitleManager.Transforms.Add(
                        new TabsStudioExt.TitleTransform("^.*$", GetWindowCaption(ext.Window), transformTag));
                    tab.TitleManager.ApplyTransforms();
                }
            }
        }

        private string GetWindowCaption(EnvDTE.Window w)
        {
            string result = w.Caption;
            string readOnlySuffix = " [Read Only]";
            if (result.EndsWith(readOnlySuffix))
                result = result.Remove(result.Length - readOnlySuffix.Length);
            return result;
        }

        private bool IsInterfaceWindow(EnvDTE.Window w)
        {
            return interfaceRegex.IsMatch(GetWindowCaption(w));
        }

        private void RemoveTransforms(TabsStudioExt.Tab tab)
        {
            RemoveTransforms(tab.TitleManager);
            foreach (TabsStudioExt.TabExtension ext in tab.TabExtensions)
                RemoveTransforms(ext.TitleManager);
        }

        private void RemoveTransforms(TabsStudioExt.ITitleManager titleManager)
        {
            var toRemove = new List<TabsStudioExt.TitleTransform>();
            foreach (TabsStudioExt.TitleTransform t in titleManager.Transforms)
            {
                if (t.Id == transformTag || t.Id == transformRenameTag)
                    toRemove.Add(t);
            }

            if (toRemove.Count > 0)
            {
                toRemove.ForEach(i => titleManager.Transforms.Remove(i));
                titleManager.ApplyTransforms();
            }
        }

        private void TimerTick(object sender, System.EventArgs e)
        {
            timer.Stop();
            foreach (TabsStudioExt.Tabs tabs in engine.GetTabs())
            {
                foreach (TabsStudioExt.Tab tab in tabs.TabList)
                {
                    UpdateTab(tab);
                }
            }
        }

        private static string transformTag = "[ITransform]";
        private static string transformRenameTag = "[ITransformRename]";
        private OptionsStorage storage;
        private Options options;
        private System.Text.RegularExpressions.Regex interfaceRegex;
        private System.Windows.Threading.DispatcherTimer timer;
        private TabsStudioExt.ITabsStudioEngine engine;
    }
}
