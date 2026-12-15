using Microsoft.AspNetCore.Mvc;
using System;
using WebStock_NET5.DAL;
using static WebStock_NET5.Common;

namespace WebStock_NET5.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class StockMemoController : ControllerBase
    {
        private IStockMemoDAL _IStockMemoDAL;
        public StockMemoController(IStockMemoDAL stockMemoDAL)
        {
            _IStockMemoDAL = stockMemoDAL;
        }

        [HttpPost]
        public JsonResult Create(EditMemo editMemo)
        {
            bool check = true;
            if (string.IsNullOrWhiteSpace(editMemo.type))
            {
                check = false;
            }
            if (string.IsNullOrWhiteSpace(editMemo.codes))
            {
                check = false;
            }

            bool status;
            string msg;
            if (check)
            {
                status = _IStockMemoDAL.Create(editMemo.type, editMemo.codes, editMemo.memoContent);
                msg = status ? "更新成功!" : "更新失敗!";
            }
            else
            {
                status = false;
                msg = "資料輸入錯誤!";

            }

            return new JsonResult(new Results<DBNull>
            {
                Success = status,
                Message = msg,
                Data = null,
                TotalCount = status ? 1 : 0
            });
        }
    }
}
