namespace TabsStudioMRU
{
    public class MRU : TabsStudioExt.ITabsStudioAddin
    {
        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte_)
        {
			engine = engine_;
			engine.TabCreated += OnTabEvent;
		}
        
        public void OnDisconnection()
        {
			engine.TabCreated -= OnTabEvent;
		}

		private void OnTabEvent(object sender, TabsStudioExt.TabEventArgs e)
		{
            SubscribeToTabSelectedChanges(e.Tab.TabItem);
            OnTabSelectedChanged(e.Tab.TabItem, new System.EventArgs());
		}

        private void SubscribeToTabSelectedChanges(System.Windows.Controls.TabItem tabItem)
        {
            if (isTabSelectedDescriptor == null)
                isTabSelectedDescriptor = System.ComponentModel.DependencyPropertyDescriptor.FromName(
                    "IsTabSelected", tabItem.GetType(), tabItem.GetType());

            isTabSelectedDescriptor.AddValueChanged(tabItem, OnTabSelectedChanged);
        }

        private void OnTabSelectedChanged(object sender, System.EventArgs e)
        {
            if ((bool)isTabSelectedDescriptor.GetValue(sender))
            {
                System.Windows.Controls.TabItem tabItem = sender as
                    System.Windows.Controls.TabItem;
                System.Windows.Controls.Panel panel = tabItem.Parent as
                    System.Windows.Controls.Panel;

                panel.Children.Remove(tabItem);
                panel.Children.Insert(0, tabItem);
            }
        }

		private TabsStudioExt.ITabsStudioEngine engine;
        private System.ComponentModel.DependencyPropertyDescriptor isTabSelectedDescriptor;
	}
}
