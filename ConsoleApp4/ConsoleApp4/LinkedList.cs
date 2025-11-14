using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp4
{

    internal class LinkedList<T>
    {
        private Node<T> _head;
        private Node<T> _tail;
        private int _count;
        private int Count => _count;
        public LinkedList() 
        { 
            _head = new Node<T>(default(T),null);
            _tail = new Node<T>(default(T), null);
            _head.Next(_tail);

        }
        public void AddFirst(INode<T> node)
        {
            var temp = _head.LinkToNextNode;
            _head.Next(node);
            node.LinkToNextNode.Next(temp);
            _count++;
        }

    }
}
