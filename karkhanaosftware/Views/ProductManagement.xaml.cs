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
using System.Windows.Shapes;
using System.Configuration;
using Microsoft.Data.SqlClient;
using karkhanaosftware.ViewModels;
using karkhanaosoftware.ViewModels;


namespace karkhanaosftware.Views
{
    /// <summary>
    /// Interaction logic for ProductManagement.xaml
    /// </summary>
    public partial class ProductManagement : Window
    {
        StockItemView stockItemView = new StockItemView();
        public ProductManagement()
        {
            InitializeComponent();
            this.DataContext = stockItemView;

        }

       
        private void ProductList_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (DataContext is StockItemView vm && vm.SelectedProduct != null)
            {
                vm.SearchText = vm.SelectedProduct.Product_Name;
                vm.IsSearchPopupOpen = false;
            }
        }


    }
}
