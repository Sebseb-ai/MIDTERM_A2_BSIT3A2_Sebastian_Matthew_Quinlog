using LibraryManagementSystem.Data;
using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Services
{
    public class AuthorService : IAuthorService
    {
        private readonly LibraryDbContext _context;

        public AuthorService(LibraryDbContext context)
        {
            _context = context;
        }

        public async Task<List<AuthorViewModel>> GetAllAuthorsAsync(bool includeArchived = false)
        {
            var query = _context.Authors.AsQueryable();
            
            if (!includeArchived)
            {
                query = query.Where(a => !a.IsArchived);
            }

            return await query
                .Select(a => new AuthorViewModel
                {
                    Id = a.Id,
                    Name = a.Name,
                    Biography = a.Biography,
                    BirthDate = a.BirthDate,
                    ProfileImageUrl = a.ProfileImageUrl,
                    BookCount = a.Books.Count(b => !b.IsArchived),
                    IsArchived = a.IsArchived
                })
                .OrderBy(a => a.Name)
                .ToListAsync();
        }

        public async Task<Author> GetAuthorByIdAsync(int id)
        {
            return await _context.Authors.FindAsync(id);
        }

        public async Task<AuthorDetailsViewModel> GetAuthorDetailsAsync(int id)
        {
            var author = await _context.Authors
                .Include(a => a.Books.Where(b => !b.IsArchived))
                .FirstOrDefaultAsync(a => a.Id == id);

            if (author == null) return null;

            return new AuthorDetailsViewModel
            {
                Id = author.Id,
                Name = author.Name,
                Biography = author.Biography,
                BirthDate = author.BirthDate,
                ProfileImageUrl = author.ProfileImageUrl,
                Books = author.Books.ToList(),
                IsArchived = author.IsArchived
            };
        }

        public async Task<Author> CreateAuthorAsync(AuthorViewModel model)
        {
            var author = new Author
            {
                Name = model.Name,
                Biography = model.Biography,
                BirthDate = model.BirthDate,
                ProfileImageUrl = model.ProfileImageUrl
            };

            _context.Authors.Add(author);
            await _context.SaveChangesAsync();
            return author;
        }

        public async Task<Author> UpdateAuthorAsync(int id, AuthorViewModel model)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return null;

            author.Name = model.Name;
            author.Biography = model.Biography;
            author.BirthDate = model.BirthDate;
            author.ProfileImageUrl = model.ProfileImageUrl;

            await _context.SaveChangesAsync();
            return author;
        }

        public async Task<bool> DeleteAuthorAsync(int id)
        {
            var author = await _context.Authors
                .Include(a => a.Books)
                .FirstOrDefaultAsync(a => a.Id == id);

            if (author == null) return false;

            // Check if author has books
            if (author.Books.Any(b => !b.IsArchived))
            {
                throw new InvalidOperationException("Cannot delete author with active books. Archive or reassign books first.");
            }

            _context.Authors.Remove(author);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ArchiveAuthorAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return false;

            author.IsArchived = true;
            author.ArchivedDate = DateTime.Now;

            // Also archive all books by this author
            var books = await _context.Books.Where(b => b.AuthorId == id).ToListAsync();
            foreach (var book in books)
            {
                book.IsArchived = true;
                book.ArchivedDate = DateTime.Now;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RestoreAuthorAsync(int id)
        {
            var author = await _context.Authors.FindAsync(id);
            if (author == null) return false;

            author.IsArchived = false;
            author.ArchivedDate = null;
            await _context.SaveChangesAsync();
            return true;
        }
    }
}