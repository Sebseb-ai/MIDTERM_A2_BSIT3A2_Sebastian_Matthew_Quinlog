public class BookCopy
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public Book Book { get; set; }
    public string Condition { get; set; }
    public bool IsAvailable { get; set; } = true;
    
    // Pull-out fields
    public bool IsPulledOut { get; set; }
    public DateTime? PulloutDate { get; set; }
    public string PulloutReason { get; set; }
}