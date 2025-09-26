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
    /// Логика взаимодействия для ORP.xaml
    /// </summary>
    public partial class ORP : Page
    {
        public ORP()
        {
            InitializeComponent();
            spSDG.ItemsSource = Connect.context.Organizazz.ToList();
        }

        private void PAGE_Click(object sender, RoutedEventArgs e)
        {
            Nav.MainFrame.GoBack();
        }
    }
}
