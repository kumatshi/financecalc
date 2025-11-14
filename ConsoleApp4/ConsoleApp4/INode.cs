using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{
    internal class INode<T>
    {
        T Value { get; set; }
        T LinkToNextNode { get; private set; }
        void Next(INode<T> node);
    }
}
