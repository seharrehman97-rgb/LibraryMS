using System;
using System.Windows.Forms;
using LibraryMS.Data; // Resolves access to our DataStore database routines

namespace LibraryMS
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // This directive creates the local database and structural schemas if they do not exist
            DataStore.InitializeDatabase();

            Application.Run(new Forms.LoginForm());
        }
    }
}