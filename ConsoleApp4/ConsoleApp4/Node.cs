using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace ConsoleApp4
{
    internal class Node<T> : INode<T>
    {
        private T _value;
        public T Value
        {
            get => _value;
            set => _value = value;

        }

        public INode<T> LinkToNextNode { get; private set; }
        public Node(T val, INode<T> link)
        {
            Value = val;
            LinkToNextNode = link;
        }
        public override string ToString()
        {
            string result = "";
            
          result += Value + "\n" + 
                LinkToNextNode.Value;

            return result;
        }

        public void Next(in INode<T> node)
        {
            this.LinkToNextNode = node;
        }



    }
}
