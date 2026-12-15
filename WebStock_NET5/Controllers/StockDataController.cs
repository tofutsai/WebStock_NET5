using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using WebStock_NET5.DAL;
using WebStock_NET5.DTO;
using static WebStock_NET5.Common;

namespace WebStock_NET5.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StockDataController : ControllerBase
    {
        private IStockDataDAL _StockDataDAL;

        public StockDataController(IStockDataDAL stockDataDAL)
        {
            _StockDataDAL = stockDataDAL;
        }

        [HttpPost]
        public JsonResult Read(FormSearch f)
        {
            bool check = true;
            List<StockDataDTO> data = null;
            if (string.IsNullOrEmpty(f.code))
            {
                check = false;
            }
            if (f.dataDate == DateTime.MinValue)
            {
                check = false;
            }
            bool status;
            string msg;
            if (check)
            {
                data = _StockDataDAL.Read(f);
                status = data.Count() > 0 ? true : false;
                msg = status ? "查詢成功!" : "查詢失敗!";
            }
            else
            {
                status = false;
                msg = "資料輸入錯誤!";
            }

            return new JsonResult(new Results<List<StockDataDTO>>
            {
                Success = status,
                Message = msg,
                Data = data,
                TotalCount = status ? data.FirstOrDefault().totalCount : 0
            });

        }
    }
}
