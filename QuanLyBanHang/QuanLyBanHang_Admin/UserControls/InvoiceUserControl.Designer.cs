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
            this.txtSearchInvoice = new System.Windows.Forms.TextBox();
            this.lblSearchInvoice = new System.Windows.Forms.Label();
            this.invoiceDetailInfo = new System.Windows.Forms.GroupBox();
            this.invoiceDetailProductList = new System.Windows.Forms.GroupBox();
            this.dtgInvoiceDetail = new System.Windows.Forms.DataGridView();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.invoiceIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsInvoiceDetailModel = new System.Windows.Forms.BindingSource(this.components);
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.customerIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.fullNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.addressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cAddressDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cDateDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.totalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsInvoice = new System.Windows.Forms.BindingSource(this.components);
            this.invoiceList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceList)).BeginInit();
            this.invoiceDetailInfo.SuspendLayout();
            this.invoiceDetailProductList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoiceDetailModel)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoice)).BeginInit();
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
            this.fullNameDataGridViewTextBoxColumn,
            this.addressDataGridViewTextBoxColumn,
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
            this.dtgInvoiceList.CurrentCellChanged += new System.EventHandler(this.dtgInvoiceList_CurrentCellChanged);
            // 
            // txtSearchInvoice
            // 
            this.txtSearchInvoice.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchInvoice.Location = new System.Drawing.Point(189, 34);
            this.txtSearchInvoice.Name = "txtSearchInvoice";
            this.txtSearchInvoice.Size = new System.Drawing.Size(290, 31);
            this.txtSearchInvoice.TabIndex = 2;
            this.txtSearchInvoice.TextChanged += new System.EventHandler(this.txtSearchInvoice_TextChanged);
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
            this.invoiceDetailInfo.Controls.Add(this.invoiceDetailProductList);
            this.invoiceDetailInfo.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceDetailInfo.Location = new System.Drawing.Point(3, 370);
            this.invoiceDetailInfo.Name = "invoiceDetailInfo";
            this.invoiceDetailInfo.Size = new System.Drawing.Size(1144, 380);
            this.invoiceDetailInfo.TabIndex = 5;
            this.invoiceDetailInfo.TabStop = false;
            this.invoiceDetailInfo.Text = "Chi tiết hóa đơn";
            // 
            // invoiceDetailProductList
            // 
            this.invoiceDetailProductList.BackColor = System.Drawing.Color.Transparent;
            this.invoiceDetailProductList.Controls.Add(this.dtgInvoiceDetail);
            this.invoiceDetailProductList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceDetailProductList.Location = new System.Drawing.Point(11, 30);
            this.invoiceDetailProductList.Name = "invoiceDetailProductList";
            this.invoiceDetailProductList.Size = new System.Drawing.Size(1127, 344);
            this.invoiceDetailProductList.TabIndex = 6;
            this.invoiceDetailProductList.TabStop = false;
            // 
            // dtgInvoiceDetail
            // 
            this.dtgInvoiceDetail.AllowUserToAddRows = false;
            this.dtgInvoiceDetail.AllowUserToDeleteRows = false;
            this.dtgInvoiceDetail.AutoGenerateColumns = false;
            this.dtgInvoiceDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgInvoiceDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgInvoiceDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.invoiceIdDataGridViewTextBoxColumn,
            this.ProductName,
            this.quantityDataGridViewTextBoxColumn,
            this.unitPriceDataGridViewTextBoxColumn,
            this.amountDataGridViewTextBoxColumn});
            this.dtgInvoiceDetail.DataSource = this.bdsInvoiceDetailModel;
            this.dtgInvoiceDetail.Location = new System.Drawing.Point(6, 0);
            this.dtgInvoiceDetail.Name = "dtgInvoiceDetail";
            this.dtgInvoiceDetail.RowHeadersVisible = false;
            this.dtgInvoiceDetail.RowTemplate.Height = 24;
            this.dtgInvoiceDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgInvoiceDetail.Size = new System.Drawing.Size(1115, 338);
            this.dtgInvoiceDetail.TabIndex = 5;
            // 
            // ProductName
            // 
            this.ProductName.DataPropertyName = "Name";
            this.ProductName.HeaderText = "Tên";
            this.ProductName.Name = "ProductName";
            // 
            // invoiceIdDataGridViewTextBoxColumn
            // 
            this.invoiceIdDataGridViewTextBoxColumn.DataPropertyName = "ItemId";
            this.invoiceIdDataGridViewTextBoxColumn.HeaderText = "Mã";
            this.invoiceIdDataGridViewTextBoxColumn.Name = "invoiceIdDataGridViewTextBoxColumn";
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
            // bdsInvoiceDetailModel
            // 
            this.bdsInvoiceDetailModel.DataSource = typeof(Repository.ViewModels.InvoiceDetailModel);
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
            this.customerIdDataGridViewTextBoxColumn.HeaderText = "Mã khách hàng";
            this.customerIdDataGridViewTextBoxColumn.Name = "customerIdDataGridViewTextBoxColumn";
            // 
            // fullNameDataGridViewTextBoxColumn
            // 
            this.fullNameDataGridViewTextBoxColumn.DataPropertyName = "FullName";
            this.fullNameDataGridViewTextBoxColumn.HeaderText = "Họ và tên KH";
            this.fullNameDataGridViewTextBoxColumn.Name = "fullNameDataGridViewTextBoxColumn";
            this.fullNameDataGridViewTextBoxColumn.ReadOnly = true;
            // 
            // addressDataGridViewTextBoxColumn
            // 
            this.addressDataGridViewTextBoxColumn.DataPropertyName = "Address";
            this.addressDataGridViewTextBoxColumn.HeaderText = "Địa chỉ KH";
            this.addressDataGridViewTextBoxColumn.Name = "addressDataGridViewTextBoxColumn";
            // 
            // cAddressDataGridViewTextBoxColumn
            // 
            this.cAddressDataGridViewTextBoxColumn.DataPropertyName = "C_Address";
            this.cAddressDataGridViewTextBoxColumn.HeaderText = "Địa chỉ KH";
            this.cAddressDataGridViewTextBoxColumn.Name = "cAddressDataGridViewTextBoxColumn";
            this.cAddressDataGridViewTextBoxColumn.Visible = false;
            // 
            // cDateDataGridViewTextBoxColumn
            // 
            this.cDateDataGridViewTextBoxColumn.DataPropertyName = "C_Date";
            this.cDateDataGridViewTextBoxColumn.HeaderText = "Ngày";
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
            this.bdsInvoice.DataSource = typeof(Repository.ViewModels.InvoiceModel);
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
            this.invoiceDetailInfo.ResumeLayout(false);
            this.invoiceDetailProductList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoiceDetailModel)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoice)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox invoiceList;
        private System.Windows.Forms.DataGridView dtgInvoiceList;
        private System.Windows.Forms.TextBox txtSearchInvoice;
        private System.Windows.Forms.Label lblSearchInvoice;
        private System.Windows.Forms.GroupBox invoiceDetailInfo;
        private System.Windows.Forms.GroupBox invoiceDetailProductList;
        private System.Windows.Forms.DataGridView dtgInvoiceDetail;
        private System.Windows.Forms.BindingSource bdsInvoice;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn customerIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn fullNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn addressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cAddressDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cDateDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalDataGridViewTextBoxColumn;
        private System.Windows.Forms.BindingSource bdsInvoiceDetailModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn productIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn invoiceIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
    }
}
