using System;

namespace graph2
{
    class Program
    {
        static void Main(string[] args)
        {
            int[,] weightMatrix = {
                { 0, 1, 1, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 1 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 },
                { 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0, 0 }
            };

            int start = 0; // Город А
            int end = 11;  // Город М
            int via = 2;   // Город В

            int totalPaths = CountPaths(weightMatrix, start, end);
            int pathsViaV = CountPaths(weightMatrix, start, via) * CountPaths(weightMatrix, via, end);

            Console.WriteLine($"Общее количество путей из A в M: {totalPaths}");
            Console.WriteLine($"Количество путей через В: {pathsViaV}");
        }

        static int CountPaths(int[,] graph, int start, int end)
        {
            int n = graph.GetLength(0);
            bool[] visited = new bool[n];
            return DFS(graph, start, end, visited);
        }

        static int DFS(int[,] graph, int current, int target, bool[] visited)
        {
            if (current == target) return 1;
            visited[current] = true;
            int count = 0;

            for (int i = 0; i < graph.GetLength(0); i++)
            {
                if (graph[current, i] == 1 && !visited[i])
                {
                    count += DFS(graph, i, target, visited);
                }
            }

            visited[current] = false;
            return count;
        }
    }
}
