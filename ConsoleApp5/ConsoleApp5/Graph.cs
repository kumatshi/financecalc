using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp5;

namespace ConsoleApp5;
class Graph
{
    private Dictionary<Person, List<Person>> adjacencyList = new Dictionary<Person, List<Person>>();

    public void AddPerson(Person person)
    {
        if (!adjacencyList.ContainsKey(person))
        {
            adjacencyList[person] = new List<Person>();
        }
    }

    public void AddFriendship(Person person1, Person person2)
    {
        if (adjacencyList.ContainsKey(person1) && adjacencyList.ContainsKey(person2))
        {
            adjacencyList[person1].Add(person2);
            adjacencyList[person2].Add(person1);
        }
    }

    public void BFS(Person start)
    {
        HashSet<Person> visited = new HashSet<Person>();
        Queue<Person> queue = new Queue<Person>();
        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Person person = queue.Dequeue();
            Console.WriteLine(person);

            foreach (var friend in adjacencyList[person])
            {
                if (!visited.Contains(friend))
                {
                    visited.Add(friend);
                    queue.Enqueue(friend);
                }
            }
        }
    }

    public void DFS(Person start, HashSet<Person> visited = null)
    {
        if (visited == null)
        {
            visited = new HashSet<Person>();
        }

        if (!visited.Contains(start))
        {
            visited.Add(start);
            Console.WriteLine(start);

            foreach (var friend in adjacencyList[start])
            {
                DFS(friend, visited);
            }
        }
    }

    public List<Person> FindFriendshipPath(Person start, Person end)
    {
        Dictionary<Person, Person> previous = new Dictionary<Person, Person>();
        Queue<Person> queue = new Queue<Person>();
        queue.Enqueue(start);
        previous[start] = null;

        while (queue.Count > 0)
        {
            Person current = queue.Dequeue();
            if (current == end)
            {
                List<Person> path = new List<Person>();
                while (current != null)
                {
                    path.Insert(0, current);
                    current = previous[current];
                }
                return path;
            }
            foreach (var friend in adjacencyList[current])
            {
                if (!previous.ContainsKey(friend))
                {
                    queue.Enqueue(friend);
                    previous[friend] = current;
                }
            }
        }
        return null;
    }
}