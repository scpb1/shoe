namespace shoeshop
{
    partial class CatalogForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tableLayoutPanelMain = new TableLayoutPanel();
            tableLayoutPanel1 = new TableLayoutPanel();
            pictureBox1 = new PictureBox();
            labelCatalogTitle = new Label();
            label1 = new Label();
            button1 = new Button();
            panel1 = new Panel();
            tableLayoutPanel2 = new TableLayoutPanel();
            textBoxSearch = new TextBox();
            comboBoxFilter = new ComboBox();
            comboBoxSort = new ComboBox();
            tableLayoutPanel3 = new TableLayoutPanel();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            tableLayoutPanelMain.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            tableLayoutPanel2.SuspendLayout();
            tableLayoutPanel3.SuspendLayout();
            SuspendLayout();
            // 
            // tableLayoutPanelMain
            // 
            tableLayoutPanelMain.ColumnCount = 1;
            tableLayoutPanelMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain.Controls.Add(tableLayoutPanel1, 0, 0);
            tableLayoutPanelMain.Controls.Add(panel1, 0, 2);
            tableLayoutPanelMain.Controls.Add(flowLayoutPanel1, 0, 4);
            tableLayoutPanelMain.Dock = DockStyle.Fill;
            tableLayoutPanelMain.Location = new Point(0, 0);
            tableLayoutPanelMain.Margin = new Padding(0);
            tableLayoutPanelMain.Name = "tableLayoutPanelMain";
            tableLayoutPanelMain.RowCount = 5;
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 90F));
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Absolute, 10F));
            tableLayoutPanelMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanelMain.Size = new Size(1204, 561);
            tableLayoutPanelMain.TabIndex = 0;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 3;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66.6666641F));
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel1.Controls.Add(pictureBox1, 0, 0);
            tableLayoutPanel1.Controls.Add(labelCatalogTitle, 1, 0);
            tableLayoutPanel1.Controls.Add(label1, 2, 0);
            tableLayoutPanel1.Controls.Add(button1, 2, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel1.Size = new Size(1204, 70);
            tableLayoutPanel1.TabIndex = 0;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.ErrorImage = Properties.Resources.Icon;
            pictureBox1.Image = Properties.Resources.Icon;
            pictureBox1.Location = new Point(3, 3);
            pictureBox1.Name = "pictureBox1";
            tableLayoutPanel1.SetRowSpan(pictureBox1, 2);
            pictureBox1.Size = new Size(64, 64);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // labelCatalogTitle
            // 
            labelCatalogTitle.Dock = DockStyle.Fill;
            labelCatalogTitle.Font = new Font("Times New Roman", 24F, FontStyle.Regular, GraphicsUnit.Point, 204);
            labelCatalogTitle.Location = new Point(73, 0);
            labelCatalogTitle.Name = "labelCatalogTitle";
            tableLayoutPanel1.SetRowSpan(labelCatalogTitle, 2);
            labelCatalogTitle.Size = new Size(750, 70);
            labelCatalogTitle.TabIndex = 1;
            labelCatalogTitle.Text = "Каталог товаров";
            labelCatalogTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Fill;
            label1.Location = new Point(829, 0);
            label1.Name = "label1";
            label1.Size = new Size(372, 35);
            label1.TabIndex = 2;
            label1.Text = "ФИО пользователя / Гость";
            label1.TextAlign = ContentAlignment.MiddleRight;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Right;
            button1.BackColor = Color.MediumSpringGreen;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Location = new Point(1122, 38);
            button1.Margin = new Padding(3, 3, 7, 3);
            button1.Name = "button1";
            button1.Size = new Size(75, 29);
            button1.TabIndex = 3;
            button1.Text = "Выйти";
            button1.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(tableLayoutPanel2);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(3, 83);
            panel1.Name = "panel1";
            panel1.Size = new Size(1198, 84);
            panel1.TabIndex = 1;
            // 
            // tableLayoutPanel2
            // 
            tableLayoutPanel2.ColumnCount = 4;
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tableLayoutPanel2.Controls.Add(textBoxSearch, 0, 0);
            tableLayoutPanel2.Controls.Add(comboBoxFilter, 3, 0);
            tableLayoutPanel2.Controls.Add(comboBoxSort, 2, 0);
            tableLayoutPanel2.Controls.Add(tableLayoutPanel3, 0, 1);
            tableLayoutPanel2.Dock = DockStyle.Fill;
            tableLayoutPanel2.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            tableLayoutPanel2.Location = new Point(0, 0);
            tableLayoutPanel2.Name = "tableLayoutPanel2";
            tableLayoutPanel2.RowCount = 2;
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
            tableLayoutPanel2.Size = new Size(1196, 82);
            tableLayoutPanel2.TabIndex = 0;
            // 
            // textBoxSearch
            // 
            textBoxSearch.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            tableLayoutPanel2.SetColumnSpan(textBoxSearch, 2);
            textBoxSearch.Location = new Point(7, 6);
            textBoxSearch.Margin = new Padding(7, 0, 7, 0);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Поиск...";
            textBoxSearch.Size = new Size(584, 29);
            textBoxSearch.TabIndex = 0;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // comboBoxFilter
            // 
            comboBoxFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBoxFilter.FormattingEnabled = true;
            comboBoxFilter.Location = new Point(904, 9);
            comboBoxFilter.Margin = new Padding(7, 0, 7, 0);
            comboBoxFilter.Name = "comboBoxFilter";
            comboBoxFilter.Size = new Size(285, 29);
            comboBoxFilter.TabIndex = 2;
            // 
            // comboBoxSort
            // 
            comboBoxSort.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            comboBoxSort.FlatStyle = FlatStyle.System;
            comboBoxSort.Font = new Font("Times New Roman", 14F, FontStyle.Regular, GraphicsUnit.Point, 204);
            comboBoxSort.FormattingEnabled = true;
            comboBoxSort.Location = new Point(605, 6);
            comboBoxSort.Margin = new Padding(7, 0, 7, 0);
            comboBoxSort.Name = "comboBoxSort";
            comboBoxSort.Size = new Size(285, 29);
            comboBoxSort.TabIndex = 1;
            // 
            // tableLayoutPanel3
            // 
            tableLayoutPanel3.ColumnCount = 3;
            tableLayoutPanel2.SetColumnSpan(tableLayoutPanel3, 2);
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.3333321F));
            tableLayoutPanel3.Controls.Add(button2, 0, 0);
            tableLayoutPanel3.Controls.Add(button3, 1, 0);
            tableLayoutPanel3.Controls.Add(button4, 2, 0);
            tableLayoutPanel3.Dock = DockStyle.Fill;
            tableLayoutPanel3.Location = new Point(0, 41);
            tableLayoutPanel3.Margin = new Padding(0);
            tableLayoutPanel3.Name = "tableLayoutPanel3";
            tableLayoutPanel3.RowCount = 1;
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tableLayoutPanel3.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tableLayoutPanel3.Size = new Size(598, 41);
            tableLayoutPanel3.TabIndex = 3;
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button2.BackColor = Color.MediumSpringGreen;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Location = new Point(7, 6);
            button2.Margin = new Padding(7, 0, 7, 0);
            button2.Name = "button2";
            button2.Size = new Size(185, 29);
            button2.TabIndex = 0;
            button2.Text = "Добавить товар";
            button2.UseVisualStyleBackColor = false;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button3.BackColor = Color.MediumSpringGreen;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Location = new Point(206, 6);
            button3.Margin = new Padding(7, 0, 7, 0);
            button3.Name = "button3";
            button3.Size = new Size(185, 29);
            button3.TabIndex = 1;
            button3.Text = "Изменить товар";
            button3.UseVisualStyleBackColor = false;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            button4.BackColor = Color.MediumSpringGreen;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Location = new Point(405, 6);
            button4.Margin = new Padding(7, 0, 7, 0);
            button4.Name = "button4";
            button4.Size = new Size(186, 29);
            button4.TabIndex = 2;
            button4.Text = "Удалить товар";
            button4.UseVisualStyleBackColor = false;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Dock = DockStyle.Fill;
            flowLayoutPanel1.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanel1.Location = new Point(7, 183);
            flowLayoutPanel1.Margin = new Padding(7, 3, 7, 3);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(1190, 375);
            flowLayoutPanel1.TabIndex = 2;
            flowLayoutPanel1.WrapContents = false;
            // 
            // CatalogForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1204, 561);
            Controls.Add(tableLayoutPanelMain);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            MinimumSize = new Size(1210, 600);
            Name = "CatalogForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            WindowState = FormWindowState.Maximized;
            Resize += CatalogForm_Resize;
            tableLayoutPanelMain.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            tableLayoutPanel2.ResumeLayout(false);
            tableLayoutPanel2.PerformLayout();
            tableLayoutPanel3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TableLayoutPanel tableLayoutPanelMain;
        private TableLayoutPanel tableLayoutPanel1;
        private PictureBox pictureBox1;
        private Label labelCatalogTitle;
        private Label label1;
        private Button button1;
        private Panel panel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TextBox textBoxSearch;
        private ComboBox comboBoxSort;
        private ComboBox comboBoxFilter;
        private TableLayoutPanel tableLayoutPanel3;
        private Button button2;
        private Button button3;
        private Button button4;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}
