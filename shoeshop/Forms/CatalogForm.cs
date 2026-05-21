using Npgsql;
using shoeshop.Services;
using System.Data;
using System.Text;

namespace shoeshop
{
    public partial class CatalogForm : Form
    {
        private System.Windows.Forms.Timer seacrchTimer;

        public CatalogForm()
        {
            InitializeComponent();

            seacrchTimer = new System.Windows.Forms.Timer();
            seacrchTimer.Interval = 300;
            seacrchTimer.Tick += SeacrhTimer_Tick;

            comboBoxSort.SelectedIndexChanged += comboBoxSort_SelectedIndexChanged;
            comboBoxFilter.SelectedIndexChanged += comboBoxFilter_SelectedIndexChanged;

            LoadDetails();

            LoadData();


        }

        private void LoadDetails()
        {
            FillCountComboBox();

            FillSupplierComboBox();

        }

        private void FillCountComboBox()
        {
            comboBoxSort.Items.Clear();
            comboBoxSort.Items.Add("По умолчанию");
            comboBoxSort.Items.Add("Количество на складе: по возрастанию");
            comboBoxSort.Items.Add("Количество на складе: по убыванию");
            comboBoxSort.SelectedIndex = 0;
        }

        private void FillSupplierComboBox()
        {
            DataTable dt = DatabaseManager.ExecuteQuery("SELECT name FROM suppliers ORDER BY name");

            comboBoxFilter.Items.Clear();
            comboBoxFilter.Items.Add("Все поставщики");

            foreach (DataRow row in dt.Rows)
            {
                comboBoxFilter.Items.Add(row["name"].ToString());
            }

            comboBoxFilter.SelectedIndex = 0;
        }

        private void LoadData()
        {
            if (textBoxSearch == null || comboBoxFilter == null || comboBoxSort == null) return;

            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();
            flowLayoutPanel1.Invalidate();

            int targetWidth = CalculateCardWidth();

            StringBuilder sql = new StringBuilder("SELECT * FROM products_list WHERE 1=1");
            List<NpgsqlParameter> parameters = new List<NpgsqlParameter>();

            if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                sql.Append(" AND (name ILIKE @search OR description ILIKE @search OR category ILIKE @search)");
                parameters.Add(new NpgsqlParameter("@search", $"%{textBoxSearch.Text.Trim().ToLower()}%"));
            }

            if (comboBoxFilter.SelectedIndex > 0)
            {
                sql.Append(" AND supplier = @filter");
                parameters.Add(new NpgsqlParameter("@filter", comboBoxFilter.SelectedItem.ToString()));
            }

            if (comboBoxSort.SelectedIndex == 1)
            {
                sql.Append(" ORDER BY count ASC");
            }

            if (comboBoxSort.SelectedIndex == 2)
            {
                sql.Append(" ORDER BY count DESC");
            }

            DataTable dt = DatabaseManager.ExecuteQuery(sql.ToString(), parameters.ToArray());

            foreach (DataRow row in dt.Rows)
            {
                ProductCard card =
                new ProductCard(row);

                card.Width = targetWidth;

                flowLayoutPanel1.Controls.Add(card);
            }

            flowLayoutPanel1.ResumeLayout(true);
            flowLayoutPanel1.PerformLayout();
        }

        private void CatalogForm_Resize(object sender, EventArgs e)
        {
            if (flowLayoutPanel1.Controls.Count == 0) return;

            flowLayoutPanel1.SuspendLayout();


            int targetWidth = CalculateCardWidth();

            foreach (Control ctrl in flowLayoutPanel1.Controls)
            {
                ctrl.Width = targetWidth;
            }

            flowLayoutPanel1.ResumeLayout();
            flowLayoutPanel1.Refresh();
        }

        private int CalculateCardWidth()
        {
            int targetWidth = flowLayoutPanel1.Width - SystemInformation.VerticalScrollBarWidth - 12;

            return targetWidth > 0 ? targetWidth : 1000;
        }

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            seacrchTimer.Stop();
            seacrchTimer.Start();
        }

        private void SeacrhTimer_Tick(object sender, EventArgs e)
        {
            seacrchTimer.Stop();
            LoadData();
        }

        private void comboBoxSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }

        private void comboBoxFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadData();
        }
    }
}
