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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.invoiceList = new System.Windows.Forms.GroupBox();
            this.dtgInvoiceList = new System.Windows.Forms.DataGridView();
            this.txtSearchInvoice = new System.Windows.Forms.TextBox();
            this.lblSearchInvoice = new System.Windows.Forms.Label();
            this.invoiceDetailInfo = new System.Windows.Forms.GroupBox();
            this.dtgInvoiceDetail = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.invoiceIdDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.quantityDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.unitPriceDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.amountDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.bdsInvoiceDetailModel = new System.Windows.Forms.BindingSource(this.components);
            this.cbStatus = new System.Windows.Forms.ComboBox();
            this.lblStatus = new System.Windows.Forms.Label();
            this.invoiceList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceList)).BeginInit();
            this.invoiceDetailInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceDetail)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoiceDetailModel)).BeginInit();
            this.SuspendLayout();
            // 
            // invoiceList
            // 
            this.invoiceList.BackColor = System.Drawing.Color.Transparent;
            this.invoiceList.Controls.Add(this.cbStatus);
            this.invoiceList.Controls.Add(this.lblStatus);
            this.invoiceList.Controls.Add(this.dtgInvoiceList);
            this.invoiceList.Controls.Add(this.txtSearchInvoice);
            this.invoiceList.Controls.Add(this.lblSearchInvoice);
            this.invoiceList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceList.Location = new System.Drawing.Point(3, 12);
            this.invoiceList.Name = "invoiceList";
            this.invoiceList.Size = new System.Drawing.Size(1144, 481);
            this.invoiceList.TabIndex = 4;
            this.invoiceList.TabStop = false;
            this.invoiceList.Text = "Danh sách hóa đơn";
            // 
            // dtgInvoiceList
            // 
            this.dtgInvoiceList.AllowUserToAddRows = false;
            this.dtgInvoiceList.AllowUserToDeleteRows = false;
            this.dtgInvoiceList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgInvoiceList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgInvoiceList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5});
            this.dtgInvoiceList.Location = new System.Drawing.Point(11, 71);
            this.dtgInvoiceList.Name = "dtgInvoiceList";
            this.dtgInvoiceList.RowHeadersVisible = false;
            this.dtgInvoiceList.RowTemplate.Height = 24;
            this.dtgInvoiceList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgInvoiceList.Size = new System.Drawing.Size(1127, 404);
            this.dtgInvoiceList.TabIndex = 4;
            this.dtgInvoiceList.CurrentCellChanged += new System.EventHandler(this.dtgInvoiceList_CurrentCellChanged);
            // 
            // txtSearchInvoice
            // 
            this.txtSearchInvoice.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchInvoice.Location = new System.Drawing.Point(189, 29);
            this.txtSearchInvoice.Name = "txtSearchInvoice";
            this.txtSearchInvoice.Size = new System.Drawing.Size(290, 31);
            this.txtSearchInvoice.TabIndex = 2;
            this.txtSearchInvoice.TextChanged += new System.EventHandler(this.txtSearchInvoice_TextChanged);
            // 
            // lblSearchInvoice
            // 
            this.lblSearchInvoice.AutoSize = true;
            this.lblSearchInvoice.Location = new System.Drawing.Point(6, 32);
            this.lblSearchInvoice.Name = "lblSearchInvoice";
            this.lblSearchInvoice.Size = new System.Drawing.Size(177, 25);
            this.lblSearchInvoice.TabIndex = 3;
            this.lblSearchInvoice.Text = "Tìm kiếm hóa đơn:";
            this.lblSearchInvoice.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // invoiceDetailInfo
            // 
            this.invoiceDetailInfo.BackColor = System.Drawing.Color.Transparent;
            this.invoiceDetailInfo.Controls.Add(this.dtgInvoiceDetail);
            this.invoiceDetailInfo.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.invoiceDetailInfo.Location = new System.Drawing.Point(6, 499);
            this.invoiceDetailInfo.Name = "invoiceDetailInfo";
            this.invoiceDetailInfo.Size = new System.Drawing.Size(1144, 337);
            this.invoiceDetailInfo.TabIndex = 5;
            this.invoiceDetailInfo.TabStop = false;
            this.invoiceDetailInfo.Text = "Chi tiết hóa đơn";
            // 
            // dtgInvoiceDetail
            // 
            this.dtgInvoiceDetail.AllowUserToAddRows = false;
            this.dtgInvoiceDetail.AllowUserToDeleteRows = false;
            this.dtgInvoiceDetail.AutoGenerateColumns = false;
            this.dtgInvoiceDetail.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgInvoiceDetail.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgInvoiceDetail.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dtgInvoiceDetail.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgInvoiceDetail.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.invoiceIdDataGridViewTextBoxColumn,
            this.ProductName,
            this.quantityDataGridViewTextBoxColumn,
            this.unitPriceDataGridViewTextBoxColumn,
            this.amountDataGridViewTextBoxColumn});
            this.dtgInvoiceDetail.DataSource = this.bdsInvoiceDetailModel;
            this.dtgInvoiceDetail.Location = new System.Drawing.Point(8, 30);
            this.dtgInvoiceDetail.Name = "dtgInvoiceDetail";
            this.dtgInvoiceDetail.RowHeadersVisible = false;
            this.dtgInvoiceDetail.RowTemplate.Height = 24;
            this.dtgInvoiceDetail.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgInvoiceDetail.Size = new System.Drawing.Size(1127, 293);
            this.dtgInvoiceDetail.TabIndex = 5;
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Mã HĐ";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Tên KH";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Địa chỉ";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Trạng thái";
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "Tổng tiền";
            this.Column5.Name = "Column5";
            // 
            // ProductName
            // 
            this.ProductName.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.ProductName.DataPropertyName = "Name";
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.ProductName.DefaultCellStyle = dataGridViewCellStyle2;
            this.ProductName.HeaderText = "Tên";
            this.ProductName.Name = "ProductName";
            this.ProductName.Width = 72;
            // 
            // invoiceIdDataGridViewTextBoxColumn
            // 
            this.invoiceIdDataGridViewTextBoxColumn.DataPropertyName = "ItemId";
            this.invoiceIdDataGridViewTextBoxColumn.HeaderText = "Mã";
            this.invoiceIdDataGridViewTextBoxColumn.Name = "invoiceIdDataGridViewTextBoxColumn";
            this.invoiceIdDataGridViewTextBoxColumn.Visible = false;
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
            // cbStatus
            // 
            this.cbStatus.DisplayMember = "ProductTypeName";
            this.cbStatus.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbStatus.FormattingEnabled = true;
            this.cbStatus.Items.AddRange(new object[] {
            "Đang xử lý",
            "Đã giao"});
            this.cbStatus.Location = new System.Drawing.Point(897, 29);
            this.cbStatus.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.cbStatus.Name = "cbStatus";
            this.cbStatus.Size = new System.Drawing.Size(241, 33);
            this.cbStatus.TabIndex = 5;
            this.cbStatus.ValueMember = "Id";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(784, 32);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(107, 25);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Trạng thái:";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // InvoiceUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.invoiceDetailInfo);
            this.Controls.Add(this.invoiceList);
            this.Name = "InvoiceUserControl";
            this.Size = new System.Drawing.Size(1150, 839);
            this.Load += new System.EventHandler(this.InvoiceUserControl_Load);
            this.invoiceList.ResumeLayout(false);
            this.invoiceList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceList)).EndInit();
            this.invoiceDetailInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dtgInvoiceDetail)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsInvoiceDetailModel)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox invoiceList;
        private System.Windows.Forms.DataGridView dtgInvoiceList;
        private System.Windows.Forms.TextBox txtSearchInvoice;
        private System.Windows.Forms.Label lblSearchInvoice;
        private System.Windows.Forms.GroupBox invoiceDetailInfo;
        private System.Windows.Forms.BindingSource bdsInvoiceDetailModel;
        private System.Windows.Forms.DataGridViewTextBoxColumn productIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridView dtgInvoiceDetail;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn invoiceIdDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn quantityDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn unitPriceDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn amountDataGridViewTextBoxColumn;
        private System.Windows.Forms.ComboBox cbStatus;
        private System.Windows.Forms.Label lblStatus;
    }
}
