using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Krizanke
{
    public class Baza
    {
        Node root;
        private List<String> words;

        public Baza()
        {
            root = new Node();
            root.Word = "";
            root.Level = -1;
        }

        public void AddWord(String word)
        {
            if (string.IsNullOrWhiteSpace(word)) return;
            word = word.ToLower();
            AddPartialWord(word, root, 0);
        }

        private void AddPartialWord(String word, Node subNode, int level)
        {
            if (subNode.ChildExists(word[0]))
                subNode = subNode.GetChild(word[0]);
            else
            {
                subNode = subNode.AddChild(word[0]);
                subNode.Level = level;
            }

            if (word.Length > 1)
            {
                word = word.Substring(1);
                AddPartialWord(word, subNode, level + 1);
            }
            else
                subNode.IsWord = true;
        }

        public List<String> FindWords(String searchString)
        {
            // example searchString: *d****f
            //                level: 0123456
            // * means any letter
            // use foreach for * and only find correct child where defined
            words = new List<string>();

            FindWords(searchString, root);

            return words;
        }

        private void FindWords(String searchString, Node subNode)
        {
            if (subNode.Level == searchString.Length - 1)
            {
                if (subNode.IsWord)
                    words.Add(subNode.Word);
            }
            else
            {
                if (searchString[subNode.Level + 1] == '*')
                {
                    foreach (KeyValuePair<char, Node> entry in subNode.Children)
                    {
                        FindWords(searchString, entry.Value);
                    }
                }
                else if (subNode.ChildExists(searchString[subNode.Level + 1]))
                {
                    FindWords(searchString, subNode.GetChild(searchString[subNode.Level + 1]));
                }
            }
        }
    }
}
