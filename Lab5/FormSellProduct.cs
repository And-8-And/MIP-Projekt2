using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Lab5
{
    public partial class FormSellProduct : Form
    {
        private int productId;
        private int availableQuantity;
        private string productName;

        public FormSellProduct(int id, string name, int quantity)
        {
            InitializeComponent();

            productId = id;
            productName = name;
            availableQuantity = quantity;
        }

        private void FormSellProduct_Load(object sender, EventArgs e)
        {
            labelProductName.Text = productName;
            labelAvailableQty.Text = availableQuantity.ToString();
            numericUpDownSell.Minimum = 1;
            numericUpDownSell.Maximum = availableQuantity;
        }

        private void buttonSell_Click(object sender, EventArgs e)
        {
            int sellQty = (int)numericUpDownSell.Value;

            using (var context = new ProductDbContext())
            {
                var product = context.Product.Find(productId);

                if (product != null)
                {
                    if (product.Quantity > sellQty)
                    {
                        product.Quantity -= sellQty;
                    }
                    else
                    {
                        context.Product.Remove(product);
                    }

                    SalesHistory sale = new SalesHistory();
                    sale.ProductId = productId;
                    sale.QuantitySold = sellQty;
                    sale.SaleDate = DateTime.Now;

                    context.SalesHistory.Add(sale);

                    context.SaveChanges();

                    MessageBox.Show("Product sold");
                }
            }

            this.Close();
        }
    }
}
