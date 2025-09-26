using PPP.APPDATA;
using PPP.Pages;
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

namespace PPP
{
    /// <summary>
    /// Логика взаимодействия для PAGE.xaml
    /// </summary>
    public partial class PAGE : Page
    {
        public PAGE()
        {
            InitializeComponent();
        }


        private void MAT_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new MP());
        }

        private void ob_CLICK(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new OB());
        }

        private void ORG_CLICK(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new ORP());
        }

        private void SHTAT(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new SHTATP());
        }

        private void SOTR_CLICK(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new SOTRP());
        }

        private void tovar_click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.Navigate(new TOVP());
        }
    }
    
}
