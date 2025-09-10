using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models.ViewModels
{
    public class AuthorViewModel
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; }
        
        [DataType(DataType.MultilineText)]
        public string Biography { get; set; }
        
        [DataType(DataType.Date)]
        [Display(Name = "Birth Date")]
        public DateTime? BirthDate { get; set; }
        
        [Url]
        [Display(Name = "Profile Image URL")]
        public string ProfileImageUrl { get; set; }
        
        public int BookCount { get; set; }
        public bool IsArchived { get; set; }
    }

    public class AuthorDetailsViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Biography { get; set; }
        public DateTime? BirthDate { get; set; }
        public string ProfileImageUrl { get; set; }
        public List<Book> Books { get; set; } = new List<Book>();
        public bool IsArchived { get; set; }
    }
}