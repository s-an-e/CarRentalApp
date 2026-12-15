using System.Windows;

namespace View
{
    /// <summary>
    /// Главное окно приложения.
    /// Всё взаимодействие с данными выполняется через привязки
    /// к MainViewModel.
    /// </summary>
    public partial class MainView : ViewBase
    {
        /// <summary>
        /// Создаёт главное окно.
        /// </summary>
        public MainView()
        {
            InitializeComponent();
        }
    }
}
