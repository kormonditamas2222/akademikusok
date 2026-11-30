using System;
using System.Collections.Generic;
using System.Text;

namespace akademikusok
{
    internal class Tag
    {
        int id;
        string nev;
        string nem;
        int? szuletett;
        int? elhunyt;
        string? identitas;

        public Tag(int id, string nev, string nem, int? szuletett, int? elhunyt, string? identitas)
        {
            this.id = id;
            this.nev = nev;
            this.nem = nem;
            this.szuletett = szuletett;
            this.elhunyt = elhunyt;
            this.identitas = identitas;
        }

        public int Id { get => id; set => id = value; }
        public string Nev { get => nev; set => nev = value; }
        public string Nem { get => nem; set => nem = value; }
        public int? Szuletett { get => szuletett; set => szuletett = value; }
        public int? Elhunyt { get => elhunyt; set => elhunyt = value; }
        public string? Identitas { get => identitas; set => identitas = value; }

        public override string ToString()
        {
            return $"{nev} ({nem}), {szuletett}-{elhunyt}, Identitás: {identitas}";
        }
    }
}
