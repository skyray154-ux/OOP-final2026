using System;
using System.Windows.Forms;
using PersonalBudgetTracker.Forms;

namespace PersonalBudgetTracker
{
    static class Program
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
