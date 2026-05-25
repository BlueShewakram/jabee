namespace JollibeeApp.Firebase
{
    public static class FirebaseConfig
    {
        // TODO: Replace with your actual Firebase Realtime Database URL (e.g., "https://jolibee-maui-default-rtdb.firebaseio.com/")
        public const string DatabaseUrl = "https://jollibee-7ec09-default-rtdb.firebaseio.com/";

        // TODO: Replace with your actual Firebase Web API Key for Authentication
        public const string WebApiKey = "AIzaSyD4zKCOJ5yKxXPG5oM_AOiAy7uaR-OlXvM";

        // TODO: Replace with your Firebase Project ID
        public const string ProjectId = "jollibee-7ec09";

        // Set to true only if you want the app to silently fall back to local mock data
        public static bool AllowMockFallback { get; set; } = false;

        public const string AuthTokenPreferenceKey = "firebase_id_token";

        public static string AuthDomain => $"{ProjectId}.firebaseapp.com";
        
        // Helper property to check if the user has replaced the default fake key
        public static bool IsConfigured => 
            !string.IsNullOrWhiteSpace(DatabaseUrl) && 
            !DatabaseUrl.Contains("jolibee-maui-default-rtdb") && 
            !string.IsNullOrWhiteSpace(WebApiKey) && 
            !WebApiKey.StartsWith("AIzaSyFakeKey") &&
            !string.IsNullOrWhiteSpace(ProjectId);
    }
}
