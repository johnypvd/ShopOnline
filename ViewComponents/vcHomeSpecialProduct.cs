using Microsoft.AspNetCore.Mvc;

namespace ShopOnline.ViewComponents
{
    public class vcHomeSpecialProduct : ViewComponent
    {
        public IViewComponentResult Invoke()
        {
            return View();
        }
    }
}
