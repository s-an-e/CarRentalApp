using System.Windows;

namespace View
{
    /// <summary>
    /// Базовый класс для всех окон представления.
    /// Конкретные окна наследуются от него
    /// и получают ViewModel через DataContext.
    /// </summary>
    public class ViewBase : Window
    {
    }
}
