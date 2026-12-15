using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace Krizanke
{
    class Program
    {
        private static Dictionary<string, string> info = new Dictionary<string, string>();
        private static Baza baza = new Baza();
        private static int gesel = 0;

        // Data source paths (make sure "Copy to Output Directory" is set to "Copy if newer")
        private static readonly string sloleksTxtPath = @"sloleks_words.txt";
        private static readonly string datPath = @"sloleks.dat";

        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            if (!Load())
            {
                ReadTextSourceMaterial(sloleksTxtPath);

                if (gesel > 0)
                {
                    Save();
                }
            }

            Krizanka kriz = new Krizanka();
            kriz.Height = 8;
            kriz.Width = 8;
            kriz.Generate();
            kriz.Print();

            Console.WriteLine("Gesel: " + gesel);
            Console.WriteLine("Finished loading.");

            string cmd = "";
            while (cmd != "exit")
            {
                Console.Write("Vnesite iskano geslo (npr. *d****f): ");
                cmd = Console.ReadLine()?.Trim().ToLower() ?? "";
                if (cmd == "exit" || string.IsNullOrEmpty(cmd)) continue;

                List<string> list = baza.FindWords(cmd);
                if (list.Count == 0)
                {
                    Console.WriteLine("Ni zadetkov.");
                }

                foreach (string s in list)
                {
                    if (info.ContainsKey(s))
                    {
                        string[] subList = info[s].Split(new string[] { "||" }, StringSplitOptions.RemoveEmptyEntries);
                        foreach (string st in subList)
                        {
                            Console.WriteLine($"{s} - {st}.");
                        }
                    }
                }
            }
        }

        public static void ReadTextSourceMaterial(string filePath)
        {
            string fullPath = Path.GetFullPath(filePath);
            if (!File.Exists(fullPath))
            {
                Console.WriteLine("Sloleks datoteka ne obstaja: " + fullPath);
                return;
            }

            Console.WriteLine("Processing Sloleks TXT: " + filePath);
            int count = 0;

            foreach (string line in File.ReadLines(fullPath, Encoding.UTF8))
            {
                string[] parts = line.Split('\t');
                if (parts.Length >= 2)
                {
                    string word = parts[0].Trim().ToLower();
                    string desc = parts[1].Trim();

                    if (IsValidCrosswordWord(word) && !string.IsNullOrEmpty(desc))
                    {
                        AddNewPair(word, desc);
                        count++;
                    }
                }
            }

            Console.WriteLine($" - Sloleks Completed ({count} entries processed)");
        }

        private static bool IsValidCrosswordWord(string word)
        {
            if (string.IsNullOrWhiteSpace(word) || word.Length < 2) return false;
            foreach (char c in word)
            {
                if (!char.IsLetter(c)) return false;
            }
            return true;
        }

        private static void AddNewPair(string key, string desc)
        {
            key = key.ToLower();

            if (info.ContainsKey(key))
            {
                if (!info[key].Contains(desc))
                {
                    info[key] += "||" + desc;
                }
            }
            else
            {
                info.Add(key, desc);
                baza.AddWord(key);
                gesel++;
            }
        }

        private static void Save()
        {
            string dir = Path.GetDirectoryName(Path.GetFullPath(datPath));
            if (!string.IsNullOrEmpty(dir))
            {
                Directory.CreateDirectory(dir);
            }

            using (var file = File.Create(datPath))
            using (var writer = new BinaryWriter(file, Encoding.UTF8))
            {
                writer.Write(info.Count);
                foreach (var kvp in info)
                {
                    writer.Write(kvp.Key);
                    writer.Write(kvp.Value);
                }
                writer.Flush();
            }
        }

        private static bool Load()
        {
            if (File.Exists(datPath))
            {
                using (var file = File.OpenRead(datPath))
                using (var reader = new BinaryReader(file, Encoding.UTF8))
                {
                    int count = reader.ReadInt32();
                    for (int n = 0; n < count; n++)
                    {
                        var key = reader.ReadString();
                        var value = reader.ReadString();
                        AddNewPair(key, value);
                    }
                }
                return true;
            }
            return false;
        }
    }
}
