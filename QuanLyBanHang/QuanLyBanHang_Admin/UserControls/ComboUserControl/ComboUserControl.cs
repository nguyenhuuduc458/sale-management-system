using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLyBanHang_Admin.UserControls.ComboUserControl
{
    public partial class ComboUserControl : UserControl
    {
        #region CUSTOM VARIABLES
        OpenFileDialog openFileDialog = new OpenFileDialog();
        #endregion

        public ComboUserControl()
        {
            InitializeComponent();
        }

        private void ComboUserControl_Load(object sender, EventArgs e)
        {

        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            // to where your opendialog box get starting location
            openFileDialog.InitialDirectory = "C://Desktop";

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
                        string filename = System.IO.Path.GetFileName(openFileDialog.FileName);
                        txtComboImage.Text = filename;
                    }
                }
            }
            catch (Exception ex)
            {
                // it will give if file is already exits..
                MessageBox.Show(ex.Message);
            }
        }

        #region COMBO_PRODUCT

        private void btnInsertProduct_Click(object sender, EventArgs e)
        {
            ComboDetailInsertForm form = new ComboDetailInsertForm();
            form.Show();
        }

        private void btnUpdateProductQuantity_Click(object sender, EventArgs e)
        {
            ComboDetailUpdateForm form = new ComboDetailUpdateForm();
            form.Show();
        }
        
        #endregion

    }
}
