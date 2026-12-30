using Microsoft.AspNetCore.Mvc;

namespace Library.Client.Web.Controllers;

public class ShelvesController : Controller
{
    public IActionResult Index() => RedirectToActionPermanent("Index", "Books");

    public IActionResult Details(Guid id, int page = 1)
    {
        if (page > 1)
        {
            return RedirectToActionPermanent("Index", "Books", new { shelfId = id, page });
        }

        return RedirectToActionPermanent("Index", "Books", new { shelfId = id });
    }
}
