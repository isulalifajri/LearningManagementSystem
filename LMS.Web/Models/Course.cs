using System.ComponentModel.DataAnnotations;

namespace LMS.Web.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Course title is required")]
        [StringLength(100)]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "Description is required")]
        public string Description { get; set; } = string.Empty;

        [Range(0, 1000000000, ErrorMessage = "Price must be greater than or equal to zero")]
        public decimal Price { get; set; }
    }
}