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
    public partial class StockStatisticUserControl : UserControl
    {
        public StockStatisticUserControl()
        {
            InitializeComponent();
        }

        private void StockStatistic_Load(object sender, EventArgs e)
        {
            loadData();
        }

        private void loadData()
        {
            object[] row = new object[] { "id", "test", 10 };

            for (int i = 0;i < 4;i++)
            {
                dtgProductList.Rows.Add(row);
            }
        }

        #region PRODUCT
        #endregion

        #region STOCK STATISTIC
        #endregion
    }
}
