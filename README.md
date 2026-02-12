# 💰 ExpenseApp

A modern .NET 8 MVC web application for tracking personal expenses with a beautiful dark-themed UI.

## ✨ Features

- **Expense Categories**: Track expenses across three categories:
  - ⚡ Utility Bills
  - 📚 Philosophy
  - 💊 Medicine

- **Full CRUD Operations**: Create, Read, Update, and Delete expenses
- **Dashboard View**: Summary cards showing totals by category
- **Local SQLite Database**: Data persists locally
- **Modern Dark UI**: Sleek design with gradients and animations
- **Responsive Design**: Works on desktop and mobile devices

## 🚀 Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/YOUR_USERNAME/ExpenseApp.git
   cd ExpenseApp/ExpenseApp
   ```

2. Run the application:
   ```bash
   dotnet run
   ```

3. Open your browser and navigate to:
   - http://localhost:5000

## 📸 Screenshots

The app features a modern dark theme with:
- Sidebar navigation
- Summary cards for expense categories
- Responsive expense table
- Beautiful form designs

## 🛠️ Technologies Used

- **Framework**: ASP.NET Core 8 MVC
- **Database**: SQLite with Entity Framework Core
- **Frontend**: HTML5, CSS3 (Custom dark theme)
- **Fonts**: Outfit, JetBrains Mono

## 📁 Project Structure

```
ExpenseApp/
├── Controllers/
│   └── ExpenseController.cs    # CRUD operations
├── Data/
│   └── ApplicationDbContext.cs # Database context
├── Models/
│   └── Expense.cs              # Expense model
├── Views/
│   ├── Expense/                # Expense views
│   └── Shared/                 # Layout
└── wwwroot/
    └── css/site.css            # Custom styles
```

## 📝 License

This project is open source and available under the [MIT License](LICENSE).
