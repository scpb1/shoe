using System.Data;

namespace shoeshop
{
    public partial class ProductCard : UserControl
    {
        private DataRow _row;
        public ProductCard(DataRow row)
        {
            InitializeComponent();

            _row = row;

            LoadData();
        }

        private void LoadData()
        {
            labelCategoryAndName.Text =
                $"{_row["category"]} | {_row["name"]}";

            labelDescription.Text =
                _row["description"].ToString();

            labelSupplier.Text =
                _row["supplier"].ToString();

            labelMaker.Text =
                _row["maker"].ToString();

            labelUnit.Text =
                _row["unit"].ToString();

            int count =
                Convert.ToInt32(_row["count"]);

            labelCount.Text = count.ToString();

            decimal basePrice =
                Convert.ToDecimal(_row["price"]);

            labelBasePrice.Text =
                $"{basePrice:F2} руб.";

            decimal discount =
                Convert.ToDecimal(_row["discount"]);

            labelDiscount.Text = $"{discount}%";

            if (discount >= 15)
                this.BackColor = ColorTranslator.FromHtml("#2E8B57");

            if (count == 0)
                this.BackColor = Color.LightBlue;

            if (discount == 0)
            {
                labelDiscountPrice.Text = "";
            }
            else
            {
                CalculateDiscount(basePrice, discount);
            }

            LoadImage();

        }

        private void CalculateDiscount(decimal basePrice, decimal discount)
        {

            decimal discountPrice = basePrice - (basePrice * (discount / 100));

            labelDiscountPrice.Text = $"{discountPrice:F2} руб.";

            labelBasePrice.ForeColor = Color.Red;

            labelBasePrice.Font =
                new Font(
                    labelBasePrice.Font,
                    FontStyle.Strikeout);
        }

        private void LoadImage()
        {
            try
            {
                string imagePath =
                    _row["photo"].ToString();

                if (!string.IsNullOrWhiteSpace(imagePath) &&
                    File.Exists(imagePath))
                {
                    using (var ms = new MemoryStream(File.ReadAllBytes(imagePath)))
                    {
                        pictureBoxProductPhoto.Image = Image.FromStream(ms);
                    }
                }
                else
                {
                    pictureBoxProductPhoto.Image =
                    Image.FromFile("Res/picture.png");
                }
            }
            catch (Exception ex)
            {
                pictureBoxProductPhoto.Image =
                    Image.FromFile("Res/picture.png");

                MessageBox.Show(ex.Message);
            }
        }
    }
}