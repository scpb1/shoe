namespace shoeshop
{
    partial class ProductCard
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanel1 = new TableLayoutPanel();
            pictureBoxProductPhoto = new PictureBox();
            flowLayoutPanelSupplier = new FlowLayoutPanel();
            labelSupplierTitle = new Label();
            labelSupplier = new Label();
            flowLayoutPanelCategoryAndName = new FlowLayoutPanel();
            labelCategoryAndName = new Label();
            flowLayoutPanelDescription = new FlowLayoutPanel();
            labelDescriptionTitle = new Label();
            labelDescription = new Label();
            flowLayoutPanelMaker = new FlowLayoutPanel();
            labelMakerTitle = new Label();
            labelMaker = new Label();
            flowLayoutPanelPrice = new FlowLayoutPanel();
            labelPriceTitle = new Label();
            labelBasePrice = new Label();
            labelDiscountPrice = new Label();
            flowLayoutPanelUnit = new FlowLayoutPanel();
            labelUnitTitle = new Label();
            labelUnit = new Label();
            flowLayoutPanelCount = new FlowLayoutPanel();
            labelCountTitle = new Label();
            labelCount = new Label();
            panelDiscount = new Panel();
            labelDiscount = new Label();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProductPhoto).BeginInit();
            flowLayoutPanelSupplier.SuspendLayout();
            flowLayoutPanelCategoryAndName.SuspendLayout();
            flowLayoutPanelDescription.SuspendLayout();
            flowLayoutPanelMaker.SuspendLayout();
            flowLayoutPanelPrice.SuspendLayout();
            flowLayoutPanelUnit.SuspendLayout();
            flowLayoutPanelCount.SuspendLayout();
            panelDiscount.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 140F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.Controls.Add(pictureBoxProductPhoto, 0, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanelSupplier, 1, 3);
            tableLayoutPanel1.Controls.Add(flowLayoutPanelCategoryAndName, 1, 0);
            tableLayoutPanel1.Controls.Add(flowLayoutPanelDescription, 1, 1);
            tableLayoutPanel1.Controls.Add(flowLayoutPanelMaker, 1, 2);
            tableLayoutPanel1.Controls.Add(flowLayoutPanelPrice, 1, 4);
            tableLayoutPanel1.Controls.Add(flowLayoutPanelUnit, 1, 5);
            tableLayoutPanel1.Controls.Add(flowLayoutPanelCount, 1, 6);
            tableLayoutPanel1.Controls.Add(panelDiscount, 2, 0);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1200, 145);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // pictureBoxProductPhoto
            // 
            pictureBoxProductPhoto.Dock = DockStyle.Fill;
            pictureBoxProductPhoto.Location = new Point(3, 3);
            pictureBoxProductPhoto.Name = "pictureBoxProductPhoto";
            tableLayoutPanel1.SetRowSpan(pictureBoxProductPhoto, 7);
            pictureBoxProductPhoto.Size = new Size(134, 139);
            pictureBoxProductPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxProductPhoto.TabIndex = 7;
            pictureBoxProductPhoto.TabStop = false;
            // 
            // flowLayoutPanelSupplier
            // 
            flowLayoutPanelSupplier.Anchor = AnchorStyles.Left;
            flowLayoutPanelSupplier.AutoSize = true;
            flowLayoutPanelSupplier.Controls.Add(labelSupplierTitle);
            flowLayoutPanelSupplier.Controls.Add(labelSupplier);
            flowLayoutPanelSupplier.Location = new Point(143, 63);
            flowLayoutPanelSupplier.Name = "flowLayoutPanelSupplier";
            flowLayoutPanelSupplier.Size = new Size(106, 14);
            flowLayoutPanelSupplier.TabIndex = 8;
            // 
            // labelSupplierTitle
            // 
            labelSupplierTitle.Anchor = AnchorStyles.Left;
            labelSupplierTitle.AutoSize = true;
            labelSupplierTitle.Font = new Font("Times New Roman", 9.75F);
            labelSupplierTitle.Location = new Point(3, 0);
            labelSupplierTitle.Name = "labelSupplierTitle";
            labelSupplierTitle.Size = new Size(72, 15);
            labelSupplierTitle.TabIndex = 4;
            labelSupplierTitle.Text = "Поставщик:";
            // 
            // labelSupplier
            // 
            labelSupplier.AutoSize = true;
            labelSupplier.Font = new Font("Times New Roman", 9.75F);
            labelSupplier.Location = new Point(81, 0);
            labelSupplier.Name = "labelSupplier";
            labelSupplier.Size = new Size(22, 15);
            labelSupplier.TabIndex = 5;
            labelSupplier.Text = "xxx";
            // 
            // flowLayoutPanelCategoryAndName
            // 
            flowLayoutPanelCategoryAndName.Anchor = AnchorStyles.Left;
            flowLayoutPanelCategoryAndName.AutoSize = true;
            flowLayoutPanelCategoryAndName.Controls.Add(labelCategoryAndName);
            flowLayoutPanelCategoryAndName.Location = new Point(143, 3);
            flowLayoutPanelCategoryAndName.Name = "flowLayoutPanelCategoryAndName";
            flowLayoutPanelCategoryAndName.Size = new Size(243, 14);
            flowLayoutPanelCategoryAndName.TabIndex = 9;
            // 
            // labelCategoryAndName
            // 
            labelCategoryAndName.Anchor = AnchorStyles.Left;
            labelCategoryAndName.AutoSize = true;
            labelCategoryAndName.Font = new Font("Times New Roman", 9.75F, FontStyle.Bold);
            labelCategoryAndName.Location = new Point(5, 0);
            labelCategoryAndName.Margin = new Padding(5, 0, 0, 0);
            labelCategoryAndName.Name = "labelCategoryAndName";
            labelCategoryAndName.Size = new Size(238, 15);
            labelCategoryAndName.TabIndex = 0;
            labelCategoryAndName.Text = "Категория товара | Наименование товара";
            // 
            // flowLayoutPanelDescription
            // 
            flowLayoutPanelDescription.Anchor = AnchorStyles.Left;
            flowLayoutPanelDescription.AutoSize = true;
            flowLayoutPanelDescription.Controls.Add(labelDescriptionTitle);
            flowLayoutPanelDescription.Controls.Add(labelDescription);
            flowLayoutPanelDescription.Location = new Point(143, 23);
            flowLayoutPanelDescription.Name = "flowLayoutPanelDescription";
            flowLayoutPanelDescription.Size = new Size(139, 14);
            flowLayoutPanelDescription.TabIndex = 10;
            // 
            // labelDescriptionTitle
            // 
            labelDescriptionTitle.Anchor = AnchorStyles.Left;
            labelDescriptionTitle.AutoSize = true;
            labelDescriptionTitle.Font = new Font("Times New Roman", 9.75F);
            labelDescriptionTitle.Location = new Point(3, 0);
            labelDescriptionTitle.Name = "labelDescriptionTitle";
            labelDescriptionTitle.Size = new Size(105, 15);
            labelDescriptionTitle.TabIndex = 1;
            labelDescriptionTitle.Text = "Описание товара:";
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Font = new Font("Times New Roman", 9.75F);
            labelDescription.Location = new Point(114, 0);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(22, 15);
            labelDescription.TabIndex = 2;
            labelDescription.Text = "xxx";
            // 
            // flowLayoutPanelMaker
            // 
            flowLayoutPanelMaker.Anchor = AnchorStyles.Left;
            flowLayoutPanelMaker.AutoSize = true;
            flowLayoutPanelMaker.Controls.Add(labelMakerTitle);
            flowLayoutPanelMaker.Controls.Add(labelMaker);
            flowLayoutPanelMaker.Location = new Point(143, 43);
            flowLayoutPanelMaker.Name = "flowLayoutPanelMaker";
            flowLayoutPanelMaker.Size = new Size(128, 14);
            flowLayoutPanelMaker.TabIndex = 11;
            // 
            // labelMakerTitle
            // 
            labelMakerTitle.Anchor = AnchorStyles.Left;
            labelMakerTitle.AutoSize = true;
            labelMakerTitle.Font = new Font("Times New Roman", 9.75F);
            labelMakerTitle.Location = new Point(3, 0);
            labelMakerTitle.Name = "labelMakerTitle";
            labelMakerTitle.Size = new Size(94, 15);
            labelMakerTitle.TabIndex = 3;
            labelMakerTitle.Text = "Производитель:";
            // 
            // labelMaker
            // 
            labelMaker.AutoSize = true;
            labelMaker.Font = new Font("Times New Roman", 9.75F);
            labelMaker.Location = new Point(103, 0);
            labelMaker.Name = "labelMaker";
            labelMaker.Size = new Size(22, 15);
            labelMaker.TabIndex = 4;
            labelMaker.Text = "xxx";
            // 
            // flowLayoutPanelPrice
            // 
            flowLayoutPanelPrice.Anchor = AnchorStyles.Left;
            flowLayoutPanelPrice.AutoSize = true;
            flowLayoutPanelPrice.Controls.Add(labelPriceTitle);
            flowLayoutPanelPrice.Controls.Add(labelBasePrice);
            flowLayoutPanelPrice.Controls.Add(labelDiscountPrice);
            flowLayoutPanelPrice.Location = new Point(143, 83);
            flowLayoutPanelPrice.Name = "flowLayoutPanelPrice";
            flowLayoutPanelPrice.Size = new Size(133, 14);
            flowLayoutPanelPrice.TabIndex = 12;
            // 
            // labelPriceTitle
            // 
            labelPriceTitle.Anchor = AnchorStyles.Left;
            labelPriceTitle.AutoSize = true;
            labelPriceTitle.Font = new Font("Times New Roman", 9.75F);
            labelPriceTitle.Location = new Point(3, 0);
            labelPriceTitle.Name = "labelPriceTitle";
            labelPriceTitle.Size = new Size(35, 15);
            labelPriceTitle.TabIndex = 6;
            labelPriceTitle.Text = "Цена";
            // 
            // labelBasePrice
            // 
            labelBasePrice.AutoSize = true;
            labelBasePrice.Font = new Font("Times New Roman", 9.75F);
            labelBasePrice.Location = new Point(44, 0);
            labelBasePrice.Name = "labelBasePrice";
            labelBasePrice.Size = new Size(40, 15);
            labelBasePrice.TabIndex = 8;
            labelBasePrice.Text = "0 руб.";
            // 
            // labelDiscountPrice
            // 
            labelDiscountPrice.AutoSize = true;
            labelDiscountPrice.Font = new Font("Times New Roman", 9.75F);
            labelDiscountPrice.Location = new Point(90, 0);
            labelDiscountPrice.Name = "labelDiscountPrice";
            labelDiscountPrice.Size = new Size(40, 15);
            labelDiscountPrice.TabIndex = 7;
            labelDiscountPrice.Text = "0 руб.";
            // 
            // flowLayoutPanelUnit
            // 
            flowLayoutPanelUnit.Anchor = AnchorStyles.Left;
            flowLayoutPanelUnit.AutoSize = true;
            flowLayoutPanelUnit.Controls.Add(labelUnitTitle);
            flowLayoutPanelUnit.Controls.Add(labelUnit);
            flowLayoutPanelUnit.Location = new Point(143, 103);
            flowLayoutPanelUnit.Name = "flowLayoutPanelUnit";
            flowLayoutPanelUnit.Size = new Size(154, 14);
            flowLayoutPanelUnit.TabIndex = 13;
            // 
            // labelUnitTitle
            // 
            labelUnitTitle.Anchor = AnchorStyles.Left;
            labelUnitTitle.AutoSize = true;
            labelUnitTitle.Font = new Font("Times New Roman", 9.75F);
            labelUnitTitle.Location = new Point(3, 0);
            labelUnitTitle.Name = "labelUnitTitle";
            labelUnitTitle.Size = new Size(120, 15);
            labelUnitTitle.TabIndex = 2;
            labelUnitTitle.Text = "Единица измерения:";
            // 
            // labelUnit
            // 
            labelUnit.AutoSize = true;
            labelUnit.Font = new Font("Times New Roman", 9.75F);
            labelUnit.Location = new Point(129, 0);
            labelUnit.Name = "labelUnit";
            labelUnit.Size = new Size(22, 15);
            labelUnit.TabIndex = 3;
            labelUnit.Text = "xxx";
            // 
            // flowLayoutPanelCount
            // 
            flowLayoutPanelCount.Anchor = AnchorStyles.Left;
            flowLayoutPanelCount.AutoSize = true;
            flowLayoutPanelCount.Controls.Add(labelCountTitle);
            flowLayoutPanelCount.Controls.Add(labelCount);
            flowLayoutPanelCount.Location = new Point(143, 125);
            flowLayoutPanelCount.Name = "flowLayoutPanelCount";
            flowLayoutPanelCount.Size = new Size(154, 15);
            flowLayoutPanelCount.TabIndex = 14;
            // 
            // labelCountTitle
            // 
            labelCountTitle.Anchor = AnchorStyles.Left;
            labelCountTitle.AutoSize = true;
            labelCountTitle.Font = new Font("Times New Roman", 9.75F);
            labelCountTitle.Location = new Point(3, 0);
            labelCountTitle.Name = "labelCountTitle";
            labelCountTitle.Size = new Size(129, 15);
            labelCountTitle.TabIndex = 5;
            labelCountTitle.Text = "Количество на складе:";
            // 
            // labelCount
            // 
            labelCount.AutoSize = true;
            labelCount.Font = new Font("Times New Roman", 9.75F);
            labelCount.Location = new Point(138, 0);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(13, 15);
            labelCount.TabIndex = 6;
            labelCount.Text = "0";
            // 
            // panelDiscount
            // 
            panelDiscount.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelDiscount.Controls.Add(labelDiscount);
            panelDiscount.Dock = DockStyle.Fill;
            panelDiscount.Location = new Point(1133, 3);
            panelDiscount.Name = "panelDiscount";
            tableLayoutPanel1.SetRowSpan(panelDiscount, 7);
            panelDiscount.Size = new Size(64, 139);
            panelDiscount.TabIndex = 15;
            // 
            // labelDiscount
            // 
            labelDiscount.Dock = DockStyle.Fill;
            labelDiscount.Font = new Font("Times New Roman", 9.75F);
            labelDiscount.Location = new Point(0, 0);
            labelDiscount.Name = "labelDiscount";
            labelDiscount.Size = new Size(64, 139);
            labelDiscount.TabIndex = 0;
            labelDiscount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ProductCard
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Chartreuse;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "ProductCard";
            Size = new Size(1200, 145);
            tableLayoutPanel1.ResumeLayout(false);
            tableLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxProductPhoto).EndInit();
            flowLayoutPanelSupplier.ResumeLayout(false);
            flowLayoutPanelSupplier.PerformLayout();
            flowLayoutPanelCategoryAndName.ResumeLayout(false);
            flowLayoutPanelCategoryAndName.PerformLayout();
            flowLayoutPanelDescription.ResumeLayout(false);
            flowLayoutPanelDescription.PerformLayout();
            flowLayoutPanelMaker.ResumeLayout(false);
            flowLayoutPanelMaker.PerformLayout();
            flowLayoutPanelPrice.ResumeLayout(false);
            flowLayoutPanelPrice.PerformLayout();
            flowLayoutPanelUnit.ResumeLayout(false);
            flowLayoutPanelUnit.PerformLayout();
            flowLayoutPanelCount.ResumeLayout(false);
            flowLayoutPanelCount.PerformLayout();
            panelDiscount.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanel1;
        private Label labelPriceTitle;
        private Label labelCountTitle;
        private Label labelSupplierTitle;
        private Label labelMakerTitle;
        private Label labelUnitTitle;
        private Label labelDescriptionTitle;
        private Label labelCategoryAndName;
        private PictureBox pictureBoxProductPhoto;
        private FlowLayoutPanel flowLayoutPanelSupplier;
        private FlowLayoutPanel flowLayoutPanelCategoryAndName;
        private FlowLayoutPanel flowLayoutPanelDescription;
        private FlowLayoutPanel flowLayoutPanelMaker;
        private FlowLayoutPanel flowLayoutPanelPrice;
        private FlowLayoutPanel flowLayoutPanelUnit;
        private FlowLayoutPanel flowLayoutPanelCount;
        private Label labelDescription;
        private Label labelSupplier;
        private Label labelMaker;
        private Label labelBasePrice;
        private Label labelDiscountPrice;
        private Label labelUnit;
        private Label labelCount;
        private Panel panelDiscount;
        private Label labelDiscount;
    }
}
