using System.ComponentModel;

namespace ViewModel
{
    /// <summary>
    /// Базовый класс для всех ViewModel приложения.
    /// Реализует <see cref="INotifyPropertyChanged"/>,
    /// чтобы WPF узнавал об изменении свойств.
    /// </summary>
    public abstract class ViewModelBase : INotifyPropertyChanged
    {
        /// <summary>
        /// Событие изменения значения свойства ViewModel.
        /// </summary>
        public event PropertyChangedEventHandler PropertyChanged;

        /// <summary>
        /// Уведомляет подписчиков об изменении свойства.
        /// </summary>
        /// <param name="propertyName">Имя изменённого свойства.</param>
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
