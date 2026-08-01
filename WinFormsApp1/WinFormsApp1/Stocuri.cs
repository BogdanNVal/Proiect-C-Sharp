using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using Produse;

namespace Stocuri
{
    class Gestionare
    {
        static Gestionare Instance;
        List<Produs_alimentar> produse_a;
        List<Produs_nealimentar> produse_na;

        private Gestionare()
        {
            produse_a = new List<Produs_alimentar>();
            produse_na = new List<Produs_nealimentar>();
        }

        public static Gestionare getInstance()
        {
            if (Instance == null) Instance = new Gestionare();
            return Instance;
        }

        public List<Produs_alimentar> getPa()
        {
            return produse_a;
        }

        public List<Produs_nealimentar> getPna()
        {
            return produse_na;
        }

        public void citire_bd()
        {
            produse_a = new List<Produs_alimentar>();
            produse_na = new List<Produs_nealimentar>();

            string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=test;Integrated Security=True;Encrypt=False";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string query = "SELECT * FROM produse";
                    SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                    DataTable dtable = new DataTable();
                    sda.Fill(dtable);

                    foreach (DataRow row in dtable.Rows)
                    {
                        int id = Convert.ToInt32(row["id"]);
                        string nume = row["denumire"].ToString();
                        string descriere = row["descriere"].ToString();
                        double pret = Convert.ToDouble(row["pret"]);
                        string categorie = row["categorie"].ToString();
                        string specific = row["specific"].ToString();
                        int stoc = Convert.ToInt32(row["cantitate"]);
                        String  ean8= row["ean_8"].ToString();
                        String ean13= row["ean_13"].ToString();


                        if (categorie == "produs_alimentar")
                        {
                            produse_a.Add(new Produs_alimentar(id, nume, descriere, pret, stoc, ean8,ean13, specific));
                        }
                        else
                        {
                            produse_na.Add(new Produs_nealimentar(id, nume, descriere, pret, stoc, ean8,ean13, specific));
                        }
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        public void actualizare_bd(int cod, int stoc)
        {
            string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=test;Integrated Security=True;Encrypt=False";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    // Scadem cantitatea comandata, iar daca produsul a ramas fara stoc
                    // (cantitate <= 0), il stergem definitiv din lista de produse.
                    string query = @"
                        UPDATE produse SET cantitate = cantitate - @stoc WHERE id = @cod;
                        DELETE FROM produse WHERE id = @cod AND cantitate <= 0;";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@stoc", stoc);
                        cmd.Parameters.AddWithValue("@cod", cod);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }

        /// <summary>
        /// Adauga un produs nou in tabela 'produse'. Categorie trebuie sa fie
        /// 'produs_alimentar' sau 'produs_nealimentar'; specific e valabilitatea
        /// (pentru alimentar) sau garantia (pentru nealimentar).
        /// </summary>
        public void adauga_produs(string denumire, string descriere, double pret, int cantitate, string categorie, string specific, string ean8, string ean13)
        {
            string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=test;Integrated Security=True;Encrypt=False";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string query = @"INSERT INTO produse (denumire, descriere, pret, categorie, specific, cantitate, ean_8, ean_13)
                                      VALUES (@denumire, @descriere, @pret, @categorie, @specific, @cantitate, @ean8, @ean13)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@denumire", denumire);
                        cmd.Parameters.AddWithValue("@descriere", (object)descriere ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@pret", pret);
                        cmd.Parameters.AddWithValue("@categorie", categorie);
                        cmd.Parameters.AddWithValue("@specific", (object)specific ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@cantitate", cantitate);
                        cmd.Parameters.AddWithValue("@ean8", (object)ean8 ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@ean13", (object)ean13 ?? DBNull.Value);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                    throw;
                }
            }
        }

        /// <summary>
        /// Sterge definitiv un produs din tabela 'produse', dupa id.
        /// </summary>
        public void sterge_produs(int cod)
        {
            string connectionString = @"Data Source=localhost\SQLEXPRESS;Initial Catalog=test;Integrated Security=True;Encrypt=False";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    string query = "DELETE FROM produse WHERE id = @cod";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@cod", cod);

                        conn.Open();
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (SqlException ex)
                {
                    Console.WriteLine("SQL Error: " + ex.Message);
                    throw;
                }
            }
        }
    }
}
 