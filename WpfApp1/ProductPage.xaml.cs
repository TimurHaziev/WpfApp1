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
using static System.Net.Mime.MediaTypeNames;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для ProductPage.xaml
    /// </summary>
    public partial class ProductPage : Page
    {
        public ProductPage()
        {
            InitializeComponent();
            var currentProduct = HEntities.GetContext().Products.ToList();
            ProductListView.ItemsSource = currentProduct;
            UpdateService();
        }

        private void UpdateService()
        {
            var currentProduct = HEntities.GetContext().Products.ToList();

            if (ComboSort.SelectedIndex == 0)
            {
                currentProduct = currentProduct.OrderBy(p => p.Quantity).ToList();
            }
            if (ComboSort.SelectedIndex == 1)
            {
                currentProduct = currentProduct.OrderByDescending(p => p.Quantity).ToList();
            }
            if (ComboSort.SelectedIndex == 2)
            {
                currentProduct = currentProduct.OrderBy(p => p.Price).ToList();
            }
            if (ComboSort.SelectedIndex == 3)
            {
                currentProduct = currentProduct.OrderByDescending(p => p.Price).ToList();
            }
            if (ComboSort.SelectedIndex == 4)
            {
                currentProduct = currentProduct.OrderBy(p => p.Discount).ToList();
            }
            if (ComboSort.SelectedIndex == 5)
            {
                currentProduct = currentProduct.OrderByDescending(p => p.Discount).ToList();
            }



            if (ComboFiltr.SelectedIndex == 0)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains(""))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 1)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("М500"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 2)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Изостронг"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 3)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Knauf"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 4)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("MixMaster"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 5)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("ЛСР"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 6)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("ВОЛМА"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 7)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Vinylon"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 8)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Павловский завод"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 9)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Weber"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 10)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Hesler"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 11)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Armero"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 12)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Wenzo Roma"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 13)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("KILIMGRIN"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 14)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Исток"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 15)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("RUIZ"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 16)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Husqvarna"))).ToList();
            }
            if (ComboFiltr.SelectedIndex == 17)
            {
                currentProduct = currentProduct.Where(p => (p.Manufacturer.Contains("Delta"))).ToList();
            }

            currentProduct = currentProduct.Where(p => p.Name.ToLower().Contains(TboxSearch.Text.ToLower())).ToList();
            ProductListView.ItemsSource = currentProduct;
        }

        

        private void TboxSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            UpdateService();
        }

        private void ComboSort_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateService();
        }

        private void ComboFiltr_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            UpdateService();
        }

        private void AddBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage(null));
        }

        private void EditBtn_Click(object sender, RoutedEventArgs e)
        {
            Manager.MainFrame.Navigate(new AddEditPage((sender as Button).DataContext as Products));
        }
    }
}
