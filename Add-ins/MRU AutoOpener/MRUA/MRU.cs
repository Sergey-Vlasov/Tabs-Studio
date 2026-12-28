namespace TabsStudioMRU
{
    public class MRU : TabsStudioExt.ITabsStudioAddin
    {
		private void OnWindowActivated(EnvDTE.Window wgot, EnvDTE.Window wlost)
		{
			tabs = engine.GetTabs();
			if (tabs.Count > 0)
			{
				int i;

				for (i = 0; i < tabs.Count; i++)
				{
					if (MoveToFront(tabs[i], wgot)) break;
				}
            }
		}

		private bool MoveToFront(TabsStudioExt.Tabs tabs, EnvDTE.Window wnd)
		{

			foreach (TabsStudioExt.Tab tab in tabs.TabList)
			{
				if (tab.IsTabSelected && tabs.TabPanel.Children.IndexOf(tab.TabItem) != 0)
				{
					for (int i = 0; i < tab.TabExtensions.Count; i++)
					{
						if (tab.TabExtensions[i].IsExtensionActive)
						{
							if (tab.TabExtensions[i].Window == wnd)
							{
								tabs.TabPanel.Children.Remove(tab.TabItem);
								tabs.TabPanel.Children.Insert(0, tab.TabItem);

								return true;
							}
							break;
						}
					}
					break;
				}
			}
			return false;
		}

        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte_)
        {
			EnvDTE.Events events;

			engine = engine_;

			dte = dte_;

			events = dte.Events;
			windowEvents = events.get_WindowEvents(null);
			windowEvents.WindowActivated += OnWindowActivated;

			engine.TabCreated += OnTabEvent;
			solution = dte.Solution;

			documents = dte.Documents;

			solutionEventsSink = new SolutionEventsSink();
			System.IServiceProvider serviceProvider = new Microsoft.VisualStudio.Shell.ServiceProvider(
					dte as Microsoft.VisualStudio.OLE.Interop.IServiceProvider);
			vsSolution = serviceProvider.GetService(typeof(Microsoft.VisualStudio.Shell.Interop.SVsSolution)) as
				Microsoft.VisualStudio.Shell.Interop.IVsSolution;
			vsSolution.AdviseSolutionEvents(solutionEventsSink, out sinkCookie);
		}
        
        public void OnDisconnection()
        {
			vsSolution.UnadviseSolutionEvents(sinkCookie);

			windowEvents.WindowActivated -= OnWindowActivated;

			engine.TabCreated -= OnTabEvent;
		}

		private void OnTabEvent(object sender, TabsStudioExt.TabEventArgs e)
		{
			if (!solution.IsOpen || solutionEventsSink.loadstate == 0)
			{
				return;
			}
			else if (solutionEventsSink.loadstate == 1)
			{
				if (System.DateTime.Now.Ticks < solutionEventsSink.loadtime)
				{
					solutionEventsSink.loadtime = System.DateTime.Now.Ticks + 20000000;
					return;
				}
				else 
				{
					solutionEventsSink.loadstate = 2;
				}
			}

			dte.ExecuteCommand("TabsStudio.Connect.OpenCorrespondingFile", "");
			for (int i = 0; i < e.Tab.TabExtensions.Count; i++)
			{
				if (e.Tab.TabExtensions[i].IsExtensionActive)
				{
					if (e.Tab.TabExtensions[i].Window != dte.ActiveWindow) {
						e.Tab.TabExtensions[i].Window.Activate();
					}

				}
			}
		}

		private string GetTabName(System.Windows.Controls.TabItem tabItem)
		{
			System.Windows.Controls.DockPanel tabInternals = tabItem.Header as System.Windows.Controls.DockPanel;
			System.Windows.Controls.StackPanel tabNameGroup = tabInternals.Children[0] as System.Windows.Controls.StackPanel;
			System.Windows.Controls.Label tabName = tabNameGroup.Children[0] as System.Windows.Controls.Label;
			return tabName.Content as string;
		}

		private TabsStudioExt.ITabsStudioEngine engine;
		private System.Collections.Generic.List<TabsStudioExt.Tabs> tabs;
		private EnvDTE.WindowEvents windowEvents;
		private EnvDTE.Solution solution;
		private EnvDTE.Documents documents;
		private Microsoft.VisualStudio.Shell.Interop.IVsSolution vsSolution;
		private SolutionEventsSink solutionEventsSink;
		private uint sinkCookie;
		private EnvDTE80.DTE2 dte;
	}
}
