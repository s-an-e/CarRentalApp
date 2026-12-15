using System.Windows;

namespace View
{
    /// <summary>
    /// Окно добавления или редактирования автомобиля.
    /// Всё взаимодействие с данными выполняется через привязки
    /// к CarEditViewModel.
    /// </summary>
    public partial class CarEditView : ViewBase
    {
        /// <summary>
        /// Создаёт окно добавления или редактирования.
        /// </summary>
        public CarEditView()
        {
            InitializeComponent();
        }
    }
}
