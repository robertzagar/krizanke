using System;
using System.Collections.Generic;

namespace Krizanke
{
    class GraphNode
    {
        public bool IsSolved { get; set; }
        public int ID { get; set; }
        public int X { get; set; }
        public int Y { get; set; }
        public Dictionary<int, float> relations = new Dictionary<int, float>();

        public GraphNode GetNext()
        {
            float min = 999;
            GraphNode minGN = null;
            return minGN;
        }
    }
}
