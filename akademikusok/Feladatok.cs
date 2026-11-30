using K4os.Compression.LZ4.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace akademikusok
{
    internal class Feladatok
    {
        List<Tagsag> lista;
        public Feladatok()
        {
            Adatbazis a = new();
            lista = a.Feltolt();
        }

        public void F2jelenleg()
        {
            var query = lista.Where(x => x.Tag.Elhunyt == null).OrderBy(x => x.Tag.Nev);
            Console.WriteLine("Élő akadémikusok:");
            foreach (var item in query)
            {
                Console.WriteLine(item.ToString());
            }
        }
        public void F3mas()
        {
            var query = lista.Where(x => x.Tag.Identitas != "magyar").OrderBy(x => x.Ev);
            Console.WriteLine("Nem vagy nem csak magyar identitású akadémikusok:");
            foreach (var item in query)
            {
                Console.WriteLine(item.ToString());
            }
        }
        public void F4mikor()
        {
            var query = lista.GroupBy(x => x.Tag.Id).Select(g => new { Nev = g.First().Tag.Nev, ElsoValasztas = g.Min(x => x.Ev) }).OrderBy(x => x.ElsoValasztas);
            Console.WriteLine("Az egyes tagok első választásának éve:");
            foreach (var item in query)
            {
                Console.WriteLine($"{item.Nev}: {item.ElsoValasztas}");
            }
        }
        public void F5arany()
        {
            var tagok = lista.GroupBy(x => x.Tag.Id).Select(g => g.First().Tag).ToList();
            var query = tagok.Count(x => x.Nem == "n") / (double)tagok.Count;
            Console.WriteLine($"A nők aránya az akadémia eddigi tagjai között: {query}");
        }
        public void F6atlag()
        {
            var idotartamok = lista.GroupBy(x => x.Tag.Id)
                .Select(g => new
                {
                    LevelezoValasztas = g.Where(x => x.Tipus == "l").Select(x => (int?)x.Ev).Min(),
                    RendesValasztas = g.Where(x => x.Tipus == "r").Select(x => (int?)x.Ev).Min()
                })
                .Where(x => x.LevelezoValasztas.HasValue && x.RendesValasztas.HasValue && x.RendesValasztas.Value >= x.LevelezoValasztas.Value)
                .Select(x => x.RendesValasztas.Value - x.LevelezoValasztas.Value);
            var query = idotartamok.Average();  
            Console.WriteLine($"Az átlagos levelező tagság hossza: {query}");
        }

        public void F7Teller()
        {
            var teller = lista.Where(x => x.Tag.Nev == "Teller Ede").Select(x => x.Ev).ToList();
            var query = lista.Where(x => x.Tipus == "t" && x.Ev >= teller.Min() && x.Ev <= teller.Max()).GroupBy(x => x.Tag.Id).Select(g => g.First().Tag).OrderBy(x => x.Nev);
            Console.WriteLine("Teller Ede tiszteleti tagsága teljes ideje alatt mindvégig az akadémia tiszteleti tagjai:");
            foreach (var item in query)
            {
                Console.WriteLine(item.ToString());
            }
        }
        // Készítsen jelentést a XX. században (1901 és 2000 között) megválasztott rendes tagokról! A tagokat megválasztás éve szerint csoportosítsa, azon belül név szerint rendezze! A szövegszerű tartalmat és a mezők sorrendjét tekintve az alábbi minta legyen a meghatározó! Biztosítsa, hogy minden érték látható legyen! A jelentést lekérdezéssel készítse elő!
        public void F8rendes()
        {
            var query = lista.Where(x => x.Tipus == "r" && x.Ev >= 1901 && x.Ev <= 2000).GroupBy(x => x.Ev).OrderBy(x => x.Key);
            Console.WriteLine("XX. században megválasztott rendes tagok:");
            foreach (var ev in query)
            {
                Console.WriteLine($"Év: {ev.Key}");
                foreach (var item in ev.OrderBy(x => x.Tag.Nev))
                {
                    Console.WriteLine(item.ToString());
                }
            }
        }
    }
}
