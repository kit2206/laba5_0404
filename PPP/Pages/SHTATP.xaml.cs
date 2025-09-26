using PPP.APPDATA;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace PPP.Pages
{
    /// <summary>
    /// Логика взаимодействия для SHTATP.xaml
    /// </summary>
    public partial class SHTATP : Page
    {
        public SHTATP()
        {
            InitializeComponent();
            spSDG.ItemsSource = Connect.context.Shtatnoe_raspisanie.ToList();
        }

        private void PAGE_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
