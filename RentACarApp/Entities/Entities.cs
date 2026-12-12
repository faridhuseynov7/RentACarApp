using System;

namespace RentACarApp.Entities
{
    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public string FullName { get; set; }
        public string Role { get; set; }
        public bool IsAdmin => string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);
    }

    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }

    public class Car
    {
        public int CarId { get; set; }
        public string Brand { get; set; }
        public string Model { get; set; }
        public string PlateNumber { get; set; }
        public int Year { get; set; }
        public decimal DailyPrice { get; set; }
        public int CategoryId { get; set; }
        public bool IsAvailable { get; set; }

        public string CategoryName { get; set; }
        public string AvailabilityText => IsAvailable ? "✓ Boşdur" : "● İcarədədir";
        public string DisplayText => $"{Brand} {Model} [{PlateNumber}] — {DailyPrice:0.##} AZN/gün";
    }

    public class Customer
    {
        public int CustomerId { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
        public string DriverLicense { get; set; }
        public string DisplayText => $"{FullName} ({DriverLicense})";
    }

    public class Rental
    {
        public int RentalId { get; set; }
        public int CarId { get; set; }
        public int CustomerId { get; set; }
        public DateTime RentDate { get; set; }
        public int Days { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime? ReturnDate { get; set; }

        public string CarName { get; set; }
        public string PlateNumber { get; set; }
        public string CustomerName { get; set; }
        public string Status => ReturnDate == null ? "● Aktiv icarədə" : "✓ Təhvil alınıb";
    }
}
