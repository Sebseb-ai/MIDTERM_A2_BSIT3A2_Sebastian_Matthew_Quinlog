public async Task<List<Book>> GetAllBooksAsync()
{
    return await _context.Books
        .Where(b => !b.IsArchived)
        .Include(b => b.Author)
        .ToListAsync();
}