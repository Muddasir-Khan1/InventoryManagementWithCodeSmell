using InventoryManagementSystem_v1.Models;
using System.Linq;
using System.Web.Mvc;

namespace InventoryManagementSystem_v1.Controllers
{
    public class PurchaseController : BaseController
    {
        Inventory_management_v1Entities1 db = new Inventory_management_v1Entities1();

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult DisplayPurchase()
        {
            var list = db.Purchases.OrderByDescending(x => x.id).ToList();
            return View(list);
        }

        [HttpGet]
        public ActionResult PurchaseProduct()
        {
            // CODE SMELL: dropdown query duplicated (same line exists in SaleController)
            ViewBag.ProductName = new SelectList(db.Products.Select(x => x.Product_name).ToList());
            return View(new Purchase());
        }

        [HttpPost]
        public ActionResult PurchaseProduct(Purchase pur)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductName = new SelectList(db.Products.Select(x => x.Product_name).ToList());
                return View(pur);
            }

            // Add the purchase record
            db.Purchases.Add(pur);
            db.SaveChanges();

            // CODE SMELL: product-quantity update logic copied into the controller (increase)
            int purchasedQty = 0;
            int.TryParse(pur.Purchase_qnty, out purchasedQty);
            var product = db.Products.FirstOrDefault(x => x.Product_name == pur.Purchase_prod);
            if (product != null)
            {
                int currentQty = 0;
                int.TryParse(product.Product_qnty, out currentQty);
                int newQty = currentQty + purchasedQty;
                product.Product_qnty = (newQty < 0 ? 0 : newQty).ToString();
                db.SaveChanges();
            }

            return RedirectToAction("DisplayPurchase");
        }

        [HttpGet]
        public ActionResult Edit(int id)
        {
            var p = db.Purchases.SingleOrDefault(x => x.id == id);
            ViewBag.ProductName = new SelectList(db.Products.Select(x => x.Product_name).ToList());
            return View(p);
        }

        [HttpPost]
        public ActionResult Edit(Purchase pur)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.ProductName = new SelectList(db.Products.Select(x => x.Product_name).ToList());
                return View(pur);
            }

            var existing = db.Purchases.SingleOrDefault(x => x.id == pur.id);
            if (existing != null)
            {

                int oldQty = 0;
                int.TryParse(existing.Purchase_qnty, out oldQty);
                var oldProduct = db.Products.FirstOrDefault(x => x.Product_name == existing.Purchase_prod);
                if (oldProduct != null)
                {
                    int currentQty = 0;
                    int.TryParse(oldProduct.Product_qnty, out currentQty);
                    int newQty = currentQty - oldQty;
                    oldProduct.Product_qnty = (newQty < 0 ? 0 : newQty).ToString();
                    db.SaveChanges();
                }

                int addQty = 0;
                int.TryParse(pur.Purchase_qnty, out addQty);
                var newProduct = db.Products.FirstOrDefault(x => x.Product_name == pur.Purchase_prod);
                if (newProduct != null)
                {
                    int currentQty = 0;
                    int.TryParse(newProduct.Product_qnty, out currentQty);
                    int newQty = currentQty + addQty;
                    newProduct.Product_qnty = (newQty < 0 ? 0 : newQty).ToString();
                    db.SaveChanges();
                }
                existing.Purchase_date = pur.Purchase_date;
                existing.Purchase_prod = pur.Purchase_prod;
                existing.Purchase_qnty = pur.Purchase_qnty;
                db.SaveChanges();
            }

            return RedirectToAction("DisplayPurchase");
        }

        [HttpGet]
        public ActionResult Details(int id)
        {
            var p = db.Purchases.SingleOrDefault(x => x.id == id);
            return View(p);
        }

        [HttpGet]
        public ActionResult Delete(int id)
        {
            var p = db.Purchases.SingleOrDefault(x => x.id == id);
            return View(p);
        }

        [HttpPost]
        public ActionResult Delete(Purchase pur)
        {
            var p = db.Purchases.SingleOrDefault(x => x.id == pur.id);
            if (p != null)
            {
            
                int qty = 0;
                int.TryParse(p.Purchase_qnty, out qty);
                var product = db.Products.FirstOrDefault(x => x.Product_name == p.Purchase_prod);
                if (product != null)
                {
                    int currentQty = 0;
                    int.TryParse(product.Product_qnty, out currentQty);
                    int newQty = currentQty - qty;
                    product.Product_qnty = (newQty < 0 ? 0 : newQty).ToString();
                    db.SaveChanges();
                }

                db.Purchases.Remove(p);
                db.SaveChanges();
            }

            return RedirectToAction("DisplayPurchase");
        }
    }
}
