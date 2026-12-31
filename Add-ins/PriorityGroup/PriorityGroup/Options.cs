namespace TabsStudioPriorityGroup
{
    public class Options
    {
        public Options()
        {
            priorityRules = new System.Collections.Generic.List<PriorityRule>();
        }

        // public for serialization
        public System.Collections.Generic.List<PriorityRule> priorityRules;
    }
}
