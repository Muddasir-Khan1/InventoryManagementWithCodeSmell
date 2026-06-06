using InventoryManagementSystem_v1.Models;
using System.Linq;
using System.Web.Mvc;

namespace InventoryManagementSystem_v1.Controllers
{
    public class SaleController : BaseController
    {
        Inventory_management_v1Entities1 db = new Inventory_management_v1Entities1();

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult DisplaySale()
        {
            var list = db.Sales.OrderByDescending(x => x.id).ToList();
            return View(list);
        }

        [HttpGet]
        public ActionResult SaleProduct()
        {
            // CODE SMELL: dropdown query duplicated (same line exists in PurchaseController)
            ViewBag.ProductName = new SelectList(db.Products.Select(x => x.Product_name).ToList());
            return View(new Sale());
        }

        [HttpPost]
        public ActionResult SaleProduct(Sale s)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductName = new SelectList(db.Products.Select(x => x.Product_name).ToList());
                return View(s);
            }

            db.Sales.Add(s);
            db.SaveChanges();

            int soldQty = 0;
            int.TryParse(s.Sale_qnty, out soldQty);
            var product = db.Products.FirstOrDefault(x => x.Product_name == s.Sale_prod);
            if (product != null)
            {
                int currentQty = 0;
                int.TryParse(product.Product_qnty, out currentQty);
                int newQty = currentQty - soldQty;
                product.Product_qnty = (newQty < 0 ? 0 : newQty).ToString();
                db.SaveChanges();
            }

            return RedirectToAction("DisplaySale");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var s = db.Sales.SingleOrDefault(x => x.id == id);
            ViewBag.ProductName = new SelectList(db.Products.Select(x => x.Product_name).ToList());
            return View(s);
        }

        [HttpPost]
        public ActionResult Edit(Sale sale)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductName = new SelectList(db.Products.Select(x => x.Product_name).ToList());
                return View(sale);
            }

            var existing = db.Sales.SingleOrDefault(x => x.id == sale.id);
            if (existing != null)
            {
               
                int oldQty = 0;
                int.TryParse(existing.Sale_qnty, out oldQty);
                var oldProduct = db.Products.FirstOrDefault(x => x.Product_name == existing.Sale_prod);
                if (oldProduct != null)
                {
                    int currentQty = 0;
                    int.TryParse(oldProduct.Product_qnty, out currentQty);
                    int newQty = currentQty + oldQty;
                    oldProduct.Product_qnty = (newQty < 0 ? 0 : newQty).ToString();
                    db.SaveChanges();
                }

                int deductQty = 0;
                int.TryParse(sale.Sale_qnty, out deductQty);
                var newProduct = db.Products.FirstOrDefault(x => x.Product_name == sale.Sale_prod);
                if (newProduct != null)
                {
                    int currentQty = 0;
                    int.TryParse(newProduct.Product_qnty, out currentQty);
                    int newQty = currentQty - deductQty;
                    newProduct.Product_qnty = (newQty < 0 ? 0 : newQty).ToString();
                    db.SaveChanges();
                }

                existing.Sale_date = sale.Sale_date;
                existing.Sale_prod = sale.Sale_prod;
                existing.Sale_qnty = sale.Sale_qnty;
                db.SaveChanges();
            }

            return RedirectToAction("DisplaySale");
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var s = db.Sales.SingleOrDefault(x => x.id == id);
            return View(s);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var s = db.Sales.SingleOrDefault(x => x.id == id);
            return View(s);
        }

        [HttpPost]
        public ActionResult Delete(Sale s)
        {
            var sale = db.Sales.SingleOrDefault(x => x.id == s.id);
            if (sale != null)
            {
    
                int qty = 0;
                int.TryParse(sale.Sale_qnty, out qty);
                var product = db.Products.FirstOrDefault(x => x.Product_name == sale.Sale_prod);
                if (product != null)
                {
                    int currentQty = 0;
                    int.TryParse(product.Product_qnty, out currentQty);
                    int newQty = currentQty + qty;
                    product.Product_qnty = (newQty < 0 ? 0 : newQty).ToString();
                    db.SaveChanges();
                }

                db.Sales.Remove(sale);
                db.SaveChanges();
            }

            return RedirectToAction("DisplaySale");
        }
    }
}
