using Microsoft.AspNetCore.Mvc;

namespace Media.Areas.Admin.Controllers
{
    public class ProjectController:Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
