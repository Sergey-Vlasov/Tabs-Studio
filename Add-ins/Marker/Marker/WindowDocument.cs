namespace TabsStudioMarker
{
	class WindowDocument
	{
		public WindowDocument(EnvDTE.Window window_, TabsStudioExt.ITabsStudioEngine engine)
		{
			this.engine = engine;
			window = window_;
			document = GetWindowID(window);
			InitProject();
			InitSolutionItem();
		}

		public void UpdateDocument()
		{
			document = GetWindowID(window);
		}

		private string GetWindowID(EnvDTE.Window window)
		{
			return TabsStudioExt.Util.Document.GetFullName(window, engine) ?? window.Caption;
		}

		private void InitProject()
		{
			try
			{
				if (window.ProjectItem != null && window.ProjectItem.ContainingProject != null)
				{
					EnvDTE.Project project = window.ProjectItem.ContainingProject;
					projectID = project.UniqueName;
					projectPath = System.IO.Path.GetDirectoryName(project.FullName);
				}
			}
			catch (System.Exception)
			{
			}
		}

		private void InitSolutionItem()
		{
			try
			{
				if (window.ProjectItem != null && window.ProjectItem.Collection != null)
				{
					EnvDTE.Project p = window.ProjectItem.Collection.Parent as EnvDTE.Project;
					if (p != null && p.Kind == EnvDTE.Constants.vsProjectKindSolutionItems)
						solutionItem = true;
				}
			}
			catch (System.Exception)
			{
			}
		}

		private TabsStudioExt.ITabsStudioEngine engine;

		public EnvDTE.Window window;
		public string document;
		public string projectID, projectPath;
		public bool solutionItem;
	}
}
