using karkhanaosftware.ViewModels;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace karkhanaosftware.Views
{
    public partial class Purchase : Window
    {
        public Purchase()
        {
            InitializeComponent();

           
            DataContext = new PurchaseViewModel();
        }
     
        private void PurchaseGrid_RowEditEnding(object sender, DataGridRowEditEndingEventArgs e)
        {
            if (e.EditAction != DataGridEditAction.Commit)
                return;

            if (DataContext is not PurchaseViewModel vm)
                return;

            // VERY IMPORTANT: delay until DataGrid finishes
            Dispatcher.BeginInvoke(new Action(() =>
            {
                vm.CommitInputRow();
            }), System.Windows.Threading.DispatcherPriority.Background);
        }

    }
}
