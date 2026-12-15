using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using WebStock_NET5.DAL;
using WebStock_NET5.DTO;
using static WebStock_NET5.Common;

namespace WebStock_NET5.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StockStatisticsController : ControllerBase
    {
        private IStockStatisticsDAL _StockStatisticsDAL;
        public StockStatisticsController(IStockStatisticsDAL stockStatisticsDAL)
        {
            _StockStatisticsDAL = stockStatisticsDAL;
        }
        [HttpPost]
        public JsonResult Read(FormSearch f)
        {
            bool check = true;
            List<StockStatisticsDTO> data = null;
            if (string.IsNullOrEmpty(f.type))
            { check = false; }

            bool status;
            string msg;
            if (check)
            {
                data = _StockStatisticsDAL.Read(f);
                status = data.Count() > 0 ? true : false;
                msg = status ? "查詢成功!" : "查詢失敗!";
            }
            else
            {
                status = false;
                msg = "資料輸入錯誤!";
            }

            return new JsonResult(new Results<List<StockStatisticsDTO>>
            {
                Success = status,
                Message = msg,
                Data = data,
                TotalCount = status ? data.FirstOrDefault().totalCount : 0
            });
        }
    }
}
