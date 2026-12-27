namespace TabsStudioAfterClose
{
	class CommandEventsListener
	{
		public event System.EventHandler ClosingSingleTabBefore;
		public event System.EventHandler ClosingSingleTabAfter;
		public event System.EventHandler ClosingSingleTabExtensionBefore;
		public event System.EventHandler ClosingSingleTabExtensionAfter;

		public CommandEventsListener(EnvDTE80.DTE2 dte, ITabsStudio2010Helper.IEnvDTEInteropService interop)
		{
			this.dte = dte;
			this.interop = interop;
			commands = dte.Commands as EnvDTE80.Commands2;

			interop.CommandBeforeExecute += OnBeforeExecute;
			interop.CommandAfterExecute += OnAfterExecute;
		}

		public void Stop()
		{
			interop.CommandBeforeExecute -= OnBeforeExecute;
			interop.CommandAfterExecute -= OnAfterExecute;
		}

		private void OnBeforeExecute(string Guid, int ID)
		{
			try
			{
				string name = GetCommandName(Guid, ID);
				if (name == "File.Close" || name == "Window.CloseDocumentWindow")
				{
					if (ClosingSingleTabExtensionBefore != null)
						ClosingSingleTabExtensionBefore(null, null);
				}
				if (name == "CloseTab" || name == "TabsStudio.Connect.CloseTab")
				{
					if (ClosingSingleTabBefore != null)
						ClosingSingleTabBefore(null, null);
				}
			}
			catch (System.Exception)
			{
			}
		}

		private void OnAfterExecute(string Guid, int ID)
		{
			try
			{
				string name = GetCommandName(Guid, ID);
				if (name == "File.Close" || name == "Window.CloseDocumentWindow")
				{
					if (ClosingSingleTabExtensionAfter != null)
						ClosingSingleTabExtensionAfter(null, null);
				}
				if (name == "CloseTab" || name == "TabsStudio.Connect.CloseTab")
				{
					if (ClosingSingleTabAfter != null)
						ClosingSingleTabAfter(null, null);
				}
			}
			catch (System.Exception)
			{
			}
		}

		// throw()
		private string GetCommandName(string Guid, int ID)
		{
			if (Guid == null)
				return "null";

			string result = "";
			if (commands != null)
			{
				try
				{
					return commands.Item(Guid, ID).Name;
				}
				catch (System.Exception)
				{
				}
			}
			return result;
		}

		private EnvDTE80.DTE2 dte;
		private ITabsStudio2010Helper.IEnvDTEInteropService interop;
		private EnvDTE80.Commands2 commands;
	}
}
