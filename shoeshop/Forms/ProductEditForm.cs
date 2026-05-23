using Npgsql;
using shoeshop.Services;
using System.Data;

namespace shoeshop.Forms
{
    public partial class ProductEditForm : Form
    {
        private string _article = null;
        private readonly string _resFolderPath = AppDomain.CurrentDomain.BaseDirectory;
        private string _imageName = null;
        private DataRow _row;

        public ProductEditForm()
        {
            InitializeComponent();
            this.Icon = Icon.FromHandle(((Bitmap)Properties.Resources.Icon).GetHicon());
            this.Text = "Добавление товара";

            LoadDetails();
        }

        public ProductEditForm(DataRow row)
        {
            InitializeComponent();
            _row = row;

            LoadDetails();
            LoadData();

            this.Icon = Icon.FromHandle(((Bitmap)Properties.Resources.Icon).GetHicon());
            this.Text = "Редактирование товара";
            textBoxArticle.ReadOnly = true; // Запрещаем менять артикул при редактировании
        }

        private void LoadDetails()
        {
            DataTable suppliersDt = DatabaseManager.ExecuteQuery("SELECT * FROM suppliers ORDER BY id");
            comboBoxSupplier.DataSource = suppliersDt;
            comboBoxSupplier.ValueMember = "id";
            comboBoxSupplier.DisplayMember = "name";
            comboBoxSupplier.SelectedIndex = -1;

            DataTable categoriesDt = DatabaseManager.ExecuteQuery("SELECT * FROM categories ORDER BY id");
            comboBoxCategory.DataSource = categoriesDt;
            comboBoxCategory.ValueMember = "id";
            comboBoxCategory.DisplayMember = "name";
            comboBoxCategory.SelectedIndex = -1;

            DataTable makersDt = DatabaseManager.ExecuteQuery("SELECT * FROM makers ORDER BY id");
            comboBoxMaker.DataSource = makersDt;
            comboBoxMaker.ValueMember = "id";
            comboBoxMaker.DisplayMember = "name";
            comboBoxMaker.SelectedIndex = -1;

            DataTable unitsDt = DatabaseManager.ExecuteQuery("SELECT * FROM units ORDER BY id");
            comboBoxUnit.DataSource = unitsDt;
            comboBoxUnit.ValueMember = "id";
            comboBoxUnit.DisplayMember = "name";
            comboBoxUnit.SelectedIndex = -1;

            if (!Directory.Exists(_resFolderPath))
            {
                Directory.CreateDirectory(_resFolderPath);
            }
        }

        private void LoadData()
        {
            _article = _row["article"].ToString();
            textBoxArticle.Text = _article;
            textBoxName.Text = _row["name"].ToString();
            textBoxDescription.Text = _row["description"].ToString();
            textBoxPrice.Text = _row["price"].ToString();
            numericUpDownCount.Value = Convert.ToInt32(_row["count"]);
            numericUpDownDiscount.Value = Convert.ToInt32(_row["discount"]);

            // Привязка по ValueMember (id)
            comboBoxCategory.SelectedText = _row["category"].ToString();
            comboBoxSupplier.SelectedText = _row["supplier"].ToString();
            comboBoxMaker.SelectedText = _row["maker"].ToString();
            comboBoxUnit.SelectedText = _row["unit"].ToString();

            LoadImage();
        }

        private void LoadImage()
        {
            _imageName = _row["photo"]?.ToString();

            if (!ValidationService.IsEmpty(_imageName))
            {
                string imagePath = Path.Combine(_resFolderPath, _imageName);

                if (File.Exists(imagePath))
                {
                    using (var ms = new MemoryStream(File.ReadAllBytes(imagePath)))
                    {
                        pictureBox1.Image = Image.FromStream(ms);
                    }
                }
                return;
            }

        }

        private void DeleteCurrentExtensionImage()
        {
            try
            {
                if (!string.IsNullOrEmpty(_imageName))
                {
                    string filePath = Path.Combine(_resFolderPath, _imageName);

                    pictureBox1.Image = Properties.Resources.picture;

                    // Освобождаем файл в памяти ресурсов C#
                    GC.Collect();
                    GC.WaitForPendingFinalizers();

                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }

                    _imageName = null;
                }
            }
            catch (Exception ex)
            {
                MessageService.ShowError($"Не удалось удалить изображение с диска: {ex.Message}");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (ValidationForm() == false) return;

            if (_article == null)
            {
                CreateProduct();
            }
            else
            {
                EditProduct();
            }
        }

        private void CreateProduct()
        {
            var sql = "INSERT INTO products VALUES (@article, @name, @unit, @price, @supplier, @maker, @cat, @discount, @count, @desc, @photo)";

            NpgsqlParameter[] parameters =
            {
                new NpgsqlParameter("@article", textBoxArticle.Text),
                new NpgsqlParameter("@name", textBoxName.Text),
                new NpgsqlParameter("@cat", comboBoxCategory.SelectedValue),
                new NpgsqlParameter("@desc", textBoxDescription.Text),
                new NpgsqlParameter("@supplier", comboBoxSupplier.SelectedValue),
                new NpgsqlParameter("@maker", comboBoxMaker.SelectedValue),
                new NpgsqlParameter("@price", Convert.ToDecimal(textBoxPrice.Text)) {NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Numeric},
                new NpgsqlParameter("@discount", Convert.ToInt32(numericUpDownDiscount.Value)),
                new NpgsqlParameter("@unit", comboBoxUnit.SelectedValue),
                new NpgsqlParameter("@count", Convert.ToInt32(numericUpDownCount.Value)),
                new NpgsqlParameter("@photo", (object)_imageName ?? DBNull.Value)
            };

            try
            {
                var result = DatabaseManager.ExecuteNonQuery(sql, parameters);

                if (result == 1)
                {
                    MessageService.ShowInfo("Товар успешно добавлен!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageService.ShowError($"Произошла непредвиденная ошибка: {ex.Message}!");
            }
        }

        private void EditProduct()
        {
            var sql = "UPDATE public.products SET " +
                      "article=@article, " +
                      "name=@name, " +
                      "unit_id=@unit, " +
                      "price=@price, " +
                      "supplier_id=@supplier, " +
                      "maker_id=@maker, " +
                      "category_id=@cat, " +
                      "discount=@discount, " +
                      "count=@count, " +
                      "description=@desc, " +
                      "photo=@photo " +
                      "WHERE article=@oldArticle";

            NpgsqlParameter[] parameters =
            {
                new NpgsqlParameter("@article", textBoxArticle.Text),
                new NpgsqlParameter("@oldArticle", _article),
                new NpgsqlParameter("@name", textBoxName.Text),
                new NpgsqlParameter("@cat", comboBoxCategory.SelectedValue),
                new NpgsqlParameter("@desc", textBoxDescription.Text),
                new NpgsqlParameter("@supplier", comboBoxSupplier.SelectedValue),
                new NpgsqlParameter("@maker", comboBoxMaker.SelectedValue),
                new NpgsqlParameter("@price", Convert.ToDecimal(textBoxPrice.Text)) {NpgsqlDbType = NpgsqlTypes.NpgsqlDbType.Numeric},
                new NpgsqlParameter("@discount", Convert.ToInt32(numericUpDownDiscount.Value)),
                new NpgsqlParameter("@unit", comboBoxUnit.SelectedValue),
                new NpgsqlParameter("@count", Convert.ToInt32(numericUpDownCount.Value)),
                new NpgsqlParameter("@photo", (object)_imageName ?? DBNull.Value)
            };

            try
            {
                var result = DatabaseManager.ExecuteNonQuery(sql, parameters);

                if (result == 1)
                {
                    MessageService.ShowInfo("Товар успешно изменен!");
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (Exception ex)
            {
                MessageService.ShowError($"Произошла непредвиденная ошибка: {ex.Message}!");
            }
        }

        private bool ValidationForm()
        {
            if (ValidationService.IsEmpty(textBoxArticle.Text))
            {
                MessageService.ShowError("Заполните поле 'Артикул'!");
                textBoxArticle.Focus();
                return false;
            }
            if (ValidationService.IsEmpty(textBoxName.Text))
            {
                MessageService.ShowError("Заполните поле 'Название'!");
                textBoxName.Focus();
                return false;
            }
            if (comboBoxCategory.SelectedIndex == -1)
            {
                MessageService.ShowError("Выберите значение в поле 'Категория'!");
                comboBoxCategory.Focus();
                return false;
            }
            if (ValidationService.IsEmpty(textBoxDescription.Text))
            {
                MessageService.ShowError("Заполните поле 'Описание'!");
                textBoxDescription.Focus();
                return false;
            }
            if (comboBoxSupplier.SelectedIndex == -1)
            {
                MessageService.ShowError("Выберите значение в поле 'Поставщик'!");
                comboBoxSupplier.Focus();
                return false;
            }
            if (comboBoxMaker.SelectedIndex == -1)
            {
                MessageService.ShowError("Выберите значение в поле 'Производитель'!");
                comboBoxMaker.Focus();
                return false;
            }
            if (ValidationService.IsEmpty(textBoxPrice.Text))
            {
                MessageService.ShowError("Заполните поле 'Цена'!");
                textBoxPrice.Focus();
                return false;
            }
            if (comboBoxUnit.SelectedIndex == -1)
            {
                MessageService.ShowError("Выберите значение в поле 'Единица измерения'!");
                comboBoxUnit.Focus();
                return false;
            }
            if (ValidationService.IsInvalidArticle(textBoxArticle.Text))
            {
                MessageService.ShowError("Артикул должен состоять из 6 символов: букв или цифр!");
                textBoxArticle.Focus();
                return false;
            }
            if (ValidationService.IsTooLong(textBoxName.Text, 50))
            {
                MessageService.ShowError("Название не может быть длиннее 50 символов!");
                textBoxName.Focus();
                return false;
            }
            if (ValidationService.IsInvalidDecimal(textBoxPrice.Text, out decimal price))
            {
                MessageService.ShowError("Цена должна состоять только из цифр и разделителя целой и дробной части!");
                textBoxPrice.Focus();
                return false;
            }
            if (ValidationService.IsZeroOrLess(price))
            {
                MessageService.ShowError("Цена не может быть равна 0 или менее!");
                textBoxPrice.Focus();
                return false;
            }

            // Проверка уникальности артикула только при создании нового товара
            if (_article == null && ValidationService.IsNotUniqueArticle(textBoxArticle.Text))
            {
                MessageService.ShowError($"Товар с артикулом {textBoxArticle.Text} уже существует!");
                textBoxArticle.Focus();
                return false;
            }

            return true;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Кнопка: Выбрать / Заменить изображение
        private void button3_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Изображения (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        DeleteCurrentExtensionImage();

                        string ext = Path.GetExtension(ofd.FileName);
                        string newImageName = $"{Guid.NewGuid()}{ext}";
                        string targetPath = Path.Combine(_resFolderPath, newImageName);

                        File.Copy(ofd.FileName, targetPath, true);

                        _imageName = newImageName;

                        using (var ms = new MemoryStream(File.ReadAllBytes(targetPath)))
                        {
                            pictureBox1.Image = Image.FromStream(ms);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageService.ShowError($"Ошибка при загрузке картинки: {ex.Message}");
                    }
                }
            }
        }

        // Кнопка: Удалить фото (вернуть заглушку)
        private void button4_Click(object sender, EventArgs e)
        {
            DeleteCurrentExtensionImage();
        }
    }
}