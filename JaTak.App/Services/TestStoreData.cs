using JaTak.App.Models;

// Forfatter: Andreas Larsen, Benyamin Mannan, Magnus Mortensen, Said Hamidi.
// Dato: 09-12-2026

namespace JaTak.App.Services
{
    /// <summary>
    /// Contains predefined test stores used until stores are saved in the database.
    /// </summary>
    public static class TestStoreData
    {
        private static readonly List<StoreViewModel> _stores = new List<StoreViewModel>
        {
                        new StoreViewModel { StoreId = 1, Name = "Bilka Skalborg", ImageUrl = "bilka.png" },
            new StoreViewModel { StoreId = 2, Name = "Spar Vejgaard", ImageUrl = "spar.png" },
            new StoreViewModel { StoreId = 3, Name = "Min Købmand Nørhalne", ImageUrl = "min-koebmand.png" },
            new StoreViewModel { StoreId = 4, Name = "Super Brugsen Vejgaard", ImageUrl = "super-brugsen.png" },
            new StoreViewModel { StoreId = 5, Name = "Test Butik" },
        };

        public static List<StoreViewModel> GetAll()
        {
            return _stores;
        }

        public static StoreViewModel? GetById(int storeId)
        {
            return _stores.FirstOrDefault(store => store.StoreId == storeId);
        }
    }
}