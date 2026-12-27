namespace TabsStudioDecorator
{
    public class Properties
    {
        public static readonly System.Windows.DependencyProperty IsTopProjectProperty;
        
        static Properties()
        {
            IsTopProjectProperty = System.Windows.DependencyProperty.RegisterAttached(
                "IsTopProject", typeof(bool), typeof(Properties));
        }
        
        public static void SetIsTopProject(System.Windows.UIElement element, bool value)
        {
            element.SetValue(IsTopProjectProperty, value);
        }

        public static bool GetIsTopProject(System.Windows.UIElement element)
        {
            return (bool)element.GetValue(IsTopProjectProperty);
        }
    }
}
