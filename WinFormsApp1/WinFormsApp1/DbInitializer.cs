using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal static class DbInitializer
    {
        // Conexiune catre serverul SQL, fara sa specifice o baza de date anume (foloseste "master")
        private const string MasterConnectionString =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=master;Integrated Security=True;Encrypt=False";

        // Conexiune catre baza de date "test", folosita de restul aplicatiei
        public const string ConnectionString =
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=test;Integrated Security=True;Encrypt=False";

        /// <summary>
        /// Verifica daca baza de date "test" si tabelele necesare exista.
        /// Daca nu exista, le creeaza automat. Se apeleaza o singura data, la pornirea aplicatiei.
        /// </summary>
        public static void Initialize()
        {
            try
            {
                CreateDatabaseIfNotExists();
                CreateTablesIfNotExist();
                AddRoleColumnIfMissing();
                SeedDefaultUserIfEmpty();
                SeedDefaultProductsIfNeverSeeded();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Nu m-am putut conecta la SQL Server sau initializa baza de date.\n\n" +
                    "Detalii: " + ex.Message +
                    "\n\nVerifica daca serviciul 'SQL Server (SQLEXPRESS)' ruleaza.",
                    "Eroare initializare baza de date",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        private static void CreateDatabaseIfNotExists()
        {
            using (SqlConnection conn = new SqlConnection(MasterConnectionString))
            {
                conn.Open();

                string query = @"
                    IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'test')
                    BEGIN
                        CREATE DATABASE test;
                    END";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private static void CreateTablesIfNotExist()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                // Tabela pentru utilizatori (login)
                string createUsers = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'users')
                    BEGIN
                        CREATE TABLE users (
                            id INT IDENTITY(1,1) PRIMARY KEY,
                            nume NVARCHAR(100) NOT NULL,
                            password NVARCHAR(100) NOT NULL,
                            rol NVARCHAR(20) NOT NULL DEFAULT 'user'
                        );
                    END";

                // Tabela pentru produse (folosita in Produse.cs si Stocuri.cs)
                string createProduse = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'produse')
                    BEGIN
                        CREATE TABLE produse (
                            id INT IDENTITY(1,1) PRIMARY KEY,
                            denumire NVARCHAR(200) NOT NULL,
                            descriere NVARCHAR(500) NULL,
                            pret FLOAT NOT NULL,
                            categorie NVARCHAR(50) NOT NULL,   -- 'produs_alimentar' sau 'produs_nealimentar'
                            specific NVARCHAR(200) NULL,       -- valabilitate (alimentar) sau garantie (nealimentar)
                            cantitate INT NOT NULL DEFAULT 0,
                            ean_8 NVARCHAR(20) NULL,
                            ean_13 NVARCHAR(20) NULL
                        );
                    END";

                // Tabela folosita ca "flag" persistent, ca sa stim ce actiuni de initializare
                // (ex: seed-ul de produse) au fost deja facute vreodata, chiar daca datele
                // respective sunt sterse ulterior de utilizator.
                string createAppSettings = @"
                    IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'app_settings')
                    BEGIN
                        CREATE TABLE app_settings (
                            setting_key NVARCHAR(50) NOT NULL PRIMARY KEY,
                            setting_value NVARCHAR(50) NOT NULL
                        );
                    END";

                using (SqlCommand cmd = new SqlCommand(createUsers, conn))
                    cmd.ExecuteNonQuery();

                using (SqlCommand cmd = new SqlCommand(createProduse, conn))
                    cmd.ExecuteNonQuery();

                using (SqlCommand cmd = new SqlCommand(createAppSettings, conn))
                    cmd.ExecuteNonQuery();
            }
        }

        private static void AddRoleColumnIfMissing()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                // Daca tabela 'users' a fost creata inainte sa existe coloana 'rol', o adaugam acum
                string query = @"
                    IF NOT EXISTS (
                        SELECT * FROM sys.columns 
                        WHERE object_id = OBJECT_ID('users') AND name = 'rol'
                    )
                    BEGIN
                        ALTER TABLE users ADD rol NVARCHAR(20) NOT NULL DEFAULT 'user';
                    END";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.ExecuteNonQuery();
                }

                // Ne asiguram ca userul 'admin' are mereu rolul de admin
                string updateAdmin = "UPDATE users SET rol = 'admin' WHERE nume = 'admin'";
                using (SqlCommand cmd = new SqlCommand(updateAdmin, conn))
                {
                    cmd.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Adauga o lista initiala de produse exemplu, dar NUMAI daca acest lucru nu s-a
        /// mai intamplat niciodata pana acum (verificam un flag in 'app_settings', nu
        /// numarul curent de produse). Astfel, daca userul sterge toate produsele, lista
        /// initiala NU va fi adaugata din nou la urmatoarea pornire a aplicatiei.
        /// </summary>
        private static void SeedDefaultProductsIfNeverSeeded()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                string checkQuery = "SELECT COUNT(*) FROM app_settings WHERE setting_key = 'produse_seeded'";
                using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                {
                    int alreadySeeded = (int)checkCmd.ExecuteScalar();
                    if (alreadySeeded > 0)
                        return; // Seed-ul a mai fost facut candva, nu il repetam.
                }

                string insertProducts = @"
                    INSERT INTO produse (denumire, descriere, pret, categorie, specific, cantitate, ean_8, ean_13) VALUES
                    (N'Paine alba', N'Paine felii, 500g', 4.50, 'produs_alimentar', N'3 zile', 40, '12345670', '1234567890128'),
                    (N'Lapte 1.5%', N'Lapte UHT, 1L', 6.20, 'produs_alimentar', N'10 zile', 35, '12345671', '1234567890129'),
                    (N'Mere Golden', N'Mere Golden, 1kg', 5.90, 'produs_alimentar', N'14 zile', 60, '12345672', '1234567890130'),
                    (N'Ciocolata cu lapte', N'Baton ciocolata, 100g', 7.30, 'produs_alimentar', N'12 luni', 50, '12345673', '1234567890131'),
                    (N'Apa plata', N'Apa plata, 2L', 3.10, 'produs_alimentar', N'6 luni', 80, '12345674', '1234567890132'),
                    (N'Detergent rufe', N'Detergent lichid, 1.5L', 24.99, 'produs_nealimentar', N'24 luni', 20, '12345675', '1234567890133'),
                    (N'Periuta de dinti', N'Periuta medie', 8.50, 'produs_nealimentar', N'36 luni', 45, '12345676', '1234567890134'),
                    (N'Bec LED', N'Bec LED 9W, E27', 9.90, 'produs_nealimentar', N'24 luni', 30, '12345677', '1234567890135'),
                    (N'Caiet A4', N'Caiet dictando 96 file', 4.20, 'produs_nealimentar', N'-', 100, '12345678', '1234567890136'),
                    (N'Sampon', N'Sampon par normal, 400ml', 15.75, 'produs_nealimentar', N'24 luni', 25, '12345679', '1234567890137');";

                using (SqlCommand insertCmd = new SqlCommand(insertProducts, conn))
                {
                    insertCmd.ExecuteNonQuery();
                }

                // Marcam definitiv faptul ca seed-ul a fost facut, ca sa nu se mai repete
                // niciodata, indiferent daca produsele sunt ulterior sterse de utilizator.
                string markSeeded = "INSERT INTO app_settings (setting_key, setting_value) VALUES ('produse_seeded', '1')";
                using (SqlCommand markCmd = new SqlCommand(markSeeded, conn))
                {
                    markCmd.ExecuteNonQuery();
                }
            }
        }

        private static void SeedDefaultUserIfEmpty()
        {
            using (SqlConnection conn = new SqlConnection(ConnectionString))
            {
                conn.Open();

                string countQuery = "SELECT COUNT(*) FROM users";
                using (SqlCommand cmd = new SqlCommand(countQuery, conn))
                {
                    int count = (int)cmd.ExecuteScalar();
                    if (count == 0)
                    {
                        string insert = "INSERT INTO users (nume, password, rol) VALUES ('admin', 'admin', 'admin')";
                        using (SqlCommand insertCmd = new SqlCommand(insert, conn))
                        {
                            insertCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }
    }
}
