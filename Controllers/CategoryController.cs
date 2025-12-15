using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WebApplication2mvc.Models;
using WebApplication2mvc.Repository;
using WebApplication2mvc.Repository.Base;

namespace WebApplication2mvc.Controllers
{


    [Authorize(Roles = clsRoles.roleAdmin)]
    public class CategoryController : Controller
    {
        public CategoryController(IUnitOfWork _myUnit)
        {
      
            myUnit = _myUnit;
        }

        private readonly IUnitOfWork myUnit;
        
        public async Task<IActionResult> Index()
        {
            var oneCat = myUnit.Categories.SelectOne(x => x.Name == "com");

            var allCat = await myUnit.Categories    .FindIdAsync("Items");

            return View(allCat);
        }

        public IActionResult New()
        {
            return View();
        }


        // post
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult New (Category category)
        {
            if (ModelState.IsValid)
            {
                string fileName = string.Empty;
                if (category.clientFile != null)
                {
                    MemoryStream stream = new MemoryStream();
                    category.clientFile.CopyTo(stream);
                    category.dbImage = stream.ToArray();
                }

                myUnit.Categories.AddOne(category);
                return RedirectToAction("Index");
            }
            else
            {
                return View();
            }
        }

        //GET
        public IActionResult Edit(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            var category = myUnit.Categories.FindId(Id.Value);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Category category)
        {
            if (ModelState.IsValid)
            {
                myUnit.Categories.UpdateOne(category);
                return RedirectToAction("Index");
            }
            else
            {
                return View(category);
            }
        }

        //GET
        public IActionResult Delete(int? Id)
        {
            if (Id == null || Id == 0)
            {
                return NotFound();
            }
            var category = myUnit.Categories.FindId(Id.Value);
            if (category == null)
            {
                return NotFound();
            }
            return View(category);
        }

        //POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(Category category)
        {
            myUnit.Categories.DeleteOne(category);
            TempData["Message"] = "category has been deleted successfully";
            return RedirectToAction("Index");
        }

    }
}
