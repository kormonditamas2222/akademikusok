using System;
using System.Collections.Generic;
using System.Text;
using MySql.Data.MySqlClient;

namespace akademikusok
{
    internal class Adatbazis
    {
        readonly string connectionString = "server=localhost;database=akademikusok;uid=root;pwd=;";

        public List<Tagsag> Feltolt()
        {
            List<Tagsag> lista = new();
            Dictionary<int, Tag> tagok = new();
            try
            {
                using (MySqlConnection conn = new(connectionString))
                {
                    conn.Open();
                    Console.WriteLine("Database connection opened.");
                    string query = "SELECT * FROM tag";
                    using (MySqlCommand command = new(query, conn))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32("id");
                                int? szuletett = reader.IsDBNull(reader.GetOrdinal("szuletett")) ? null : reader.GetInt32("szuletett");
                                int? elhunyt = reader.IsDBNull(reader.GetOrdinal("elhunyt")) ? null : reader.GetInt32("elhunyt");
                                string? identitas = reader.IsDBNull(reader.GetOrdinal("identitas")) ? null : reader.GetString("identitas");
                                Tag t = new(id, reader.GetString("nev"), reader.GetString("nem"), szuletett, elhunyt, identitas);
                                tagok[id] = t;
                            }
                        }
                    }
                    query = "SELECT * FROM tagsag";
                    using (MySqlCommand command = new(query, conn))
                    {
                        using (MySqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                int id = reader.GetInt32("id");
                                Tag t = tagok[reader.GetInt32("tagid")];
                                string tipus = reader.GetString("tipus");
                                int ev = reader.GetInt32("ev");
                                lista.Add(new Tagsag(id, t, tipus, ev));
                            }
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("Hiba történt az adatbázis elérésénél." + ex.Message);
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Hiba történt: " + ex.Message);
                Environment.Exit(0);
            }
            return lista;
        }
    }
}
