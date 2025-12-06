using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ShopOnline.Models;

namespace ShopOnline.ViewComponents
{
    public class PagingDatasource
    {
        public string PageFirstUrl { get; set; } = string.Empty;
        public string PageLastUrl { get; set; }  = string.Empty;
        public string PageBackUrl { get; set; }  = string.Empty;
        public string PageNextUrl { get; set; }  = string.Empty;
        public Dictionary<int, string> PageNumbers { get; set; } = new Dictionary<int, string>();
        public int Page { get; set; } = 1;
    }

    public class vcPaging : ViewComponent
    {
        //Url có dạng: san-pham/catid/1/page/{0}
        public IViewComponentResult Invoke(int totals, int pageSize, int page, string url)
        {
            int totalPages = (int)Math.Ceiling((double)totals /pageSize);
            int pageFirst = 1;
            int pageLast = totalPages;
            
            int pageBack = page - 1;
            if (page < 1)
            {
                pageBack = 1;
            }

            int pageNext = page + 1;
            if (pageNext > pageLast)
            {
                pageNext = pageLast;
            }

            string pageFirstUrl = string.Format(url, pageFirst);
            string pageLastUrl = string.Format(url, pageLast);
            string pageBackUrl = string.Format(url, pageBack);
            string pageNextUrl = string.Format(url, pageNext);

            Dictionary<int, string> pageNumbers = new Dictionary<int, string>();
            for (int i = pageFirst; i <= pageLast; i++)
            {
                pageNumbers.Add(i, string.Format(url, i));
            }

            PagingDatasource data = new PagingDatasource();
            data.PageFirstUrl = pageFirstUrl;
            data.PageLastUrl = pageLastUrl;
            data.PageBackUrl = pageBackUrl;
            data.PageNextUrl = pageNextUrl;
            data.PageNumbers = pageNumbers;
            data.Page = page;

            return View(data);
        }
    }
}
