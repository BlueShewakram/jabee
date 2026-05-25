using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using JollibeeApp.Models;
using User = JollibeeApp.Models.User;
using JollibeeApp.Firebase;
using Firebase.Auth;
using Firebase.Auth.Providers;
using Newtonsoft.Json;
using Microsoft.Maui.Storage;

namespace JollibeeApp.Services
{
    public interface IFirebaseAuthService
    {
        User? CurrentUser { get; }
        bool IsInMemoryMode { get; }
        Task<User?> RegisterAsync(string name, string email, string password, string role);
        Task<User?> LoginAsync(string email, string password);
        void Logout();
        Task<bool> InitializeSessionAsync();
        Task<User?> GetUserFromDatabaseAsync(string uid);
    }

    public class FirebaseAuthService : IFirebaseAuthService
    {
        private readonly IFirebaseDatabaseService _databaseService;
        private FirebaseAuthClient? _authClient;
        
        public User? CurrentUser { get; private set; }
        public bool IsInMemoryMode { get; private set; } = true;

        // In-memory local user store for fallback
        private static readonly Dictionary<string, string> MockCredentials = new() // Email -> Password
        {
            { "customer@jollibee.com", "customer123" },
            { "rider@jollibee.com", "rider123" }
        };

        private static readonly Dictionary<string, User> MockUsers = new() // Uid -> User
        {
            {
                "mock_customer_uid", new User
                {
                    Uid = "mock_customer_uid",
                    Name = "Jollibee Lover",
                    Email = "customer@jollibee.com",
                    Role = "customer",
                    ProfileImage = "profile_customer.jpg",
                    CreatedAt = DateTime.UtcNow.ToString("o")
                }
            },
            {
                "mock_rider_uid", new User
                {
                    Uid = "mock_rider_uid",
                    Name = "Rider Bee",
                    Email = "rider@jollibee.com",
                    Role = "rider",
                    ProfileImage = "profile_rider.jpg",
                    CreatedAt = DateTime.UtcNow.ToString("o")
                }
            }
        };

        public FirebaseAuthService(IFirebaseDatabaseService databaseService)
        {
            _databaseService = databaseService;
            
            try
            {
                if (FirebaseConfig.IsConfigured)
                {
                    var config = new FirebaseAuthConfig
                    {
                        ApiKey = FirebaseConfig.WebApiKey,
                        AuthDomain = FirebaseConfig.AuthDomain,
                        Providers = new[] { new EmailProvider() }
                    };
                    _authClient = new FirebaseAuthClient(config);
                    IsInMemoryMode = false;
                    System.Diagnostics.Debug.WriteLine("Firebase Auth initialized successfully.");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine("Firebase Config is placeholder. Firebase Auth not initialized.");
                    IsInMemoryMode = FirebaseConfig.AllowMockFallback;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase Auth initialization failed: {ex.Message}.");
                IsInMemoryMode = FirebaseConfig.AllowMockFallback;
            }
        }

        private void EnsureFirebaseAuthReady()
        {
            if (_authClient == null && !FirebaseConfig.AllowMockFallback)
            {
                throw new InvalidOperationException("Firebase Auth is not initialized. Check FirebaseConfig values.");
            }
        }

        public async Task<User?> LoginAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Email and password cannot be empty.");

            email = email.Trim().ToLower();

            EnsureFirebaseAuthReady();

            if (IsInMemoryMode || _authClient == null)
            {
                await Task.Delay(1000); // Simulate network latency

                if (MockCredentials.TryGetValue(email, out var pwd) && pwd == password)
                {
                    // Find mock user
                    foreach (var mockUser in MockUsers.Values)
                    {
                        if (mockUser.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                        {
                            CurrentUser = mockUser;
                            SaveSession(mockUser);
                            return CurrentUser;
                        }
                    }
                }
                
                throw new Exception("Invalid email or password (Mock Mode). Try customer@jollibee.com / customer123 or rider@jollibee.com / rider123");
            }

            try
            {
                var userCredential = await _authClient.SignInWithEmailAndPasswordAsync(email, password);
                if (userCredential?.User != null)
                {
                    await CacheIdTokenAsync(userCredential.User);
                    string uid = userCredential.User.Uid;
                    
                    // Fetch user details from Database
                    var userDetails = await GetUserFromDatabaseAsync(uid);
                    if (userDetails == null)
                    {
                        // Fallback in case user exists in Auth but not in Database
                        userDetails = new User
                        {
                            Uid = uid,
                            Name = userCredential.User.Info.DisplayName ?? email.Split('@')[0],
                            Email = email,
                            Role = "customer",
                            CreatedAt = DateTime.UtcNow.ToString("o")
                        };
                        await _databaseService.SaveUserAsync(userDetails);
                    }

                    CurrentUser = userDetails;
                    SaveSession(userDetails);
                    return CurrentUser;
                }
                throw new Exception("Authentication failed.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase Login failed: {ex.Message}.");
                if (FirebaseConfig.AllowMockFallback && MockCredentials.TryGetValue(email, out var pwd) && pwd == password)
                {
                    foreach (var mockUser in MockUsers.Values)
                    {
                        if (mockUser.Email.Equals(email, StringComparison.OrdinalIgnoreCase))
                        {
                            CurrentUser = mockUser;
                            SaveSession(mockUser);
                            IsInMemoryMode = true; // Switch to in-memory mode due to connection error
                            return CurrentUser;
                        }
                    }
                }
                throw new Exception($"Login error: {ex.Message}");
            }
        }

        public async Task<User?> RegisterAsync(string name, string email, string password, string role)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || 
                string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(role))
                throw new ArgumentException("Please fill out all fields.");

            email = email.Trim().ToLower();

            EnsureFirebaseAuthReady();

            if (IsInMemoryMode || _authClient == null)
            {
                await Task.Delay(1000); // Simulate network latency

                if (MockCredentials.ContainsKey(email))
                    throw new Exception("Email is already in use (Mock Mode).");

                string newUid = Guid.NewGuid().ToString();
                var newUser = new User
                {
                    Uid = newUid,
                    Name = name,
                    Email = email,
                    Role = role,
                    ProfileImage = "profile_customer.jpg",
                    CreatedAt = DateTime.UtcNow.ToString("o")
                };

                MockCredentials.Add(email, password);
                MockUsers.Add(newUid, newUser);

                CurrentUser = newUser;
                SaveSession(newUser);
                return CurrentUser;
            }

            try
            {
                var userCredential = await _authClient.CreateUserWithEmailAndPasswordAsync(email, password, name);
                if (userCredential?.User != null)
                {
                    await CacheIdTokenAsync(userCredential.User);
                    string uid = userCredential.User.Uid;
                    var newUser = new User
                    {
                        Uid = uid,
                        Name = name,
                        Email = email,
                        Role = role,
                        ProfileImage = "profile_customer.jpg",
                        CreatedAt = DateTime.UtcNow.ToString("o")
                    };

                    await _databaseService.SaveUserAsync(newUser);
                    CurrentUser = newUser;
                    SaveSession(newUser);
                    return CurrentUser;
                }
                throw new Exception("Registration failed.");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Firebase Registration failed: {ex.Message}.");
                if (FirebaseConfig.AllowMockFallback)
                {
                    string newUid = Guid.NewGuid().ToString();
                    var newUser = new User
                    {
                        Uid = newUid,
                        Name = name,
                        Email = email,
                        Role = role,
                        ProfileImage = "profile_customer.jpg",
                        CreatedAt = DateTime.UtcNow.ToString("o")
                    };

                    if (!MockCredentials.ContainsKey(email))
                    {
                        MockCredentials.Add(email, password);
                        MockUsers.Add(newUid, newUser);
                    }

                    CurrentUser = newUser;
                    SaveSession(newUser);
                    IsInMemoryMode = true;
                    return CurrentUser;
                }
                throw;
            }
        }

        public void Logout()
        {
            try
            {
                if (!IsInMemoryMode && _authClient != null)
                {
                    _authClient.SignOut();
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error signing out from Firebase: {ex.Message}");
            }
            finally
            {
                CurrentUser = null;
                Preferences.Default.Remove("user_session");
                Preferences.Default.Remove(FirebaseConfig.AuthTokenPreferenceKey);
            }
        }

        public async Task<bool> InitializeSessionAsync()
        {
            try
            {
                string sessionData = Preferences.Default.Get("user_session", string.Empty);
                if (!string.IsNullOrWhiteSpace(sessionData))
                {
                    var user = JsonConvert.DeserializeObject<User>(sessionData);
                    if (user != null)
                    {
                        CurrentUser = user;
                        // If it's a real Firebase project, verify connection
                        if (!IsInMemoryMode)
                        {
                            try
                            {
                                if (_authClient?.User != null)
                                {
                                    await CacheIdTokenAsync(_authClient.User);
                                }
                                var dbUser = await GetUserFromDatabaseAsync(user.Uid);
                                if (dbUser != null)
                                {
                                    CurrentUser = dbUser;
                                    SaveSession(dbUser);
                                }
                            }
                            catch
                            {
                                // Offline or error, keep cached session
                            }
                        }
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Session restoration error: {ex.Message}");
            }
            return false;
        }

        public async Task<User?> GetUserFromDatabaseAsync(string uid)
        {
            if (IsInMemoryMode)
            {
                if (FirebaseConfig.AllowMockFallback && MockUsers.TryGetValue(uid, out var user))
                    return user;
                return null;
            }
            
            try
            {
                return await _databaseService.GetUserAsync(uid);
            }
            catch
            {
                if (FirebaseConfig.AllowMockFallback && MockUsers.TryGetValue(uid, out var user))
                    return user;
                return null;
            }
        }

        private async Task CacheIdTokenAsync(global::Firebase.Auth.User firebaseUser)
        {
            try
            {
                var token = await firebaseUser.GetIdTokenAsync(false);
                if (!string.IsNullOrWhiteSpace(token))
                {
                    Preferences.Default.Set(FirebaseConfig.AuthTokenPreferenceKey, token);
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error retrieving Firebase ID token: {ex.Message}");
            }
        }

        private void SaveSession(User user)
        {
            try
            {
                string sessionJson = JsonConvert.SerializeObject(user);
                Preferences.Default.Set("user_session", sessionJson);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error saving session: {ex.Message}");
            }
        }
    }
}
