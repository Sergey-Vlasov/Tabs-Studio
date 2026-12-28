namespace Logger
{
    public class Logger : TabsStudioExt.ITabsStudioAddin, TabsStudioExt.ILogger
    {
        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte)
        {
            Log("OnConnection");
        }

        public void OnDisconnection()
        {
            Log("OnDisconnection");
        }

        public void WriteLine(string message, string tags)
        {
            Log($"({tags}) {message}");
        }

        private static void Log(string message)
        {
            System.Diagnostics.Trace.WriteLine("[TabsStudioLogger] " + message);
        }
    }
}
