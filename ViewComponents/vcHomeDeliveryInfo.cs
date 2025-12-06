using Microsoft.AspNetCore.Mvc;

namespace ShopOnline.ViewComponents
{
    public class vcHomeDeliveryInfo : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
