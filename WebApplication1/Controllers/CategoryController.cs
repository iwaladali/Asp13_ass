using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    public class CategoryController : Controller
    {
        ApplicationDbContext context=new ApplicationDbContext();
        public ActionResult Index()
        {
            var cat = context.Categories;

            return View("Index",cat);
        }
        public ActionResult Details(int id)
        {
            var cat = context.Categories.Find(id);
            return View("Details",cat);
        }
        public ActionResult Create(Category cat)
        {

            context.Categories.Add(cat);
            context.SaveChanges();
            return View("Create");
        }
        public ActionResult Delete(int id)
        {
          
            Category cate = context.Categories.Find(id);
            if(cate!=null)
            context.Categories.Remove(cate);
            context.SaveChanges();
            var cat = context.Categories;
            return View("Index",cat);
        }
    }
}
