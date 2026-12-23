
using System;
using System.Collections.Generic;

class Program
{
    const long INF = long.MaxValue / 4;
    const long MOD = 1_000_000_007;

    class Edge
    {
        public int From;
        public int To;
        public long Weight;

        public Edge(int from, int to, long weight)
        {
            From = from;
            To = to;
            Weight = weight;
        }
    }

    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
    }

    // Задача 1. Dijkstra: находим кратчайшие пути при неотрицательных весах.
    static void Task1()
    {
        int n = 5;
        int s = 1;

        List<(int To, long Weight)>[] graph = CreateGraph(n);

        AddDirected(graph, 1, 2, 4);
        AddDirected(graph, 1, 3, 1);
        AddDirected(graph, 3, 2, 2);
        AddDirected(graph, 2, 4, 1);
        AddDirected(graph, 3, 4, 5);

        long[] dist = new long[n + 1];
        Array.Fill(dist, INF);
        dist[s] = 0;

        PriorityQueue<int, long> queue = new PriorityQueue<int, long>();
        queue.Enqueue(s, 0);

        while (queue.Count > 0)
        {
            queue.TryDequeue(out int v, out long current);

            if (current != dist[v])
                continue;

            foreach (var edge in graph[v])
            {
                long next = current + edge.Weight;

                if (next < dist[edge.To])
                {
                    dist[edge.To] = next;
                    queue.Enqueue(edge.To, next);
                }
            }
        }

        Console.WriteLine("Задача 1:");
        for (int i = 1; i <= n; i++)
            Console.WriteLine(dist[i] == INF ? "INF" : dist[i].ToString());
    }

    // Задача 2. Bellman-Ford: учитываем отрицательные веса рёбер.
    static void Task2()
    {
        int n = 5;
        int s = 1;

        List<Edge> edges = new List<Edge>
        {
            new Edge(1, 2, 4),
            new Edge(1, 3, 5),
            new Edge(2, 3, -2),
            new Edge(3, 4, 3),
            new Edge(2, 4, 6)
        };

        long[] dist = new long[n + 1];
        Array.Fill(dist, INF);
        dist[s] = 0;

        for (int i = 1; i < n; i++)
        {
            bool changed = false;

            foreach (Edge edge in edges)
            {
                if (dist[edge.From] == INF)
                    continue;

                long next = dist[edge.From] + edge.Weight;

                if (next < dist[edge.To])
                {
                    dist[edge.To] = next;
                    changed = true;
                }
            }

            if (!changed)
                break;
        }

        Console.WriteLine("Задача 2:");
        for (int i = 1; i <= n; i++)
            Console.WriteLine(dist[i] == INF ? "INF" : dist[i].ToString());
    }

    // Задача 3. Multi-source Dijkstra: одновременно запускаем поиск от всех пунктов.
    // При одинаковом расстоянии выбираем пункт с меньшим номером.
    static void Task3()
    {
        int n = 6;
        int[] sources = { 2, 5 };

        List<(int To, long Weight)>[] graph = CreateGraph(n);

        AddUndirected(graph, 1, 2, 3);
        AddUndirected(graph, 1, 3, 2);
        AddUndirected(graph, 3, 4, 2);
        AddUndirected(graph, 4, 5, 3);
        AddUndirected(graph, 5, 6, 1);

        long[] dist = new long[n + 1];
        int[] owner = new int[n + 1];

        Array.Fill(dist, INF);
        Array.Fill(owner, int.MaxValue);

        PriorityQueue<(int Vertex, int Source), (long Distance, int Source)> queue =
            new PriorityQueue<(int Vertex, int Source), (long Distance, int Source)>();

        foreach (int source in sources)
        {
            dist[source] = 0;
            owner[source] = source;
            queue.Enqueue((source, source), (0, source));
        }

        while (queue.Count > 0)
        {
            queue.TryDequeue(out var current, out var priority);

            int v = current.Vertex;
            int source = current.Source;
            long distance = priority.Distance;

            if (distance != dist[v] || source != owner[v])
                continue;

            foreach (var edge in graph[v])
            {
                long next = distance + edge.Weight;

                if (next < dist[edge.To] ||
                    (next == dist[edge.To] && source < owner[edge.To]))
                {
                    dist[edge.To] = next;
                    owner[edge.To] = source;

                    queue.Enqueue(
                        (edge.To, source),
                        (next, source)
                    );
                }
            }
        }

        Console.WriteLine("Задача 3:");

        for (int i = 1; i <= n; i++)
        {
            if (dist[i] == INF)
                Console.WriteLine("-1 -1");
            else
                Console.WriteLine($"{owner[i]} {dist[i]}");
        }
    }

    // Задача 4. Dijkstra с двумя состояниями: купон ещё не использован или уже использован.
    static void Task4()
    {
        int n = 5;
        int s = 1;
        int t = 5;

        List<(int To, long Weight)>[] graph = CreateGraph(n);

        AddDirected(graph, 1, 2, 8);
        AddDirected(graph, 1, 3, 5);
        AddDirected(graph, 2, 4, 4);
        AddDirected(graph, 3, 4, 10);
        AddDirected(graph, 4, 5, 6);

        long[,] dist = new long[n + 1, 2];

        for (int i = 1; i <= n; i++)
        {
            dist[i, 0] = INF;
            dist[i, 1] = INF;
        }

        dist[s, 0] = 0;

        PriorityQueue<(int Vertex, int Used), long> queue =
            new PriorityQueue<(int Vertex, int Used), long>();

        queue.Enqueue((s, 0), 0);

        while (queue.Count > 0)
        {
            queue.TryDequeue(out var state, out long current);

            int v = state.Vertex;
            int used = state.Used;

            if (current != dist[v, used])
                continue;

            foreach (var edge in graph[v])
            {
                long normal = current + edge.Weight;

                if (normal < dist[edge.To, used])
                {
                    dist[edge.To, used] = normal;
                    queue.Enqueue((edge.To, used), normal);
                }

                if (used == 0)
                {
                    long discounted = current + edge.Weight / 2;

                    if (discounted < dist[edge.To, 1])
                    {
                        dist[edge.To, 1] = discounted;
                        queue.Enqueue((edge.To, 1), discounted);
                    }
                }
            }
        }

        long answer = Math.Min(dist[t, 0], dist[t, 1]);

        Console.WriteLine("Задача 4:");
        Console.WriteLine(answer == INF ? "-1" : answer.ToString());
    }

    // Задача 5. Bellman-Ford: после n-1 итераций находим вершины,
    // достижимые из отрицательных циклов, и распространяем отметку по графу.
    static void Task5()
    {
        int n = 5;
        int s = 1;

        List<Edge> edges = new List<Edge>
        {
            new Edge(1, 2, 2),
            new Edge(2, 3, -4),
            new Edge(3, 2, 1),
            new Edge(1, 4, 5)
        };

        List<int>[] graph = new List<int>[n + 1];

        for (int i = 0; i <= n; i++)
            graph[i] = new List<int>();

        foreach (Edge edge in edges)
            graph[edge.From].Add(edge.To);

        long[] dist = new long[n + 1];
        Array.Fill(dist, INF);
        dist[s] = 0;

        for (int i = 1; i < n; i++)
        {
            bool changed = false;

            foreach (Edge edge in edges)
            {
                if (dist[edge.From] == INF)
                    continue;

                long next = dist[edge.From] + edge.Weight;

                if (next < dist[edge.To])
                {
                    dist[edge.To] = next;
                    changed = true;
                }
            }

            if (!changed)
                break;
        }

        bool[] negative = new bool[n + 1];
        Queue<int> queue = new Queue<int>();

        foreach (Edge edge in edges)
        {
            if (dist[edge.From] != INF &&
                dist[edge.From] + edge.Weight < dist[edge.To])
            {
                if (!negative[edge.To])
                {
                    negative[edge.To] = true;
                    queue.Enqueue(edge.To);
                }
            }
        }

        while (queue.Count > 0)
        {
            int v = queue.Dequeue();

            foreach (int to in graph[v])
            {
                if (!negative[to])
                {
                    negative[to] = true;
                    queue.Enqueue(to);
                }
            }
        }

        Console.WriteLine("Задача 5:");

        for (int i = 1; i <= n; i++)
        {
            if (dist[i] == INF)
                Console.WriteLine("*");
            else if (negative[i])
                Console.WriteLine("-");
            else
                Console.WriteLine(dist[i]);
        }
    }

    // Задача 6. DP по количеству рёбер: учитываем маршруты длины от 0 до K.
    // При равной минимальной стоимости складываем количество маршрутов.
    static void Task6()
    {
        int n = 4;
        int s = 1;
        int t = 4;
        int k = 3;

        List<Edge> edges = new List<Edge>
        {
            new Edge(1, 2, 2),
            new Edge(1, 3, 2),
            new Edge(2, 4, 3),
            new Edge(3, 4, 3),
            new Edge(1, 4, 8)
        };

        long[] previousDist = new long[n + 1];
        long[] previousCount = new long[n + 1];

        Array.Fill(previousDist, INF);
        previousDist[s] = 0;
        previousCount[s] = 1;

        long best = s == t ? 0 : INF;
        long ways = s == t ? 1 : 0;

        for (int step = 1; step <= k; step++)
        {
            long[] currentDist = new long[n + 1];
            long[] currentCount = new long[n + 1];

            Array.Fill(currentDist, INF);

            foreach (Edge edge in edges)
            {
                if (previousDist[edge.From] == INF)
                    continue;

                long next = previousDist[edge.From] + edge.Weight;

                if (next < currentDist[edge.To])
                {
                    currentDist[edge.To] = next;
                    currentCount[edge.To] = previousCount[edge.From];
                }
                else if (next == currentDist[edge.To])
                {
                    currentCount[edge.To] =
                        (currentCount[edge.To] + previousCount[edge.From]) % MOD;
                }
            }

            if (currentDist[t] < best)
            {
                best = currentDist[t];
                ways = currentCount[t];
            }
            else if (currentDist[t] == best && best != INF)
            {
                ways = (ways + currentCount[t]) % MOD;
            }

            previousDist = currentDist;
            previousCount = currentCount;
        }

        Console.WriteLine("Задача 6:");

        if (best == INF)
            Console.WriteLine("IMPOSSIBLE");
        else
            Console.WriteLine($"{best} {ways}");
    }

    static List<(int To, long Weight)>[] CreateGraph(int n)
    {
        List<(int To, long Weight)>[] graph =
            new List<(int To, long Weight)>[n + 1];

        for (int i = 0; i <= n; i++)
            graph[i] = new List<(int To, long Weight)>();

        return graph;
    }

    static void AddDirected(
        List<(int To, long Weight)>[] graph,
        int from,
        int to,
        long weight)
    {
        graph[from].Add((to, weight));
    }

    static void AddUndirected(
        List<(int To, long Weight)>[] graph,
        int from,
        int to,
        long weight)
    {
        graph[from].Add((to, weight));
        graph[to].Add((from, weight));
    }
}
