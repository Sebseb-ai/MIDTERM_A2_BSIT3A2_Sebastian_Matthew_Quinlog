public async Task PulloutCopyAsync(int copyId, string reason)
{
    var copy = await _context.BookCopies.FindAsync(copyId);
    if (copy != null)
    {
        copy.IsPulledOut = true;
        copy.PulloutDate = DateTime.Now;
        copy.PulloutReason = reason;
        copy.IsAvailable = false;
        await _context.SaveChangesAsync();
    }
}

public async Task RestoreCopyAsync(int copyId)
{
    var copy = await _context.BookCopies.FindAsync(copyId);
    if (copy != null)
    {
        copy.IsPulledOut = false;
        copy.PulloutDate = null;
        copy.PulloutReason = null;
        copy.IsAvailable = true;
        await _context.SaveChangesAsync();
    }
}