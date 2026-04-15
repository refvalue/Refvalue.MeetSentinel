using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace Refvalue.MeetSentinel.Behaviors
{
    public static class RichTextBoxBehavior
    {
        public static readonly DependencyProperty DocumentProperty = DependencyProperty.RegisterAttached("Document", typeof(FlowDocument), typeof(RichTextBoxBehavior), new PropertyMetadata(default(FlowDocument), OnDocumentChangedCallback));

        public static FlowDocument? GetDocument(DependencyObject target) => target.GetValue(DocumentProperty) as FlowDocument;

        public static void SetDocument(DependencyObject target, FlowDocument? value) => target.SetValue(DocumentProperty, value);

        private static void OnDocumentChangedCallback(DependencyObject target, DependencyPropertyChangedEventArgs e)
        {
            if (target is RichTextBox textBox && e.NewValue is FlowDocument document)
            {
                textBox.Document = document;
            }
        }
    }
}
