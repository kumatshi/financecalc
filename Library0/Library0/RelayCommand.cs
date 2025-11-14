using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library0
{
    public class RelayCommand : ICommand
    {
        private readonly RelayCommand _command;
        private readonly Func<oblect, bool> _canExecute;


        public RelayCommnand(Action<object > canExecute)
    }
}
