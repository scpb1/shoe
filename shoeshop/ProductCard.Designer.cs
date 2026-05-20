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
            labelCategoryAndName = new Label();
            labelDescriptionTitle = new Label();
            labelUnitTitle = new Label();
            labelMakerTitle = new Label();
            labelSupplierTitle = new Label();
            labelCountTitle = new Label();
            labelPriceTitle = new Label();
            pictureBoxProductPhoto = new PictureBox();
            flowLayoutPanelSupplier = new FlowLayoutPanel();
            flowLayoutPanelCategoryAndName = new FlowLayoutPanel();
            flowLayoutPanelDescription = new FlowLayoutPanel();
            flowLayoutPanelMaker = new FlowLayoutPanel();
            flowLayoutPanelPrice = new FlowLayoutPanel();
            flowLayoutPanelUnit = new FlowLayoutPanel();
            flowLayoutPanelCount = new FlowLayoutPanel();
            labelDescription = new Label();
            labelMaker = new Label();
            labelSupplier = new Label();
            labelDiscountPrice = new Label();
            labelBasePrice = new Label();
            labelUnit = new Label();
            labelCount = new Label();
            panelDiscount = new Panel();
            label1 = new Label();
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
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 245F));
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
            tableLayoutPanel1.Margin = new Padding(4, 4, 4, 4);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 7;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 35F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel1.Size = new Size(1200, 245);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // labelCategoryAndName
            // 
            labelCategoryAndName.Anchor = AnchorStyles.Left;
            labelCategoryAndName.AutoSize = true;
            labelCategoryAndName.Location = new Point(0, 0);
            labelCategoryAndName.Margin = new Padding(0);
            labelCategoryAndName.Name = "labelCategoryAndName";
            labelCategoryAndName.Size = new Size(339, 21);
            labelCategoryAndName.TabIndex = 0;
            labelCategoryAndName.Text = "Категория товара | Наименование товара";
            // 
            // labelDescriptionTitle
            // 
            labelDescriptionTitle.Anchor = AnchorStyles.Left;
            labelDescriptionTitle.AutoSize = true;
            labelDescriptionTitle.Location = new Point(3, 0);
            labelDescriptionTitle.Name = "labelDescriptionTitle";
            labelDescriptionTitle.Size = new Size(151, 21);
            labelDescriptionTitle.TabIndex = 1;
            labelDescriptionTitle.Text = "Описание товара:";
            // 
            // labelUnitTitle
            // 
            labelUnitTitle.Anchor = AnchorStyles.Left;
            labelUnitTitle.AutoSize = true;
            labelUnitTitle.Location = new Point(3, 0);
            labelUnitTitle.Name = "labelUnitTitle";
            labelUnitTitle.Size = new Size(173, 21);
            labelUnitTitle.TabIndex = 2;
            labelUnitTitle.Text = "Единица измерения:";
            // 
            // labelMakerTitle
            // 
            labelMakerTitle.Anchor = AnchorStyles.Left;
            labelMakerTitle.AutoSize = true;
            labelMakerTitle.Location = new Point(3, 0);
            labelMakerTitle.Name = "labelMakerTitle";
            labelMakerTitle.Size = new Size(137, 21);
            labelMakerTitle.TabIndex = 3;
            labelMakerTitle.Text = "Производитель:";
            // 
            // labelSupplierTitle
            // 
            labelSupplierTitle.Anchor = AnchorStyles.Left;
            labelSupplierTitle.AutoSize = true;
            labelSupplierTitle.Location = new Point(3, 0);
            labelSupplierTitle.Name = "labelSupplierTitle";
            labelSupplierTitle.Size = new Size(104, 21);
            labelSupplierTitle.TabIndex = 4;
            labelSupplierTitle.Text = "Поставщик:";
            // 
            // labelCountTitle
            // 
            labelCountTitle.Anchor = AnchorStyles.Left;
            labelCountTitle.AutoSize = true;
            labelCountTitle.Location = new Point(3, 0);
            labelCountTitle.Name = "labelCountTitle";
            labelCountTitle.Size = new Size(190, 21);
            labelCountTitle.TabIndex = 5;
            labelCountTitle.Text = "Количество на складе:";
            // 
            // labelPriceTitle
            // 
            labelPriceTitle.Anchor = AnchorStyles.Left;
            labelPriceTitle.AutoSize = true;
            labelPriceTitle.Location = new Point(3, 0);
            labelPriceTitle.Name = "labelPriceTitle";
            labelPriceTitle.Size = new Size(49, 21);
            labelPriceTitle.TabIndex = 6;
            labelPriceTitle.Text = "Цена";
            // 
            // pictureBoxProductPhoto
            // 
            pictureBoxProductPhoto.Dock = DockStyle.Fill;
            pictureBoxProductPhoto.Location = new Point(3, 3);
            pictureBoxProductPhoto.Name = "pictureBoxProductPhoto";
            tableLayoutPanel1.SetRowSpan(pictureBoxProductPhoto, 7);
            pictureBoxProductPhoto.Size = new Size(239, 239);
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
            flowLayoutPanelSupplier.Location = new Point(248, 112);
            flowLayoutPanelSupplier.Name = "flowLayoutPanelSupplier";
            flowLayoutPanelSupplier.Size = new Size(153, 21);
            flowLayoutPanelSupplier.TabIndex = 8;
            // 
            // flowLayoutPanelCategoryAndName
            // 
            flowLayoutPanelCategoryAndName.Anchor = AnchorStyles.Left;
            flowLayoutPanelCategoryAndName.AutoSize = true;
            flowLayoutPanelCategoryAndName.Controls.Add(labelCategoryAndName);
            flowLayoutPanelCategoryAndName.Location = new Point(248, 7);
            flowLayoutPanelCategoryAndName.Name = "flowLayoutPanelCategoryAndName";
            flowLayoutPanelCategoryAndName.Size = new Size(339, 21);
            flowLayoutPanelCategoryAndName.TabIndex = 9;
            // 
            // flowLayoutPanelDescription
            // 
            flowLayoutPanelDescription.Anchor = AnchorStyles.Left;
            flowLayoutPanelDescription.AutoSize = true;
            flowLayoutPanelDescription.Controls.Add(labelDescriptionTitle);
            flowLayoutPanelDescription.Controls.Add(labelDescription);
            flowLayoutPanelDescription.Location = new Point(248, 42);
            flowLayoutPanelDescription.Name = "flowLayoutPanelDescription";
            flowLayoutPanelDescription.Size = new Size(200, 21);
            flowLayoutPanelDescription.TabIndex = 10;
            // 
            // flowLayoutPanelMaker
            // 
            flowLayoutPanelMaker.Anchor = AnchorStyles.Left;
            flowLayoutPanelMaker.AutoSize = true;
            flowLayoutPanelMaker.Controls.Add(labelMakerTitle);
            flowLayoutPanelMaker.Controls.Add(labelMaker);
            flowLayoutPanelMaker.Location = new Point(248, 77);
            flowLayoutPanelMaker.Name = "flowLayoutPanelMaker";
            flowLayoutPanelMaker.Size = new Size(186, 21);
            flowLayoutPanelMaker.TabIndex = 11;
            // 
            // flowLayoutPanelPrice
            // 
            flowLayoutPanelPrice.Anchor = AnchorStyles.Left;
            flowLayoutPanelPrice.AutoSize = true;
            flowLayoutPanelPrice.Controls.Add(labelPriceTitle);
            flowLayoutPanelPrice.Controls.Add(labelBasePrice);
            flowLayoutPanelPrice.Controls.Add(labelDiscountPrice);
            flowLayoutPanelPrice.Location = new Point(248, 147);
            flowLayoutPanelPrice.Name = "flowLayoutPanelPrice";
            flowLayoutPanelPrice.Size = new Size(183, 21);
            flowLayoutPanelPrice.TabIndex = 12;
            // 
            // flowLayoutPanelUnit
            // 
            flowLayoutPanelUnit.Anchor = AnchorStyles.Left;
            flowLayoutPanelUnit.AutoSize = true;
            flowLayoutPanelUnit.Controls.Add(labelUnitTitle);
            flowLayoutPanelUnit.Controls.Add(labelUnit);
            flowLayoutPanelUnit.Location = new Point(248, 182);
            flowLayoutPanelUnit.Name = "flowLayoutPanelUnit";
            flowLayoutPanelUnit.Size = new Size(222, 21);
            flowLayoutPanelUnit.TabIndex = 13;
            // 
            // flowLayoutPanelCount
            // 
            flowLayoutPanelCount.Anchor = AnchorStyles.Left;
            flowLayoutPanelCount.AutoSize = true;
            flowLayoutPanelCount.Controls.Add(labelCountTitle);
            flowLayoutPanelCount.Controls.Add(labelCount);
            flowLayoutPanelCount.Location = new Point(248, 217);
            flowLayoutPanelCount.Name = "flowLayoutPanelCount";
            flowLayoutPanelCount.Size = new Size(221, 21);
            flowLayoutPanelCount.TabIndex = 14;
            // 
            // labelDescription
            // 
            labelDescription.AutoSize = true;
            labelDescription.Location = new Point(160, 0);
            labelDescription.Name = "labelDescription";
            labelDescription.Size = new Size(37, 21);
            labelDescription.TabIndex = 2;
            labelDescription.Text = "xxx";
            // 
            // labelMaker
            // 
            labelMaker.AutoSize = true;
            labelMaker.Location = new Point(146, 0);
            labelMaker.Name = "labelMaker";
            labelMaker.Size = new Size(37, 21);
            labelMaker.TabIndex = 4;
            labelMaker.Text = "xxx";
            // 
            // labelSupplier
            // 
            labelSupplier.AutoSize = true;
            labelSupplier.Location = new Point(113, 0);
            labelSupplier.Name = "labelSupplier";
            labelSupplier.Size = new Size(37, 21);
            labelSupplier.TabIndex = 5;
            labelSupplier.Text = "xxx";
            // 
            // labelDiscountPrice
            // 
            labelDiscountPrice.AutoSize = true;
            labelDiscountPrice.Location = new Point(122, 0);
            labelDiscountPrice.Name = "labelDiscountPrice";
            labelDiscountPrice.Size = new Size(58, 21);
            labelDiscountPrice.TabIndex = 7;
            labelDiscountPrice.Text = "0 руб.";
            // 
            // labelBasePrice
            // 
            labelBasePrice.AutoSize = true;
            labelBasePrice.Location = new Point(58, 0);
            labelBasePrice.Name = "labelBasePrice";
            labelBasePrice.Size = new Size(58, 21);
            labelBasePrice.TabIndex = 8;
            labelBasePrice.Text = "0 руб.";
            // 
            // labelUnit
            // 
            labelUnit.AutoSize = true;
            labelUnit.Location = new Point(182, 0);
            labelUnit.Name = "labelUnit";
            labelUnit.Size = new Size(37, 21);
            labelUnit.TabIndex = 3;
            labelUnit.Text = "xxx";
            // 
            // labelCount
            // 
            labelCount.AutoSize = true;
            labelCount.Location = new Point(199, 0);
            labelCount.Name = "labelCount";
            labelCount.Size = new Size(19, 21);
            labelCount.TabIndex = 6;
            labelCount.Text = "0";
            // 
            // panelDiscount
            // 
            panelDiscount.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelDiscount.Controls.Add(label1);
            panelDiscount.Dock = DockStyle.Fill;
            panelDiscount.Location = new Point(958, 3);
            panelDiscount.Name = "panelDiscount";
            tableLayoutPanel1.SetRowSpan(panelDiscount, 7);
            panelDiscount.Size = new Size(239, 239);
            panelDiscount.TabIndex = 15;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(239, 239);
            label1.TabIndex = 0;
            label1.Text = "0%";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // ProductCard
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4, 4, 4, 4);
            Name = "ProductCard";
            Size = new Size(1200, 245);
            Load += ProductCard_Load;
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
        private Label label1;
    }
}
