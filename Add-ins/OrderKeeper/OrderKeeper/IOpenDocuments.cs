namespace TabsStudioOrderKeeper
{
    public interface IOpenDocuments
    {
        string FindDocument(TabsStudioExt.TabExtension extension);
        System.Collections.Generic.List<string> FindDocuments(TabsStudioExt.Tab tab);
    }
}
