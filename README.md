# 📋 Loan Tracker — .NET MAUI App

A native iPhone app for managing your lending business. Works **100% offline** — all data is stored locally on your device using SQLite.

---

## Features

- **Dashboard** — See total outstanding, collected, overdue loans, and due this week at a glance
- **Loan Management** — Add, edit, and delete loans with full borrower details
- **Payment Tracking** — Record payments and see remaining balance update in real-time
- **Smart Status** — Loans auto-categorize as Active, Due Soon, Overdue, or Paid
- **Search & Filter** — Quickly find borrowers by name or phone, filter by status
- **Call Borrowers** — One-tap phone call directly from loan details
- **Notes** — Track collateral, special terms, and reminders per loan
- **Progress Bars** — Visual payment progress for each loan
- **Offline First** — Zero internet needed, ever. All data stays on your phone.

---

## Tech Stack

| Component       | Technology                          |
|-----------------|-------------------------------------|
| Framework       | .NET 8 + MAUI                       |
| Architecture    | MVVM (CommunityToolkit.Mvvm)        |
| Database        | SQLite (sqlite-net-pcl)             |
| UI Toolkit      | CommunityToolkit.Maui               |
| Target Platform | iOS 15+ (also supports Android/Mac) |

---

## Prerequisites

1. **Visual Studio 2022** (17.8+) with the ".NET MAUI" workload installed
   - OR **Visual Studio for Mac** / **JetBrains Rider** with MAUI support
2. **.NET 8 SDK** — https://dotnet.microsoft.com/download/dotnet/8.0
3. **Xcode 15+** installed (for iOS builds) — from the Mac App Store
4. An **Apple Developer account** (free works for personal device testing)

---

## Setup & Build Instructions

### Step 1: Get the project files

Copy the entire `LoanTracker/` folder to your development machine (Mac required for iOS).

### Step 2: Restore NuGet packages

```bash
cd LoanTracker
dotnet restore
```

### Step 3: Build for iOS

**Option A — Visual Studio (recommended)**
1. Open `LoanTracker.csproj` in Visual Studio
2. Select your iPhone or iOS Simulator as the target
3. Press ▶️ Run

**Option B — Command line**
```bash
# Build for iOS simulator
dotnet build -f net8.0-ios

# Build for physical iPhone (requires provisioning profile)
dotnet build -f net8.0-ios -c Release -p:RuntimeIdentifier=ios-arm64
```

### Step 4: Deploy to your iPhone

**For testing (free Apple account):**
1. Connect your iPhone via USB
2. In Visual Studio: select your device as target → Run
3. On your iPhone: go to Settings → General → VPN & Device Management → trust your developer profile

**For permanent install (Apple Developer $99/year):**
1. Set up a provisioning profile in the Apple Developer portal
2. Build in Release mode
3. Deploy via Visual Studio or `dotnet publish`

---

## Project Structure

```
LoanTracker/
├── Models/
│   ├── Loan.cs              # Loan entity with computed properties
│   └── Payment.cs           # Payment entity
├── Services/
│   └── DatabaseService.cs   # SQLite database operations
├── ViewModels/
│   ├── LoansViewModel.cs    # Dashboard & list logic
│   ├── LoanFormViewModel.cs # Add/edit loan logic
│   └── LoanDetailViewModel.cs # Detail & payment recording
├── Views/
│   ├── LoansPage.xaml/.cs       # Main dashboard
│   ├── LoanFormPage.xaml/.cs    # Add/edit form
│   └── LoanDetailPage.xaml/.cs  # Loan detail & payments
├── Platforms/iOS/
│   ├── AppDelegate.cs
│   ├── Info.plist
│   └── Program.cs
├── App.xaml/.cs             # Global resources & converters
├── AppShell.xaml/.cs        # Navigation shell
├── Converters.cs            # XAML value converters
├── GlobalUsings.cs          # Global using directives
├── MauiProgram.cs           # DI & app configuration
└── LoanTracker.csproj       # Project file with dependencies
```

---

## Customization Ideas

- **Currency**: Change the `StringFormat` in XAML from `$` to your local currency (e.g., MXN)
- **Notifications**: Add local notifications for upcoming due dates using `Plugin.LocalNotification`
- **Export**: Add CSV export of all loans and payments
- **Backup**: Add iCloud backup using `SecureStorage` or file export
- **Biometric Lock**: Add Face ID/Touch ID using `Plugin.Fingerprint`

---

## Troubleshooting

| Issue | Solution |
|-------|---------|
| "No provisioning profile" | Go to VS → Preferences → Apple Accounts → sign in |
| NuGet restore fails | Run `dotnet nuget locals all --clear` then `dotnet restore` |
| Simulator not showing | Ensure Xcode is installed and `xcode-select` path is set |
| App crashes on launch | Check that all NuGet packages match .NET 8 (not 7) |

---

## License

Personal use. Built for managing your lending business.
