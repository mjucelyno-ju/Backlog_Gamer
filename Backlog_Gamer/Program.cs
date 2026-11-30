using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Backlog_Gamer
{
    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Tela de abertura: ShowDialog() trava aqui até o tempo  do splash acabar.
            using (var splash = new FormSplash())
            {
                splash.ShowDialog();               
            }

            // Login: o FormLogin devolve DialogResult.OK
            // só quando usuário e senha estão corretos.
            using (var login = new FormLogin())
            {
                if (login.ShowDialog() != DialogResult.OK)
                    return;
            }

            Application.Run(new FormInicial());
        }
    }
}
