using System;
using System.Windows.Forms;
using BancoWinForms.Data;
using BancoWinForms.Forms;

namespace BancoWinForms
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Database db = new Database();
            db.TestConnection();

            ApplicationConfiguration.Initialize();
            Application.Run(new LoginForm());
        }
    }
}
