namespace TabsStudioOpenView
{
    class ShellHelper
    {
        public ShellHelper(EnvDTE80.DTE2 dte)
        {
            System.IServiceProvider service_provider =
                new Microsoft.VisualStudio.Shell.ServiceProvider(
                    (Microsoft.VisualStudio.OLE.Interop.IServiceProvider)dte);

            uiShell = (Microsoft.VisualStudio.Shell.Interop.IVsUIShell)
                service_provider.GetService(typeof(Microsoft.VisualStudio.Shell.Interop.SVsUIShell));

            uiShellOpenDocument = (Microsoft.VisualStudio.Shell.Interop.IVsUIShellOpenDocument)
                service_provider.GetService(typeof(Microsoft.VisualStudio.Shell.Interop.SVsUIShellOpenDocument));
        }

        public bool IsCommandEnabled(EnvDTE.Window w, Microsoft.VisualStudio.VSConstants.VSStd97CmdID cmd)
        {
            try
            {
                Microsoft.VisualStudio.Shell.Interop.IVsUIHierarchy uiHierarchy;
                int item;
                if (!FindProjectItem(w, out uiHierarchy, out item))
                    return false;

                Microsoft.VisualStudio.OLE.Interop.OLECMD command = new Microsoft.VisualStudio.OLE.Interop.OLECMD();
                command.cmdID = (uint)cmd;
                Microsoft.VisualStudio.OLE.Interop.OLECMD[] commands = { command };
                System.Guid group = Microsoft.VisualStudio.Shell.VsMenus.guidStandardCommandSet97;
                if (uiHierarchy.QueryStatusCommand((uint)item, ref group,
                        (uint)commands.Length, commands, System.IntPtr.Zero) != Microsoft.VisualStudio.VSConstants.S_OK)
                    return false;

                return commands[0].cmdf == (uint)(Microsoft.VisualStudio.OLE.Interop.OLECMDF.OLECMDF_ENABLED |
                    Microsoft.VisualStudio.OLE.Interop.OLECMDF.OLECMDF_SUPPORTED);
            }
            catch (System.Exception)
            {
            }
            return false;
        }

        public bool IsViewOpen(EnvDTE.Window w, System.Guid targetView)
        {
            try
            {
                Microsoft.VisualStudio.Shell.Interop.IVsUIHierarchy uiHierarchy;
                int item;
                if (!FindProjectItem(w, out uiHierarchy, out item))
                    return false;

                System.Guid editorGuid = System.Guid.Empty;
                string physicalView;
                Microsoft.VisualStudio.Shell.Interop.IVsEditorFactory editorFactory;
                if (uiShellOpenDocument.GetStandardEditorFactory(0, ref editorGuid, w.Document.FullName, ref targetView, 
                        out physicalView, out editorFactory) != Microsoft.VisualStudio.VSConstants.S_OK)
                    return false;

                Microsoft.VisualStudio.Shell.Interop.IVsUIHierarchy hierarchyOpen;
                uint itemOpen;
                Microsoft.VisualStudio.Shell.Interop.IVsWindowFrame frameOpen;
                int resultOpen;
                if (uiShellOpenDocument.IsSpecificDocumentViewOpen(uiHierarchy, (uint)item, w.Document.FullName,
                        ref editorGuid, physicalView, 0, out hierarchyOpen, out itemOpen, out frameOpen, out resultOpen)
                            != Microsoft.VisualStudio.VSConstants.S_OK)
                    return false;
                return resultOpen != 0;
            }
            catch (System.Exception)
            {
            }
            return false;
        }

        public void OpenDocument(System.Guid targetView, string documentPath)
        {
            try
            {
                Microsoft.VisualStudio.OLE.Interop.IServiceProvider sp;
                Microsoft.VisualStudio.Shell.Interop.IVsUIHierarchy hierarchy;
                uint item;
                Microsoft.VisualStudio.Shell.Interop.IVsWindowFrame frame;

                if (uiShellOpenDocument.OpenDocumentViaProject(documentPath, ref targetView, out sp, out hierarchy,
                        out item, out frame) != Microsoft.VisualStudio.VSConstants.S_OK || frame == null)
                    return;
                frame.Show();
            }
            catch (System.Exception)
            {
            }
        }

        private Microsoft.VisualStudio.Shell.Interop.IVsWindowFrame FindFrame(EnvDTE.Window w)
        {
            Microsoft.VisualStudio.Shell.Interop.IEnumWindowFrames enumFrames;
            if (uiShell.GetDocumentWindowEnum(out enumFrames) != Microsoft.VisualStudio.VSConstants.S_OK ||
                    enumFrames == null)
                return null;

            if (enumFrames.Reset() != Microsoft.VisualStudio.VSConstants.S_OK)
                return null;

            Microsoft.VisualStudio.Shell.Interop.IVsWindowFrame[] frames = { null };
            bool hasMoreWindows = true;
            do
            {
                System.UInt32 fetched;
                hasMoreWindows = enumFrames.Next(1, frames, out fetched) == Microsoft.VisualStudio.VSConstants.S_OK && 
                    fetched == 1;
                if (hasMoreWindows)
                {
                    if (frames[0] == null)
                        continue;

                    object dteWindow;
                    if (frames[0].GetProperty((int)(
                            Microsoft.VisualStudio.Shell.Interop.__VSFPROPID.VSFPROPID_ExtWindowObject), out dteWindow) 
                                != Microsoft.VisualStudio.VSConstants.S_OK || dteWindow == null)
                        continue;

                    if (dteWindow == w)
                        return frames[0];
                }
            }
            while (hasMoreWindows);

            return null;
        }

        private bool FindProjectItem(EnvDTE.Window w, 
            out Microsoft.VisualStudio.Shell.Interop.IVsUIHierarchy uiHierarchy, out int item)
        {
            uiHierarchy = null;
            item = 0;

            Microsoft.VisualStudio.Shell.Interop.IVsWindowFrame frame = FindFrame(w);
            if (frame == null)
                return false;

            object hierarchy;
            if (frame.GetProperty((int)Microsoft.VisualStudio.Shell.Interop.__VSFPROPID.VSFPROPID_Hierarchy,
                    out hierarchy) != Microsoft.VisualStudio.VSConstants.S_OK || hierarchy == null)
                return false;
            uiHierarchy = hierarchy as Microsoft.VisualStudio.Shell.Interop.IVsUIHierarchy;
            if (uiHierarchy == null)
                return false;

            object oitem;
            if (frame.GetProperty((int)(Microsoft.VisualStudio.Shell.Interop.__VSFPROPID.VSFPROPID_ItemID),
                    out oitem) != Microsoft.VisualStudio.VSConstants.S_OK || oitem == null)
                return false;
            item = (int)oitem;
            return true;
        }

        private Microsoft.VisualStudio.Shell.Interop.IVsUIShell uiShell;
        private Microsoft.VisualStudio.Shell.Interop.IVsUIShellOpenDocument uiShellOpenDocument;
    }
}
