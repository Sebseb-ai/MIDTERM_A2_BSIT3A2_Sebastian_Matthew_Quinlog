using LibraryManagementSystem.Models;
using LibraryManagementSystem.Models.ViewModels;

namespace LibraryManagementSystem.Services
{
    public interface IAuthorService
    {
        Task<List<AuthorViewModel>> GetAllAuthorsAsync(bool includeArchived = false);
        Task<Author> GetAuthorByIdAsync(int id);
        Task<AuthorDetailsViewModel> GetAuthorDetailsAsync(int id);
        Task<Author> CreateAuthorAsync(AuthorViewModel model);
        Task<Author> UpdateAuthorAsync(int id, AuthorViewModel model);
        Task<bool> DeleteAuthorAsync(int id);
        Task<bool> ArchiveAuthorAsync(int id);
        Task<bool> RestoreAuthorAsync(int id);
    }
}