using Purchases.Models;
using Purchases.MyLogic;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace Purchases.Controllers
{
    public class AccountSubsController : Controller
    {
        private readonly Entities db;
        private SharedClass obj;
        private TreeClass treeObj;

        // constructor
        public AccountSubsController()
        {
            db = new Entities();
            obj = new SharedClass();
            treeObj = new TreeClass();
        }

        // GET: StatementNotes
        public ActionResult Index()
        {
            var notes = obj.GetFinancialStatementNotes();
            ViewBag.FinancialStatementNotes = new SelectList(notes, "id", "text");

            return View();
        }

        public ActionResult LoadData()
        {
            var data = db.AccountSubs
                            .AsNoTracking()
                            .Where(q=> q.FinancialStatementNoteId != null || q.FinancialStatementNoteId > 0)
                            .Select(q => new
                            {
                                Id = q.Id,
                                AccTreeId = q.AccTreeId,
                                AccName = q.AccountTree.AccName,
                                AccParent = q.AccountTree.AccParent,
                                AccParentName = "",
                                AccountNature = q.AccountTree.AccountNature.Name,
                                ReportTitle = q.FinancialStatementNote.ReportTitle ?? "غير مدخل",
                                FinancialStatementNoteId = q.FinancialStatementNoteId,
                            })
                            .ToList()
                            .Select(q => new
                            {
                                q.Id,
                                q.AccTreeId,
                                q.AccName,
                                q.AccParent,
                                AccParentName = treeObj.GetParentName(q.AccParent),
                                q.AccountNature,
                                q.ReportTitle,
                                q.FinancialStatementNoteId
                            })
                            .ToList();

            return Json(data, JsonRequestBehavior.AllowGet);
        }

        public ActionResult Update(int FinancialStatementNoteId, int accSubId)
        {
            try
            {
                if (accSubId <= 0 || FinancialStatementNoteId <= 0)
                    return Json(new { Message = "لم يتم اختيار أي حسابات", Title = "تنبيه", Status = "warning" });

                var account = db.AccountSubs.Find(accSubId);

                account.FinancialStatementNoteId = FinancialStatementNoteId;

                db.SaveChanges();

                return Json(new { Message = "تمت عملية التعديل بنجاح", Title = "نجاح", Status = "success" });
            }
            catch
            {
                return Json(new { Message = "حدث خطأ أثناء عملية التعديل", Title = "خطأ", Status = "error" });
            }
        }
    }
}