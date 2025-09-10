public class Book
{
    // Existing properties...
    
    [Display(Name = "Author")]
    public int AuthorId { get; set; }
    
    public virtual Author Author { get; set; }
    
    // Add this property for archiving
    public bool IsArchived { get; set; } = false;
    public DateTime? ArchivedDate { get; set; }
}