using Microsoft.AspNetCore.Mvc;
using MVC_CRUD.Models;

namespace MVC_CRUD.Controllers
{
    public class CategoryController : Controller
    {
       
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Category category)
        {
           
            return View();
        }
        public IActionResult Details(int id)
        {
            Category category = new Category();
            return View(category);
        }

        
        public IActionResult Delete(int id)
        {
            return View();
        }

     
        [HttpPost]
        public IActionResult DeleteConfirmed(int id)
        {
       
            return RedirectToAction("Create");
        }
    }
}

