using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang_Admin.UserControls
{
    public partial class ProductUserControl : UserControl
    {
        #region CUSTOM VARIABLES
        private OpenFileDialog openFileDialog = new OpenFileDialog();
        #endregion

        public ProductUserControl()
        {
            InitializeComponent();
        }

        private void ProductUserControl_Load(object sender, EventArgs e)
        {
            tabControl.SelectedTab = productTab;
        }

        #region PRODUCT

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            // to where your opendialog box get starting location
            openFileDialog.InitialDirectory = "C://Desktop";

            // opendialog box title name
            openFileDialog.Title = "Chọn hình ảnh";

            // which type image format you want to upload in database
            openFileDialog.Filter = "Image Only(*.jpg; *.jpeg; *.gif; *.bmp; *.png)|*.jpg; *.jpeg; *.gif; *.bmp; *.png";

            // FilterIndex property represents the index of the filter currently selected in the file dialog box.
            openFileDialog.FilterIndex = 1;

            try
            {
                if (openFileDialog.ShowDialog() == System.Windows.Forms.DialogResult.OK)
                {
                    if (openFileDialog.CheckFileExists)
                    {
                        string path = System.IO.Path.GetFullPath(openFileDialog.FileName);
                        txtProductImage.Text = path;
                    }
                }
            }
            catch (Exception ex)
            {
                // it will give if file is already exits..
                MessageBox.Show(ex.Message);
            }
        }

        #endregion

        #region PRODUCT TYPE
        #endregion
    }
}
