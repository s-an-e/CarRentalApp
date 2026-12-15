using System;
using System.Windows.Input;

namespace ViewModel
{
    /// <summary>
    /// Команда, которая хранит делегаты выполнения действия
    /// и проверки возможности его выполнения.
    /// Используется для привязки кнопок WPF к методам ViewModel.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool> _canExecute;

        /// <summary>
        /// Создаёт команду, которая всегда может быть выполнена.
        /// </summary>
        /// <param name="execute">Метод, выполняемый командой.</param>
        public RelayCommand(Action execute)
            : this(execute, null)
        {
        }

        /// <summary>
        /// Создаёт команду с проверкой возможности выполнения.
        /// </summary>
        /// <param name="execute">Метод, выполняемый командой.</param>
        /// <param name="canExecute">Метод проверки возможности выполнения.</param>
        public RelayCommand(Action execute, Func<bool> canExecute)
        {
            _execute = execute ??
                throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }

        /// <summary>
        /// Событие изменения доступности команды.
        /// </summary>
        public event EventHandler CanExecuteChanged;

        /// <summary>
        /// Проверяет, можно ли выполнить команду.
        /// </summary>
        /// <param name="parameter">Параметр команды (не используется).</param>
        /// <returns>
        /// <c>true</c>, если команду можно выполнить.
        /// </returns>
        public bool CanExecute(object parameter)
        {
            return _canExecute == null || _canExecute();
        }

        /// <summary>
        /// Выполняет команду.
        /// </summary>
        /// <param name="parameter">Параметр команды (не используется).</param>
        public void Execute(object parameter)
        {
            _execute();
        }

        /// <summary>
        /// Сообщает WPF о необходимости повторно
        /// проверить доступность команды.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
