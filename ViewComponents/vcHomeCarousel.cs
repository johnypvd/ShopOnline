using Microsoft.AspNetCore.Mvc;
using ShopOnline.Models;

namespace ShopOnline.ViewComponents
{
    public class vcHomeCarousel : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            DBContext db = new DBContext();
            //C1 Lamda expression:
            var data = db.Pictures
                         .Where(x => x.PictureCategoryId == 1 && x.Status == true)
                         .OrderBy(x => x.Position)
                         .ToList();

            return View(data);
        }
    }
}
