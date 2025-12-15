using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WebApplication2mvc.Data;
using WebApplication2mvc.Models;
using IHostingEnvironment = Microsoft.AspNetCore.Hosting.IHostingEnvironment;

namespace WebApplication2mvc.Controllers
{
    [Authorize]
    public class ItemsController : Controller
    {

        public ItemsController(AppdbContext db, IHostingEnvironment host)
        {
            _db = db;
            _host = host;
        }

        private readonly IHostingEnvironment _host;
        private readonly AppdbContext _db;

        public IActionResult Index()
        {
            IEnumerable<Item> itemsList = _db.Items.Include(c => c.Category).ToList();

            return View(itemsList);
        }
        //get
        public IActionResult New()
        {
            createSelectList();
            return View();
        }
        //post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult New(Item item)
        {

            if (ModelState.IsValid)
            {
                string fileName = string.Empty;
                if(item.clientFile != null)
                {
                    string myUpload = Path.Combine(_host.WebRootPath, "images");
                    fileName = item.clientFile.FileName;
                    string fullPath = Path.Combine(myUpload, fileName);
                    item.clientFile.CopyTo(new FileStream(fullPath, FileMode.Create));
                    item.imagesPath = fileName;
                }

                _db.Items.Add(item);
                _db.SaveChanges();
               
                TempData["Message"] = "Item added successfully";
                return RedirectToAction("Index");
            }
            else
            {
                return View(item);
            }
        }
        public void createSelectList(int selectId = 1)
        {
            //List<Category> categories = new List<Category> {
            //  new Category() {Id = 0, Name = "Select Category"},
            //  new Category() {Id = 1, Name = "Computers"},
            //  new Category() {Id = 2, Name = "Mobiles"},
            //  new Category() {Id = 3, Name = "Electric machines"},
            //};
            List<Category> categories = _db.Categories.ToList();
            SelectList listItems = new SelectList(categories, "Id", "Name", selectId);
            ViewBag.CategoryList = listItems;
        }


        //get
        public IActionResult Edit(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            var item = _db.Items.Find(Id);
            createSelectList(item.CategoryId);
            return View(item);
        }
        //post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Item item)
        {
            if (ModelState.IsValid)
            {
                var existingItem = _db.Items.Find(item.Id);
                if (existingItem == null) return NotFound();
                existingItem.Name = item.Name;
                existingItem.Price = item.Price;
                existingItem.CategoryId = item.CategoryId;

                if (item.clientFile != null)
                {
                    string myUpload = Path.Combine(_host.WebRootPath, "images");
                    string fileName = item.clientFile.FileName;
                    string fullPath = Path.Combine(myUpload, fileName);
                    item.clientFile.CopyTo(new FileStream(fullPath, FileMode.Create));
                    existingItem.imagesPath = fileName;
                }
          
                _db.SaveChanges();
                TempData["Message"] = "Item updated successfully";
                return RedirectToAction("Index");
            }
            else
            {
                return View(item);
            }
        }


        public IActionResult Delete(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            var item = _db.Items.Find(Id);
            createSelectList(item.CategoryId);
            return View(item);
        }
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteItem(Item item)
        {
            if (item == null)
            {
                return NotFound();
            }
                _db.Remove(item);
                _db.SaveChanges();
            TempData["Message"] = "Item deleted successfully";
            return RedirectToAction("Index");
        }


    }
}
