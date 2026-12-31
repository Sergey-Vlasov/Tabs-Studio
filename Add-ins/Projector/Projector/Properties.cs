namespace TabsStudioProjector
{
    public class Properties
    {
        public static readonly System.Windows.DependencyProperty ProjectNameProperty;

        static Properties()
        {
            ProjectNameProperty = System.Windows.DependencyProperty.RegisterAttached(
                "ProjectName", typeof(string), typeof(Properties));
        }

        public static void SetProjectName(System.Windows.UIElement element, string value)
        {
            element.SetValue(ProjectNameProperty, value);
        }

        public static string GetProjectName(System.Windows.UIElement element)
        {
            return (string)element.GetValue(ProjectNameProperty);
        }
    }
}
