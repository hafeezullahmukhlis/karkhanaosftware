using System;
using System.CodeDom;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace karkhanaosftware.Commands
{
   public class RelyCommands : ICommand
    {
        public event EventHandler? CanExecuteChanged;

        public Action<object> _ActionExecution {  get; set; }
        public Predicate<object> _CanActionExecution { get; set; }

        public RelyCommands(Action<object> _ActionExecutionMethod , Predicate<object> _CanActionExecutionMethod)
        {
            _ActionExecution = _ActionExecutionMethod;
            _CanActionExecution = _CanActionExecutionMethod;
        }

      

        public bool CanExecute(object? parameter)
        {
            return _CanActionExecution(parameter);
        }

        public void Execute(object? parameter)
        {
            _ActionExecution(parameter);
        }
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
