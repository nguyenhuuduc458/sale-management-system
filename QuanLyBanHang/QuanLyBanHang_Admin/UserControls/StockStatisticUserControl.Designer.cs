namespace QuanLyBanHang_Admin.UserControls
{
    partial class StockStatisticUserControl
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
            this.productList = new System.Windows.Forms.GroupBox();
            this.dtgProductList = new System.Windows.Forms.DataGridView();
            this.Id = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ProductName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Stock = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.txtSearchProduct = new System.Windows.Forms.TextBox();
            this.lblSearchProduct = new System.Windows.Forms.Label();
            this.statisticList = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnStatistic = new System.Windows.Forms.Button();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.productList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductList)).BeginInit();
            this.statisticList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // productList
            // 
            this.productList.BackColor = System.Drawing.Color.Transparent;
            this.productList.Controls.Add(this.txtSearchProduct);
            this.productList.Controls.Add(this.lblSearchProduct);
            this.productList.Controls.Add(this.dtgProductList);
            this.productList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.productList.Location = new System.Drawing.Point(6, 3);
            this.productList.Name = "productList";
            this.productList.Size = new System.Drawing.Size(1141, 368);
            this.productList.TabIndex = 5;
            this.productList.TabStop = false;
            this.productList.Text = "Danh sách sản phẩm";
            // 
            // dtgProductList
            // 
            this.dtgProductList.AllowUserToAddRows = false;
            this.dtgProductList.AllowUserToDeleteRows = false;
            this.dtgProductList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgProductList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgProductList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Id,
            this.ProductName,
            this.Stock});
            this.dtgProductList.Location = new System.Drawing.Point(11, 71);
            this.dtgProductList.Name = "dtgProductList";
            this.dtgProductList.RowHeadersVisible = false;
            this.dtgProductList.RowTemplate.Height = 24;
            this.dtgProductList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgProductList.Size = new System.Drawing.Size(1124, 291);
            this.dtgProductList.TabIndex = 4;
            // 
            // Id
            // 
            this.Id.FillWeight = 71.36485F;
            this.Id.HeaderText = "Mã sản phẩm";
            this.Id.Name = "Id";
            // 
            // ProductName
            // 
            this.ProductName.FillWeight = 131.458F;
            this.ProductName.HeaderText = "Tên sản phẩm";
            this.ProductName.Name = "ProductName";
            // 
            // Stock
            // 
            this.Stock.FillWeight = 144.28F;
            this.Stock.HeaderText = "Số lượng tồn (hiện tại)";
            this.Stock.Name = "Stock";
            // 
            // txtSearchProduct
            // 
            this.txtSearchProduct.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchProduct.Location = new System.Drawing.Point(210, 29);
            this.txtSearchProduct.Name = "txtSearchProduct";
            this.txtSearchProduct.Size = new System.Drawing.Size(290, 31);
            this.txtSearchProduct.TabIndex = 5;
            // 
            // lblSearchProduct
            // 
            this.lblSearchProduct.AutoSize = true;
            this.lblSearchProduct.Location = new System.Drawing.Point(6, 32);
            this.lblSearchProduct.Name = "lblSearchProduct";
            this.lblSearchProduct.Size = new System.Drawing.Size(188, 25);
            this.lblSearchProduct.TabIndex = 6;
            this.lblSearchProduct.Text = "Tìm kiếm sản phẩm:";
            this.lblSearchProduct.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // statisticList
            // 
            this.statisticList.BackColor = System.Drawing.Color.Transparent;
            this.statisticList.Controls.Add(this.btnStatistic);
            this.statisticList.Controls.Add(this.dtpTo);
            this.statisticList.Controls.Add(this.lblTo);
            this.statisticList.Controls.Add(this.dtpFrom);
            this.statisticList.Controls.Add(this.lblFrom);
            this.statisticList.Controls.Add(this.dataGridView1);
            this.statisticList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statisticList.Location = new System.Drawing.Point(6, 382);
            this.statisticList.Name = "statisticList";
            this.statisticList.Size = new System.Drawing.Size(1141, 357);
            this.statisticList.TabIndex = 15;
            this.statisticList.TabStop = false;
            this.statisticList.Text = "Bảng thống kê số lượng tồn";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn3,
            this.Date});
            this.dataGridView1.Location = new System.Drawing.Point(11, 71);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1124, 279);
            this.dataGridView1.TabIndex = 4;
            // 
            // btnStatistic
            // 
            this.btnStatistic.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnStatistic.Location = new System.Drawing.Point(515, 28);
            this.btnStatistic.Name = "btnStatistic";
            this.btnStatistic.Size = new System.Drawing.Size(108, 36);
            this.btnStatistic.TabIndex = 19;
            this.btnStatistic.Text = "Xem";
            this.btnStatistic.UseVisualStyleBackColor = true;
            // 
            // dtpTo
            // 
            this.dtpTo.CustomFormat = "dd/MM/yyyy";
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpTo.Location = new System.Drawing.Point(306, 30);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(187, 31);
            this.dtpTo.TabIndex = 18;
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(247, 34);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(53, 25);
            this.lblTo.TabIndex = 17;
            this.lblTo.Text = "Đến:";
            this.lblTo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dtpFrom
            // 
            this.dtpFrom.CustomFormat = "dd/MM/yyyy";
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpFrom.Location = new System.Drawing.Point(54, 30);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(187, 31);
            this.dtpFrom.TabIndex = 16;
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(7, 35);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(41, 25);
            this.lblFrom.TabIndex = 15;
            this.lblFrom.Text = "Từ:";
            this.lblFrom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.FillWeight = 144.28F;
            this.dataGridViewTextBoxColumn3.HeaderText = "Số lượng tồn";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // Date
            // 
            this.Date.HeaderText = "Thời gian thay đổi";
            this.Date.Name = "Date";
            // 
            // StockStatisticUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.statisticList);
            this.Controls.Add(this.productList);
            this.Name = "StockStatisticUserControl";
            this.Size = new System.Drawing.Size(1150, 753);
            this.Load += new System.EventHandler(this.StockStatistic_Load);
            this.productList.ResumeLayout(false);
            this.productList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgProductList)).EndInit();
            this.statisticList.ResumeLayout(false);
            this.statisticList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox productList;
        private System.Windows.Forms.DataGridView dtgProductList;
        private System.Windows.Forms.DataGridViewTextBoxColumn Id;
        private System.Windows.Forms.DataGridViewTextBoxColumn ProductName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Stock;
        private System.Windows.Forms.TextBox txtSearchProduct;
        private System.Windows.Forms.Label lblSearchProduct;
        private System.Windows.Forms.GroupBox statisticList;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Button btnStatistic;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Date;
    }
}
