namespace TabsStudioNameSplit
{
    class Properties
    {
        public Properties(System.Reflection.Assembly tabsStudioAssembly_)
        {
            tabsStudioAssembly = tabsStudioAssembly_;

            tabsDescriptors = new System.Collections.Generic.List<System.ComponentModel.DependencyPropertyDescriptor>();
            tabsDescriptors.Add(GetDescriptor("IsGroupSelected", "TabsStudio.Tabs"));
            tabsDescriptors.Add(GetDescriptor("IsGroupFocused", "TabsStudio.Tabs"));
            tabsDescriptors.Add(GetDescriptor("IsGroupWithLastActiveDocument", "TabsStudio.Tabs"));

            tabDescriptors = new System.Collections.Generic.List<System.ComponentModel.DependencyPropertyDescriptor>();
            tabDescriptors.Add(GetDescriptor("IsTabSelected", "TabsStudio.Tab"));
            tabDescriptors.Add(GetDescriptor("IsPreviouslySelectedTab", "TabsStudio.Tab"));
            tabDescriptors.Add(GetDescriptor("IsDocument", "TabsStudio.Tab"));
            tabDescriptors.Add(GetDescriptor("IsMultiExtensions", "TabsStudio.Tab"));

            isExtensionActiveDescriptor = GetDescriptor("IsExtensionActive", "TabsStudio.TabExtensionGroup");

            nameDescriptors = new System.Collections.Generic.List<System.ComponentModel.DependencyPropertyDescriptor>();
            nameDescriptors.Add(GetDescriptor("IsNameReadOnly", "TabsStudio.TabNameGroup"));
            nameDescriptors.Add(GetDescriptor("IsNameModified", "TabsStudio.TabNameGroup"));
            nameDescriptors.Add(GetDescriptor("IsNameExecuting", "TabsStudio.TabNameGroup"));
            nameDescriptors.Add(GetDescriptor("IsNameDebugging", "TabsStudio.TabNameGroup"));

            extensionDescriptors = new System.Collections.Generic.List<System.ComponentModel.DependencyPropertyDescriptor>();
            extensionDescriptors.Add(GetDescriptor("IsExtensionReadOnly", "TabsStudio.TabExtensionGroup"));
            extensionDescriptors.Add(GetDescriptor("IsExtensionModified", "TabsStudio.TabExtensionGroup"));
            extensionDescriptors.Add(GetDescriptor("IsExtensionExecuting", "TabsStudio.TabExtensionGroup"));
            extensionDescriptors.Add(GetDescriptor("IsExtensionDebugging", "TabsStudio.TabExtensionGroup"));
        }

        public void SetExtensionActive(object extension)
        {
            isExtensionActiveDescriptor.SetValue(extension, true);
        }

        public void UpdateTabsProperties(object tabs, object tab)
        {
            foreach (System.ComponentModel.DependencyPropertyDescriptor d in tabsDescriptors)
            {
                bool v = (bool)d.GetValue(tabs);
                d.SetValue(tabs, !v);
                d.SetValue(tabs, v);
            }

            foreach (System.ComponentModel.DependencyPropertyDescriptor d in tabDescriptors)
            {
                bool v = (bool)d.GetValue(tab);
                d.SetValue(tab, !v);
                d.SetValue(tab, v);
            }
        }

        public void BindNamePropertiesToExtension(System.Windows.FrameworkElement name, 
            System.Windows.FrameworkElement extension)
        {
            for (int i = 0; i < nameDescriptors.Count; ++i)
            {
                BindProperty(name, nameDescriptors[i].DependencyProperty, 
                    extension, extensionDescriptors[i].DependencyProperty);
            }
        }

        private System.ComponentModel.DependencyPropertyDescriptor GetDescriptor(string name, string typeName)
        {
            return System.ComponentModel.DependencyPropertyDescriptor.FromName(
                name, tabsStudioAssembly.GetType(typeName), tabsStudioAssembly.GetType(typeName));
        }

        private void BindProperty(System.Windows.FrameworkElement source, 
                System.Windows.DependencyProperty sourceProperty,
                System.Windows.FrameworkElement target,
                System.Windows.DependencyProperty targetProperty)
        {
	        System.Windows.Data.Binding bind = new System.Windows.Data.Binding();
	        bind.Source = source;
	        bind.Path = new System.Windows.PropertyPath(sourceProperty);
	        target.SetBinding(targetProperty, bind);
        }

        private System.Reflection.Assembly tabsStudioAssembly;
        private System.Collections.Generic.List<System.ComponentModel.DependencyPropertyDescriptor> tabsDescriptors;
        private System.Collections.Generic.List<System.ComponentModel.DependencyPropertyDescriptor> tabDescriptors;
        private System.Collections.Generic.List<System.ComponentModel.DependencyPropertyDescriptor> nameDescriptors;
        private System.Collections.Generic.List<System.ComponentModel.DependencyPropertyDescriptor> extensionDescriptors;
        private System.ComponentModel.DependencyPropertyDescriptor isExtensionActiveDescriptor;
    }
}
