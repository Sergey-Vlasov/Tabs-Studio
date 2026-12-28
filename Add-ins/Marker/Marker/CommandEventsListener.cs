namespace TabsStudioMarker
{
	class CommandEventsListener
	{
		public CommandEventsListener(EnvDTE80.DTE2 dte_, SolutionStateSaver saver_, ITabsStudio2010Helper.IEnvDTEInteropService interop)
		{
			dte = dte_;
			saver = saver_;
			this.interop = interop;
			commands = dte.Commands as EnvDTE80.Commands2;

			interop.CommandAfterExecute += OnAfterExecute;
		}

		public void Close()
		{
			interop.CommandAfterExecute -= OnAfterExecute;
		}

		private void OnAfterExecute(string Guid, int ID)
		{
			try
			{
				if (GetCommandInfo(Guid, ID).Equals("File.SaveAll"))
					saver.Save();
			}
			catch (System.Exception)
			{
			}
		}

		// throw()
		private string GetCommandInfo(string Guid, int ID)
		{
			string result = "";
			if (Guid != null && commands != null)
			{
				try
				{
					result = commands.Item(Guid, ID).Name;
				}
				catch (System.Exception)
				{
				}
			}
			return result;
		}

		private EnvDTE80.DTE2 dte;
		private SolutionStateSaver saver;
		private ITabsStudio2010Helper.IEnvDTEInteropService interop;
		private EnvDTE80.Commands2 commands;
	}
}
