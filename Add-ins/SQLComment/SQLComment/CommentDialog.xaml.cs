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

namespace TabsStudioSQLComment
{
    public partial class CommentDialog
    {
        public CommentDialog(string title, string comment_)
        {
            comment = comment_;
            InitializeComponent();
            Title = title;
            textBox1.Text = comment;
            textBox1.Focus();
        }

        public string GetComment()
        {
            return comment;
        }

        private void button1_Click(object sender, RoutedEventArgs e)
        {
            comment = textBox1.Text;
            DialogResult = true;
        }

        private string comment;
    }
}
