namespace QuanLyBanHang_Admin.UserControls
{
    partial class ProductUserControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle19 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle20 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle21 = new System.Windows.Forms.DataGridViewCellStyle();
            this.tabControl = new MetroFramework.Controls.MetroTabControl();
            this.productTab = new MetroFramework.Controls.MetroTabPage();
            this.productTypeTab = new MetroFramework.Controls.MetroTabPage();
            this.productInfo = new System.Windows.Forms.GroupBox();
            this.txtProductDescription = new System.Windows.Forms.TextBox();
            this.lblProductDescription = new System.Windows.Forms.Label();
            this.txtProductName = new System.Windows.Forms.TextBox();
            this.lblProductName = new System.Windows.Forms.Label();
            this.cbProductType = new System.Windows.Forms.ComboBox();
            this.lblProductType = new System.Windows.Forms.Label();
            this.txtProductId = new System.Windows.Forms.TextBox();
            this.lblProductId = new System.Windows.Forms.Label();
            this.productList = new System.Windows.Forms.GroupBox();
            this.txtSearchProduct = new System.Windows.Forms.TextBox();
            this.lblSearchProduct = new System.Windows.Forms.Label();
            this.dtgProductList = new System.Windows.Forms.DataGridView();
            this.lblProductImage = new System.Windows.Forms.Label();
            this.txtProductImage = new System.Windows.Forms.TextBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txtProductPrice = new System.Windows.Forms.TextBox();
            this.lblProductPrice = new System.Windows.Forms.Label();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.txtProductStock = new System.Windows.Forms.TextBox();
            this.lblProductStock = new System.Windows.Forms.Label();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productTypeIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cImageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.stockDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.priceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cDescriptionDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsProduct = new System.Windows.Forms.BindingSource(this.components);
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.productTypeList = new System.Windows.Forms.GroupBox();
            this.dtgProductTypeList = new System.Windows.Forms.DataGridView();
            this.txtSearchProductType = new System.Windows.Forms.TextBox();
            this.lblSearchProductType = new System.Windows.Forms.Label();
            this.productTypeInfo = new System.Windows.Forms.GroupBox();
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.textBox7 = new System.Windows.Forms.TextBox();
            this.lblProductTypeId = new System.Windows.Forms.Label();
            this.bdsProductType = new System.Windows.Forms.BindingSource(this.components);
            this.idDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productTypeNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.tabControl.SuspendLayout();
            this.productTab.SuspendLayout();
            this.productTypeTab.SuspendLayout();
            this.productInfo.SuspendLayout();
            this.productList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsProduct)).BeginInit();
            this.productTypeList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductTypeList)).BeginInit();
            this.productTypeInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bdsProductType)).BeginInit();
            this.SuspendLayout();
            // 
            // tabControl
            // 
            this.tabControl.Controls.Add(this.productTab);
            this.tabControl.Controls.Add(this.productTypeTab);
            this.tabControl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabControl.Location = new System.Drawing.Point(0, 0);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(1150, 753);
            this.tabControl.TabIndex = 0;
            this.tabControl.UseSelectable = true;
            // 
            // productTab
            // 
            this.productTab.Controls.Add(this.productList);
            this.productTab.Controls.Add(this.productInfo);
            this.productTab.HorizontalScrollbarBarColor = true;
            this.productTab.HorizontalScrollbarHighlightOnWheel = false;
            this.productTab.HorizontalScrollbarSize = 10;
            this.productTab.Location = new System.Drawing.Point(4, 38);
            this.productTab.Name = "productTab";
            this.productTab.Size = new System.Drawing.Size(1142, 711);
            this.productTab.TabIndex = 0;
            this.productTab.Text = "Sản phẩm";
            this.productTab.VerticalScrollbarBarColor = true;
            this.productTab.VerticalScrollbarHighlightOnWheel = false;
            this.productTab.VerticalScrollbarSize = 10;
            // 
            // productTypeTab
            // 
            this.productTypeTab.Controls.Add(this.productTypeList);
            this.productTypeTab.Controls.Add(this.productTypeInfo);
            this.productTypeTab.HorizontalScrollbarBarColor = true;
            this.productTypeTab.HorizontalScrollbarHighlightOnWheel = false;
            this.productTypeTab.HorizontalScrollbarSize = 10;
            this.productTypeTab.Location = new System.Drawing.Point(4, 38);
            this.productTypeTab.Name = "productTypeTab";
            this.productTypeTab.Size = new System.Drawing.Size(1142, 711);
            this.productTypeTab.TabIndex = 1;
            this.productTypeTab.Text = "Loại sản phẩm";
            this.productTypeTab.VerticalScrollbarBarColor = true;
            this.productTypeTab.VerticalScrollbarHighlightOnWheel = false;
            this.productTypeTab.VerticalScrollbarSize = 10;
            // 
            // productInfo
            // 
            this.productInfo.BackColor = System.Drawing.Color.Transparent;
            this.productInfo.Controls.Add(this.btnUpdate);
            this.productInfo.Controls.Add(this.btnInsert);
            this.productInfo.Controls.Add(this.txtProductStock);
            this.productInfo.Controls.Add(this.lblProductStock);
            this.productInfo.Controls.Add(this.lblCurrency);
            this.productInfo.Controls.Add(this.txtProductPrice);
            this.productInfo.Controls.Add(this.lblProductPrice);
            this.productInfo.Controls.Add(this.btnBrowse);
            this.productInfo.Controls.Add(this.txtProductImage);
            this.productInfo.Controls.Add(this.lblProductImage);
            this.productInfo.Controls.Add(this.txtProductDescription);
            this.productInfo.Controls.Add(this.lblProductDescription);
            this.productInfo.Controls.Add(this.txtProductName);
            this.productInfo.Controls.Add(this.lblProductName);
            this.productInfo.Controls.Add(this.cbProductType);
            this.productInfo.Controls.Add(this.lblProductType);
            this.productInfo.Controls.Add(this.txtProductId);
            this.productInfo.Controls.Add(this.lblProductId);
            this.productInfo.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productInfo.Location = new System.Drawing.Point(3, 361);
            this.productInfo.Name = "productInfo";
            this.productInfo.Size = new System.Drawing.Size(1130, 347);
            this.productInfo.TabIndex = 2;
            this.productInfo.TabStop = false;
            this.productInfo.Text = "Thông tin sản phẩm";
            // 
            // txtProductDescription
            // 
            this.txtProductDescription.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductDescription.Location = new System.Drawing.Point(156, 157);
            this.txtProductDescription.Multiline = true;
            this.txtProductDescription.Name = "txtProductDescription";
            this.txtProductDescription.Size = new System.Drawing.Size(410, 125);
            this.txtProductDescription.TabIndex = 5;
            // 
            // lblProductDescription
            // 
            this.lblProductDescription.AutoSize = true;
            this.lblProductDescription.Location = new System.Drawing.Point(6, 160);
            this.lblProductDescription.Name = "lblProductDescription";
            this.lblProductDescription.Size = new System.Drawing.Size(69, 25);
            this.lblProductDescription.TabIndex = 6;
            this.lblProductDescription.Text = "Mô tả:";
            this.lblProductDescription.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtProductName
            // 
            this.txtProductName.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductName.Location = new System.Drawing.Point(156, 120);
            this.txtProductName.Name = "txtProductName";
            this.txtProductName.Size = new System.Drawing.Size(242, 31);
            this.txtProductName.TabIndex = 3;
            // 
            // lblProductName
            // 
            this.lblProductName.AutoSize = true;
            this.lblProductName.Location = new System.Drawing.Point(6, 123);
            this.lblProductName.Name = "lblProductName";
            this.lblProductName.Size = new System.Drawing.Size(138, 25);
            this.lblProductName.TabIndex = 4;
            this.lblProductName.Text = "Tên sản phẩm:";
            this.lblProductName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cbProductType
            // 
            this.cbProductType.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbProductType.FormattingEnabled = true;
            this.cbProductType.Location = new System.Drawing.Point(156, 81);
            this.cbProductType.Name = "cbProductType";
            this.cbProductType.Size = new System.Drawing.Size(242, 33);
            this.cbProductType.TabIndex = 1;
            // 
            // lblProductType
            // 
            this.lblProductType.AutoSize = true;
            this.lblProductType.Location = new System.Drawing.Point(6, 84);
            this.lblProductType.Name = "lblProductType";
            this.lblProductType.Size = new System.Drawing.Size(144, 25);
            this.lblProductType.TabIndex = 2;
            this.lblProductType.Text = "Loại sản phẩm:";
            this.lblProductType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtProductId
            // 
            this.txtProductId.Enabled = false;
            this.txtProductId.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductId.Location = new System.Drawing.Point(156, 42);
            this.txtProductId.Name = "txtProductId";
            this.txtProductId.Size = new System.Drawing.Size(136, 31);
            this.txtProductId.TabIndex = 1;
            // 
            // lblProductId
            // 
            this.lblProductId.AutoSize = true;
            this.lblProductId.Location = new System.Drawing.Point(6, 45);
            this.lblProductId.Name = "lblProductId";
            this.lblProductId.Size = new System.Drawing.Size(135, 25);
            this.lblProductId.TabIndex = 1;
            this.lblProductId.Text = "Mã sản phẩm:";
            this.lblProductId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // productList
            // 
            this.productList.BackColor = System.Drawing.Color.Transparent;
            this.productList.Controls.Add(this.dtgProductList);
            this.productList.Controls.Add(this.txtSearchProduct);
            this.productList.Controls.Add(this.lblSearchProduct);
            this.productList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productList.Location = new System.Drawing.Point(3, 3);
            this.productList.Name = "productList";
            this.productList.Size = new System.Drawing.Size(1136, 352);
            this.productList.TabIndex = 3;
            this.productList.TabStop = false;
            this.productList.Text = "Danh sách sản phẩm";
            // 
            // txtSearchProduct
            // 
            this.txtSearchProduct.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchProduct.Location = new System.Drawing.Point(219, 34);
            this.txtSearchProduct.Name = "txtSearchProduct";
            this.txtSearchProduct.Size = new System.Drawing.Size(290, 31);
            this.txtSearchProduct.TabIndex = 2;
            // 
            // lblSearchProduct
            // 
            this.lblSearchProduct.AutoSize = true;
            this.lblSearchProduct.Location = new System.Drawing.Point(6, 37);
            this.lblSearchProduct.Name = "lblSearchProduct";
            this.lblSearchProduct.Size = new System.Drawing.Size(188, 25);
            this.lblSearchProduct.TabIndex = 3;
            this.lblSearchProduct.Text = "Tìm kiếm sản phẩm:";
            this.lblSearchProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtgProductList
            // 
            this.dtgProductList.AutoGenerateColumns = false;
            this.dtgProductList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle19.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle19.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle19.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle19.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle19.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle19.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle19.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgProductList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle19;
            this.dtgProductList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgProductList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.productNameDataGridViewTextBoxColumn,
            this.productTypeIdDataGridViewTextBoxColumn,
            this.cImageDataGridViewTextBoxColumn,
            this.stockDataGridViewTextBoxColumn,
            this.priceDataGridViewTextBoxColumn,
            this.cDescriptionDataGridViewTextBoxColumn});
            this.dtgProductList.DataSource = this.bdsProduct;
            dataGridViewCellStyle20.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle20.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle20.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle20.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle20.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle20.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle20.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dtgProductList.DefaultCellStyle = dataGridViewCellStyle20;
            this.dtgProductList.Location = new System.Drawing.Point(11, 71);
            this.dtgProductList.Name = "dtgProductList";
            this.dtgProductList.RowHeadersVisible = false;
            this.dtgProductList.RowTemplate.Height = 24;
            this.dtgProductList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgProductList.Size = new System.Drawing.Size(1119, 275);
            this.dtgProductList.TabIndex = 4;
            // 
            // lblProductImage
            // 
            this.lblProductImage.AutoSize = true;
            this.lblProductImage.Location = new System.Drawing.Point(616, 45);
            this.lblProductImage.Name = "lblProductImage";
            this.lblProductImage.Size = new System.Drawing.Size(188, 25);
            this.lblProductImage.TabIndex = 8;
            this.lblProductImage.Text = "Hình ảnh sản phẩm:";
            this.lblProductImage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtProductImage
            // 
            this.txtProductImage.Enabled = false;
            this.txtProductImage.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductImage.Location = new System.Drawing.Point(810, 42);
            this.txtProductImage.Multiline = true;
            this.txtProductImage.Name = "txtProductImage";
            this.txtProductImage.Size = new System.Drawing.Size(216, 75);
            this.txtProductImage.TabIndex = 9;
            // 
            // btnBrowse
            // 
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.Location = new System.Drawing.Point(1032, 42);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(92, 33);
            this.btnBrowse.TabIndex = 10;
            this.btnBrowse.Text = "Chọn...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // txtProductPrice
            // 
            this.txtProductPrice.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductPrice.Location = new System.Drawing.Point(810, 133);
            this.txtProductPrice.Name = "txtProductPrice";
            this.txtProductPrice.Size = new System.Drawing.Size(216, 31);
            this.txtProductPrice.TabIndex = 11;
            // 
            // lblProductPrice
            // 
            this.lblProductPrice.AutoSize = true;
            this.lblProductPrice.Location = new System.Drawing.Point(668, 136);
            this.lblProductPrice.Name = "lblProductPrice";
            this.lblProductPrice.Size = new System.Drawing.Size(136, 25);
            this.lblProductPrice.TabIndex = 12;
            this.lblProductPrice.Text = "Giá sản phẩm:";
            this.lblProductPrice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCurrency
            // 
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrency.Location = new System.Drawing.Point(1031, 139);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(30, 20);
            this.lblCurrency.TabIndex = 13;
            this.lblCurrency.Text = "(đ)";
            // 
            // txtProductStock
            // 
            this.txtProductStock.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtProductStock.Location = new System.Drawing.Point(810, 176);
            this.txtProductStock.Name = "txtProductStock";
            this.txtProductStock.Size = new System.Drawing.Size(216, 31);
            this.txtProductStock.TabIndex = 14;
            // 
            // lblProductStock
            // 
            this.lblProductStock.AutoSize = true;
            this.lblProductStock.Location = new System.Drawing.Point(668, 179);
            this.lblProductStock.Name = "lblProductStock";
            this.lblProductStock.Size = new System.Drawing.Size(135, 25);
            this.lblProductStock.TabIndex = 15;
            this.lblProductStock.Text = "Số lượng tồn:";
            this.lblProductStock.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Mã sản phẩm";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            // 
            // productNameDataGridViewTextBoxColumn
            // 
            this.productNameDataGridViewTextBoxColumn.DataPropertyName = "ProductName";
            this.productNameDataGridViewTextBoxColumn.HeaderText = "Tên sản phẩm";
            this.productNameDataGridViewTextBoxColumn.Name = "productNameDataGridViewTextBoxColumn";
            // 
            // productTypeIdDataGridViewTextBoxColumn
            // 
            this.productTypeIdDataGridViewTextBoxColumn.DataPropertyName = "ProductTypeId";
            this.productTypeIdDataGridViewTextBoxColumn.HeaderText = "Loại sản phẩm";
            this.productTypeIdDataGridViewTextBoxColumn.Name = "productTypeIdDataGridViewTextBoxColumn";
            // 
            // cImageDataGridViewTextBoxColumn
            // 
            this.cImageDataGridViewTextBoxColumn.DataPropertyName = "C_Image";
            this.cImageDataGridViewTextBoxColumn.HeaderText = "Tên hình ảnh";
            this.cImageDataGridViewTextBoxColumn.Name = "cImageDataGridViewTextBoxColumn";
            // 
            // stockDataGridViewTextBoxColumn
            // 
            this.stockDataGridViewTextBoxColumn.DataPropertyName = "Stock";
            this.stockDataGridViewTextBoxColumn.HeaderText = "Số lượng tồn";
            this.stockDataGridViewTextBoxColumn.Name = "stockDataGridViewTextBoxColumn";
            // 
            // priceDataGridViewTextBoxColumn
            // 
            this.priceDataGridViewTextBoxColumn.DataPropertyName = "Price";
            this.priceDataGridViewTextBoxColumn.HeaderText = "Giá";
            this.priceDataGridViewTextBoxColumn.Name = "priceDataGridViewTextBoxColumn";
            // 
            // cDescriptionDataGridViewTextBoxColumn
            // 
            this.cDescriptionDataGridViewTextBoxColumn.DataPropertyName = "C_Description";
            this.cDescriptionDataGridViewTextBoxColumn.HeaderText = "Mô tả";
            this.cDescriptionDataGridViewTextBoxColumn.Name = "cDescriptionDataGridViewTextBoxColumn";
            // 
            // bdsProduct
            // 
            this.bdsProduct.DataSource = typeof(Repository.Models.Product);
            // 
            // btnInsert
            // 
            this.btnInsert.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsert.Location = new System.Drawing.Point(461, 297);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(127, 33);
            this.btnInsert.TabIndex = 16;
            this.btnInsert.Text = "Thêm mới";
            this.btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(594, 297);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(127, 33);
            this.btnUpdate.TabIndex = 17;
            this.btnUpdate.Text = "Sửa đổi";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // productTypeList
            // 
            this.productTypeList.BackColor = System.Drawing.Color.Transparent;
            this.productTypeList.Controls.Add(this.dtgProductTypeList);
            this.productTypeList.Controls.Add(this.txtSearchProductType);
            this.productTypeList.Controls.Add(this.lblSearchProductType);
            this.productTypeList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productTypeList.Location = new System.Drawing.Point(424, 3);
            this.productTypeList.Name = "productTypeList";
            this.productTypeList.Size = new System.Drawing.Size(715, 562);
            this.productTypeList.TabIndex = 5;
            this.productTypeList.TabStop = false;
            this.productTypeList.Text = "Danh sách loại sản phẩm";
            // 
            // dtgProductTypeList
            // 
            this.dtgProductTypeList.AutoGenerateColumns = false;
            this.dtgProductTypeList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle21.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle21.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle21.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle21.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle21.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle21.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle21.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgProductTypeList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle21;
            this.dtgProductTypeList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgProductTypeList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn1,
            this.productTypeNameDataGridViewTextBoxColumn});
            this.dtgProductTypeList.DataSource = this.bdsProductType;
            this.dtgProductTypeList.Location = new System.Drawing.Point(6, 72);
            this.dtgProductTypeList.Name = "dtgProductTypeList";
            this.dtgProductTypeList.RowHeadersVisible = false;
            this.dtgProductTypeList.RowTemplate.Height = 24;
            this.dtgProductTypeList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgProductTypeList.Size = new System.Drawing.Size(703, 484);
            this.dtgProductTypeList.TabIndex = 4;
            // 
            // txtSearchProductType
            // 
            this.txtSearchProductType.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchProductType.Location = new System.Drawing.Point(250, 35);
            this.txtSearchProductType.Name = "txtSearchProductType";
            this.txtSearchProductType.Size = new System.Drawing.Size(290, 31);
            this.txtSearchProductType.TabIndex = 2;
            // 
            // lblSearchProductType
            // 
            this.lblSearchProductType.AutoSize = true;
            this.lblSearchProductType.Location = new System.Drawing.Point(6, 37);
            this.lblSearchProductType.Name = "lblSearchProductType";
            this.lblSearchProductType.Size = new System.Drawing.Size(225, 25);
            this.lblSearchProductType.TabIndex = 3;
            this.lblSearchProductType.Text = "Tìm kiếm loại sản phẩm:";
            this.lblSearchProductType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // productTypeInfo
            // 
            this.productTypeInfo.BackColor = System.Drawing.Color.Transparent;
            this.productTypeInfo.Controls.Add(this.button1);
            this.productTypeInfo.Controls.Add(this.button2);
            this.productTypeInfo.Controls.Add(this.textBox6);
            this.productTypeInfo.Controls.Add(this.label7);
            this.productTypeInfo.Controls.Add(this.textBox7);
            this.productTypeInfo.Controls.Add(this.lblProductTypeId);
            this.productTypeInfo.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productTypeInfo.Location = new System.Drawing.Point(3, 3);
            this.productTypeInfo.Name = "productTypeInfo";
            this.productTypeInfo.Size = new System.Drawing.Size(415, 194);
            this.productTypeInfo.TabIndex = 4;
            this.productTypeInfo.TabStop = false;
            this.productTypeInfo.Text = "Thông tin loại sản phẩm";
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(213, 137);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(127, 33);
            this.button1.TabIndex = 17;
            this.button1.Text = "Sửa đổi";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // button2
            // 
            this.button2.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button2.Location = new System.Drawing.Point(80, 137);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(127, 33);
            this.button2.TabIndex = 16;
            this.button2.Text = "Thêm mới";
            this.button2.UseVisualStyleBackColor = true;
            // 
            // textBox6
            // 
            this.textBox6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox6.Location = new System.Drawing.Point(195, 88);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(214, 31);
            this.textBox6.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(6, 91);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(175, 25);
            this.label7.TabIndex = 4;
            this.label7.Text = "Tên loại sản phẩm:";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // textBox7
            // 
            this.textBox7.Enabled = false;
            this.textBox7.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox7.Location = new System.Drawing.Point(195, 42);
            this.textBox7.Name = "textBox7";
            this.textBox7.Size = new System.Drawing.Size(136, 31);
            this.textBox7.TabIndex = 1;
            // 
            // lblProductTypeId
            // 
            this.lblProductTypeId.AutoSize = true;
            this.lblProductTypeId.Location = new System.Drawing.Point(6, 45);
            this.lblProductTypeId.Name = "lblProductTypeId";
            this.lblProductTypeId.Size = new System.Drawing.Size(172, 25);
            this.lblProductTypeId.TabIndex = 1;
            this.lblProductTypeId.Text = "Mã loại sản phẩm:";
            this.lblProductTypeId.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bdsProductType
            // 
            this.bdsProductType.DataSource = typeof(Repository.Models.ProductType);
            // 
            // idDataGridViewTextBoxColumn1
            // 
            this.idDataGridViewTextBoxColumn1.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn1.HeaderText = "Mã loại sản phẩm";
            this.idDataGridViewTextBoxColumn1.Name = "idDataGridViewTextBoxColumn1";
            // 
            // productTypeNameDataGridViewTextBoxColumn
            // 
            this.productTypeNameDataGridViewTextBoxColumn.DataPropertyName = "ProductTypeName";
            this.productTypeNameDataGridViewTextBoxColumn.HeaderText = "Tên loại sản phẩm";
            this.productTypeNameDataGridViewTextBoxColumn.Name = "productTypeNameDataGridViewTextBoxColumn";
            // 
            // ProductUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.tabControl);
            this.Name = "ProductUserControl";
            this.Size = new System.Drawing.Size(1150, 753);
            this.Load += new System.EventHandler(this.ProductUserControl_Load);
            this.tabControl.ResumeLayout(false);
            this.productTab.ResumeLayout(false);
            this.productTypeTab.ResumeLayout(false);
            this.productInfo.ResumeLayout(false);
            this.productInfo.PerformLayout();
            this.productList.ResumeLayout(false);
            this.productList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsProduct)).EndInit();
            this.productTypeList.ResumeLayout(false);
            this.productTypeList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductTypeList)).EndInit();
            this.productTypeInfo.ResumeLayout(false);
            this.productTypeInfo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.bdsProductType)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private MetroFramework.Controls.MetroTabControl tabControl;
        private MetroFramework.Controls.MetroTabPage productTab;
        private System.Windows.Forms.GroupBox productInfo;
        private System.Windows.Forms.TextBox txtProductDescription;
        private System.Windows.Forms.Label lblProductDescription;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.ComboBox cbProductType;
        private System.Windows.Forms.Label lblProductType;
        private System.Windows.Forms.TextBox txtProductId;
        private System.Windows.Forms.Label lblProductId;
        private MetroFramework.Controls.MetroTabPage productTypeTab;
        private System.Windows.Forms.GroupBox productList;
        private System.Windows.Forms.TextBox txtSearchProduct;
        private System.Windows.Forms.Label lblSearchProduct;
        private System.Windows.Forms.DataGridView dtgProductList;
        private System.Windows.Forms.BindingSource bdsProduct;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn productNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn productTypeIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cImageDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn stockDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn priceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cDescriptionDataGridViewTextBoxColumn;
        private System.Windows.Forms.Label lblProductImage;
        private System.Windows.Forms.TextBox txtProductStock;
        private System.Windows.Forms.Label lblProductStock;
        private System.Windows.Forms.Label lblCurrency;
        private System.Windows.Forms.TextBox txtProductPrice;
        private System.Windows.Forms.Label lblProductPrice;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtProductImage;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.GroupBox productTypeList;
        private System.Windows.Forms.DataGridView dtgProductTypeList;
        private System.Windows.Forms.TextBox txtSearchProductType;
        private System.Windows.Forms.Label lblSearchProductType;
        private System.Windows.Forms.GroupBox productTypeInfo;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.TextBox textBox7;
        private System.Windows.Forms.Label lblProductTypeId;
        private System.Windows.Forms.BindingSource bdsProductType;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn productTypeNameDataGridViewTextBoxColumn;
    }
}
