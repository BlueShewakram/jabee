using System.Collections.Generic;
using System.Threading.Tasks;
using JollibeeApp.Models;

namespace JollibeeApp.Services
{
    public interface IRestaurantService
    {
        Task<List<Restaurant>> GetRestaurantsAsync();
        Task<Restaurant?> GetRestaurantByIdAsync(string id);
    }

    public class RestaurantService : IRestaurantService
    {
        private readonly IFirebaseDatabaseService _databaseService;

        public RestaurantService(IFirebaseDatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<List<Restaurant>> GetRestaurantsAsync()
        {
            return await _databaseService.GetRestaurantsAsync();
        }

        public async Task<Restaurant?> GetRestaurantByIdAsync(string id)
        {
            var list = await _databaseService.GetRestaurantsAsync();
            return list.Find(r => r.Id == id);
        }
    }
}
