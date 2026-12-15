using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Krizanke
{
    class Krizanka
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public Kvadratek[,] Board { get; set; }
        Dictionary<int, GraphNode> nodes;

        public void Generate()
        {
            Board = new Kvadratek[Width, Height];
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                {
                    Board[x, y] = new Kvadratek();
                    if (x == 0)
                        Board[x, y].IsHint = true;
                    if (y == 0)
                        Board[x, y].IsHint = true;
                    if (x == 0 && y == 0)
                    {
                        Board[x, y].isEmpty = true;
                        Board[x, y].IsHint = false;
                    }
                    if (x != 0)
                        Board[x, y].Levo = Board[x - 1, y];
                    if (y != 0)
                        Board[x, y].Gor = Board[x, y - 1];
                    if (x < Width - 1)
                        Board[x, y].Desno = Board[x + 1, y];
                    if (y < Height - 1)
                        Board[x, y].Dol = Board[x, y + 1];
                    Board[x, y].Horizontala = Board[0, y];
                    Board[x, y].Vertikala = Board[x, 0];
                }
            // Manual hint insert
            Board[5, 5].IsHint = true;

            MakeOrderGraph();
        }

        public void MakeOrderGraph()
        {
            // travel from top left horizontal line by line and 
            // add each keyword needed
            bool started = false;
            int i = 1;
            nodes = new Dictionary<int, GraphNode>();
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                {
                    if (!Board[x, y].IsHint && !Board[x, y].isEmpty)
                    {
                        if (!started && Board[x, y].Levo.IsHint)
                        {
                            started = true;
                            GraphNode temp = new GraphNode();
                            temp.ID = i;
                            temp.X = x;
                            temp.Y = y;
                            nodes.Add(i, temp);
                        }
                        if (started)
                        {
                            if (Board[x, y].Owned == null)
                                Board[x, y].Owned = new List<int>();
                            if (!Board[x, y].Owned.Contains(i))
                                Board[x, y].Owned.Add(i);
                        }
                    }
                    else if(started)
                    {
                        started = false;
                        i++;
                    }
                }

            // do same for vertical
            i++;
            started = false;
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                {
                    if (!Board[x, y].IsHint && !Board[x, y].isEmpty)
                    {
                        if (!started && Board[x, y].Gor.IsHint)
                        {
                            started = true;
                            GraphNode temp = new GraphNode();
                            temp.ID = i;
                            temp.X = x;
                            temp.Y = y;
                            nodes.Add(i, temp);
                        }
                        if (started)
                        {
                            if (Board[x, y].Owned == null)
                                Board[x, y].Owned = new List<int>();
                            if (!Board[x, y].Owned.Contains(i))
                                Board[x, y].Owned.Add(i);
                        }
                    }
                    else if (started)
                    {
                        started = false;
                        i++;
                    }
                }

            // fill relations in graphnodes
            for (int x = 0; x < Width; x++)
                for (int y = 0; y < Height; y++)
                    if (!Board[x, y].IsHint && !Board[x, y].isEmpty)
                    {
                        foreach (int m in Board[x, y].Owned)
                        {
                            foreach (int n in Board[x, y].Owned)
                            {
                                if (m != n)
                                {
                                    if (nodes[m].relations == null)
                                        nodes[m].relations = new Dictionary<int, float>();
                                    if (!nodes[m].relations.ContainsKey(n))
                                        nodes[m].relations.Add(n, 0);
                                }
                            }
                        }
                    }

            // calculate weights in graphnodes
            foreach (var nEl1 in nodes)
            {
                foreach (var nEl2 in nodes)
                {
                    if (nEl1.Value.relations.ContainsKey(nEl2.Key))
                    {
                        nEl1.Value.relations[nEl2.Key] = Calculate((float)nEl1.Value.X, (float)nEl2.Value.X, (float)nEl1.Value.Y, (float)nEl2.Value.Y);
                    }
                }
            }
        }

        private float Calculate(float x1, float x2, float y1, float y2)
        {
            return (float)Math.Sqrt(Math.Abs(x2 - x1) + Math.Abs(y2 - y1));
        }

        public void Print()
        {
            for (int y = 0; y < Height; y++)
            {
                Console.WriteLine();
                for (int x = 0; x < Width; x++)
                    if (Board[x, y].IsHint)
                        Console.Write("?");
                    else if (Board[x, y].isEmpty)
                        Console.Write("*");
                    else
                        Console.Write("a");
            }
            Console.WriteLine();

            foreach (var node in nodes)
            {
                Console.Write(node.Key + ": ");
                foreach (var node2 in node.Value.relations)
                    Console.Write(node2.Key + ",");
                Console.Write(".");
                Console.WriteLine();
            }
        }
    }
}
