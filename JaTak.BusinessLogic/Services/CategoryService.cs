using JaTak.BusinessLogic.Services.Interfaces;
using JaTak.DataAccess.Dao.Interfaces;
using JaTak.DataAccess.Models;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 08-12-2026

namespace JaTak.BusinessLogic.Services
{
    /// <summary>
    /// Handles business logic related to offer categories.
    /// </summary>
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryDao _categoryDao;

        /// <summary>
        /// Initializes a new instance of the CategoryService class.
        /// </summary>
        /// <param name="categoryDao">DAO used to retrieve categories.</param>
        public CategoryService(ICategoryDao categoryDao)
        {
            _categoryDao = categoryDao;
        }

        /// <summary>
        /// Retrieves all categories.
        /// </summary>
        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await _categoryDao.GetAllCategoriesAsync();
        }
    }
}