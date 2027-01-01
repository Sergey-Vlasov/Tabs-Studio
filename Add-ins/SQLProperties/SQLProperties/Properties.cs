namespace SQLProperties
{
    public class Properties
    {
        public static readonly System.Windows.DependencyProperty DatabaseNameProperty;
        public static readonly System.Windows.DependencyProperty ServerNameProperty;
        public static readonly System.Windows.DependencyProperty UserNameProperty;

        static Properties()
        {
            DatabaseNameProperty = System.Windows.DependencyProperty.RegisterAttached(
                "DatabaseName", typeof(string), typeof(Properties));
            ServerNameProperty = System.Windows.DependencyProperty.RegisterAttached(
                "ServerName", typeof(string), typeof(Properties));
            UserNameProperty = System.Windows.DependencyProperty.RegisterAttached(
                "UserName", typeof(string), typeof(Properties));
        }

        internal static void SetDatabaseName(System.Windows.UIElement element, string value)
        {
            element.SetValue(DatabaseNameProperty, value);
        }

        internal static void SetServerName(System.Windows.UIElement element, string value)
        {
            element.SetValue(ServerNameProperty, value);
        }

        internal static void SetUserName(System.Windows.UIElement element, string value)
        {
            element.SetValue(UserNameProperty, value);
        }
    }
}
