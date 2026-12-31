namespace TabsStudioOrderEx
{
    class Extension
    {
        public Extension(System.Windows.UIElement element, int priority)
        {
            this.element = element;
            this.priority = priority;
        }

        public System.Windows.UIElement element;
        public int priority;
    }
}
