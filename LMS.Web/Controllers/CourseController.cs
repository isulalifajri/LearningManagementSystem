using Microsoft.AspNetCore.Mvc;
using LMS.Web.Models;

namespace LMS.Web.Controllers
{
    public class CourseController : Controller
    {
        private static readonly List<Course> Courses = new()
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

        // Bertugas menampilkan halaman form tambah kursus.
        public IActionResult Index()
        {
            return View(Courses);
        }

        // GET: Course/Create
        // Bertugas menerima data yang dikirim dari form.
        public IActionResult Create()
        {
            return View();
        }

        // POST: Course/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Course course)
        {
            // Memeriksa apakah data sudah memenuhi validasi yang kita tentukan di Model.
            if (!ModelState.IsValid)
            {
                return View(course);
            }

            course.Id = Courses.Max(c => c.Id) + 1;

            // Memasukkan kursus baru ke dalam list.
            Courses.Add(course);

            // Setelah berhasil menambahkan kursus, pengguna diarahkan kembali ke halaman daftar kursus.
            return RedirectToAction(nameof(Index));
        }

        // GET: Course/Edit/1
        public IActionResult Edit(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: Course/Edit/1
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Course course)
        {
            if (id != course.Id)
            {
                return BadRequest();
            }

            if (!ModelState.IsValid)
            {
                return View(course);
            }

            var existingCourse = Courses.FirstOrDefault(c => c.Id == id);

            if (existingCourse == null)
            {
                return NotFound();
            }

            existingCourse.Title = course.Title;
            existingCourse.Description = course.Description;
            existingCourse.Price = course.Price;

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // GET: Course/Delete/1
        public IActionResult Delete(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            return View(course);
        }

        // POST: Course/Delete/1
        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var course = Courses.FirstOrDefault(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            Courses.Remove(course);

            return RedirectToAction(nameof(Index));
        }
    }
}