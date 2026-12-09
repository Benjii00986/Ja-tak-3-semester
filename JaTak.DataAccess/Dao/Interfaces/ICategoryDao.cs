using JaTak.DataAccess.Models;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 08-12-2026

namespace JaTak.DataAccess.Dao.Interfaces
{
    /// <summary>
    /// Defines database operations for offer categories.
    /// </summary>
    public interface ICategoryDao
    {
        Task<List<Category>> GetAllCategoriesAsync();
    }
}