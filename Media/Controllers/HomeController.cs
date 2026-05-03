using Media.Dal;
using Media.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;
using System.Xml.Linq;
using static System.Net.WebRequestMethods;

namespace Media.Controllers
{
    public class HomeController:Controller
    {
        private readonly AppDBContext _db;
        public HomeController(AppDBContext dbContext)
        {
            _db = dbContext;
        }
        public IActionResult Index()
        {
            List<Slider> sliders = new List<Slider>
        {
           new Slider { Id = 1, Title = " Media Agentliyi", Name = "Nurlana", Description = "Platforma maraqlidir", ImageUrl = "slider-dec.png" }
        };

            List<Project> projects = new List<Project>
        {
            new Project { Id = 1, Title = "Website sekilleri", Description = "Bu proyekte  baxin", ImageUrl = "portfolio-01.jpg" ,Category=" marketing"},
           
        };

            HomeVM vm = new HomeVM
            {
                Sliders = sliders,
                Projects = projects 
            };

            return View(vm);
        }
    }
}
