using Appointment_Booking_System.Models;
using Microsoft.AspNetCore.Identity;

namespace Appointment_Booking_System.Data
{
    public static class SeedData
    {
        public static async Task Initialize(IServiceProvider serviceProvider)
        {
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            
            if (context == null || userManager == null || roleManager == null)
            {
                return;
            }

            // Ensure database is created
            await context.Database.EnsureCreatedAsync();

            // Create roles
            string[] roles = { "Admin", "User" };
            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            // Create default admin user
            if (await userManager.FindByEmailAsync("admin@admin.com") == null)
            {
                var adminUser = new AppUser
                {
                    UserName = "admin@admin.com",
                    Email = "admin@admin.com",
                    Name = "Administrator",
                    UserType = "Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, "admin123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }

            // Create sample services
            if (!context.Services.Any())
            {
                context.Services.AddRange(
                    new Service
                    {
                        Name = "General Medical Consultation",
                        Description = "Comprehensive health checkup and consultation",
                        Category = "Doctor",
                        Price = 100,
                        DurationMinutes = 30,
                        ProviderName = "Dr. John Smith",
                        IsActive = true
                    },
                    new Service
                    {
                        Name = "Haircut & Styling",
                        Description = "Professional haircut and styling service",
                        Category = "Salon",
                        Price = 25,
                        DurationMinutes = 45,
                        ProviderName = "Style Studio",
                        IsActive = true
                    },
                    new Service
                    {
                        Name = "Math Tutoring",
                        Description = "One-on-one mathematics tutoring session",
                        Category = "Tutor",
                        Price = 50,
                        DurationMinutes = 60,
                        ProviderName = "Math Excellence Academy",
                        IsActive = true
                    }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}

