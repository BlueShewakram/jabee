# 🐝 Jollibee-Inspired Food Delivery App (.NET MAUI + Firebase)

A complete, beautiful, and highly responsive Android food delivery application inspired by the Jollibee mobile application. Designed using a **Clean MVVM architecture**, standard Dependency Injection (DI) services, and a dual-role flow (Customer and Rider) with realtime-simulated order telemetry tracking.

---

## 📱 Features & Visual Highlights

### 🎨 Premium UI/UX Design System
- **Curated Aesthetics**: Bold Jollibee red primary color (`#E31837`), premium honey-yellow highlights (`#FFC107`), clean modern typography, smooth rounded card elevations, and elegant gradient drop-shadows.
- **Dynamic UX Elements**: Category chips highlighting with custom XAML DataTriggers, parallax menu headers on restaurant details, and a dynamic floating basket checkout bar.

### 👥 Dual-Role System Flows
1. **Customer Flow**:
   - **Splash Flow**: Automated session check, 2.5-second brand delay, and role-based shell redirection.
   - **Login & Register**: Modern interface with role selectors, dynamic borders, and account creation validation.
   - **Branch Browser**: Search branches by name, view ratings, delivery fees, ETA times, and menu previews.
   - **Interactive Menu**: Category filtering chips, item description popup/card views, and a one-tap floating basket count updates.
   - **Cart & Swipe Operations**: Reactive quantity adjustment controls, list deletions using SwipeView swipe gestures, and empty cart states.
   - **Checkout**: Delivery address forms, COD choice selector, total price breakdown, and instant order placement.
   - **Simulated Telemetry HUD**: Order status timeline tracking with animated progress bars, live latitude/longitude coordinate telemetry readouts, and assigned rider profiles.

2. **Rider Flow**:
   - **Rider Job Board**: Realtime board displaying new customer orders waiting to be picked up.
   - **Simulated Order Acceptance**: Instant job binding with status updates ("Accept Order", "Set Picked Up", "Set Out For Delivery", "Complete Delivery").
   - **Live Route Telemetry Progression**: Active coordinate shifting simulator (updates every second in 40 steps from store to customer coordinates), rendering in the coordinate HUD.

---

## 🛠️ Technology Stack
- **Framework**: .NET MAUI (.NET 9.0)
- **Primary Language**: C# 13 + XAML
- **State & Architecture**: MVVM using `CommunityToolkit.Mvvm` (ObservableObjects, RelayCommands, QueryProperty)
- **Database / Backend**: Firebase Realtime Database (`FirebaseDatabase.net` 5.0.0)
- **User Authentication**: Firebase Auth (`FirebaseAuthentication.net` 4.1.0)
- **Serialization**: `Newtonsoft.Json` 13.0.4

---

## 🚀 Dual Mode Strategy: Out-Of-The-Box Execution
To ensure zero build friction and beginner accessibility, the app features an **Autodetect Mock Fallback System**. 

- **If Firebase API keys are left as placeholders** inside [FirebaseConfig.cs](file:///c:/Users/Blue%20Shewakram/Downloads/oplado/jolibee/Firebase/FirebaseConfig.cs):
  The services automatically transition into a robust, in-memory **Mock State**. All auth flows, registration, store selections, order completions, and tracking telemetry run fully locally!
- **Default Credentials for Quick Test**:
  - **Customer Role**: `customer@jollibee.com` / `customer123`
  - **Rider Role**: `rider@jollibee.com` / `rider123`

---

## ⚙️ Production Firebase Configuration Guide

If you wish to hook the application up to your production Firebase instance:

1. **Create a Firebase Project** in the [Firebase Console](https://console.firebase.google.com/).
2. **Add an Android App** to the project using package id `com.companyname.jollibeeapp`.
3. Download the `google-services.json` and place it in the project root.
4. **Enable Email/Password Authentication** in the Firebase Auth dashboard.
5. **Create a Realtime Database** in test mode or import our rules found in [firebase-rules.json](file:///c:/Users/Blue%20Shewakram/Downloads/oplado/jolibee/firebase-rules.json).
6. Open [FirebaseConfig.cs](file:///c:/Users/Blue%20Shewakram/Downloads/oplado/jolibee/Firebase/FirebaseConfig.cs) and replace the placeholder fields with your credentials:
   ```csharp
   public const string WebApiKey = "YOUR_FIREBASE_API_KEY";
   public const string DatabaseUrl = "https://your-project-id-default-rtdb.firebaseio.com/";
   ```
7. Rebuild the app and it will seamlessly interface with your live Firebase instance!

---

## 📦 Build and Run Command reference

Compile, clean, or package the project using standard `.NET CLI` terminal commands:

- **Build targeting Android Emulator/Device**:
  ```bash
  dotnet build -f net9.0-android
  ```

- **Clean build artifacts**:
  ```bash
  dotnet clean
  ```

- **Run directly on the default connected Android emulator**:
  ```bash
  dotnet build -t:Run -f net9.0-android
  ```

---

## 📁 Codebase Architecture
```
jolibee/
│
├── Constants/          # App-wide color, styling, and navigation constants
├── Converters/         # Custom XAML binding converters (e.g., inverted booleans, role-based styles)
├── Firebase/           # Firebase connection configuration keys
├── Models/             # Strongly typed data models (User, Order, CartItem, Restaurant, FoodItem)
├── Services/           # DI services (Auth, Database, Navigation, Cart, Tracking, Restaurants)
├── ViewModels/         # MVVM Clean ViewModels extending CommunityToolkit BaseViewModel
├── Views/              # Gorgeous XAML mobile pages and code-behind files
├── firebase-rules.json # Production-grade security rules for Firebase Database
└── JollibeeApp.csproj  # Target frameworks and NuGet dependencies (.NET 9.0)
```

---

*Enjoy the hot, delicious, crispy Chickenjoy 🍗 delivered straight to your virtual mobile screen!*
# jabee
