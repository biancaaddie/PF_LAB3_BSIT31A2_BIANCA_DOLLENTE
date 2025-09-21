# 🃏 Greed Island Card Manager

A comprehensive Hunter x Hunter themed card collection management system built with ASP.NET Core MVC, featuring complete CRUD operations, user authentication, and a beautiful Greed Island-inspired interface.

![Greed Island Logo](https://img.shields.io/badge/Hunter%20x%20Hunter-Greed%20Island-green?style=for-the-badge)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-blue?style=for-the-badge)
![Entity Framework](https://img.shields.io/badge/Entity%20Framework-Core-orange?style=for-the-badge)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-purple?style=for-the-badge)

## 📖 Project Overview

This project implements a complete MVC web application that allows users to create, manage, and organize their own collection of Hunter x Hunter Greed Island cards. The application demonstrates proper software engineering practices including:

- **MVC Architecture**: Clear separation of concerns with Models, Views, and Controllers
- **Database Management**: Dual database contexts for Identity and Card data
- **User Authentication**: Secure user registration, login, and authorization
- **CRUD Operations**: Complete Create, Read, Update, Delete functionality
- **Responsive Design**: Mobile-friendly interface with Bootstrap 5
- **Custom Theming**: Hunter x Hunter Greed Island visual theme

## 🚀 Features

### Core Functionality
- ✅ **User Authentication**: Register, login, logout with ASP.NET Identity
- ✅ **Card Management**: Full CRUD operations for Hunter x Hunter cards
- ✅ **Search & Filter**: Advanced filtering by name, rarity, and card type
- ✅ **User Authorization**: Users can only edit/delete their own cards
- ✅ **Responsive Design**: Works on desktop, tablet, and mobile devices

### Card Properties
- **Name**: Unique card names (max 100 characters)
- **Card Number**: Unique numbers from 1-99
- **Rarity Levels**: SS (Super Rare), S (Rare), A (Common), B (Normal), C (Beginner), D (Starter)
- **Card Types**: Spell, Item, Character, Event
- **Descriptions**: Detailed card abilities and lore (max 500 characters)
- **Character Images**: Optional image URLs for visual representation
- **Timestamps**: Creation and last update tracking

### User Interface
- 🎨 **Greed Island Theme**: Custom CSS with Hunter x Hunter color palette
- 🃏 **Card Display**: Visual card layouts with rarity-based styling
- 📱 **Mobile Responsive**: Bootstrap-based responsive design
- 🔍 **Search Interface**: Intuitive filtering and search functionality

## 🛠️ Technical Stack

### Backend
- **Framework**: ASP.NET Core 8.0 MVC
- **Database**: Entity Framework Core with SQL Server LocalDB
- **Authentication**: ASP.NET Core Identity
- **Languages**: C# 12, HTML5, CSS3, JavaScript ES6

### Frontend
- **CSS Framework**: Bootstrap 5.3
- **Icons**: Font Awesome 6.0
- **Fonts**: Google Fonts (Cinzel, Roboto)
- **Styling**: Custom Greed Island theme with CSS Grid and Flexbox

### Architecture
- **Pattern**: Model-View-Controller (MVC)
- **Database Contexts**: 
  - `ApplicationDbContext` (Identity management)
  - `GreedDbContext` (Card data)
- **Data Models**: Card entity with validation attributes
- **Controllers**: HomeController, CardsController with authorization

## 📋 Prerequisites

Before running this application, ensure you have:

1. **Visual Studio 2022** (Community, Professional, or Enterprise)
2. **.NET 8.0 SDK** or later
3. **SQL Server LocalDB** (included with Visual Studio)
4. **Git** for version control (optional)

### Verification Commands
```bash
dotnet --version          # Should show 8.0.x or later
sqllocaldb info          # Should show MSSQLLocalDB instance
```

## 🚀 Getting Started

### 1. Clone the Repository
```bash
git clone <repository-url>
cd PF_LAB3_BSIT31A2_BIANCA_DOLLENTE
```

### 2. Restore NuGet Packages
```bash
dotnet restore
```

### 3. Update Database Connection Strings
The application uses LocalDB by default. If needed, update connection strings in `appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=GreedIslandIdentity;Trusted_Connection=true;MultipleActiveResultSets=true",
    "GreedConnection": "Server=(localdb)\\mssqllocaldb;Database=GreedIslandCards;Trusted_Connection=true;MultipleActiveResultSets=true"
  }
}
```

### 4. Create and Apply Database Migrations

#### For Identity Database:
```bash
dotnet ef migrations add InitialIdentityMigration --context ApplicationDbContext
dotnet ef database update --context ApplicationDbContext
```

#### For Cards Database:
```bash
dotnet ef migrations add InitialCardMigration --context GreedDbContext  
dotnet ef database update --context GreedDbContext
```

### 5. Run the Application
```bash
dotnet run
```

Or use Visual Studio:
- Press `F5` or `Ctrl+F5`
- Navigate to `https://localhost:5001` or `http://localhost:5000`

## 📁 Project Structure

```
PF_LAB3_BSIT31A2_BIANCA_DOLLENTE/
├── Controllers/
│   ├── HomeController.cs       # Home page and error handling
│   └── CardsController.cs      # Card CRUD operations
├── Data/
│   ├── ApplicationDbContext.cs # Identity database context
│   └── GreedDbContext.cs      # Cards database context
├── Models/
│   ├── Card.cs                # Card entity model
│   └── ErrorViewModel.cs      # Error handling model
├── Views/
│   ├── Home/
│   │   └── Index.cshtml       # Home page
│   ├── Cards/
│   │   ├── Index.cshtml       # Card listing with search/filter
│   │   ├── Details.cshtml     # Individual card details
│   │   ├── Create.cshtml      # Create new card form
│   │   ├── Edit.cshtml        # Edit existing card form
│   │   └── Delete.cshtml      # Delete confirmation page
│   └── Shared/
│       ├── _Layout.cshtml     # Main layout template
│       └── Error.cshtml       # Error page
├── wwwroot/
│   ├── css/
│   │   └── site.css          # Custom Greed Island theme
│   ├── js/
│   │   └── site.js           # Custom JavaScript
│   └── lib/                  # Bootstrap and jQuery libraries
├── Extensions/
│   └── EnumExtensions.cs     # Enum display name helpers
├── appsettings.json          # Configuration settings
├── Program.cs                # Application startup configuration
└── README.md                 # This file
```

## 🎯 Key Implementation Details

### Database Design
The application uses two separate database contexts:

1. **ApplicationDbContext**: Handles user authentication and identity management
2. **GreedDbContext**: Manages card data with proper entity configuration

### Security Features
- **Authentication**: Users must register/login to create cards
- **Authorization**: Users can only modify cards they created
- **CSRF Protection**: Anti-forgery tokens on all forms
- **Input Validation**: Server-side and client-side validation

### Card Entity Features
```csharp
public class Card
{
    public int Id { get; set; }
    [Required, StringLength(100)]
    public string Name { get; set; }
    
    public CardRarity Rarity { get; set; }  // SS, S, A, B, C, D
    public CardType CardType { get; set; }  // Spell, Item, Character, Event
    
    [Range(1, 99)]
    public int CardNumber { get; set; }
    
    [StringLength(500)]
    public string Description { get; set; }
    
    [Url]
    public string? CharacterImageUrl { get; set; }
    
    public DateTime CreatedDate { get; set; }
    public DateTime? LastUpdated { get; set; }
    public string CreatedByUserId { get; set; }
}
```

## 🎨 User Interface Features

### Theme Elements
- **Color Palette**: Green forest tones (#2c5f41, #1a4a2e) with gold accents (#FFD700)
- **Typography**: Cinzel serif font for headings, Roboto for body text
- **Card Styling**: Rarity-based color coding and visual effects
- **Responsive Layout**: Mobile-first design with Bootstrap grid system

### Interactive Elements
- **Hover Effects**: Cards lift and glow on hover
- **Smooth Animations**: CSS transitions for better user experience
- **Form Validation**: Real-time feedback with character counters
- **Search Interface**: Instant filtering without page reload

## 🧪 Testing the Application

### Manual Testing Checklist

#### User Authentication
- [ ] Register new user account
- [ ] Login with valid credentials
- [ ] Logout functionality
- [ ] Access control (redirects for unauthenticated users)

#### Card Operations
- [ ] Create new card with all fields
- [ ] View card details
- [ ] Edit own cards (success)
- [ ] Attempt to edit other users' cards (should fail)
- [ ] Delete own cards with confirmation
- [ ] Card number uniqueness validation

#### Search and Filter
- [ ] Search by card name
- [ ] Filter by rarity level
- [ ] Filter by card type
- [ ] Combined search and filter

#### User Interface
- [ ] Responsive design on different screen sizes
- [ ] Form validation messages
- [ ] Success/error notifications
- [ ] Navigation menu functionality

## 🔧 Troubleshooting

### Common Issues

#### Database Connection Errors
```bash
# Reset databases
dotnet ef database drop --context ApplicationDbContext
dotnet ef database drop --context GreedDbContext
dotnet ef database update --context ApplicationDbContext
dotnet ef database update --context GreedDbContext
```

#### Migration Issues
```bash
# Remove migrations and recreate
dotnet ef migrations remove --context ApplicationDbContext
dotnet ef migrations add InitialIdentityMigration --context ApplicationDbContext
```

#### Package Restore Issues
```bash
# Clear NuGet cache and restore
dotnet nuget locals all --clear
dotnet restore
```

### Port Conflicts
If ports 5000/5001 are in use, update `Properties/launchSettings.json`:
```json
{
  "applicationUrl": "https://localhost:7001;http://localhost:5001"
}
```

## 🚀 Deployment Considerations

### For Production Deployment:

1. **Update Connection Strings**: Replace LocalDB with production SQL Server
2. **Configure HTTPS**: Ensure SSL certificates are properly configured
3. **Environment Variables**: Move sensitive settings to environment variables
4. **Error Handling**: Implement comprehensive error logging
5. **Performance**: Add caching and optimize database queries

### Example Production Connection String:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=your-server;Database=GreedIslandIdentity;Trusted_Connection=false;MultipleActiveResultSets=true;User Id=your-user;Password=your-password"
  }
}
```

## 📚 Learning Objectives

This project demonstrates:

1. **MVC Pattern Implementation**: Clear separation of concerns
2. **Entity Framework Core**: Database-first and code-first approaches
3. **ASP.NET Identity**: User authentication and authorization
4. **Responsive Web Design**: Mobile-friendly interfaces
5. **Form Handling**: Validation and data binding
6. **Security Best Practices**: CSRF protection and authorization
7. **Modern Web Technologies**: HTML5, CSS3, JavaScript ES6

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE.md](LICENSE.md) file for details.

## 🙏 Acknowledgments

- **Yoshihiro Togashi**: Creator of Hunter x Hunter manga and Greed Island concept
- **ASP.NET Core Team**: For the excellent web framework
- **Bootstrap Team**: For the responsive CSS framework
- **Font Awesome**: For the comprehensive icon library

## 📞 Support

For questions or issues:
1. Check the [Troubleshooting](#-troubleshooting) section
2. Review the [Issues](../../issues) page
3. Create a new issue with detailed error information

---

**Happy Coding! May your Greed Island collection grow strong! 🃏✨**
