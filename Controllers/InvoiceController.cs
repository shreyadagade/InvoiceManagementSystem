using Microsoft.AspNetCore.Mvc;
using Invoice_System_Project_18_02.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace Invoice_System_Project_18_02.Controllers
{
    public class InvoiceController : Controller
    {
        InvoiceSystemContext db;
        public InvoiceController()
        {
            db = new InvoiceSystemContext();
        }
        public IActionResult Index()
        {
            ViewBag.customers = new SelectList(db.Tblcustomers.ToList(), "CustomerId", "CustomerName");
            ViewBag.products = new SelectList(db.Tblproducts.ToList(), "ProductId", "ProductName");
            return View();
        }
        public IActionResult AllInvoices()
        {
            List<InvoiceModel> lst = GetAllInvoices();
            return View(lst);
        }

        [HttpPost]
        public string GenerateInvoice([FromBody] TblinvoiceDetail d)
        {
            db.TblinvoiceDetails.Add(d);
            db.SaveChanges();
            return "Invoice generated successfully";
        }

        public List<InvoiceModel> GetAllInvoices()
        {
            List<InvoiceModel> lst = new List<InvoiceModel>();
            foreach (TblinvoiceDetail d in db.TblinvoiceDetails.ToList())
            {
                InvoiceModel m = GetInvoiceModel(d);
                lst.Add(m);
            }
            return lst;
        }

        public IActionResult PayNow(int id)
        {
            TblinvoiceDetail d = db.TblinvoiceDetails.Find(id);
            InvoiceModel m = GetInvoiceModel(d);
            ViewData["invoice"] = m;
            TblinvoicePayment p = new TblinvoicePayment() { InvoiceId = id };

            return View(p);
        }

        [HttpPost]
        public IActionResult PayNow(TblinvoicePayment p)
        {
            db.TblinvoicePayments.Add(p);
            db.SaveChanges();
            ModelState.Clear();
            ViewBag.msg = "Payment accepted successfully";
            TblinvoiceDetail d = db.TblinvoiceDetails.Find(p.InvoiceId);
            InvoiceModel m = GetInvoiceModel(d);
            ViewData["invoice"] = m;
            TblinvoicePayment pr = new TblinvoicePayment() { InvoiceId = d.InvoiceId };
            return View(pr);
        }

        public IActionResult ViewInvoice(int id)
        {
            // TblinvoiceDetail d = GetInvoiceById(id);
            TblinvoiceDetail d = db.TblinvoiceDetails.Find(id);
            Tblcustomer c = db.Tblcustomers.Find(d.CustomerId);
            List<TblinvoicePayment> payments = db.TblinvoicePayments.Where(e => e.InvoiceId.Equals(id)).ToList();
            List<TblinvoiceProduct> products = db.TblinvoiceProducts.Where(e => e.InvoiceId.Equals(id)).ToList();
            List<TblinvoiceProduct> lst = new List<TblinvoiceProduct>();
            foreach (TblinvoiceProduct p in products)
            {
                Tblproduct pr = db.Tblproducts.Find(p.ProductId);
                p.Product = pr;
                lst.Add(p);
            }
            ViewData["payments"] = payments;
            ViewData["products"] = lst;
            ViewData["customer"] = c;
            return View(d);
        }

        public InvoiceModel GetInvoiceModel(TblinvoiceDetail d)
        {
            //            TblinvoiceDetail d = db.TblinvoiceDetails.Find(id);
            Tblcustomer c = db.Tblcustomers.Find(d.CustomerId);
            float total_amount = (float)d.TotalAmount;
            float paid_amount = 0, remaining_amount = 0;
            List<TblinvoicePayment> payments = db.TblinvoicePayments.Where(e => e.InvoiceId.Equals(d.InvoiceId)).ToList();

            if (payments != null)
            {
                paid_amount = (float)payments.Sum(e => e.PaymentAmount);
            }
            remaining_amount = total_amount - paid_amount;
            string status = "";
            if (paid_amount == 0)
            {
                status = "Un Paid";
            }
            else if (paid_amount > 0 && paid_amount < total_amount)
            {
                status = "Partial Paid";
            }
            else
            {
                status = "Paid";
            }
            InvoiceModel m = new InvoiceModel()
            {
                InvoiceId = d.InvoiceId,
                InvoiceDate = (DateTime)d.InvoiceDate,
                CustomerId = c.CustomerId,
                CustomerName = c.CustomerName,
                TotalAmount = total_amount,
                PaidAmount = paid_amount,
                RemainingAmount = remaining_amount,
                Status = status

            };
            return m;
        }
        public TblinvoiceDetail GetInvoiceById(int id)
        {
            TblinvoiceDetail d = db.TblinvoiceDetails.Find(id);
            Tblcustomer c = db.Tblcustomers.Find(d.CustomerId);
            List<TblinvoiceProduct> products = new List<TblinvoiceProduct>();
            foreach (TblinvoiceProduct pr in db.TblinvoiceProducts.Where(e => e.InvoiceId.Equals(d.InvoiceId)).ToList())
            {
                Tblproduct product = db.Tblproducts.Find(pr.ProductId);
                pr.Product = product;
                products.Add(pr);
            }
            List<TblinvoicePayment> payments = db.TblinvoicePayments.Where(e => e.InvoiceId.Equals(d.InvoiceId)).ToList();
            d.Customer = c;
            d.TblinvoiceProducts = products;
            d.TblinvoicePayments = payments;
            return d;
        }

    }
}
