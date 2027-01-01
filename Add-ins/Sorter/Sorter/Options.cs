namespace TabsStudioSorter
{
    public class Options
    {
        // For serializer
        public Options()
        {
        }

        static public Options DefaultOptions()
        {
            Options result = new Options();
            result.rules = new System.Collections.Generic.List<SortingRule>();
            result.rules.Add(new SortingRule("Sort by original tab name", SortingRuleType.TabNameUntransformed, "(?<M>^.*$)", false, false));
            return result;
        }

        public System.Collections.Generic.List<SortingRule> rules;
    }
}
