namespace TabsStudioOrderKeeper
{
    public class TabOrder
    {
        public TabOrder()
        {
            before = new System.Collections.Generic.List<string>();
            after = new System.Collections.Generic.List<string>();
        }

        public bool Match(string id)
        {
            return string.Compare(tab, id, true) == 0;
        }

        public string tab;
        public System.Collections.Generic.List<string> before, after;
    }
}
