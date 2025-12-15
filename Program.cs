using Microsoft.Data.SqlClient;
using System;
using System.Windows.Forms;

namespace ProjectLibrary
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // comment this if there's no db connection
            //Initialize();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmMain());
        }
        //static void Initialize()
        //{
        //    Helper.ConnectionStringKey = "ConnectionString";
        //    try
        //    {
        //        Helper.LoadConfiguration("appsettings.json");
        //        conn = Helper.OpenConnection();
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show(ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        Environment.Exit(0);
        //    }
        //}
        //static void Initialize()
        //{
        //    try
        //    {
        //        var connection = DatabaseConnection.GetConnection(); // ✅ Just ensure it’s open
        //    }
        //    catch (Exception ex)
        //    {
        //        MessageBox.Show($"Database connection failed: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //        Environment.Exit(0);
        //    }
        //}
    }
}
