using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Krizanke
{
    public class Node
    {
        public bool IsWord { get; set; }
        public String Word { get; set; }
        public int Level { get; set; }
        private Dictionary<char, Node> children;
        public Dictionary<char, Node> Children { get { return children; } }

        public Node()
        {
            children = new Dictionary<char, Node>();
        }

        public bool ChildExists(char a)
        {
            Node value;
            if (children.TryGetValue(a, out value))
                return true;
            else
                return false;
        }

        public Node AddChild(char a)
        {
            Node newNode = new Node();
            newNode.Word = this.Word + a;
            children.Add(a, newNode);
            return children[a];
        }

        public Node GetChild(char a)
        {
            return children[a];
        }
    }
}
