using Repository.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Repositories
{
    public class StockLogRepository : Repository<StockLog>
    {
        public StockLogRepository() : base () { }

        public SaleManagementEntities context
        {
            get { return Context as SaleManagementEntities; }
        }

        #region Admin
        public List<StockLog> getStockLogByProductIdFromTo(int productId, DateTime fromDate, DateTime toDate)
        {
            var result = from p in context.StockLogs
                         where p.C_TimeStamp >= fromDate && p.C_TimeStamp <= toDate && p.ProductId == productId
                         select p;

            return result.ToList();
        }
        #endregion

        #region Client
        #endregion



    }
}
