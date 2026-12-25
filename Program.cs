using System;
using System.Windows.Forms;

namespace e_goruntuleyici
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            string acilacakDosya = (args != null && args.Length > 0) ? args[0] : null;
            Application.Run(new Form1(acilacakDosya));
        }
    }
}
