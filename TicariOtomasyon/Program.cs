using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TicariOtomasyon
{
    static class Program
    {
        /// <summary>
        /// Uygulamanın ana girdi noktası.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            using (var giris = new Formlar.FrmAdmin())
            {
                if (giris.ShowDialog() != DialogResult.OK) return;
            }
            Application.Run(new Form1());
        }
    }
}
