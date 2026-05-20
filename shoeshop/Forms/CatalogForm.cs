using shoeshop.Services;
using System.Data;

namespace shoeshop
{
    public partial class CatalogForm : Form
    {
        public CatalogForm()
        {
            InitializeComponent();


            LoadData();
        }

        private void LoadData()
        {
            DataTable dt = DatabaseManager.ExecuteQuery("SELECT * FROM products_list");

            foreach (DataRow row in dt.Rows)
            {
                ProductCard card =
                    new ProductCard(row);

                flowLayoutPanel1.Controls.Add(card);

                card.Width = flowLayoutPanel1.ClientSize.Width - 20;
            }
        }
    }
}
