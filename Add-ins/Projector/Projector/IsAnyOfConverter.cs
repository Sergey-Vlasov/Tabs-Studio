namespace TabsStudioProjector
{
    public class IsAnyOfConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, System.Type targetType,
            object parameter, System.Globalization.CultureInfo culture)
        {
            string[] allowedValues = ((string)parameter).Split(new System.Char[] { ',' });
            return ((System.Collections.Generic.IList<string>)allowedValues).Contains((string)value);
        }

        public object ConvertBack(object value, System.Type targetType,
            object parameter, System.Globalization.CultureInfo culture)
        {
            return null;
        }
    }
}
