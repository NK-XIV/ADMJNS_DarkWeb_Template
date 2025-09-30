using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Markup; // Add this using statement

namespace DarkWebWebpageGenerator
{
    public static class RichTextBoxHelper
    {
        public static readonly DependencyProperty DocumentXamlProperty =
            DependencyProperty.RegisterAttached(
                "DocumentXaml",
                typeof(string),
                typeof(RichTextBoxHelper),
                new FrameworkPropertyMetadata(string.Empty, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnDocumentXamlChanged)
            );

        public static string GetDocumentXaml(DependencyObject obj)
        {
            return (string)obj.GetValue(DocumentXamlProperty);
        }

        public static void SetDocumentXaml(DependencyObject obj, string value)
        {
            obj.SetValue(DocumentXamlProperty, value);
        }

        private static void OnDocumentXamlChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var richTextBox = d as RichTextBox;
            if (richTextBox == null)
                return;

            var xaml = e.NewValue as string;
            if (string.IsNullOrEmpty(xaml))
            {
                richTextBox.Document = new FlowDocument();
            }
            else
            {
                try
                {
                    var doc = XamlReader.Parse(xaml) as FlowDocument;
                    if (doc != null)
                        richTextBox.Document = doc;
                }
                catch
                {
                    richTextBox.Document = new FlowDocument();
                }
            }
        }
    }
}