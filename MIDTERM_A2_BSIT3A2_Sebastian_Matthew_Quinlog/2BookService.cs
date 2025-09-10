public async Task ArchiveBookAsync(int id)
{
    var book = await _context.Books.FindAsync(id);
    if (book != null)
    {
        book.IsArchived = true;
        await _context.SaveChangesAsync();
    }
}

public async Task RestoreBookAsync(int id)
{
    var book = await _context.Books.FindAsync(id);
    if (book != null)
    {
        book.IsArchived = false;
        await _context.SaveChangesAsync();
    }
}

public async Task<List<Book>> GetArchivedBooksAsync()
{
    return await _context.Books.Where(b => b.IsArchived).ToListAsync();
}