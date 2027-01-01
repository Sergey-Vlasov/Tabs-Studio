namespace SQLProperties
{
    internal class Util
    {
        public static string GetDatabaseName(EnvDTE.Window w)
        {
            return GetInfo(w).AdvancedOptions["DATABASE"];
        }

        public static string GetServerName(EnvDTE.Window w)
        {
            return GetInfo(w).ServerName;
        }

        public static string GetUserName(EnvDTE.Window w)
        {
            return GetInfo(w).UserName;
        }

        private static Microsoft.SqlServer.Management.Smo.RegSvrEnum.UIConnectionInfo GetInfo(EnvDTE.Window w)
        {
            return GetGroupInfo(w)[0];
        }

        private static Microsoft.SqlServer.Management.Smo.RegSvrEnum.UIConnectionGroupInfo GetGroupInfo(EnvDTE.Window w)
        {
            object sqlScriptEditorControl = w.Object;
            System.Reflection.FieldInfo f = sqlScriptEditorControl.GetType().GetField("m_connectionInfoList", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            return (Microsoft.SqlServer.Management.Smo.RegSvrEnum.UIConnectionGroupInfo)f.GetValue(sqlScriptEditorControl);
        }
    }
}
