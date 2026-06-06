using InventoryManagementSystem_v1.Models;
using System.Linq;
using System.Web.Mvc;

namespace InventoryManagementSystem_v1.Controllers
{
    public class ProductController : BaseController
    {
       
        Inventory_management_v1Entities1 db = new Inventory_management_v1Entities1();

        public ActionResult Index()
        {
            return View();
        }

        [HttpGet]
        public ActionResult DisplayProduct()
        {
            var list = db.Products.OrderByDescending(x => x.id).ToList();
            return View(list);
        }

        [HttpGet]
        public ActionResult CreateProduct()
        {
            return View();
        }

        [HttpPost]
        public ActionResult CreateProduct(Product pro)
        {
            if (!ModelState.IsValid)
                return View(pro);

            db.Products.Add(pro);
            db.SaveChanges();
            return RedirectToAction("DisplayProduct");
        }

        [HttpGet]
        public ActionResult UpdateProduct(int id)
        {
            var pr = db.Products.SingleOrDefault(x => x.id == id);
            return View(pr);
        }

        [HttpPost]
        public ActionResult UpdateProduct(Product pro)
        {
            if (!ModelState.IsValid)
                return View(pro);

            var existing = db.Products.SingleOrDefault(x => x.id == pro.id);
            if (existing != null)
            {
                existing.Product_name = pro.Product_name;
                existing.Product_qnty = pro.Product_qnty;
                db.SaveChanges();
            }
            return RedirectToAction("DisplayProduct");
        }

        [HttpGet]
        public ActionResult ProductDetail(int id)
        {
            var pro = db.Products.SingleOrDefault(x => x.id == id);
            return View(pro);
        }

        [HttpGet]
        public ActionResult DeleteProduct(int id)
        {
            var pro = db.Products.SingleOrDefault(x => x.id == id);
            return View(pro);
        }

        [HttpPost]
        public ActionResult DeleteProduct(Product pro)
        {
            var item = db.Products.SingleOrDefault(x => x.id == pro.id);
            if (item != null)
            {
                db.Products.Remove(item);
                db.SaveChanges();
            }
            return RedirectToAction("DisplayProduct");
        }
    }
}
