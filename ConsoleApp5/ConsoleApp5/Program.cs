using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp5;

namespace ConsoleApp5;

class Program
{
    static void Main(string[] args)
    {
        Person ivan = new Person("Иван Петров", new DateTime(1990, 5, 20));
        Person elena = new Person("Елена Смирнова", new DateTime(1988, 11, 3));
        Person sergey = new Person("Сергей Иванов", new DateTime(1995, 7, 15));
        Person maria = new Person("Мария Соколова", new DateTime(1992, 3, 10));

        Graph socialGraph = new Graph();
        socialGraph.AddPerson(ivan);
        socialGraph.AddPerson(elena);
        socialGraph.AddPerson(sergey);
        socialGraph.AddPerson(maria);

        socialGraph.AddFriendship(ivan, elena);
        socialGraph.AddFriendship(elena, sergey);
        socialGraph.AddFriendship(sergey, maria);

        Console.WriteLine("Обход в ширину:");
        socialGraph.BFS(ivan);

        Console.WriteLine("\nОбход в глубину:");
        socialGraph.DFS(ivan);

        Console.WriteLine("\nЦепочка дружбы от Ивана до Марии:");
        var path = socialGraph.FindFriendshipPath(ivan, maria);
        if (path != null)
        {
            Console.WriteLine(string.Join(" -> ", path));
        }
        else
        {
            Console.WriteLine("Путь не найден.");
        }
    }
}
