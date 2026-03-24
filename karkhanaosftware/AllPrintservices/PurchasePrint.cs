using karkhanaosftware.AllPrintservices;
using karkhanaosftware.Models;
using karkhanaosftware.ViewModels;
using karkhanaosoftware.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;

namespace karkhanaosoftware.AllPrintservices
{
    public class PurchasePrint : IPrintService
    {
        public async void PrintDataGrid(DataGrid grid)
        {
            if (grid == null || grid.ItemsSource == null)
                return;

            // Get TotalAmount from ViewModel
            var viewModel = grid.DataContext as PurchaseViewModel;
            decimal totalAmount = viewModel?.TotalAmount ?? 0;

            // Show temporary message (simulate "Printing in process...")
            MessageBox.Show("Printing in process...", "Info", MessageBoxButton.OK, MessageBoxImage.Information);

            await System.Threading.Tasks.Task.Delay(500); // simulate delay

            PrintDialog pd = new PrintDialog();

            // Show the printer dialog
            if (pd.ShowDialog() == true)
            {
                FlowDocument doc = CreateDataGridDocument(grid, totalAmount);

                try
                {
                    pd.PrintDocument(((IDocumentPaginatorSource)doc).DocumentPaginator, "Purchase Report");
                    MessageBox.Show("Printing completed successfully.", "Done", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch
                {
                    MessageBox.Show("Printing failed or no printer installed.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                MessageBox.Show("Printing canceled.", "Info", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }


        private FlowDocument CreateDataGridDocument(DataGrid grid, decimal totalAmount)
        {
            FlowDocument doc = new FlowDocument();
            Table table = new Table();
            doc.Blocks.Add(table);

            // Create table columns
            foreach (var column in grid.Columns)
                table.Columns.Add(new TableColumn());

            // Header row
            TableRow headerRow = new TableRow();
            foreach (var column in grid.Columns)
            {
                string headerText = column.Header?.ToString() ?? "";
                headerRow.Cells.Add(new TableCell(new Paragraph(new Run(headerText)))
                {
                    FontWeight = FontWeights.Bold,
                    TextAlignment = TextAlignment.Center
                });
            }

            TableRowGroup headerGroup = new TableRowGroup();
            headerGroup.Rows.Add(headerRow);
            table.RowGroups.Add(headerGroup);

            // Body rows
            TableRowGroup bodyGroup = new TableRowGroup();

            foreach (var item in grid.ItemsSource)
            {
                // Skip input row
                if (item is Purchase p && p.IsInputRow) continue;

                TableRow row = new TableRow();

                foreach (var column in grid.Columns)
                {
                    string cellText = "";

                    // Bound column
                    if (column is DataGridBoundColumn boundColumn)
                    {
                        var binding = boundColumn.Binding as System.Windows.Data.Binding;
                        if (binding != null)
                        {
                            var prop = item.GetType().GetProperty(binding.Path.Path);
                            if (prop != null)
                                cellText = prop.GetValue(item)?.ToString() ?? "";
                        }
                    }
                    // Template column (for SelectedProduct)
                    else if (column is DataGridTemplateColumn)
                    {
                        var selectedProductProp = item.GetType().GetProperty("SelectedProduct");
                        if (selectedProductProp != null)
                        {
                            var product = selectedProductProp.GetValue(item);
                            if (product != null)
                            {
                                var nameProp = product.GetType().GetProperty("Product_Name");
                                if (nameProp != null)
                                    cellText = nameProp.GetValue(product)?.ToString() ?? "";
                            }
                        }
                    }

                    var cell = new TableCell(new Paragraph(new Run(cellText)));

                    // Right-align numeric columns
                    if (column.Header.ToString() == "Price" ||
                        column.Header.ToString() == "Qty" ||
                        column.Header.ToString() == "Discount %" ||
                        column.Header.ToString() == "Total")
                    {
                        cell.TextAlignment = TextAlignment.Right;
                    }

                    row.Cells.Add(cell);
                }

                bodyGroup.Rows.Add(row);
            }

            // Total row at the end
            TableRow totalRow = new TableRow();

            // "Total" label cell
            var totalLabelCell = new TableCell(new Paragraph(new Run("Total")))
            {
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Center
            };
            totalRow.Cells.Add(totalLabelCell);

            // Total amount cell
            var totalAmountCell = new TableCell(new Paragraph(new Run(totalAmount.ToString("N2"))))
            {
                FontWeight = FontWeights.Bold,
                TextAlignment = TextAlignment.Right
            };
            totalRow.Cells.Add(totalAmountCell);

            // Fill remaining cells
            while (totalRow.Cells.Count < grid.Columns.Count)
                totalRow.Cells.Add(new TableCell(new Paragraph(new Run(""))));

            // Add to body
            bodyGroup.Rows.Add(totalRow);

            table.RowGroups.Add(bodyGroup);

            return doc;
        }
    }
}
