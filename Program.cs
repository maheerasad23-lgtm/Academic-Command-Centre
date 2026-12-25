using System;
using System.Windows.Forms;
using AcademicCommandCenter.Presentation;

namespace AcademicCommandCenter
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}