using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Krizanke
{
    class Kvadratek
    {
        public char Letter { get; set; }
        public String Word { get; set; }
        public bool IsHint { get; set; }
        public bool IsPreset { get; set; }
        public bool isEmpty { get; set; }
        public Kvadratek Gor { get; set; }
        public Kvadratek Dol { get; set; }
        public Kvadratek Levo { get; set; }
        public Kvadratek Desno { get; set; }
        public Kvadratek Horizontala { get; set; }
        public Kvadratek Vertikala { get; set; }
        public List<int> Owned { get; set; }
    }
}
