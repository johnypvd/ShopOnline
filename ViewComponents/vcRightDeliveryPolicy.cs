using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopOnline.Models;

namespace ShopOnline.ViewComponents
{
    public class vcRightDeliveryPolicy : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
