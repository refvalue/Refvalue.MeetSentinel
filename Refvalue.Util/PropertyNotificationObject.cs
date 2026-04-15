using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Refvalue.Util
{
    /// <summary>
    /// A simple object that implements System.ComponentModel.INotifyPropertyChanged.
    /// </summary>
    public class PropertyNotificationObject : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = default)
        {
            storage = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
