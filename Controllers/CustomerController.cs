using Invoice_System_Project_18_02.Models;
using Microsoft.AspNetCore.Mvc;

namespace Invoice_System_Project_18_02.Controllers
{
    public class CustomerController : Controller
    {
        InvoiceSystemContext db;

        public CustomerController()
        {
            db = new InvoiceSystemContext();
        }
        public IActionResult Index()
        {
            ViewData["customers"] = db.Tblcustomers.ToList();
            ViewBag.btnlabel = "Submit";
            ViewBag.heading = "New Customer";
            ViewBag.btncolor = "btn btn-primary";
            ViewBag.btnstatus = false;
            return View();
        }

        [HttpPost]
        public IActionResult Index(Tblcustomer c)
        {
            db.Tblcustomers.Add(c);
            db.SaveChanges();
            ModelState.Clear();
            ViewData["customers"] = db.Tblcustomers.ToList();
            ViewBag.msg = "customers added successfully";
            ViewBag.btnlabel = "Submit";
            ViewBag.heading = "New Customer";
            ViewBag.btncolor = "btn btn-primary";
            ViewBag.btnstatus = false;
            return View();
        }
        public IActionResult EditCustomer(int id)
        {
            ViewBag.btnlabel = "Update";
            ViewBag.heading = "Update Customer";
            ViewBag.btncolor = "btn btn-info";
            ViewBag.btnstatus = true;
            ViewData["customers"] = db.Tblcustomers.ToList();
            Tblcustomer customer = db.Tblcustomers.Find(id);
            return View(customer);
        }

        [HttpPost]
        public IActionResult EditCustomer(Tblcustomer c)
        {
            db.Tblcustomers.Update(c);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult DeleteCustomer(int id)
        {
            Tblcustomer customer = db.Tblcustomers.Find(id);
            db.Tblcustomers.Remove(customer);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}

