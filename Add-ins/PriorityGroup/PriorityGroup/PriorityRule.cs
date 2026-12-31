namespace TabsStudioPriorityGroup
{
    public class PriorityRule
    {
        public bool IsMatch(string tabName)
        {
            if (tabName == null || tabNameFilter == null)
                return false;

            return string.Compare(tabName, tabNameFilter, true) == 0;
        }

        // public for serialization
        public string tabNameFilter;
    }
}
