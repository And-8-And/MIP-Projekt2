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
    public partial class FormAddProduct : Form
    {
        private string mode;

        public FormAddProduct(string mode)
        {
            this.mode = mode;

            InitializeComponent();
            
            LoadCategories();
        }

        private void LoadCategories()
        {
            using (var context = new ProductDbContext())
            {
                var categories = new List<ProductCategories>();

                foreach (var cat in context.ProductCategories)
                {
                    categories.Add(cat);
                }

                comboBoxCategory.DataSource = categories;
                comboBoxCategory.DisplayMember = "Name";
                comboBoxCategory.ValueMember = "Id";
            }
        }

        private void buttonSave_Click(object sender, EventArgs e)
        {
            if (comboBoxCategory.SelectedItem == null)
            {
                MessageBox.Show("Please select a category");

                return;
            }

            ProductCategories selectedCategory = (ProductCategories)comboBoxCategory.SelectedItem;

            using (var context = new ProductDbContext())
            {
                var product = new Product();

                product.Name = textBoxName.Text;
                product.Description = textBoxDescription.Text;
                product.EntryDate = dateTimePickerEntryDate.Value;
                product.ExpirationDate = dateTimePickerExpirationDate.Value;
                product.Quantity = (int)numericUpDown1.Value;
                product.CategoryId = selectedCategory.Id;

                context.Product.Add(product);
                context.SaveChanges();
            }

            MessageBox.Show("Product Added");
            this.Close();
        }

        private void buttonAddCategory_Click(object sender, EventArgs e)
        {
            string newCategoryName = textBoxCategoryName.Text.Trim();

            if (string.IsNullOrWhiteSpace(newCategoryName))
            {
                MessageBox.Show("Please enter a category name");

                return;
            }

            using (var context = new ProductDbContext())
            {
                bool exists = false;

                foreach (var c in context.ProductCategories)
                {
                    string existingName = "";

                    if (c.Name != null)
                    {
                        existingName = c.Name.ToUpper();
                    }

                    if (existingName == newCategoryName.ToUpper())
                    {
                        exists = true;

                        break;
                    }
                }

                if (!exists)
                {
                    var category = new ProductCategories();

                    category.Name = newCategoryName;
                    context.ProductCategories.Add(category);
                    context.SaveChanges();

                    MessageBox.Show("Category added");

                    var categories = new List<ProductCategories>();

                    foreach (var cat in context.ProductCategories)
                    {
                        categories.Add(cat);
                    }
                    comboBoxCategory.DataSource = categories;

                    textBoxCategoryName.Text = "";
                }
                else
                {
                    MessageBox.Show("Category already exists");
                }
            }
        }
    }
}