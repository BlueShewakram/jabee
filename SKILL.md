---
name: jolibeeformat
description: 'Generate a complete Jollibee-inspired .NET MAUI Android food delivery app using Firebase Authentication and Realtime Database. Use when you need MVVM, customer and rider flows, realtime order tracking, simulated tracking, and clean Jollibee-style UI.'
argument-hint: 'Generate a full .NET MAUI + Firebase Jollibee-style food delivery app.'
user-invocable: true
---

# Jollibee-Style MAUI Food Delivery App

## When to Use
- Build a complete Android food delivery app inspired by the Jollibee mobile app.
- Require .NET MAUI, Firebase Authentication, Firebase Realtime Database, and MVVM.
- Need both customer and rider experiences with realtime order updates.
- Want a clean, modern, stable, beginner-friendly codebase.

## Procedure
1. Plan architecture and folder structure first.
2. Scaffold the .NET MAUI project and add required NuGet packages.
3. Implement models and services, then seed sample data.
4. Build UI pages with MVVM bindings and Shell navigation.
5. Implement Firebase auth and realtime database with proper listener cleanup.
6. Add loading, empty, and error states; validate bindings and XAML.
7. Ensure build succeeds and update README and Firebase rules.

## Specification

### Goal
Build a complete Android food delivery application inspired by Jollibee with:
- Customer application
- Rider application
- Firebase Authentication
- Firebase Realtime Database
- Realtime order tracking
- Realtime rider assignment
- Fake live location tracking
- Jollibee-inspired UI design

The app must be fully functional, modern, cleanly architected, realtime, beginner-friendly, stable, and free from runtime, XAML, build, and Firebase connection errors.

### Required Tech Stack (Use Exactly)
- .NET MAUI
- C#
- XAML
- Firebase Authentication
- Firebase Realtime Database
- MVVM architecture
- CommunityToolkit.Mvvm
- Newtonsoft.Json
- FirebaseDatabase.net package
- FirebaseAuthentication.net package

### Do Not Use
- ASP.NET backend
- Node.js
- React Native
- Flutter
- Blazor
- Google Maps API
- Mapbox
- External backend servers
- SQLite for main data
- Paid APIs
- Complex backend architecture

### Design Requirements
- Red primary colors, yellow accents
- White cards, rounded corners, modern buttons
- Clean typography, smooth spacing, subtle shadows
- Mobile-first design, beautiful food cards, professional layouts
- The app should feel modern, friendly, fast, clean, and premium

### Application Structure
Public:
- Splash Screen
- Login Page
- Register Page

Customer:
- Home Page
- Restaurant List
- Restaurant Details
- Cart Page
- Checkout Page
- Order Tracking Page
- Order History Page
- Profile Page

Rider:
- Rider Dashboard
- Available Orders Page
- Active Delivery Page
- Rider Profile Page

System:
- Loading views
- Error states
- Empty states

### Authentication System
Implement Firebase Authentication for customer and rider accounts.

Each user must contain:
```json
{
  "uid": "",
  "name": "",
  "email": "",
  "role": "customer",
  "profileImage": "",
  "createdAt": ""
}
```
Roles:
- customer
- rider

After login:
- Customers go to customer home page
- Riders go to rider dashboard

Persist login sessions properly.

## Customer Features

### Home Page
Include:
- Promotional banners
- Food categories
- Search bar
- Restaurant list
- Featured meals
- Popular foods

Add at least 10 fake restaurants. Each restaurant should include:
- Name
- Cover image
- Rating
- Delivery time
- Delivery fee
- Menu preview

Use realistic food placeholder images.

### Restaurant Details Page
Show:
- Restaurant image and info
- Menu categories
- Food cards and prices
- Add to cart buttons

### Cart System
Customer can:
- Add items
- Remove items
- Increase quantity
- Decrease quantity
- Clear cart
- View total price

### Checkout System
Checkout should:
- Save order to Firebase Realtime Database
- Generate unique order ID
- Store customer information and ordered items
- Store fake location and order status

Order statuses:
- waiting
- preparing
- picked_up
- on_the_way
- delivered

## Rider Features

### Rider Dashboard
Riders can:
- View available orders in realtime
- Accept orders
- Update delivery status
- Complete deliveries

### Realtime Assignment
When a rider accepts an order:
- Other riders can no longer accept it
- Customer instantly sees assigned rider

### Delivery Status Updates
Riders can update:
- preparing
- picked_up
- on_the_way
- delivered

All updates must happen in realtime.

## Fake Live Tracking System
Do not use real maps or GPS APIs.
Do not use Google Maps or Mapbox.

Simulate tracking with:
- Animated progress bars
- Rider movement animation
- Fake coordinates
- Delivery timeline
- Distance progress indicators

Example fake coordinates:
```json
{
  "lat": 10.3157,
  "lng": 123.8854
}
```
Simulate movement every few seconds.

## Firebase Realtime Database
Database structure:
```json
{
  "users": {},
  "restaurants": {},
  "orders": {},
  "rider_locations": {}
}
```
Store users, orders, restaurants, menus, and rider status updates.
Use realtime listeners properly and avoid duplicate listeners.

## MVVM Architecture
Use proper MVVM architecture. Create:
- Models
- Views
- ViewModels
- Services
- Helpers
- Constants
- Firebase services

## Required Folder Structure
Project/
- Models/
- Views/
- ViewModels/
- Services/
- Helpers/
- Resources/
- Controls/
- Converters/
- Constants/
- Firebase/
- Assets/

## Required Models
- User
- Restaurant
- FoodItem
- CartItem
- Order
- RiderLocation
- DeliveryStatus

## Required Services
- FirebaseAuthService
- FirebaseDatabaseService
- OrderService
- RestaurantService
- NavigationService
- CartService
- TrackingService

## UI Requirements
Add:
- Skeleton loaders
- Empty states
- Loading spinners
- Toast messages
- Pull to refresh
- Smooth animations

Use:
- CollectionView
- RefreshView
- Shell navigation
- Data binding

## Responsiveness
Optimize for Android phones, different screen sizes, portrait layouts.
Use responsive layouts properly.

## Performance Requirements
Avoid memory leaks, unnecessary Firebase listeners, infinite loops, UI freezes, and heavy rendering.
Optimize CollectionViews, images, and realtime listeners.

## Error Prevention Rules
Prevent:
- NullReferenceException
- Firebase auth errors
- Navigation crashes
- Binding errors
- Missing images
- Async deadlocks
- Duplicate listeners
- Invalid casts
- XAML parsing errors

Add try/catch blocks, defensive programming, loading states, error states, and null checking.

## Coding Style
Code must be clean, modular, reusable, beginner-friendly, properly commented, and easy to maintain.
Avoid massive code-behind files, hardcoded logic, and duplicate code.

## Sample Data Requirements
Generate:
- 10 restaurants
- 50+ food items
- Food categories
- Fake delivery times
- Fake ratings
- Food images

Categories:
- Chicken
- Burgers
- Fries
- Drinks
- Desserts
- Rice meals

## Required Packages
Install NuGet packages:
- CommunityToolkit.Mvvm
- FirebaseDatabase.net
- FirebaseAuthentication.net
- Newtonsoft.Json

## Firebase Security Rules
Generate secure Firebase rules:
- Authenticated access only
- Customers access only their orders
- Riders update assigned orders only
- Prevent unauthorized writes

## Final Output Requirements
Generate a complete working project including:
- Full source code and folder structure
- All XAML pages and ViewModels
- Models and Firebase services
- Firebase setup guide and rules
- AppShell configuration
- README.md
- Installation instructions
- Sample data seeding
- Realtime functionality

## Build Requirements
The project must build successfully using `dotnet build` and run on Android emulator/device.
No build failures, missing packages, XAML errors, missing namespaces, or invalid bindings.

## README Requirements
Include:
- Project overview
- Features
- Screenshots section
- Firebase setup
- Android setup
- Run instructions
- Required packages

## Important Final Instructions
Before generating code:
- Think step-by-step and plan architecture first
- Ensure namespaces and MVVM bindings are correct
- Ensure Firebase listeners are cleaned correctly
- Ensure navigation works correctly
- Keep the app beginner-friendly

Prioritize stability, clean UI, realtime updates, simplicity, and error prevention.
