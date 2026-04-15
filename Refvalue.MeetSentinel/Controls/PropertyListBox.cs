using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;

namespace Refvalue.MeetSentinel.Controls
{
    public class PropertyListBox : Control
    {
        public PropertyListBox()
        {
            var listBoxFactory = new FrameworkElementFactory(typeof(ListBox));

            listBoxFactory.SetValue(ItemsControl.ItemsSourceProperty, new[] { "1", "2", "3" });

            Template = new ControlTemplate(typeof(PropertyListBox))
            {
                VisualTree = listBoxFactory
            };
        }
    }
}
