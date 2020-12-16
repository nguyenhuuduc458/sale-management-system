namespace QuanLyBanHang_Admin.UserControls.ComboUserControl
{
    partial class ComboUserControl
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle10 = new System.Windows.Forms.DataGridViewCellStyle();
            this.comboList = new System.Windows.Forms.GroupBox();
            this.dtgComboList = new System.Windows.Forms.DataGridView();
            this.txtSearchCombo = new System.Windows.Forms.TextBox();
            this.lblSearchCombo = new System.Windows.Forms.Label();
            this.bdsCombo = new System.Windows.Forms.BindingSource(this.components);
            this.comboInfo = new System.Windows.Forms.GroupBox();
            this.btnBrowse = new System.Windows.Forms.Button();
            this.txtComboImage = new System.Windows.Forms.TextBox();
            this.lblComboImage = new System.Windows.Forms.Label();
            this.txtComboName = new System.Windows.Forms.TextBox();
            this.lblComboName = new System.Windows.Forms.Label();
            this.btnInsert = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.totalDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.cImageDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.comboNameDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.idDataGridViewTextBoxColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.btnInsertProduct = new System.Windows.Forms.Button();
            this.btnUpdateProductQuantity = new System.Windows.Forms.Button();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnSave = new System.Windows.Forms.Button();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblCurrency = new System.Windows.Forms.Label();
            this.comboList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgComboList)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsCombo)).BeginInit();
            this.comboInfo.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.SuspendLayout();
            // 
            // comboList
            // 
            this.comboList.BackColor = System.Drawing.Color.Transparent;
            this.comboList.Controls.Add(this.dtgComboList);
            this.comboList.Controls.Add(this.txtSearchCombo);
            this.comboList.Controls.Add(this.lblSearchCombo);
            this.comboList.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboList.Location = new System.Drawing.Point(385, 3);
            this.comboList.Name = "comboList";
            this.comboList.Size = new System.Drawing.Size(762, 396);
            this.comboList.TabIndex = 5;
            this.comboList.TabStop = false;
            this.comboList.Text = "Danh sách combo";
            // 
            // dtgComboList
            // 
            this.dtgComboList.AllowUserToAddRows = false;
            this.dtgComboList.AllowUserToDeleteRows = false;
            this.dtgComboList.AutoGenerateColumns = false;
            this.dtgComboList.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dtgComboList.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dtgComboList.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle6;
            this.dtgComboList.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dtgComboList.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.idDataGridViewTextBoxColumn,
            this.comboNameDataGridViewTextBoxColumn,
            this.cImageDataGridViewTextBoxColumn,
            this.totalDataGridViewTextBoxColumn});
            this.dtgComboList.DataSource = this.bdsCombo;
            this.dtgComboList.Location = new System.Drawing.Point(6, 77);
            this.dtgComboList.Name = "dtgComboList";
            this.dtgComboList.RowHeadersVisible = false;
            this.dtgComboList.RowTemplate.Height = 24;
            this.dtgComboList.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dtgComboList.Size = new System.Drawing.Size(745, 313);
            this.dtgComboList.TabIndex = 4;
            // 
            // txtSearchCombo
            // 
            this.txtSearchCombo.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSearchCombo.Location = new System.Drawing.Point(187, 39);
            this.txtSearchCombo.Name = "txtSearchCombo";
            this.txtSearchCombo.Size = new System.Drawing.Size(290, 31);
            this.txtSearchCombo.TabIndex = 2;
            // 
            // lblSearchCombo
            // 
            this.lblSearchCombo.AutoSize = true;
            this.lblSearchCombo.Location = new System.Drawing.Point(4, 42);
            this.lblSearchCombo.Name = "lblSearchCombo";
            this.lblSearchCombo.Size = new System.Drawing.Size(165, 25);
            this.lblSearchCombo.TabIndex = 3;
            this.lblSearchCombo.Text = "Tìm kiếm combo:";
            this.lblSearchCombo.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // bdsCombo
            // 
            this.bdsCombo.DataSource = typeof(Repository.Models.Combo);
            // 
            // comboInfo
            // 
            this.comboInfo.BackColor = System.Drawing.Color.Transparent;
            this.comboInfo.Controls.Add(this.btnSave);
            this.comboInfo.Controls.Add(this.btnInsert);
            this.comboInfo.Controls.Add(this.btnUpdate);
            this.comboInfo.Controls.Add(this.btnBrowse);
            this.comboInfo.Controls.Add(this.txtComboImage);
            this.comboInfo.Controls.Add(this.lblComboImage);
            this.comboInfo.Controls.Add(this.txtComboName);
            this.comboInfo.Controls.Add(this.lblComboName);
            this.comboInfo.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.comboInfo.Location = new System.Drawing.Point(3, 3);
            this.comboInfo.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboInfo.Name = "comboInfo";
            this.comboInfo.Padding = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.comboInfo.Size = new System.Drawing.Size(376, 396);
            this.comboInfo.TabIndex = 24;
            this.comboInfo.TabStop = false;
            this.comboInfo.Text = "Thông tin combo";
            // 
            // btnBrowse
            // 
            this.btnBrowse.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBrowse.Location = new System.Drawing.Point(129, 279);
            this.btnBrowse.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(92, 33);
            this.btnBrowse.TabIndex = 10;
            this.btnBrowse.Text = "Chọn...";
            this.btnBrowse.UseVisualStyleBackColor = true;
            this.btnBrowse.Click += new System.EventHandler(this.btnBrowse_Click);
            // 
            // txtComboImage
            // 
            this.txtComboImage.Enabled = false;
            this.txtComboImage.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComboImage.Location = new System.Drawing.Point(129, 147);
            this.txtComboImage.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtComboImage.Multiline = true;
            this.txtComboImage.Name = "txtComboImage";
            this.txtComboImage.Size = new System.Drawing.Size(212, 128);
            this.txtComboImage.TabIndex = 9;
            // 
            // lblComboImage
            // 
            this.lblComboImage.AutoSize = true;
            this.lblComboImage.Location = new System.Drawing.Point(38, 147);
            this.lblComboImage.Name = "lblComboImage";
            this.lblComboImage.Size = new System.Drawing.Size(85, 25);
            this.lblComboImage.TabIndex = 8;
            this.lblComboImage.Text = "File ảnh:";
            this.lblComboImage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txtComboName
            // 
            this.txtComboName.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtComboName.Location = new System.Drawing.Point(129, 39);
            this.txtComboName.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtComboName.Multiline = true;
            this.txtComboName.Name = "txtComboName";
            this.txtComboName.Size = new System.Drawing.Size(212, 104);
            this.txtComboName.TabIndex = 3;
            // 
            // lblComboName
            // 
            this.lblComboName.AutoSize = true;
            this.lblComboName.Location = new System.Drawing.Point(8, 39);
            this.lblComboName.Name = "lblComboName";
            this.lblComboName.Size = new System.Drawing.Size(115, 25);
            this.lblComboName.TabIndex = 4;
            this.lblComboName.Text = "Tên combo:";
            this.lblComboName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnInsert
            // 
            this.btnInsert.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsert.Location = new System.Drawing.Point(9, 349);
            this.btnInsert.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnInsert.Name = "btnInsert";
            this.btnInsert.Size = new System.Drawing.Size(123, 33);
            this.btnInsert.TabIndex = 15;
            this.btnInsert.Text = "Thêm mới";
            this.btnInsert.UseVisualStyleBackColor = true;
            // 
            // btnUpdate
            // 
            this.btnUpdate.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdate.Location = new System.Drawing.Point(138, 349);
            this.btnUpdate.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(123, 33);
            this.btnUpdate.TabIndex = 14;
            this.btnUpdate.Text = "Sửa đổi";
            this.btnUpdate.UseVisualStyleBackColor = true;
            // 
            // totalDataGridViewTextBoxColumn
            // 
            this.totalDataGridViewTextBoxColumn.DataPropertyName = "Total";
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.totalDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle9;
            this.totalDataGridViewTextBoxColumn.HeaderText = "Giá";
            this.totalDataGridViewTextBoxColumn.Name = "totalDataGridViewTextBoxColumn";
            // 
            // cImageDataGridViewTextBoxColumn
            // 
            this.cImageDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.cImageDataGridViewTextBoxColumn.DataPropertyName = "C_Image";
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.cImageDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle8;
            this.cImageDataGridViewTextBoxColumn.HeaderText = "File ảnh";
            this.cImageDataGridViewTextBoxColumn.Name = "cImageDataGridViewTextBoxColumn";
            this.cImageDataGridViewTextBoxColumn.Width = 109;
            // 
            // comboNameDataGridViewTextBoxColumn
            // 
            this.comboNameDataGridViewTextBoxColumn.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.comboNameDataGridViewTextBoxColumn.DataPropertyName = "ComboName";
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.comboNameDataGridViewTextBoxColumn.DefaultCellStyle = dataGridViewCellStyle7;
            this.comboNameDataGridViewTextBoxColumn.HeaderText = "Tên combo";
            this.comboNameDataGridViewTextBoxColumn.Name = "comboNameDataGridViewTextBoxColumn";
            this.comboNameDataGridViewTextBoxColumn.Width = 139;
            // 
            // idDataGridViewTextBoxColumn
            // 
            this.idDataGridViewTextBoxColumn.DataPropertyName = "Id";
            this.idDataGridViewTextBoxColumn.HeaderText = "Id";
            this.idDataGridViewTextBoxColumn.Name = "idDataGridViewTextBoxColumn";
            this.idDataGridViewTextBoxColumn.Visible = false;
            // 
            // groupBox1
            // 
            this.groupBox1.BackColor = System.Drawing.Color.Transparent;
            this.groupBox1.Controls.Add(this.lblCurrency);
            this.groupBox1.Controls.Add(this.lblTotal);
            this.groupBox1.Controls.Add(this.txtTotal);
            this.groupBox1.Controls.Add(this.btnInsertProduct);
            this.groupBox1.Controls.Add(this.btnUpdateProductQuantity);
            this.groupBox1.Controls.Add(this.dataGridView1);
            this.groupBox1.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(3, 405);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(1144, 420);
            this.groupBox1.TabIndex = 25;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Danh sách combo";
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dataGridView1.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells;
            dataGridViewCellStyle10.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle10.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle10.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle10.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle10.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle10.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle10.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle10;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4});
            this.dataGridView1.Location = new System.Drawing.Point(6, 90);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersVisible = false;
            this.dataGridView1.RowTemplate.Height = 24;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dataGridView1.Size = new System.Drawing.Size(1127, 287);
            this.dataGridView1.TabIndex = 4;
            // 
            // btnInsertProduct
            // 
            this.btnInsertProduct.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnInsertProduct.Location = new System.Drawing.Point(6, 41);
            this.btnInsertProduct.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnInsertProduct.Name = "btnInsertProduct";
            this.btnInsertProduct.Size = new System.Drawing.Size(163, 33);
            this.btnInsertProduct.TabIndex = 17;
            this.btnInsertProduct.Text = "Thêm sản phẩm";
            this.btnInsertProduct.UseVisualStyleBackColor = true;
            this.btnInsertProduct.Click += new System.EventHandler(this.btnInsertProduct_Click);
            // 
            // btnUpdateProductQuantity
            // 
            this.btnUpdateProductQuantity.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdateProductQuantity.Location = new System.Drawing.Point(175, 41);
            this.btnUpdateProductQuantity.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnUpdateProductQuantity.Name = "btnUpdateProductQuantity";
            this.btnUpdateProductQuantity.Size = new System.Drawing.Size(307, 33);
            this.btnUpdateProductQuantity.TabIndex = 16;
            this.btnUpdateProductQuantity.Text = "Thay đổi số lượng sản phẩm";
            this.btnUpdateProductQuantity.UseVisualStyleBackColor = true;
            this.btnUpdateProductQuantity.Click += new System.EventHandler(this.btnUpdateProductQuantity_Click);
            // 
            // Column1
            // 
            this.Column1.HeaderText = "Tên sản phẩm";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.HeaderText = "Số lượng";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.HeaderText = "Đơn giá";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.HeaderText = "Thành tiền";
            this.Column4.Name = "Column4";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSave.Location = new System.Drawing.Point(267, 349);
            this.btnSave.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(99, 33);
            this.btnSave.TabIndex = 16;
            this.btnSave.Text = "Lưu";
            this.btnSave.UseVisualStyleBackColor = true;
            // 
            // txtTotal
            // 
            this.txtTotal.Font = new System.Drawing.Font("Segoe UI", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtTotal.Location = new System.Drawing.Point(879, 383);
            this.txtTotal.Name = "txtTotal";
            this.txtTotal.ReadOnly = true;
            this.txtTotal.Size = new System.Drawing.Size(214, 31);
            this.txtTotal.TabIndex = 18;
            this.txtTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.Location = new System.Drawing.Point(770, 386);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(103, 25);
            this.lblTotal.TabIndex = 19;
            this.lblTotal.Text = "Tổng tiền:";
            this.lblTotal.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblCurrency
            // 
            this.lblCurrency.AutoSize = true;
            this.lblCurrency.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrency.Location = new System.Drawing.Point(1099, 388);
            this.lblCurrency.Name = "lblCurrency";
            this.lblCurrency.Size = new System.Drawing.Size(33, 23);
            this.lblCurrency.TabIndex = 20;
            this.lblCurrency.Text = "(đ)";
            this.lblCurrency.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // ComboUserControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.comboInfo);
            this.Controls.Add(this.comboList);
            this.Name = "ComboUserControl";
            this.Size = new System.Drawing.Size(1150, 839);
            this.Load += new System.EventHandler(this.ComboUserControl_Load);
            this.comboList.ResumeLayout(false);
            this.comboList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dtgComboList)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.bdsCombo)).EndInit();
            this.comboInfo.ResumeLayout(false);
            this.comboInfo.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox comboList;
        private System.Windows.Forms.DataGridView dtgComboList;
        private System.Windows.Forms.BindingSource bdsCombo;
        private System.Windows.Forms.TextBox txtSearchCombo;
        private System.Windows.Forms.Label lblSearchCombo;
        private System.Windows.Forms.GroupBox comboInfo;
        private System.Windows.Forms.Button btnInsert;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnBrowse;
        private System.Windows.Forms.TextBox txtComboImage;
        private System.Windows.Forms.Label lblComboImage;
        private System.Windows.Forms.TextBox txtComboName;
        private System.Windows.Forms.Label lblComboName;
        private System.Windows.Forms.DataGridViewTextBoxColumn idDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn comboNameDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn cImageDataGridViewTextBoxColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn totalDataGridViewTextBoxColumn;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnInsertProduct;
        private System.Windows.Forms.Button btnUpdateProductQuantity;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblCurrency;
    }
}
