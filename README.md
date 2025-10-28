# 📅 Appointment Booking System

A modern, full-featured appointment booking system for doctors, salons, and tutors built with .NET 9.0 and ASP.NET Core MVC.

## 📋 Description

This is a comprehensive web application that allows users to browse available services, book appointments by selecting time slots, and manage their bookings. Administrators can manage services, appointments, and users through a dedicated admin dashboard.

**Key Features:**
- 🔐 User authentication and registration
- 📅 Appointment booking with time slot selection
- 👤 Role-based access (User/Admin)
- 💾 SQLite local database storage
- 🎨 Modern gradient UI design
- 📊 Admin dashboard with statistics
- 🎯 Service management (CRUD operations)
- ✨ Responsive Bootstrap design

## 📦 Installation Steps

### Prerequisites
- .NET 9.0 SDK or later
- Visual Studio 2022, VS Code, or any C# IDE
- Modern web browser

### Installation

1. **Clone or download the project:**
   ```bash
   # If using git
   git clone <repository-url>
   
   # Or extract the project folder
   ```

2. **Navigate to project directory:**
   ```bash
   cd Appointment_Booking_System
   ```

3. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

4. **Build the project:**
   ```bash
   dotnet build
   ```

## 🚀 How to Run the Project

1. **Run the application:**
   ```bash
   dotnet run
   ```

2. **Access the application:**
   - Open your browser
   - Navigate to: `https://localhost:5001` or `http://localhost:5000`

3. **Login with default credentials:**
   - **Admin Account:**
     - Email: `admin@admin.com`
     - Password: `admin123`
   
   - **User Account:**
     - Click "Register" to create a new account

## 🎯 Usage

### For Users
1. Register or login to your account
2. Browse available services (Doctors, Salons, Tutors)
3. Select a service and book an appointment
4. Choose from available time slots
5. View and manage your appointments

### For Admins
1. Login with admin credentials
2. View dashboard statistics
3. Manage services (add, edit, delete)
4. Manage appointments (update status, edit details)
5. Manage users

## 💾 Database

- **Type:** SQLite
- **Location:** `appointments.db` (created automatically)
- **Migration:** Database is created and seeded automatically on first run

**Initial Data Includes:**
- Admin user account
- Sample services (Medical consultation, Salon services, Tutoring)
- Role-based access control

## 🛠️ Technology Stack

- **Framework:** ASP.NET Core MVC 9.0
- **Database:** SQLite with Entity Framework Core
- **Authentication:** ASP.NET Identity
- **Frontend:** Bootstrap 5, jQuery
- **Language:** C#
- **UI:** Modern gradient design with animations

## 📁 Project Structure

```
Appointment_Booking_System/
├── Controllers/
│   ├── AccountController.cs      # Authentication
│   ├── HomeController.cs          # Home page
│   ├── UserController.cs          # User features
│   └── AdminController.cs         # Admin features
├── Models/
│   ├── AppUser.cs                  # User model
│   ├── Service.cs                  # Service model
│   ├── Appointment.cs              # Appointment model
│   └── ViewModels/                 # View models
├── Data/
│   ├── ApplicationDbContext.cs    # Database context
│   └── SeedData.cs                 # Data seeding
├── Views/
│   ├── Shared/
│   │   └── _Layout.cshtml         # Main layout
│   ├── Home/                       # Home views
│   ├── Account/                     # Auth views
│   ├── User/                       # User views
│   └── Admin/                      # Admin views
├── wwwroot/                        # Static files
└── Program.cs                       # Entry point
```

## 🎨 UI Features

- ✨ Modern gradient purple-blue theme
- 🎯 Icon-based navigation with emojis
- 💫 Smooth animations and transitions
- 📱 Fully responsive design
- 🎁 Hover effects on all interactive elements

## 📝 Notes

- The database is created automatically on first run
- Admin account is created during database seeding
- All data is stored locally in SQLite
- No external configuration files needed

## 📄 License

This project is open source and available for educational purposes.

## 👥 Support

For questions or issues, please contact the development team.

