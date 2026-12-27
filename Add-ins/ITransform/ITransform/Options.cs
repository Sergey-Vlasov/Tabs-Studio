namespace TabsStudioITransform
{
    public class Options
    {
        public string interfaceRegex = @"^(?<Prefix>I)(?<Name>[A-Z].+?)(?<Ext>\..+)$";
        public string replacementRegex = "${Prefix}${Name}${Ext}";
        public string renameRegex;
    }
}
