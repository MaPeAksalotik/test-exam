using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{

    public partial class FormMain : Form
    {
        private string currentUserFullName;
        private string currentUserRole;

        public FormMain(string fullName, string role)
        {
            InitializeComponent();
            currentUserFullName = fullName;
            currentUserRole = role;
            btnLogout.Click += btnLogout_Click;

            this.Text = "Список товаров";
            this.StartPosition = FormStartPosition.CenterScreen;

            LoadProducts();
            lblUserInfo.Text = $"{currentUserFullName} ({currentUserRole})";
        }

        private void LoadProducts()
        {
            string query = "SELECT article, name, category, description, manufacturer, supplier, price, unit, quantity, discount FROM products";
            DataTable dt = DBHelper.ExecuteQuery(query);
            dgvProducts.Rows.Clear();

            foreach (DataRow row in dt.Rows)
            {
                int qty = Convert.ToInt32(row["quantity"]);
                decimal price = Convert.ToDecimal(row["price"]);
                decimal disc = Convert.ToDecimal(row["discount"]);
                decimal finalPrice = price * (1 - disc / 100);
                string priceText = disc > 0 ? $"{price:F2} руб. → {finalPrice:F2} руб." : $"{price:F2} руб.";

                int rowIndex = dgvProducts.Rows.Add(
                    row["article"], row["name"], row["category"], row["description"],
                    row["manufacturer"], row["supplier"], priceText, row["unit"], qty, $"{disc:F0}%");

                DataGridViewRow gridRow = dgvProducts.Rows[rowIndex];
                if (qty == 0)
                    gridRow.DefaultCellStyle.BackColor = Color.LightBlue;
                else if (disc > 15)
                {
                    gridRow.DefaultCellStyle.BackColor = Color.FromArgb(46, 139, 87);
                    gridRow.DefaultCellStyle.ForeColor = Color.White;
                }
            }
        }
        private void btnLogout_Click(object sender, EventArgs e)
        {
            FormLogin loginForm = new FormLogin();
            loginForm.Show();
            this.Close();
        }
    }
}
