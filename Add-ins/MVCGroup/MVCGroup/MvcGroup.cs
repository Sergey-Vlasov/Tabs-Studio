namespace TabsStudioMvcGroup
{
	public class MvcGroup : TabsStudioExt.ITabsStudioAddin, TabsStudioExt.IStyler
	{
		public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
		{
			engine = engine_;
			engine.TabCreated += OnTabCreated;
			engine.TabDestroyed += OnTabDestroyed;
			isPreviewTabProperty = new TabsStudioExt.Util.IsPreviewTabProperty();
			superGroup = new SuperGroup();
		}

		public void OnDisconnection()
		{
			engine.TabCreated -= OnTabCreated;
			engine.TabDestroyed -= OnTabDestroyed;
		}

		public string GetNamespacesForResourceDictionary()
		{
			return "xmlns:TabsStudioMvcGroup=\"clr-namespace:TabsStudioMvcGroup;assembly=MvcGroup\"";
		}

		private void OnTabCreated(object sender, TabsStudioExt.TabEventArgs e)
		{
			TabInfo info = isPreviewTabProperty.IsPreviewTab(e.Tab.TabItem) ? new TabInfo() :
				new TabInfo(e.Tab.TabExtensions[0].Window, engine);
			Properties.SetTabInfo(e.Tab.TabItem, info);
			if (info.type != TabType.Unknown)
			{
				Properties.SetGroupName(e.Tab.TabItem, info.groupName);
				Properties.SetIsController(e.Tab.TabItem, info.type == TabType.Controller);
				Properties.SetIsView(e.Tab.TabItem, info.type == TabType.View);
				System.Windows.UIElement newTabItemPosition = FindNewTabItemPosition(info, e.Tabs, e.Tab);
				if (newTabItemPosition != null)
				{
					e.Tabs.TabPanel2.Children.Remove(e.Tab.TabItem);
					e.Tabs.TabPanel2.Children.Insert(e.Tabs.TabPanel2.Children.IndexOf(newTabItemPosition),
						e.Tab.TabItem);
				}
				superGroup.UpdateProperties(e.Tabs.TabPanel2);
			}
		}

		private void OnTabDestroyed(object sender, TabsStudioExt.TabEventArgs e)
		{
			superGroup.UpdateDeletedProperties(e.Tab.TabItem, e.Tabs.TabPanel2);
		}

		private System.Windows.UIElement FindNewTabItemPosition(TabInfo info, TabsStudioExt.Tabs tabs, TabsStudioExt.Tab tab)
		{
			bool ownGroupFound = false;
			foreach (System.Windows.UIElement i in tabs.TabPanel2.Children)
			{
				if (i == tab.TabItem)
					continue;

				TabInfo currentInfo = Properties.GetTabInfo(i);
				if (currentInfo.type != TabType.Unknown)
				{
					if (TabInfo.SameGroup(info, currentInfo))
					{
						if (info.type == TabType.Controller)
							return i;
						ownGroupFound = true;
						continue;
					}
				}
				if (ownGroupFound)
					return i;
			}
			return null;
		}

		private TabsStudioExt.ITabsStudioEngine engine;
		private TabsStudioExt.Util.IsPreviewTabProperty isPreviewTabProperty;
		private SuperGroup superGroup;
	}
}
