namespace TabsStudioSQLComment
{
    public class Options
    {
        public string commentRegex = @"StoredProcedure \[\w+\]\.\[(?<M>\w+)\]";
        public string tabNameFilter = @"SQLQuery\d+\.sql";
        public string transformPattern = @"^.*$";
        public string transformReplacement = @"$_ ${SQLComment}";
    }
}
