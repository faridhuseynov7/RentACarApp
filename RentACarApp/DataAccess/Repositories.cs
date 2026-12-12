using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using RentACarApp.Entities;

namespace RentACarApp.DataAccess
{
    public interface IUserRepository
    {
        User Authenticate(string username, string password);
    }

    public class UserRepository : IUserRepository
    {
        public User Authenticate(string username, string password)
        {
            const string sql = "SELECT UserId, Username, PasswordHash, FullName, Role FROM Users WHERE Username = @u AND PasswordHash = @p";
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                cmd.Parameters.AddWithValue("@p", password);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    if (!r.Read()) return null;
                    return new User
                    {
                        UserId = (int)r["UserId"],
                        Username = r["Username"] as string,
                        PasswordHash = r["PasswordHash"] as string,
                        FullName = r["FullName"] as string,
                        Role = r["Role"] as string
                    };
                }
            }
        }
    }

    public interface ICategoryRepository
    {
        List<Category> GetAll();
    }

    public class CategoryRepository : ICategoryRepository
    {
        public List<Category> GetAll()
        {
            var list = new List<Category>();
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand("SELECT CategoryId, CategoryName FROM Categories ORDER BY CategoryName", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        list.Add(new Category
                        {
                            CategoryId = (int)r["CategoryId"],
                            CategoryName = r["CategoryName"] as string
                        });
                    }
                }
            }
            return list;
        }
    }

    public interface ICarRepository
    {
        List<Car> GetAll();
        Car GetById(int id);
        int Add(Car car);
        void Update(Car car);
        void Delete(int carId);
        void SetAvailability(int carId, bool isAvailable);
    }

    public class CarRepository : ICarRepository
    {
        private const string SelectSql =
            "SELECT c.CarId, c.Brand, c.Model, c.PlateNumber, c.Year, c.DailyPrice, c.CategoryId, c.IsAvailable, cat.CategoryName " +
            "FROM Cars c INNER JOIN Categories cat ON c.CategoryId = cat.CategoryId ";

        public List<Car> GetAll()
        {
            var list = new List<Car>();
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "ORDER BY c.Brand, c.Model", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Car GetById(int id)
        {
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "WHERE c.CarId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public int Add(Car car)
        {
            const string sql =
                "INSERT INTO Cars (Brand, Model, PlateNumber, Year, DailyPrice, CategoryId, IsAvailable) " +
                "VALUES (@b, @m, @p, @y, @price, @cid, 1); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@b", car.Brand);
                cmd.Parameters.AddWithValue("@m", car.Model);
                cmd.Parameters.AddWithValue("@p", car.PlateNumber);
                cmd.Parameters.AddWithValue("@y", car.Year);
                cmd.Parameters.AddWithValue("@price", car.DailyPrice);
                cmd.Parameters.AddWithValue("@cid", car.CategoryId);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Update(Car car)
        {
            const string sql =
                "UPDATE Cars SET Brand = @b, Model = @m, PlateNumber = @p, Year = @y, DailyPrice = @price, CategoryId = @cid " +
                "WHERE CarId = @id";
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@b", car.Brand);
                cmd.Parameters.AddWithValue("@m", car.Model);
                cmd.Parameters.AddWithValue("@p", car.PlateNumber);
                cmd.Parameters.AddWithValue("@y", car.Year);
                cmd.Parameters.AddWithValue("@price", car.DailyPrice);
                cmd.Parameters.AddWithValue("@cid", car.CategoryId);
                cmd.Parameters.AddWithValue("@id", car.CarId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void Delete(int carId)
        {
            const string sql = "DELETE FROM Cars WHERE CarId = @id";
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@id", carId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void SetAvailability(int carId, bool isAvailable)
        {
            const string sql = "UPDATE Cars SET IsAvailable = @avail WHERE CarId = @id";
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@avail", isAvailable);
                cmd.Parameters.AddWithValue("@id", carId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Car Map(SqlDataReader r)
        {
            return new Car
            {
                CarId = (int)r["CarId"],
                Brand = r["Brand"] as string,
                Model = r["Model"] as string,
                PlateNumber = r["PlateNumber"] as string,
                Year = (int)r["Year"],
                DailyPrice = (decimal)r["DailyPrice"],
                CategoryId = (int)r["CategoryId"],
                IsAvailable = (bool)r["IsAvailable"],
                CategoryName = r["CategoryName"] as string
            };
        }
    }

    public interface ICustomerRepository
    {
        List<Customer> GetAll();
        Customer GetById(int id);
        int Add(Customer customer);
        void Delete(int id);
    }

    public class CustomerRepository : ICustomerRepository
    {
        public List<Customer> GetAll()
        {
            var list = new List<Customer>();
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand("SELECT CustomerId, FullName, Phone, DriverLicense FROM Customers ORDER BY FullName", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Customer GetById(int id)
        {
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand("SELECT CustomerId, FullName, Phone, DriverLicense FROM Customers WHERE CustomerId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public int Add(Customer c)
        {
            const string sql =
                "INSERT INTO Customers (FullName, Phone, DriverLicense) VALUES (@fn, @ph, @dl); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@fn", c.FullName);
                cmd.Parameters.AddWithValue("@ph", c.Phone);
                cmd.Parameters.AddWithValue("@dl", c.DriverLicense);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void Delete(int id)
        {
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand("DELETE FROM Customers WHERE CustomerId = @id", conn))
            {
                cmd.Parameters.AddWithValue("@id", id);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Customer Map(SqlDataReader r)
        {
            return new Customer
            {
                CustomerId = (int)r["CustomerId"],
                FullName = r["FullName"] as string,
                Phone = r["Phone"] as string,
                DriverLicense = r["DriverLicense"] as string
            };
        }
    }

    public interface IRentalRepository
    {
        List<Rental> GetAllWithDetails();
        Rental GetActiveRentalByCar(int carId);
        int GetActiveCountByCustomer(int customerId);
        int Add(Rental rental);
        void ReturnCar(int rentalId, DateTime returnDate);
    }

    public class RentalRepository : IRentalRepository
    {
        private const string SelectSql =
            "SELECT r.RentalId, r.CarId, r.CustomerId, r.RentDate, r.Days, r.TotalPrice, r.ReturnDate, " +
            "(c.Brand + ' ' + c.Model) AS CarName, c.PlateNumber, cust.FullName AS CustomerName " +
            "FROM Rentals r " +
            "INNER JOIN Cars c ON r.CarId = c.CarId " +
            "INNER JOIN Customers cust ON r.CustomerId = cust.CustomerId ";

        public List<Rental> GetAllWithDetails()
        {
            var list = new List<Rental>();
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "ORDER BY r.RentalId DESC", conn))
            {
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    while (r.Read()) list.Add(Map(r));
            }
            return list;
        }

        public Rental GetActiveRentalByCar(int carId)
        {
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(SelectSql + "WHERE r.CarId = @cid AND r.ReturnDate IS NULL", conn))
            {
                cmd.Parameters.AddWithValue("@cid", carId);
                conn.Open();
                using (var r = cmd.ExecuteReader())
                    return r.Read() ? Map(r) : null;
            }
        }

        public int GetActiveCountByCustomer(int customerId)
        {
            const string sql = "SELECT COUNT(*) FROM Rentals WHERE CustomerId = @custId AND ReturnDate IS NULL";
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@custId", customerId);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public int Add(Rental r)
        {
            const string sql =
                "INSERT INTO Rentals (CarId, CustomerId, RentDate, Days, TotalPrice, ReturnDate) " +
                "VALUES (@carId, @custId, @rdate, @days, @total, NULL); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@carId", r.CarId);
                cmd.Parameters.AddWithValue("@custId", r.CustomerId);
                cmd.Parameters.AddWithValue("@rdate", r.RentDate);
                cmd.Parameters.AddWithValue("@days", r.Days);
                cmd.Parameters.AddWithValue("@total", r.TotalPrice);
                conn.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        public void ReturnCar(int rentalId, DateTime returnDate)
        {
            const string sql = "UPDATE Rentals SET ReturnDate = @rdate WHERE RentalId = @id AND ReturnDate IS NULL";
            using (var conn = RentACarDb.CreateConnection())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@rdate", returnDate);
                cmd.Parameters.AddWithValue("@id", rentalId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static Rental Map(SqlDataReader r)
        {
            return new Rental
            {
                RentalId = (int)r["RentalId"],
                CarId = (int)r["CarId"],
                CustomerId = (int)r["CustomerId"],
                RentDate = (DateTime)r["RentDate"],
                Days = (int)r["Days"],
                TotalPrice = (decimal)r["TotalPrice"],
                ReturnDate = r["ReturnDate"] as DateTime?,
                CarName = r["CarName"] as string,
                PlateNumber = r["PlateNumber"] as string,
                CustomerName = r["CustomerName"] as string
            };
        }
    }
}
