namespace TabsStudioSorter
{
    public class SortingRule
    {
        public SortingRule(string name, SortingRuleType type, string match, bool inverseOrder, bool superGroup)
        {
            this.name = name;
            this.type = type;
            this.match = match;
            this.inverseOrder = inverseOrder;
            this.superGroup = superGroup;
        }

        // For serializer
        public SortingRule()
        {
        }

        public SortingRule Clone()
        {
            return new SortingRule(name, type, match, inverseOrder, superGroup);
        }

        public string name;
        public SortingRuleType type;
        public string match;
        public bool inverseOrder;
        public bool superGroup;
    }
}
