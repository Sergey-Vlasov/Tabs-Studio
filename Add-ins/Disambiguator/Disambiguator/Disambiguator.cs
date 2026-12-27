using System.Linq;

namespace TabsStudioDisambiguator
{
	public class Disambiguator : TabsStudioExt.ITabsStudioAddin
	{
		public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
		{
			engine = engine_;
			isPreviewTabProperty = new TabsStudioExt.Util.IsPreviewTabProperty();
			engine.TabCreated += OnTabCreated;
		}

		public void OnDisconnection()
		{
			engine.TabCreated -= OnTabCreated;
		}

		private void OnTabCreated(object sender, TabsStudioExt.TabEventArgs e)
		{
			string title = GetTabName(e.Tab);
			System.Collections.Generic.List<TabInfo> tabsWithSameTitle =
				new System.Collections.Generic.List<TabInfo>();
			foreach (TabsStudioExt.Tab tab in e.Tabs.TabList)
			{
				if (!isPreviewTabProperty.IsPreviewTab(tab.TabItem) && string.Compare(GetTabName(tab), title, true) == 0)
				{
					TabInfo info = GetTabInfo(tab);
					if (info.folder != null || info.project != null || info.directory != null)
						tabsWithSameTitle.Add(info);
				}
			}
			if (tabsWithSameTitle.Count > 1)
			{
				DisambiguationType type = SelectDisambiguation(tabsWithSameTitle);
				uint directoryPathDisambiguationLevel = (type == DisambiguationType.DirectoryPath) ? DirectoryPathDisambiguation.SelectDisambiguationLevel(tabsWithSameTitle.Select(tab => tab.directoryPath).ToList()) : 0;
				foreach (TabInfo tab in tabsWithSameTitle)
				{
					RemoveDisambiguatorTag(tab.tab);
					if (type == DisambiguationType.DirectoryPath)
					{
						if (directoryPathDisambiguationLevel > 0)
							AddDisambiguatorTag(tab.tab, DirectoryPathDisambiguation.GetDirectoryPath(tab.directoryPath, directoryPathDisambiguationLevel, disambiguationSeparatorChar));
					}
					else
					{
						AddDisambiguatorTag(tab.tab, tab.GetParent(type));
					}
				}
			}
		}

		private void AddDisambiguatorTag(TabsStudioExt.Tab tab, string parent)
		{
			tab.TitleManager.Transforms.Add(
				new TabsStudioExt.TitleTransform("^.*$", parent + disambiguationSeparatorChar + "$_", disambiguatorTag));
			tab.TitleManager.ApplyTransforms();
		}

		private void RemoveDisambiguatorTag(TabsStudioExt.Tab tab)
		{
			foreach (TabsStudioExt.TitleTransform t in tab.TitleManager.Transforms)
			{
				if (t.Id == disambiguatorTag)
				{
					tab.TitleManager.Transforms.Remove(t);
					tab.TitleManager.ApplyTransforms();
					return;
				}
			}
		}

		private DisambiguationType SelectDisambiguation(System.Collections.Generic.List<TabInfo> tabs)
		{
			UniqueStringsCounter projectCounter = new UniqueStringsCounter();
			UniqueStringsCounter folderCounter = new UniqueStringsCounter();
			UniqueStringsCounter directoryCounter = new UniqueStringsCounter();
			foreach (TabInfo i in tabs)
			{
				projectCounter.Add(i.project);
				folderCounter.Add(i.folder);
				directoryCounter.Add(i.directory);
			}
			uint maxCount = System.Math.Max(directoryCounter.GetCount(),
				System.Math.Max(folderCounter.GetCount(), projectCounter.GetCount()));
			if (maxCount == 1)
				return DisambiguationType.DirectoryPath;
			return (projectCounter.GetCount() == maxCount || folderCounter.GetCount() == maxCount) ?
						(folderCounter.GetCount() > projectCounter.GetCount() ||
						(folderCounter.GetCount() == 1 && projectCounter.GetCount() == 1) ?
							DisambiguationType.Folder :
							DisambiguationType.Project)
						:
				DisambiguationType.Directory;
		}

		private string GetTabName(TabsStudioExt.Tab tab)
		{
			return GetTilteWithoutDisambiguator(tab);
		}

		private string GetTilteWithoutDisambiguator(TabsStudioExt.Tab tab)
		{
			string result = tab.TitleManager.UntransformedSplitTitle != null ? tab.TitleManager.UntransformedSplitTitle : tab.TitleManager.UntransformedTitle;
			foreach (TabsStudioExt.TitleTransform t in tab.TitleManager.Transforms)
			{
				if (!t.Id.Equals(disambiguatorTag))
					result = System.Text.RegularExpressions.Regex.Replace(result, t.PatternRegex, t.ReplacementRegex);
			}
			return result;
		}

		private TabInfo GetTabInfo(TabsStudioExt.Tab tab)
		{
			TabInfo result = new TabInfo(tab);
			EnvDTE.Window w = tab.TabExtensions[0].Window;
			try
			{
				if (w.ProjectItem != null && w.ProjectItem.Collection != null)
				{
					EnvDTE.ProjectItem pi = w.ProjectItem.Collection.Parent as EnvDTE.ProjectItem;
					while (pi != null && pi.Kind == EnvDTE.Constants.vsProjectItemKindPhysicalFile)
						pi = pi.Collection.Parent as EnvDTE.ProjectItem;
					if (pi != null)
						result.folder = pi.Name;
				}
			}
			catch (System.Exception)
			{
			}

			try
			{
				if (w.ProjectItem != null && w.ProjectItem.ContainingProject != null)
				{
					string projectName = w.ProjectItem.ContainingProject.Name;
					if (System.IO.Path.IsPathRooted(projectName))
						projectName = System.IO.Path.GetFileName(System.IO.Path.GetDirectoryName(projectName));
					result.project = projectName;
				}
			}
			catch (System.Exception)
			{
			}

			try
			{
				string documentFullName = TabsStudioExt.Util.Document.GetFullName(w, engine);
				if (documentFullName != null)
				{
					result.directoryPath = System.IO.Path.GetDirectoryName(documentFullName);
					result.directory = System.IO.Path.GetFileName(result.directoryPath);
				}
			}
			catch (System.Exception)
			{
			}

			return result;
		}

		private TabsStudioExt.ITabsStudioEngine engine;
		private TabsStudioExt.Util.IsPreviewTabProperty isPreviewTabProperty;
		private static string disambiguatorTag = "[Disambiguator]";
		private static char disambiguationSeparatorChar = '/';
	}
}
