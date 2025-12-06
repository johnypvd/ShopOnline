using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopOnline.Models;

namespace ShopOnline.ViewComponents
{
    public class vcProductRelated : ViewComponent
    {
        public IViewComponentResult Invoke(int? catID)
        {
            DBContext db = new DBContext();
            var data = db.Products
                         .Where(x => x.Status == true && x.ProductCategoryId == catID)
                         .OrderByDescending(x => Guid.NewGuid())
                         .Take(10)
                         .ToList();
            return View(data);
        }
    }
}
