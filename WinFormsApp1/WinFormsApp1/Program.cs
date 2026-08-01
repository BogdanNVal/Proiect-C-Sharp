using System;
using System.Windows.Forms;

namespace WinFormsApp1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Prinde orice exceptie neasteptata si o afiseaza intr-un MessageBox,
            // in loc sa lase aplicatia sa se inchida brusc, fara nicio explicatie.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ShowFatalError(e.Exception);
            AppDomain.CurrentDomain.UnhandledException += (s, e) => ShowFatalError(e.ExceptionObject as Exception);

            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            try
            {
                // Creeaza automat baza de date "test" si tabelele necesare, daca nu exista deja
                DbInitializer.Initialize();

                Application.Run(new Form1());
            }
            catch (Exception ex)
            {
                ShowFatalError(ex);
            }
        }

        private static void ShowFatalError(Exception ex)
        {
            MessageBox.Show(
                ex?.ToString() ?? "Eroare necunoscuta (exceptie null).",
                "Eroare neasteptata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
    }
}