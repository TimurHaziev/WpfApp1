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

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для AddEditPage.xaml
    /// </summary>
    public partial class AddEditPage : Page
    {
        private Products _currentTovar = new Products();
        public AddEditPage(Products SelectedProduct)
        {
            InitializeComponent();
            if (SelectedProduct != null)
            {
                _currentTovar = SelectedProduct;
            }

            DataContext = _currentTovar;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {

        }
    }
}
