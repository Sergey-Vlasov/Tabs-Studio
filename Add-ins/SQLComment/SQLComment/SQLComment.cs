namespace TabsStudioSQLComment
{
    public class SQLComment : TabsStudioExt.ITabsStudioAddin, TabsStudioExt.IConfigurable, EnvDTE.IDTCommandTarget
    {
        public SQLComment()
        {
            commentTabExtensionMenuItem = new System.Windows.Controls.MenuItem();
            commentTabExtensionMenuItem.Header = "Set SQL comment...";
            commentTabExtensionMenuItem.Click += CommentTabExtension;

            commentTabMenuItem = new System.Windows.Controls.MenuItem();
            commentTabMenuItem.Header = "Set SQL comment...";
            commentTabMenuItem.Click += CommentTab;

            commentFromSelectionTabExtensionMenuItem = new System.Windows.Controls.MenuItem();
            commentFromSelectionTabExtensionMenuItem.Header = "Set SQL comment from selection";
            commentFromSelectionTabExtensionMenuItem.Click += CommentFromSelectionTabExtension;

            commentFromSelectionTabMenuItem = new System.Windows.Controls.MenuItem();
            commentFromSelectionTabMenuItem.Header = "Set SQL comment from selection";
            commentFromSelectionTabMenuItem.Click += CommentFromSelectionTab;
        }

        public void OnConnection(TabsStudioExt.ITabsStudioEngine engine_, EnvDTE80.DTE2 dte_)
        {
            engine = engine_;
            dte = dte_;
            engine.TabCreated += OnTabCreated;
            engine.TabExtensionCreated += OnTabExtensionCreated;
            engine.TabExtensionDestroyed += OnTabExtensionDestroyed;
            engine.OpeningTabExtensionContextMenu += OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu += OpeningTabContextMenu;

            storage = new OptionsStorage(engine.GetAddinSettingsDirectory());
            options = storage.Load();

            tabManager = new TabManager(options);

            commandsImpl = new CommandsImpl(tabManager, engine, dte);
            commands = new Commands(engine, dte, commandsImpl);

            events = dte.Events;
            textEditorEvents = events.TextEditorEvents;
            textEditorEvents.LineChanged += OnLineChanged;

            textEditTimer = new System.Windows.Threading.DispatcherTimer();
            textEditTimer.Interval = System.TimeSpan.FromSeconds(1);
            textEditTimer.Tick += new System.EventHandler(TextEditTimerTick);
        }

        public void OnDisconnection()
        {
            engine.TabCreated -= OnTabCreated;
            engine.TabExtensionCreated -= OnTabExtensionCreated;
            engine.TabExtensionDestroyed -= OnTabExtensionDestroyed;
            engine.OpeningTabExtensionContextMenu -= OpeningTabExtensionContextMenu;
            engine.OpeningTabContextMenu -= OpeningTabContextMenu;

            textEditorEvents.LineChanged -= OnLineChanged;
            textEditTimer.Stop();
        }

        public void QueryStatus(string CmdName, EnvDTE.vsCommandStatusTextWanted NeededText,
               ref EnvDTE.vsCommandStatus StatusOption, ref System.Object CommandText)
        {
            commands.QueryStatus(CmdName, NeededText, ref StatusOption, ref CommandText);
        }

        public void Exec(string CmdName, EnvDTE.vsCommandExecOption ExecuteOption, ref System.Object VariantIn,
            ref System.Object VariantOut, ref bool Handled)
        {
            commands.Exec(CmdName, ExecuteOption, ref VariantIn, ref VariantOut, ref Handled);
        }

        public void Configure(System.Windows.Window parent)
        {
            OptionsDialog dialog = new OptionsDialog(options);
            dialog.Owner = parent;
            dialog.WindowStartupLocation = System.Windows.WindowStartupLocation.CenterOwner;
            if (dialog.ShowDialog().GetValueOrDefault())
                storage.Save(options);
        }

        ///

        private void OpeningTabExtensionContextMenu(object sender,
            TabsStudioExt.OpeningTabExtensionContextMenuEventArgs e)
        {
            storedTab = e.Tab;
            storedTabExtension = e.TabExtension;
            PlaceMenuItems(commentTabExtensionMenuItem, commentFromSelectionTabExtensionMenuItem, e.ContextMenu);
        }

        private void OpeningTabContextMenu(object sender, TabsStudioExt.OpeningTabContextMenuEventArgs e)
        {
            storedTab = e.Tab;
            PlaceMenuItems(commentTabMenuItem, commentFromSelectionTabMenuItem, e.ContextMenu);
        }

        private void CommentTabExtension(object sender, System.Windows.RoutedEventArgs e)
        {
            commandsImpl.CommentTabExtension(storedTab, storedTabExtension);
        }

        private void CommentFromSelectionTabExtension(object sender, System.Windows.RoutedEventArgs e)
        {
            commandsImpl.CommentFromSelectionTabExtension(storedTab, storedTabExtension);
        }

        private void CommentTab(object sender, System.Windows.RoutedEventArgs e)
        {
            commandsImpl.CommentTab(storedTab);
        }

        private void CommentFromSelectionTab(object sender, System.Windows.RoutedEventArgs e)
        {
            commandsImpl.CommentFromSelectionTab(storedTab);
        }

        private void PlaceMenuItems(System.Windows.Controls.MenuItem menuItem, System.Windows.Controls.MenuItem menuItemFromSelection,
            System.Windows.Controls.ContextMenu menu)
        {
            foreach (object item in menu.Items)
            {
                if (item is System.Windows.Controls.Control)
                {
                    if ((item as System.Windows.Controls.Control).Name.Equals("OpenContainingFolder"))
                    {
                        int target = menu.Items.IndexOf(item);
                        menu.Items.Insert(target + 1, new System.Windows.Controls.Separator());
                        menu.Items.Insert(target + 2, menuItem);
                        menu.Items.Insert(target + 3, menuItemFromSelection);
                        break;
                    }
                }
            }
        }

        ///

        private void OnTabCreated(object sender, TabsStudioExt.TabEventArgs e)
        {
            tabManager.OnTabCreated(e);
        }

        private void OnTabExtensionCreated(object sender, TabsStudioExt.TabExtensionEventArgs e)
        {
            tabManager.OnTabExtensionCreated(e);
        }

        private void OnTabExtensionDestroyed(object sender, TabsStudioExt.TabExtensionEventArgs e)
        {
            tabManager.OnTabExtensionDestroyed(e);
        }

        private void OnLineChanged(EnvDTE.TextPoint StartPoint, EnvDTE.TextPoint EndPoint, int Hint)
        {
            try
            {
                textEditTimer.Stop();
                textEditTimer.Start();
            }
            catch (System.Exception)
            {
            }
        }

        private void TextEditTimerTick(object sender, System.EventArgs e)
        {
            try
            {
                textEditTimer.Stop();
                tabManager.UpdateCommentsFromDocuments(engine.GetTabs());
            }
            catch (System.Exception)
            {
            }
        }

        private TabsStudioExt.ITabsStudioEngine engine;
        private EnvDTE80.DTE2 dte;
        private OptionsStorage storage;
        private Options options;
        private TabsStudioExt.TabExtension storedTabExtension;
        private System.Windows.Controls.MenuItem commentTabExtensionMenuItem;
        private System.Windows.Controls.MenuItem commentFromSelectionTabExtensionMenuItem;
        private TabsStudioExt.Tab storedTab;
        private System.Windows.Controls.MenuItem commentTabMenuItem;
        private System.Windows.Controls.MenuItem commentFromSelectionTabMenuItem;
        private TabManager tabManager;
        private CommandsImpl commandsImpl;
        private Commands commands;

        private EnvDTE.Events events;
        private EnvDTE.TextEditorEvents textEditorEvents;
        private System.Windows.Threading.DispatcherTimer textEditTimer;
    }
}
