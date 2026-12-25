using Microsoft.AspNetCore.Mvc;
using LMS.Web.Models;

namespace LMS.Web.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            var courses = new List<Course>
            {
                new Course
                {
                    Id = 1,
                    Title = "Laravel Fundamentals",
                    Description = "Learn Laravel from scratch",
                    Price = 150000
                },
                new Course
                {
                    Id = 2,
                    Title = "ASP.NET Core MVC",
                    Description = "Learn ASP.NET Core MVC",
                    Price = 200000
                }
            };

            return View(courses);
        }
    }
}