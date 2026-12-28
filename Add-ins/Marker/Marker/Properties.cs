namespace TabsStudioMarker
{
    public class Properties
    {
        public static readonly System.Windows.DependencyProperty HighlightIndexProperty;

        static Properties()
        {
            HighlightIndexProperty = System.Windows.DependencyProperty.RegisterAttached(
                "HighlightIndex", typeof(uint), typeof(Properties));
        }

        public static void SetHighlightIndex(System.Windows.UIElement element, uint value)
        {
            element.SetValue(HighlightIndexProperty, value);
        }

        public static uint GetHighlightIndex(System.Windows.UIElement element)
        {
            return (uint)element.GetValue(HighlightIndexProperty);
        }
    }
}
