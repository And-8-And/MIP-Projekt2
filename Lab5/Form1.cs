using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.Entity;

namespace Lab5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private async void Form1_Load(object sender, EventArgs e)
        {
            await LoadProducts();
        }

        private async Task LoadProducts(string search = "")
        {
            var gridItems = new List<object>();

            try
            {
                await Task.Run(delegate
                {
                    using (var context = new ProductDbContext())
                    {
                        //var productsWithCategory = context.Product.Include("Category").ToList();
                        var products = context.Product.ToList();
                        var categories = context.ProductCategories.ToList();
                        var allSales = context.SalesHistory.ToList();

                        foreach (var prod in products)
                        {
                            if (!string.IsNullOrEmpty(search))
                            {
                                string searchUpper = search.ToUpper();
                                string nameUpper = "";
                                string descUpper = "";

                                if (prod.Name != null)
                                {
                                    nameUpper = prod.Name.ToUpper();
                                }

                                if (prod.Description != null)
                                {
                                    descUpper = prod.Description.ToUpper();
                                }

                                bool found = false;

                                if (nameUpper.Contains(searchUpper))
                                {
                                    found = true;
                                }

                                if (descUpper.Contains(searchUpper))
                                {
                                    found = true;
                                }

                                if (!found)
                                {
                                    continue;
                                }
                            }

                            string categoryName = "(No category)";
                            int categoryId = 0;

                            foreach (var cat in categories)
                            {
                                if (cat.Id == prod.CategoryId)
                                {
                                    categoryName = cat.Name;
                                    categoryId = cat.Id;
                                    break;
                                }
                            }

                            int saleId = 0;
                            int saleQuantity = 0;

                            foreach (var sale in allSales)
                            {
                                if (sale.ProductId == prod.Id)
                                {
                                    saleId = sale.Id;
                                    saleQuantity = sale.QuantitySold;

                                    break;
                                }
                            }

                            var item = new
                            {
                                Id = prod.Id,
                                Name = prod.Name,
                                Description = prod.Description,
                                EntryDate = prod.EntryDate,
                                ExpirationDate = prod.ExpirationDate,
                                Quantity = prod.Quantity,
                                CategoryId = categoryId,
                                CategoryName = categoryName,
                                LastSaleId = saleId,
                                LastSaleProductId = prod.Id,
                                LastSaleQuantity = saleQuantity
                            };

                            gridItems.Add(item);
                        }
                    }
                });

                if (dataGridView1.InvokeRequired)
                {
                    dataGridView1.Invoke(new MethodInvoker(delegate
                    {
                        dataGridView1.DataSource = gridItems;
                    }));
                }
                else
                {
                    dataGridView1.DataSource = gridItems;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while loading products: " + ex.Message);
            }
        }

        private async void sellProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string idStr = Interaction.InputBox("Enter product ID to sell", "Sell Product");

            if (int.TryParse(idStr, out int productId))
            {
                using (var context = new ProductDbContext())
                {
                    var product = context.Product.Find(productId);

                    if (product != null)
                    {
                        FormSellProduct sellForm = new FormSellProduct(product.Id, product.Name, product.Quantity);
                        sellForm.ShowDialog();

                        await LoadProducts();
                    }
                    else
                    {
                        MessageBox.Show("Product not found");
                    }
                }
            }
            else
            {
                MessageBox.Show("Invalid ID");
            }
        }

        private async void searchProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string search = Interaction.InputBox ("Enter search term (Name or Description)", "Search Products");

            await LoadProducts(search);
        }

        private async void refresh_Click(object sender, EventArgs e)
        {
            await LoadProducts();
        }

        private async void newProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormAddProduct form = new FormAddProduct("new");
            form.ShowDialog();

            await LoadProducts("");
        }

        private async void existingProductToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string idStr = Interaction.InputBox("Please provide a product id", "Adding existing product");

            if (int.TryParse(idStr, out int productId))
            {
                string qtyStr = Interaction.InputBox("Please provide the quantity", "Adding quantity");

                if (int.TryParse(qtyStr, out int quantityToAdd))
                {
                    using (var context = new ProductDbContext())
                    {
                        var product = context.Product.Find(productId);

                        if (product != null)
                        {
                            product.Quantity = quantityToAdd;
                            context.SaveChanges();

                            MessageBox.Show("Quantity updated");

                            await LoadProducts();
                        }
                        else
                        {
                            MessageBox.Show("Product doesn't exists");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("Invalid quantity");
                }
            }
            else
            {
                MessageBox.Show("Invalid ID");
            }
        }

        private async void buttonSearch_Click(object sender, EventArgs e)
        {
            string search = textBoxSearch.Text;

            await LoadProducts(search);
        }

        private async void dataGridView1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dataGridView1.Rows[e.RowIndex];

                int id = (int)dataGridView1.CurrentRow.Cells["Id"].Value;
                string name = row.Cells["Name"].Value.ToString();
                int quantity = Convert.ToInt32(row.Cells["Quantity"].Value);

                FormSellProduct sellForm = new FormSellProduct(id, name, quantity);
                sellForm.ShowDialog();

                await LoadProducts();
            }
        }
    }
}
