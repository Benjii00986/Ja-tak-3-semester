using JaTak.DataAccess.Models;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 08-12-2026

namespace JaTak.BusinessLogic.Services.Interfaces
{
    /// <summary>
    /// Defines business logic operations for offer categories.
    /// </summary>
    public interface ICategoryService
    {
        Task<List<Category>> GetAllCategoriesAsync();
    }
}