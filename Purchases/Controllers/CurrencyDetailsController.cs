using Purchases.Models;
using Purchases.MyLogic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity;
using Microsoft.AspNet.Identity;

namespace Purchases.Controllers
{
    public class CurrencyDetailsController : Controller
    {
        private Entities db = new Entities();
        private TreeClass trcls = new TreeClass();
        private SharedClass sh = new SharedClass();
        private string userYear = "";

        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            base.OnActionExecuting(filterContext);
            var userId = User.Identity.GetUserId();
            userYear = sh.GetUserCurrentFinancialCycleYear(userId);
        }

        // GET: CurrencyDetails
        public ActionResult Index()
        {
            ViewBag.Year = userYear;
            return View();
        }
        
        public ActionResult LoadData()
        {
            var userId = User.Identity.GetUserId();
            var year = sh.GetUserCurrentFinancialCycleYear(userId);

            var data = db.CurrencyDetails
                                    .Where(q => q.DateOfExchangeRate.Value.Year.ToString() == year)
                                    .Select(c => new
                                    {
                                        Id = c.Id,
                                        Year = c.Year,
                                        Month = c.Month,
                                        ExchangeRate = c.ExchangeRate,
                                        CurrencyTypeId = c.CurrencyTypeId,
                                        DateOfExchangeRate = c.DateOfExchangeRate,
                                        CurrencyType = c.CurrencyType.Name
                                    })
                                    .ToList()
                                    .Select(c => new
                                    {
                                        c.Id,
                                        c.Year,
                                        c.Month,
                                        c.ExchangeRate,
                                        c.CurrencyTypeId,
                                        DateOfExchangeRate = sh.configDate(c.DateOfExchangeRate),
                                        c.CurrencyType
                                    })
                                    .ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }
        
        [HttpPost]
        public ActionResult Create(int CurrencyTypeId, decimal ExchangeRate, DateTime ExchangeDate)
        {
            try
            {
                if (!db.CurrencyTypes.Any(x => x.Id == CurrencyTypeId && x.IsLocalCurrency == true))
                {
                    if (!db.CurrencyDetails.Any(x => x.CurrencyTypeId == CurrencyTypeId && x.DateOfExchangeRate == ExchangeDate))
                    {
                        CurrencyDetail obj = new CurrencyDetail();

                        obj.CurrencyTypeId = CurrencyTypeId;
                        obj.ExchangeRate = ExchangeRate;
                        obj.DateOfExchangeRate = ExchangeDate;
                        obj.Month = ExchangeDate.Month;
                        obj.Year = ExchangeDate.Year;
                        obj.IsActive = true;

                        db.CurrencyDetails.Add(obj);
                        db.SaveChanges();

                        return Json(new { Message = " تمت عملية الحفظ بنجاح ", Title = "نجاح", Status = "success" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Message = "يوجد سعر صرف لهذه العملة في هذا الشهر...يمكنك التعديل فقط", Title = "خطأ", Status = "warning" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { Message = "لا يمكن تحديد سعر الصرف للعملة المحلية", Title = "خطأ", Status = "error" }, JsonRequestBehavior.AllowGet);
                }
            }catch(Exception e)
            {
                return Json(new { Message = " عفوا حدث خطأ اثناء العملية (Exception)", Title = "خطأ", Status = "error" }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult Update(int Id, int CurrencyTypeId, decimal ExchangeRate, DateTime ExchangeDate)
        {
            try
            {
                if (!db.CurrencyTypes.Any(x => x.Id == CurrencyTypeId && x.IsLocalCurrency == true))
                {
                    if (db.CurrencyDetails.Any(x => x.Id == Id || (x.CurrencyTypeId == CurrencyTypeId && x.DateOfExchangeRate == ExchangeDate)))
                    {
                        CurrencyDetail obj = db.CurrencyDetails.Find(Id);

                        obj.CurrencyTypeId = CurrencyTypeId;
                        obj.ExchangeRate = ExchangeRate;
                        obj.DateOfExchangeRate = ExchangeDate;
                        obj.Month = ExchangeDate.Month;
                        obj.Year = ExchangeDate.Year;
                        obj.IsActive = true;

                        db.Entry(obj).State = EntityState.Modified;
                        db.SaveChanges();

                        return Json(new { Message = " تمت عملية الحفظ بنجاح ", Title = "نجاح", Status = "success" }, JsonRequestBehavior.AllowGet);
                    }
                    else
                    {
                        return Json(new { Message = "حدث خطا اثناء عملية التعديل", Title = "خطأ", Status = "warning" }, JsonRequestBehavior.AllowGet);
                    }
                }
                else
                {
                    return Json(new { Message = "لا يمكن تحديد سعر الصرف للعملة المحلية", Title = "خطأ", Status = "error" }, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception e)
            {
                return Json(new { Message = " عفوا حدث خطأ اثناء العملية (Exception)", Title = "خطأ", Status = "error" }, JsonRequestBehavior.AllowGet);
            }
        }
        
        public ActionResult Delete(int Id)
        {
            try
            {
                if(db.CurrencyDetails.Any(x=>x.Id == Id))
                {
                    CurrencyDetail Obj =  db.CurrencyDetails.Find(Id);

                    db.CurrencyDetails.Remove(Obj);
                    db.SaveChanges();

                    return Json(new { Message = " تمت عملية الحذف بنجاح ", Title = "نجاح", Status = "success" }, JsonRequestBehavior.AllowGet);
                }

                return Json(new { Message = "لا يمكن حذف بيانات غير موجودة", Title = "خطأ", Status = "error" }, JsonRequestBehavior.AllowGet);
            }
            catch(Exception e)
            {
                return Json(new { Message = " عفوا حدث خطأ اثناء العملية (Exception) ", Title = "خطأ", Status = "error" }, JsonRequestBehavior.AllowGet);
            }
        }
    }
}