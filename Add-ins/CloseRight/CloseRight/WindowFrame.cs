namespace TabsStudioCloseRight
{
    class WindowFrame
    {
        public WindowFrame(EnvDTE.Window w_, Microsoft.VisualStudio.Shell.Interop.IVsWindowFrame frame_)
        {
            w = w_;
            frame = frame_;
        }

        public EnvDTE.Window w;
		public Microsoft.VisualStudio.Shell.Interop.IVsWindowFrame frame;
    }
}
