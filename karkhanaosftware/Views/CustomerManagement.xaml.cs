using karkhanaosftware.ViewModels;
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

namespace karkhanaosftware.Views
{
    /// <summary>
    /// Interaction logic for CustomerManagement.xaml
    /// </summary>
    public partial class CustomerManagement : Window
    {
        CustomerViewModel CustomerViewModel  = new CustomerViewModel();
        public CustomerManagement()
        {
            InitializeComponent();
            this.DataContext = CustomerViewModel;

        }
    }
}
