using Microsoft.AspNetCore.Mvc;

namespace Ecomres.Controllers;
    using Ecomres.Models;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

public class ProductsController : Controller
    {
        //public IActionResult Index()
        //{
        //    return View();
        //}
        public ViewResult Index()
        {
            return View();
        }
        public ActionResult GetResult( int id)
        {
        if (id == 0)
            return NotFound();
        if (id == 1)
            return Ok();
        List <Product> products = new List <Product> ();
        {
            new Product() { Id = 1, Name = "p1" };
            new Product() { Id = 1, Name = "p1" };
            new Product() { Id = 1, Name = "p1" };
            new Product() { Id = 1, Name = "p1" };
        };
            return Json(products);
        }
      public RedirectToActionResult Redirect()
    {
        return RedirectToAction("Index");
    }
    public ContentResult Content()
    {
        return Content(" <h1>Hello content Result <h1/>","text/html");
    
    }

   public RedirectResult RedirectFacebook()
    {
        return Redirect("https://www.facebook.com/");
    }
}

