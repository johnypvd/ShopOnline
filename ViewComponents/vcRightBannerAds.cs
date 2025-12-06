using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopOnline.Models;

namespace ShopOnline.ViewComponents
{
    public class vcRightBannerAds : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
