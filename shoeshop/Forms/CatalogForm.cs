using Npgsql;
using shoeshop.Forms;
using shoeshop.Services;
using System.Data;
using System.Text;

namespace shoeshop
{
    public partial class CatalogForm : Form
    {
        private System.Windows.Forms.Timer seacrchTimer;

        private DataRow _selectedRow = null;
        private ProductCard _selectedCard = null;

        public CatalogForm()
        {
            InitializeComponent();

            seacrchTimer = new System.Windows.Forms.Timer();
            seacrchTimer.Interval = 300;
            seacrchTimer.Tick += SeacrhTimer_Tick;

            comboBoxSort.SelectedIndexChanged += comboBoxSort_SelectedIndexChanged;
            comboBoxFilter.SelectedIndexChanged += comboBoxFilter_SelectedIndexChanged;

            button2.Click += buttonAdd_Click;    // Добавить
            button3.Click += buttonEdit_Click;   // Изменить
            button4.Click += buttonDelete_Click;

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
            _selectedRow = null;
            _selectedCard = null;

            if (textBoxSearch == null || comboBoxFilter == null || comboBoxSort == null) return;

            flowLayoutPanel1.SuspendLayout();
            flowLayoutPanel1.Controls.Clear();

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
                ProductCard card = new ProductCard(row);
                card.Width = targetWidth;

                // Подписываемся на клик по карточке, чтобы её выделить
                card.Click += (s, ev) => { SelectCard(card, row); };

                // Подписываемся также на клики внутренних элементов карточки, чтобы клик не "терялся"
                foreach (Control innerCtrl in card.Controls)
                {
                    innerCtrl.Click += (s, ev) => { SelectCard(card, row); };
                    foreach (Control deepCtrl in innerCtrl.Controls) // для вложенных FlowLayoutPanel
                    {
                        deepCtrl.Click += (s, ev) => { SelectCard(card, row); };
                    }
                }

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

        private void SelectCard(ProductCard card, DataRow row)
        {
            // Убираем рамку у старой карточки
            if (_selectedCard != null)
            {
                _selectedCard.BorderStyle = BorderStyle.None;
                _selectedCard.BackColor = Color.Red; // Сбрасываем фоновый цвет выделения
            }

            // Выделяем новую карточку
            _selectedCard = card;
            _selectedRow = row;

            _selectedCard.BorderStyle = BorderStyle.Fixed3D;
            _selectedCard.BackColor = Color.LightGray; // Визуальный фокус выделения
        }

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new ProductEditForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData(); // Перезагружаем каталог после успешного добавления
                }
            }
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (_selectedRow == null)
            {
                MessageService.ShowError("Пожалуйста, выберите товар из списка для редактирования!");
                return;
            }

            using (var editForm = new ProductEditForm(_selectedRow))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadData(); // Обновляем данные на экране
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (_selectedRow == null)
            {
                MessageService.ShowError("Пожалуйста, выберите товар для удаления!");
                return;
            }

            var dialogResult = MessageBox.Show(
                $"Вы уверены, что хотите удалить товар с артикулом {_selectedRow["article"]}?",
                "Удаление товара",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (dialogResult == DialogResult.Yes)
            {
                try
                {
                    var sql = "DELETE FROM products WHERE article = @article";
                    NpgsqlParameter[] parameters = { new NpgsqlParameter("@article", _selectedRow["article"].ToString()) };

                    int result = DatabaseManager.ExecuteNonQuery(sql, parameters);
                    if (result == 1)
                    {
                        // Если у удаляемого товара была картинка, стираем её файл с диска
                        string imgName = _selectedRow["photo"]?.ToString();
                        if (!string.IsNullOrEmpty(imgName))
                        {
                            string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Res", imgName);
                            if (File.Exists(path))
                            {
                                GC.Collect();
                                GC.WaitForPendingFinalizers();
                                File.Delete(path);
                            }
                        }

                        MessageService.ShowInfo("Товар успешно удален!");
                        LoadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageService.ShowError($"Не удалось удалить товар: {ex.Message}");
                }
            }
        }
    }
}
