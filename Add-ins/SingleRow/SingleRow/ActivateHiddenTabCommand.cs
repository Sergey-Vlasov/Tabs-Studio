namespace TabsStudioSingleRow
{
    class ActivateHiddenTabCommand : System.Windows.Input.ICommand
    {
        public ActivateHiddenTabCommand(EnvDTE.Window w_)
        {
            w = w_;
        }

		public void Execute(object parameter)
		{
            w.Activate();
        }

		public bool CanExecute(object parameter)
		{
			return true;
		}

		public event System.EventHandler CanExecuteChanged { add{} remove{}}
        private EnvDTE.Window w;
    }
}
