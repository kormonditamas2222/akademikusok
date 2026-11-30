using System;
using System.Collections.Generic;
using System.Text;

namespace akademikusok
{
    internal class Tagsag
    {
        int id;
        Tag tag;
        string tipus;
        int ev;

        public Tagsag(int id, Tag tag, string tipus, int ev)
        {
            this.id = id;
            this.tag = tag;
            this.tipus = tipus;
            this.ev = ev;
        }

        public int Id { get => id; }
        public string Tipus { get => tipus; set => tipus = value; }
        public int Ev { get => ev; set => ev = value; }
        internal Tag Tag { get => tag; set => tag = value; }

        public override string ToString()
        {
            return $"{tag.Nev} ({tag.Nem}), Tagság típusa: {tipus}, Év: {ev}";
        }
    }
}
