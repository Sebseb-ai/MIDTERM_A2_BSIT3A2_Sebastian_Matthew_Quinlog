using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Models
{
    public class Author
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
        
        public bool IsArchived { get; set; } = false;
        public DateTime? ArchivedDate { get; set; }
        
        // Navigation property
        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}