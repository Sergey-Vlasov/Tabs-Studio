using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace TabsStudioOrderEx
{
    public partial class OptionsDialog
    {
        public OptionsDialog(Options options_)
        {
            options = options_;
            InitializeComponent();
            textBox1.Text = options.extensionsPriority;
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            options.extensionsPriority = textBox1.Text;
            DialogResult = true;
        }

        private Options options;
    }
}
