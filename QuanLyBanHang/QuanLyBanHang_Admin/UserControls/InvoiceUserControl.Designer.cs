namespace QuanLyBanHang_Admin.UserControls
{
    partial class InvoiceUserControl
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
            this.invoiceList = new System.Windows.Forms.GroupBox();
            this.dtgInvoiceList = new System.Windows.Forms.DataGridView();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.CustomerName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cAddressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsInvoice = new System.Windows.Forms.BindingSource(this.components);
            this.txtSearchInvoice = new System.Windows.Forms.TextBox();
            this.lblSearchInvoice = new System.Windows.Forms.Label();
            this.invoiceDetailInfo = new System.Windows.Forms.GroupBox();
            this.invoiceDetailComboList = new System.Windows.Forms.GroupBox();
            this.dtgInvoiceDetailCombo = new System.Windows.Forms.DataGridView();
            this.invoiceIdDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.comboIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ComboName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitPriceDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsInvoiceDetailCombo = new System.Windows.Forms.BindingSource(this.components);
            this.invoiceDetailProductList = new System.Windows.Forms.GroupBox();
            this.dtgInvoiceDetailProduct = new System.Windows.Forms.DataGridView();
            this.invoiceIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsInvoiceDetailProduct = new System.Windows.Forms.BindingSource(this.components);
            this.invoiceList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoice)).BeginInit();
            this.invoiceDetailInfo.SuspendLayout();
            this.invoiceDetailComboList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceDetailCombo)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoiceDetailCombo)).BeginInit();
            this.invoiceDetailProductList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceDetailProduct)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoiceDetailProduct)).BeginInit();
            this.SuspendLayout();
            // 
            // invoiceList
            // 
            this.invoiceList.BackColor = System.Drawing.Color.Transparent;
            this.invoiceList.Controls.Add(this.dtgInvoiceList);
            this.invoiceList.Controls.Add(this.txtSearchInvoice);
            this.invoiceList.Controls.Add(this.lblSearchInvoice);
            this.invoiceList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceList.Location = new System.Drawing.Point(3, 12);
            this.invoiceList.Name = "invoiceList";
            this.invoiceList.Size = new System.Drawing.Size(1144, 352);
            this.invoiceList.TabIndex = 4;
            this.invoiceList.TabStop = false;
            this.invoiceList.Text = "Danh sách hóa đơn";
            // 
            // dtgInvoiceList
            // 
            this.dtgInvoiceList.AllowUserToAddRows = false;
            this.dtgInvoiceList.AllowUserToDeleteRows = false;
            this.dtgInvoiceList.AutoGenerateColumns = false;
            this.dtgInvoiceList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgInvoiceList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgInvoiceList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.customerIdDataGridViewTextBoxColumn,
            this.CustomerName,
            this.cAddressDataGridViewTextBoxColumn,
            this.cDateDataGridViewTextBoxColumn,
            this.totalDataGridViewTextBoxColumn});
            this.dtgInvoiceList.DataSource = this.bdsInvoice;
            this.dtgInvoiceList.Location = new System.Drawing.Point(11, 71);
            this.dtgInvoiceList.Name = "dtgInvoiceList";
            this.dtgInvoiceList.RowHeadersVisible = false;
            this.dtgInvoiceList.RowTemplate.Height = 24;
            this.dtgInvoiceList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgInvoiceList.Size = new System.Drawing.Size(1127, 275);
            this.dtgInvoiceList.TabIndex = 4;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Mã hóa đơn";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            // 
            // customerIdDataGridViewTextBoxColumn
            // 
            this.customerIdDataGridViewTextBoxColumn.DataPropertyName = "CustomerId";
            this.customerIdDataGridViewTextBoxColumn.HeaderText = "Mã KH";
            this.customerIdDataGridViewTextBoxColumn.Name = "customerIdDataGridViewTextBoxColumn";
            // 
            // CustomerName
            // 
            this.CustomerName.HeaderText = "Họ và tên KH";
            this.CustomerName.Name = "CustomerName";
            // 
            // cAddressDataGridViewTextBoxColumn
            // 
            this.cAddressDataGridViewTextBoxColumn.DataPropertyName = "C_Address";
            this.cAddressDataGridViewTextBoxColumn.HeaderText = "Địa chỉ KH";
            this.cAddressDataGridViewTextBoxColumn.Name = "cAddressDataGridViewTextBoxColumn";
            // 
            // cDateDataGridViewTextBoxColumn
            // 
            this.cDateDataGridViewTextBoxColumn.DataPropertyName = "C_Date";
            this.cDateDataGridViewTextBoxColumn.HeaderText = "Ngày lập HĐ";
            this.cDateDataGridViewTextBoxColumn.Name = "cDateDataGridViewTextBoxColumn";
            // 
            // totalDataGridViewTextBoxColumn
            // 
            this.totalDataGridViewTextBoxColumn.DataPropertyName = "Total";
            this.totalDataGridViewTextBoxColumn.HeaderText = "Tổng tiền";
            this.totalDataGridViewTextBoxColumn.Name = "totalDataGridViewTextBoxColumn";
            // 
            // bdsInvoice
            // 
            this.bdsInvoice.DataSource = typeof(Repository.Models.Invoice);
            // 
            // txtSearchInvoice
            // 
            this.txtSearchInvoice.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchInvoice.Location = new System.Drawing.Point(189, 34);
            this.txtSearchInvoice.Name = "txtSearchInvoice";
            this.txtSearchInvoice.Size = new System.Drawing.Size(290, 31);
            this.txtSearchInvoice.TabIndex = 2;
            // 
            // lblSearchInvoice
            // 
            this.lblSearchInvoice.AutoSize = true;
            this.lblSearchInvoice.Location = new System.Drawing.Point(6, 37);
            this.lblSearchInvoice.Name = "lblSearchInvoice";
            this.lblSearchInvoice.Size = new System.Drawing.Size(177, 25);
            this.lblSearchInvoice.TabIndex = 3;
            this.lblSearchInvoice.Text = "Tìm kiếm hóa đơn:";
            this.lblSearchInvoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // invoiceDetailInfo
            // 
            this.invoiceDetailInfo.BackColor = System.Drawing.Color.Transparent;
            this.invoiceDetailInfo.Controls.Add(this.invoiceDetailComboList);
            this.invoiceDetailInfo.Controls.Add(this.invoiceDetailProductList);
            this.invoiceDetailInfo.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceDetailInfo.Location = new System.Drawing.Point(3, 370);
            this.invoiceDetailInfo.Name = "invoiceDetailInfo";
            this.invoiceDetailInfo.Size = new System.Drawing.Size(1144, 380);
            this.invoiceDetailInfo.TabIndex = 5;
            this.invoiceDetailInfo.TabStop = false;
            this.invoiceDetailInfo.Text = "Chi tiết hóa đơn";
            // 
            // invoiceDetailComboList
            // 
            this.invoiceDetailComboList.BackColor = System.Drawing.Color.Transparent;
            this.invoiceDetailComboList.Controls.Add(this.dtgInvoiceDetailCombo);
            this.invoiceDetailComboList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceDetailComboList.Location = new System.Drawing.Point(579, 30);
            this.invoiceDetailComboList.Name = "invoiceDetailComboList";
            this.invoiceDetailComboList.Size = new System.Drawing.Size(559, 344);
            this.invoiceDetailComboList.TabIndex = 7;
            this.invoiceDetailComboList.TabStop = false;
            this.invoiceDetailComboList.Text = "Combo";
            // 
            // dtgInvoiceDetailCombo
            // 
            this.dtgInvoiceDetailCombo.AllowUserToAddRows = false;
            this.dtgInvoiceDetailCombo.AllowUserToDeleteRows = false;
            this.dtgInvoiceDetailCombo.AutoGenerateColumns = false;
            this.dtgInvoiceDetailCombo.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgInvoiceDetailCombo.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgInvoiceDetailCombo.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.invoiceIdDataGridViewTextBoxColumn1,
            this.comboIdDataGridViewTextBoxColumn,
            this.ComboName,
            this.quantityDataGridViewTextBoxColumn1,
            this.unitPriceDataGridViewTextBoxColumn1,
            this.amountDataGridViewTextBoxColumn1});
            this.dtgInvoiceDetailCombo.DataSource = this.bdsInvoiceDetailCombo;
            this.dtgInvoiceDetailCombo.Location = new System.Drawing.Point(6, 30);
            this.dtgInvoiceDetailCombo.Name = "dtgInvoiceDetailCombo";
            this.dtgInvoiceDetailCombo.RowHeadersVisible = false;
            this.dtgInvoiceDetailCombo.RowTemplate.Height = 24;
            this.dtgInvoiceDetailCombo.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgInvoiceDetailCombo.Size = new System.Drawing.Size(545, 308);
            this.dtgInvoiceDetailCombo.TabIndex = 5;
            // 
            // invoiceIdDataGridViewTextBoxColumn1
            // 
            this.invoiceIdDataGridViewTextBoxColumn1.DataPropertyName = "InvoiceId";
            this.invoiceIdDataGridViewTextBoxColumn1.HeaderText = "InvoiceId";
            this.invoiceIdDataGridViewTextBoxColumn1.Name = "invoiceIdDataGridViewTextBoxColumn1";
            this.invoiceIdDataGridViewTextBoxColumn1.Visible = false;
            // 
            // comboIdDataGridViewTextBoxColumn
            // 
            this.comboIdDataGridViewTextBoxColumn.DataPropertyName = "ComboId";
            this.comboIdDataGridViewTextBoxColumn.HeaderText = "Mã CB";
            this.comboIdDataGridViewTextBoxColumn.Name = "comboIdDataGridViewTextBoxColumn";
            // 
            // ComboName
            // 
            this.ComboName.DataPropertyName = "InvoiceId";
            this.ComboName.HeaderText = "Tên CB";
            this.ComboName.Name = "ComboName";
            // 
            // quantityDataGridViewTextBoxColumn1
            // 
            this.quantityDataGridViewTextBoxColumn1.DataPropertyName = "Quantity";
            this.quantityDataGridViewTextBoxColumn1.HeaderText = "Số lượng";
            this.quantityDataGridViewTextBoxColumn1.Name = "quantityDataGridViewTextBoxColumn1";
            // 
            // unitPriceDataGridViewTextBoxColumn1
            // 
            this.unitPriceDataGridViewTextBoxColumn1.DataPropertyName = "UnitPrice";
            this.unitPriceDataGridViewTextBoxColumn1.HeaderText = "Đơn giá";
            this.unitPriceDataGridViewTextBoxColumn1.Name = "unitPriceDataGridViewTextBoxColumn1";
            // 
            // amountDataGridViewTextBoxColumn1
            // 
            this.amountDataGridViewTextBoxColumn1.DataPropertyName = "Amount";
            this.amountDataGridViewTextBoxColumn1.HeaderText = "Thành tiền";
            this.amountDataGridViewTextBoxColumn1.Name = "amountDataGridViewTextBoxColumn1";
            // 
            // bdsInvoiceDetailCombo
            // 
            this.bdsInvoiceDetailCombo.DataSource = typeof(Repository.Models.InvoiceDetail_Combo);
            // 
            // invoiceDetailProductList
            // 
            this.invoiceDetailProductList.BackColor = System.Drawing.Color.Transparent;
            this.invoiceDetailProductList.Controls.Add(this.dtgInvoiceDetailProduct);
            this.invoiceDetailProductList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceDetailProductList.Location = new System.Drawing.Point(11, 30);
            this.invoiceDetailProductList.Name = "invoiceDetailProductList";
            this.invoiceDetailProductList.Size = new System.Drawing.Size(559, 344);
            this.invoiceDetailProductList.TabIndex = 6;
            this.invoiceDetailProductList.TabStop = false;
            this.invoiceDetailProductList.Text = "Sản phẩm";
            // 
            // dtgInvoiceDetailProduct
            // 
            this.dtgInvoiceDetailProduct.AllowUserToAddRows = false;
            this.dtgInvoiceDetailProduct.AllowUserToDeleteRows = false;
            this.dtgInvoiceDetailProduct.AutoGenerateColumns = false;
            this.dtgInvoiceDetailProduct.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgInvoiceDetailProduct.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgInvoiceDetailProduct.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.invoiceIdDataGridViewTextBoxColumn,
            this.productIdDataGridViewTextBoxColumn,
            this.ProductName,
            this.quantityDataGridViewTextBoxColumn,
            this.unitPriceDataGridViewTextBoxColumn,
            this.amountDataGridViewTextBoxColumn});
            this.dtgInvoiceDetailProduct.DataSource = this.bdsInvoiceDetailProduct;
            this.dtgInvoiceDetailProduct.Location = new System.Drawing.Point(6, 30);
            this.dtgInvoiceDetailProduct.Name = "dtgInvoiceDetailProduct";
            this.dtgInvoiceDetailProduct.RowHeadersVisible = false;
            this.dtgInvoiceDetailProduct.RowTemplate.Height = 24;
            this.dtgInvoiceDetailProduct.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgInvoiceDetailProduct.Size = new System.Drawing.Size(545, 308);
            this.dtgInvoiceDetailProduct.TabIndex = 5;
            // 
            // invoiceIdDataGridViewTextBoxColumn
            // 
            this.invoiceIdDataGridViewTextBoxColumn.DataPropertyName = "InvoiceId";
            this.invoiceIdDataGridViewTextBoxColumn.HeaderText = "InvoiceId";
            this.invoiceIdDataGridViewTextBoxColumn.Name = "invoiceIdDataGridViewTextBoxColumn";
            this.invoiceIdDataGridViewTextBoxColumn.Visible = false;
            // 
            // productIdDataGridViewTextBoxColumn
            // 
            this.productIdDataGridViewTextBoxColumn.DataPropertyName = "ProductId";
            this.productIdDataGridViewTextBoxColumn.HeaderText = "Mã SP";
            this.productIdDataGridViewTextBoxColumn.Name = "productIdDataGridViewTextBoxColumn";
            // 
            // ProductName
            // 
            this.ProductName.DataPropertyName = "InvoiceId";
            this.ProductName.HeaderText = "Tên SP";
            this.ProductName.Name = "ProductName";
            // 
            // quantityDataGridViewTextBoxColumn
            // 
            this.quantityDataGridViewTextBoxColumn.DataPropertyName = "Quantity";
            this.quantityDataGridViewTextBoxColumn.HeaderText = "Số lượng";
            this.quantityDataGridViewTextBoxColumn.Name = "quantityDataGridViewTextBoxColumn";
            // 
            // unitPriceDataGridViewTextBoxColumn
            // 
            this.unitPriceDataGridViewTextBoxColumn.DataPropertyName = "UnitPrice";
            this.unitPriceDataGridViewTextBoxColumn.HeaderText = "Đơn giá";
            this.unitPriceDataGridViewTextBoxColumn.Name = "unitPriceDataGridViewTextBoxColumn";
            // 
            // amountDataGridViewTextBoxColumn
            // 
            this.amountDataGridViewTextBoxColumn.DataPropertyName = "Amount";
            this.amountDataGridViewTextBoxColumn.HeaderText = "Thành tiền";
            this.amountDataGridViewTextBoxColumn.Name = "amountDataGridViewTextBoxColumn";
            // 
            // bdsInvoiceDetailProduct
            // 
            this.bdsInvoiceDetailProduct.DataSource = typeof(Repository.Models.InvoiceDetail_Product);
            // 
            // InvoiceUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.invoiceDetailInfo);
            this.Controls.Add(this.invoiceList);
            this.Name = "InvoiceUserControl";
            this.Size = new System.Drawing.Size(1150, 753);
            this.Load += new System.EventHandler(this.InvoiceUserControl_Load);
            this.invoiceList.ResumeLayout(false);
            this.invoiceList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoice)).EndInit();
            this.invoiceDetailInfo.ResumeLayout(false);
            this.invoiceDetailComboList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceDetailCombo)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoiceDetailCombo)).EndInit();
            this.invoiceDetailProductList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceDetailProduct)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoiceDetailProduct)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox invoiceList;
        private System.Windows.Forms.DataGridView dtgInvoiceList;
        private System.Windows.Forms.TextBox txtSearchInvoice;
        private System.Windows.Forms.Label lblSearchInvoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn CustomerName;
        private System.Windows.Forms.DataGridViewTextBoxColumn cAddressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource bdsInvoice;
        private System.Windows.Forms.GroupBox invoiceDetailInfo;
        private System.Windows.Forms.GroupBox invoiceDetailProductList;
        private System.Windows.Forms.DataGridView dtgInvoiceDetailProduct;
        private System.Windows.Forms.BindingSource bdsInvoiceDetailProduct;
        private System.Windows.Forms.GroupBox invoiceDetailComboList;
        private System.Windows.Forms.DataGridView dtgInvoiceDetailCombo;
        private System.Windows.Forms.DataGridViewTextBoxColumn invoiceIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn productIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn invoiceIdDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn comboIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ComboName;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitPriceDataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn1;
        private System.Windows.Forms.BindingSource bdsInvoiceDetailCombo;
    }
}
