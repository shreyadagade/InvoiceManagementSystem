using Invoice_System_Project_18_02.Models;
using Microsoft.AspNetCore.Mvc;

namespace Invoice_System_Project_18_02.Controllers
{
    public class ProductController : Controller
    {
        InvoiceSystemContext db;

        public ProductController()
        {
            db = new InvoiceSystemContext();
        }
        public IActionResult Index()
        {
            return View();
        }
        public JsonResult GetProducts()
        {
            List<ProductModel> lst = new List<ProductModel>();

           foreach(Tblproduct pr in db.Tblproducts.ToList())
           {
                ProductModel p = new ProductModel()
                {
                    ProductId = pr.ProductId,
                    ProductName = pr.ProductName,
                    Rate = (float)pr.Rate,
                    Gst = (float)pr.Gst,
                    StockQuantity = (int)pr.StockQuantity
                };
                lst.Add(p);
           }
           return Json(lst);
        }

        [HttpGet]
        public JsonResult GetProduct(int id)
        {
            Tblproduct pr = db.Tblproducts.Find(id);
            ProductModel p = new ProductModel()
            {
                ProductId = pr.ProductId,
                ProductName = pr.ProductName,
                Rate = (float)pr.Rate,
                Gst = (float)pr.Gst,
                StockQuantity = (int) pr.StockQuantity
            };
            return Json(p);
        }

        [HttpPost]
        public string AddProducts([FromBody] ProductModel p)
        {
            Tblproduct pr = new Tblproduct()
            {
                ProductName = p.ProductName,
                Rate = (float) p.Rate,
                Gst = (float) p.Gst,
                StockQuantity = (int) p.StockQuantity
            };

            db.Tblproducts.Add(pr);
            db.SaveChanges();
            return "Product Added Successfully";
        }

        [HttpPost]
        public string UpdateProduct([FromBody] ProductModel p)
        {
            Tblproduct pr = new Tblproduct()
            {
                ProductId = p.ProductId,
                ProductName = p.ProductName,
                Rate = (float)p.Rate,
                Gst = (float)p.Gst,
                StockQuantity = p.StockQuantity
            };

            db.Tblproducts.Update(pr);
            db.SaveChanges();
            return "Update Product Successfully";
        }

        [HttpPost]
        public string DeleteProduct(int id)
        {
            Tblproduct p = db.Tblproducts.Find(id);
            db.Tblproducts.Remove(p);
            db.SaveChanges();
            return " Product Deleted Successfully";
        }
    }
}
