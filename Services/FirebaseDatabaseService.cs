using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using JollibeeApp.Models;
using JollibeeApp.Firebase;
using Firebase.Database;
using Firebase.Database.Query;
using Firebase.Database.Streaming;
using Newtonsoft.Json;
using Microsoft.Maui.Storage;

namespace JollibeeApp.Services
{
    public interface IFirebaseDatabaseService
    {
        bool IsInMemoryMode { get; }
        Task SaveUserAsync(User user);
        Task<User?> GetUserAsync(string uid);
        Task<List<Restaurant>> GetRestaurantsAsync();
        Task SeedSampleDataAsync();
        Task PlaceOrderAsync(Order order);
        void ListenToOrder(string orderId, Action<Order> onOrderUpdated);
        void StopListeningToOrder(string orderId);
        Task UpdateOrderStatusAsync(string orderId, string status);
        void ListenToAvailableOrders(Action<List<Order>> onOrdersUpdated);
        void StopListeningToAvailableOrders();
        Task<bool> AcceptOrderAsync(string orderId, string riderId, string riderName);
        Task UpdateRiderLocationAsync(string orderId, double lat, double lng, double progress);
        Task<List<Order>> GetOrderHistoryAsync(string userId, string role);
    }

    public class FirebaseDatabaseService : IFirebaseDatabaseService
    {
        private FirebaseClient? _firebasePublicClient;
        private FirebaseClient? _firebaseAuthClient;
        public bool IsInMemoryMode { get; private set; } = true;

        // In-memory data store for fallback
        private static readonly Dictionary<string, User> MockUsers = new();
        private static readonly List<Restaurant> MockRestaurants = new();
        private static readonly List<Order> MockOrders = new();
        
        // Listeners for In-memory mode (acting as a pub-sub broker)
        private static readonly Dictionary<string, List<Action<Order>>> OrderListeners = new();
        private static readonly List<Action<List<Order>>> AvailableOrdersListeners = new();
        
        // Real Firebase Subscription handles
        private IDisposable? _availableOrdersSubscription;
        private readonly Dictionary<string, IDisposable> _orderSubscriptions = new();

        private bool UseMockData => FirebaseConfig.AllowMockFallback && (IsInMemoryMode || _firebaseAuthClient == null);
        private bool HasAuthToken => !string.IsNullOrWhiteSpace(GetCachedAuthToken());

        private void EnsureFirebaseReady()
        {
            if (_firebaseAuthClient == null && !FirebaseConfig.AllowMockFallback)
            {
                throw new InvalidOperationException("Firebase Realtime Database is not initialized. Check FirebaseConfig values.");
            }

            if (!FirebaseConfig.AllowMockFallback && !HasAuthToken)
            {
                throw new InvalidOperationException("Firebase auth token is missing. Please sign in again.");
            }
        }

        private void EnsureFirebasePublicReady()
        {
            if (_firebasePublicClient == null && !FirebaseConfig.AllowMockFallback)
            {
                throw new InvalidOperationException("Firebase Realtime Database is not initialized. Check FirebaseConfig values.");
            }
        }

        private string? GetCachedAuthToken()
        {
            var token = Preferences.Default.Get(FirebaseConfig.AuthTokenPreferenceKey, string.Empty);
            return string.IsNullOrWhiteSpace(token) ? null : token;
        }

        private Task<string> GetAuthTokenAsync()
        {
            return Task.FromResult(GetCachedAuthToken() ?? string.Empty);
        }

        public FirebaseDatabaseService()
        {
            try
            {
                if (FirebaseConfig.IsConfigured)
                {
                    _firebasePublicClient = new FirebaseClient(FirebaseConfig.DatabaseUrl);
                    _firebaseAuthClient = new FirebaseClient(
                        FirebaseConfig.DatabaseUrl,
                        new FirebaseOptions
                        {
                            AuthTokenAsyncFactory = GetAuthTokenAsync
                        });
                    IsInMemoryMode = false;
                    System.Diagnostics.Debug.WriteLine("Firebase Realtime Database initialized.");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Firebase Config is placeholder. Firebase DB not initialized.");
                    IsInMemoryMode = FirebaseConfig.AllowMockFallback;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase DB initialization error: {ex.Message}.");
                IsInMemoryMode = FirebaseConfig.AllowMockFallback;
            }

            // Always pre-populate the static in-memory restaurants so they are available
            PrepopulateMockRestaurants();
        }

        public async Task SaveUserAsync(User user)
        {
            if (user == null) return;

            if (UseMockData)
            {
                MockUsers[user.Uid] = user;
                return;
            }

            EnsureFirebaseReady();

            try
            {
                await _firebaseAuthClient!
                    .Child("users")
                    .Child(user.Uid)
                    .PutAsync(user);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving user to Firebase: {ex.Message}");
                if (FirebaseConfig.AllowMockFallback)
                {
                    MockUsers[user.Uid] = user;
                    return;
                }
                throw;
            }
        }

        public async Task<User?> GetUserAsync(string uid)
        {
            if (string.IsNullOrWhiteSpace(uid)) return null;

            if (UseMockData)
            {
                return MockUsers.TryGetValue(uid, out var user) ? user : null;
            }

            EnsureFirebaseReady();

            try
            {
                var user = await _firebaseAuthClient!
                    .Child("users")
                    .Child(uid)
                    .OnceSingleAsync<User>();
                return user;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting user from Firebase: {ex.Message}");
                if (FirebaseConfig.AllowMockFallback)
                {
                    return MockUsers.TryGetValue(uid, out var user) ? user : null;
                }
                throw;
            }
        }

        public async Task<List<Restaurant>> GetRestaurantsAsync()
        {
            if (UseMockData)
            {
                await Task.Delay(500); // Simulate network
                return MockRestaurants;
            }

            EnsureFirebasePublicReady();

            try
            {
                var restaurants = await _firebasePublicClient!
                    .Child("restaurants")
                    .OnceAsync<Restaurant>();
                
                var list = restaurants.Select(item => item.Object).ToList();
                if (list.Count == 0)
                {
                    // Database empty, let's seed and re-fetch
                    await SeedSampleDataAsync();
                    return await GetRestaurantsAsync();
                }
                return list;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error getting restaurants: {ex.Message}");
                if (FirebaseConfig.AllowMockFallback)
                {
                    return MockRestaurants;
                }
                throw;
            }
        }

        public async Task SeedSampleDataAsync()
        {
            PrepopulateMockRestaurants();

            if (UseMockData) return;

            if (!HasAuthToken)
            {
                System.Diagnostics.Debug.WriteLine("Skipping seed: no Firebase auth token available.");
                return;
            }

            EnsureFirebasePublicReady();
            EnsureFirebaseReady();

            try
            {
                // Check if already seeded
                var check = await _firebasePublicClient!
                    .Child("restaurants")
                    .OnceAsync<Restaurant>();

                if (check.Count == 0)
                {
                    foreach (var rest in MockRestaurants)
                    {
                        await _firebaseAuthClient!
                            .Child("restaurants")
                            .Child(rest.Id)
                            .PutAsync(rest);
                    }
                    System.Diagnostics.Debug.WriteLine("Firebase database seeded successfully.");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error seeding Firebase: {ex.Message}");
                if (!FirebaseConfig.AllowMockFallback)
                {
                    throw;
                }
            }
        }

        public async Task PlaceOrderAsync(Order order)
        {
            if (order == null) return;

            if (UseMockData)
            {
                await Task.Delay(500);
                MockOrders.Add(order);
                NotifyOrderUpdated(order);
                NotifyAvailableOrdersUpdated();
                return;
            }

            EnsureFirebaseReady();

            try
            {
                await _firebaseAuthClient!
                    .Child("orders")
                    .Child(order.Id)
                    .PutAsync(order);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error placing order to Firebase: {ex.Message}");
                if (FirebaseConfig.AllowMockFallback)
                {
                    MockOrders.Add(order);
                    NotifyOrderUpdated(order);
                    NotifyAvailableOrdersUpdated();
                    return;
                }
                throw;
            }
        }

        public async void ListenToOrder(string orderId, Action<Order> onOrderUpdated)
        {
            if (string.IsNullOrWhiteSpace(orderId) || onOrderUpdated == null) return;

            if (UseMockData)
            {
                if (!OrderListeners.ContainsKey(orderId))
                {
                    OrderListeners[orderId] = new List<Action<Order>>();
                }
                OrderListeners[orderId].Add(onOrderUpdated);
                
                // Immediately push the current state
                var currentOrder = MockOrders.FirstOrDefault(o => o.Id == orderId);
                if (currentOrder != null)
                {
                    onOrderUpdated(currentOrder);
                }
                return;
            }

            EnsureFirebaseReady();

            try
            {
                StopListeningToOrder(orderId);

                // Fetch initial state immediately to populate UI instantly
                try
                {
                    var initialOrder = await _firebaseAuthClient!
                        .Child("orders")
                        .Child(orderId)
                        .OnceSingleAsync<Order>();

                    if (initialOrder != null)
                    {
                        initialOrder.Id = orderId;
                        onOrderUpdated(initialOrder);
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Firebase ListenToOrder initial fetch error: {ex.Message}");
                }

                var subscription = _firebaseAuthClient!
                    .Child("orders")
                    .AsObservable<Order>()
                    .Subscribe(eventData =>
                    {
                        if (eventData != null && eventData.Key == orderId && eventData.Object != null)
                        {
                            var updatedOrder = eventData.Object;
                            updatedOrder.Id = eventData.Key;
                            onOrderUpdated(updatedOrder);
                        }
                    }, ex =>
                    {
                        System.Diagnostics.Debug.WriteLine($"Firebase ListenToOrder subscription error: {ex.Message}");
                    });

                _orderSubscriptions[orderId] = subscription;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase ListenToOrder error: {ex.Message}. Falling back to Mock.");
                if (FirebaseConfig.AllowMockFallback)
                {
                    if (!OrderListeners.ContainsKey(orderId))
                    {
                        OrderListeners[orderId] = new List<Action<Order>>();
                    }
                    OrderListeners[orderId].Add(onOrderUpdated);
                }
            }
        }

        public void StopListeningToOrder(string orderId)
        {
            if (string.IsNullOrWhiteSpace(orderId)) return;

            if (_orderSubscriptions.TryGetValue(orderId, out var sub))
            {
                sub.Dispose();
                _orderSubscriptions.Remove(orderId);
            }

            if (OrderListeners.TryGetValue(orderId, out var listeners))
            {
                listeners.Clear();
                OrderListeners.Remove(orderId);
            }
        }

        public async Task UpdateOrderStatusAsync(string orderId, string status)
        {
            if (UseMockData)
            {
                var order = MockOrders.FirstOrDefault(o => o.Id == orderId);
                if (order != null)
                {
                    order.Status = status;
                    NotifyOrderUpdated(order);
                    NotifyAvailableOrdersUpdated();
                }
                return;
            }

            EnsureFirebaseReady();

            try
            {
                await _firebaseAuthClient!
                    .Child("orders")
                    .Child(orderId)
                    .Child("Status")
                    .PutAsync($"\"{status}\"");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating status: {ex.Message}");
                if (FirebaseConfig.AllowMockFallback)
                {
                    var order = MockOrders.FirstOrDefault(o => o.Id == orderId);
                    if (order != null)
                    {
                        order.Status = status;
                        NotifyOrderUpdated(order);
                        NotifyAvailableOrdersUpdated();
                    }
                    return;
                }
                throw;
            }
        }

        private readonly List<Order> _cachedAvailableOrders = new();

        public async void ListenToAvailableOrders(Action<List<Order>> onOrdersUpdated)
        {
            if (onOrdersUpdated == null) return;

            if (UseMockData)
            {
                AvailableOrdersListeners.Add(onOrdersUpdated);
                var waitingOrders = MockOrders.Where(o => o.Status == DeliveryStatus.Waiting).ToList();
                onOrdersUpdated(waitingOrders);
                return;
            }

            EnsureFirebaseReady();

            try
            {
                StopListeningToAvailableOrders();

                _cachedAvailableOrders.Clear();

                try
                {
                    var allOrders = await _firebaseAuthClient!
                        .Child("orders")
                        .OnceAsync<Order>();

                    foreach (var item in allOrders)
                    {
                        if (item.Object != null && item.Object.Status == DeliveryStatus.Waiting)
                        {
                            item.Object.Id = item.Key;
                            _cachedAvailableOrders.Add(item.Object);
                        }
                    }
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Initial available orders fetch error: {ex.Message}");
                }

                onOrdersUpdated(new List<Order>(_cachedAvailableOrders));

                _availableOrdersSubscription = _firebaseAuthClient!
                    .Child("orders")
                    .AsObservable<Order>()
                    .Subscribe(eventData =>
                    {
                        if (eventData?.Object == null) return;

                        var order = eventData.Object;
                        order.Id = eventData.Key;

                        var existingIndex = _cachedAvailableOrders.FindIndex(o => o.Id == order.Id);
                        bool isWaiting = order.Status == DeliveryStatus.Waiting;

                        if (eventData.EventType == FirebaseEventType.InsertOrUpdate)
                        {
                            if (isWaiting)
                            {
                                if (existingIndex >= 0)
                                    _cachedAvailableOrders[existingIndex] = order;
                                else
                                    _cachedAvailableOrders.Add(order);
                            }
                            else if (existingIndex >= 0)
                            {
                                _cachedAvailableOrders.RemoveAt(existingIndex);
                            }
                        }
                        else if (eventData.EventType == FirebaseEventType.Delete && existingIndex >= 0)
                        {
                            _cachedAvailableOrders.RemoveAt(existingIndex);
                        }

                        onOrdersUpdated(new List<Order>(_cachedAvailableOrders));
                    }, ex =>
                    {
                        System.Diagnostics.Debug.WriteLine($"Error in available orders stream: {ex.Message}");
                    });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase ListenToAvailableOrders error: {ex.Message}.");
                if (FirebaseConfig.AllowMockFallback)
                {
                    AvailableOrdersListeners.Add(onOrdersUpdated);
                }
            }
        }

        public void StopListeningToAvailableOrders()
        {
            _availableOrdersSubscription?.Dispose();
            _availableOrdersSubscription = null;
            AvailableOrdersListeners.Clear();
        }

        public async Task<bool> AcceptOrderAsync(string orderId, string riderId, string riderName)
        {
            if (UseMockData)
            {
                await Task.Delay(500);
                var order = MockOrders.FirstOrDefault(o => o.Id == orderId);
                if (order != null && order.Status == DeliveryStatus.Waiting)
                {
                    order.RiderId = riderId;
                    order.RiderName = riderName;
                    order.Status = DeliveryStatus.Preparing;
                    NotifyOrderUpdated(order);
                    NotifyAvailableOrdersUpdated();
                    return true;
                }
                return false;
            }

            EnsureFirebaseReady();

            try
            {
                // Optimistic check + update
                var order = await _firebaseAuthClient!
                    .Child("orders")
                    .Child(orderId)
                    .OnceSingleAsync<Order>();

                if (order != null && order.Status == DeliveryStatus.Waiting)
                {
                    await _firebaseAuthClient!.Child("orders").Child(orderId).Child("RiderId").PutAsync($"\"{riderId}\"");
                    await _firebaseAuthClient!.Child("orders").Child(orderId).Child("RiderName").PutAsync($"\"{riderName}\"");
                    await _firebaseAuthClient!.Child("orders").Child(orderId).Child("Status").PutAsync($"\"{DeliveryStatus.Preparing}\"");
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error accepting order: {ex.Message}");
                if (FirebaseConfig.AllowMockFallback)
                {
                    var order = MockOrders.FirstOrDefault(o => o.Id == orderId);
                    if (order != null && order.Status == DeliveryStatus.Waiting)
                    {
                        order.RiderId = riderId;
                        order.RiderName = riderName;
                        order.Status = DeliveryStatus.Preparing;
                        NotifyOrderUpdated(order);
                        NotifyAvailableOrdersUpdated();
                        return true;
                    }
                    return false;
                }
                throw;
            }
        }

        public async Task UpdateRiderLocationAsync(string orderId, double lat, double lng, double progress)
        {
            if (UseMockData)
            {
                var order = MockOrders.FirstOrDefault(o => o.Id == orderId);
                if (order != null)
                {
                    order.Latitude = lat;
                    order.Longitude = lng;
                    order.DistanceProgress = progress;
                    NotifyOrderUpdated(order);
                }
                return;
            }

            EnsureFirebaseReady();

            try
            {
                await _firebaseAuthClient!.Child("orders").Child(orderId).Child("Latitude").PutAsync(lat);
                await _firebaseAuthClient!.Child("orders").Child(orderId).Child("Longitude").PutAsync(lng);
                await _firebaseAuthClient!.Child("orders").Child(orderId).Child("DistanceProgress").PutAsync(progress);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating rider location: {ex.Message}");
                if (FirebaseConfig.AllowMockFallback)
                {
                    var order = MockOrders.FirstOrDefault(o => o.Id == orderId);
                    if (order != null)
                    {
                        order.Latitude = lat;
                        order.Longitude = lng;
                        order.DistanceProgress = progress;
                        NotifyOrderUpdated(order);
                    }
                    return;
                }
                throw;
            }
        }

        public async Task<List<Order>> GetOrderHistoryAsync(string userId, string role)
        {
            if (UseMockData)
            {
                await Task.Delay(500);
                if (role == "rider")
                {
                    return MockOrders.Where(o => o.RiderId == userId).OrderByDescending(o => o.CreatedAt).ToList();
                }
                else
                {
                    return MockOrders.Where(o => o.CustomerId == userId).OrderByDescending(o => o.CreatedAt).ToList();
                }
            }

            EnsureFirebaseReady();

            try
            {
                var orders = await _firebaseAuthClient!
                    .Child("orders")
                    .OnceAsync<Order>();

                var list = orders.Select(o => o.Object);
                if (role == "rider")
                {
                    return list.Where(o => o.RiderId == userId).OrderByDescending(o => o.CreatedAt).ToList();
                }
                else
                {
                    return list.Where(o => o.CustomerId == userId).OrderByDescending(o => o.CreatedAt).ToList();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error fetching history: {ex.Message}");
                if (FirebaseConfig.AllowMockFallback)
                {
                    if (role == "rider")
                    {
                        return MockOrders.Where(o => o.RiderId == userId).OrderByDescending(o => o.CreatedAt).ToList();
                    }
                    else
                    {
                        return MockOrders.Where(o => o.CustomerId == userId).OrderByDescending(o => o.CreatedAt).ToList();
                    }
                }
                throw;
            }
        }

        // Pub-sub helper triggers
        private void NotifyOrderUpdated(Order order)
        {
            if (OrderListeners.TryGetValue(order.Id, out var listeners))
            {
                foreach (var listener in listeners)
                {
                    try
                    {
                        listener(order);
                    }
                    catch { }
                }
            }
        }

        private void NotifyAvailableOrdersUpdated()
        {
            var waiting = MockOrders.Where(o => o.Status == DeliveryStatus.Waiting).ToList();
            foreach (var listener in AvailableOrdersListeners)
            {
                try
                {
                    listener(waiting);
                }
                catch { }
            }
        }

        // Seeding Data
        private void PrepopulateMockRestaurants()
        {
            if (MockRestaurants.Count > 0) return;

            string[] categories = { "Chicken", "Burgers", "Fries", "Drinks", "Desserts", "Rice meals" };
            string[] names = {
                "Jollibee - Plaza Branch",
                "Jollibee - Fuente Drive-Thru",
                "Jollibee - IT Park Tower",
                "Jollibee - SM Seaside",
                "Jollibee - Colon Street",
                "Jollibee - Mandaue Central",
                "Jollibee - Talisay Highway",
                "Jollibee - Banilad Town Centre",
                "Jollibee - Lahug Junction",
                "Jollibee - Lapu-Lapu City"
            };

            string[] coverImages = {
                "cover_1.jpg",
                "cover_2.jpg",
                "cover_3.jpg",
                "cover_4.jpg",
                "cover_5.jpg",
                "cover_6.jpg",
                "cover_7.jpg",
                "cover_8.jpg",
                "cover_9.jpg",
                "cover_10.jpg"
            };

            Random rand = new Random();

            for (int i = 0; i < names.Length; i++)
            {
                var restaurant = new Restaurant
                {
                    Id = $"rest_{i + 1}",
                    Name = names[i],
                    CoverImage = coverImages[i],
                    Rating = Math.Round(4.2 + (rand.NextDouble() * 0.7), 1),
                    DeliveryTime = $"{15 + (i * 3)}-{25 + (i * 3)} mins",
                    DeliveryFee = 39.0 + (i * 5),
                    MenuPreview = "Chickenjoy, Yumburgers, Jolly Spaghetti, Peach Mango Pie",
                    Menu = new List<FoodItem>()
                };

                // Generate 6 menu items per restaurant (1 of each category) to hit 60 food items total
                restaurant.Menu.Add(new FoodItem
                {
                    Id = $"food_chicken_{i + 1}",
                    Name = i % 2 == 0 ? "1-pc. Chickenjoy" : "2-pc. Chickenjoy",
                    Description = "Jollibee's signature crispy, juicy fried chicken served with rich gravy.",
                    Price = i % 2 == 0 ? 89.0 : 169.0,
                    Image = "chicken.jpg",
                    Category = "Chicken"
                });

                restaurant.Menu.Add(new FoodItem
                {
                    Id = $"food_burger_{i + 1}",
                    Name = i % 3 == 0 ? "Cheesy Yumburger" : (i % 3 == 1 ? "Bacon Cheesy Yumburger" : "Amazing Aloha Champ"),
                    Description = "A beefy patty with fresh ingredients and our secret signature dressing.",
                    Price = i % 3 == 0 ? 65.0 : (i % 3 == 1 ? 95.0 : 199.0),
                    Image = "burger.jpg",
                    Category = "Burgers"
                });

                restaurant.Menu.Add(new FoodItem
                {
                    Id = $"food_fries_{i + 1}",
                    Name = "Jolly Crispy Fries",
                    Description = "Thick-cut potatoes fried to golden perfection, crispy outside and fluffy inside.",
                    Price = 55.0,
                    Image = "fries.jpg",
                    Category = "Fries"
                });

                restaurant.Menu.Add(new FoodItem
                {
                    Id = $"food_drink_{i + 1}",
                    Name = i % 2 == 0 ? "Pineapple Juice" : "Jolly Chocolate Freeze",
                    Description = "The perfect refreshing beverage to pair with your crispy Chickenjoy.",
                    Price = 45.0 + (i % 2 * 20),
                    Image = "drink.jpg",
                    Category = "Drinks"
                });

                restaurant.Menu.Add(new FoodItem
                {
                    Id = $"food_dessert_{i + 1}",
                    Name = i % 2 == 0 ? "Peach Mango Pie" : "Jolly Strawberry Twirl",
                    Description = "Sweet local mangoes and peaches in a flaky, warm crust.",
                    Price = 49.0,
                    Image = "dessert.jpg",
                    Category = "Desserts"
                });

                restaurant.Menu.Add(new FoodItem
                {
                    Id = $"food_rice_{i + 1}",
                    Name = i % 2 == 0 ? "Jolly Spaghetti with Chickenjoy" : "1-pc. Burger Steak Meal",
                    Description = "Classic sweet-style spaghetti topped with ham and hotdog, served with Chickenjoy.",
                    Price = i % 2 == 0 ? 149.0 : 99.0,
                    Image = "rice_meal.jpg",
                    Category = "Rice meals"
                });

                MockRestaurants.Add(restaurant);
            }
        }
    }
}
