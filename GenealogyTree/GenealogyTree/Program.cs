using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GenealogyTree;

namespace GenealogyTree
{

    class Program
    {
        static void Main()
        {
            BalancedTree tree = new BalancedTree();

           
            tree.Insert(new Person("Иванов Иван", "15-06-1950", "12-08-2010"));
            tree.Insert(new Person("Петров Петр", "10-07-1980"));
            tree.Insert(new Person("Сидоров Алексей", "22-03-1925", "01-01-1999"));
            tree.Insert(new Person("Васильева Анна", "01-12-1975"));
            tree.Insert(new Person("Кузнецова Мария", "30-04-2005"));
            tree.Insert(new Person("Федоров Артем", "05-11-2010"));
            tree.Insert(new Person("Григорьев Михаил", "07-09-1945", "14-02-2005"));

            
            tree.PreorderTraversal();
            Console.WriteLine($"Высота дерева: {tree.GetHeight()}");
            Console.WriteLine($"Количество узлов на уровне 2: {tree.CountNodesAtLevel(2)}");
            Console.WriteLine($"Живых членов семьи: {tree.CountLivingMembers()}");
            Console.WriteLine($"Средняя продолжительность жизни: {tree.AverageLifespan():F2} лет");
            tree.PrintPeopleByCentury(20);
            tree.PrintPeopleByCentury(21);
        }
    }
}