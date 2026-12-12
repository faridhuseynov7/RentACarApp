using System;
using System.Collections.Generic;
using RentACarApp.DataAccess;
using RentACarApp.Entities;

namespace RentACarApp.Business
{
    public class RentalService
    {
        private readonly IRentalRepository _rentals;
        private readonly ICarRepository _cars;
        private readonly ICustomerRepository _customers;

        public RentalService(
            IRentalRepository rentals,
            ICarRepository cars,
            ICustomerRepository customers)
        {
            _rentals = rentals;
            _cars = cars;
            _customers = customers;
        }

        public List<Rental> GetAllWithDetails() => _rentals.GetAllWithDetails();

        public int GetActiveCountByCustomer(int customerId)
        {
            if (customerId <= 0)
                throw new BusinessException("Zəhmət olmasa müştəri seçin.");
            return _rentals.GetActiveCountByCustomer(customerId);
        }

        public void RentCar(int carId, int customerId, int days)
        {
            if (carId <= 0)
                throw new BusinessException("Avtomobil seçilməyib.");
            if (customerId <= 0)
                throw new BusinessException("Müştəri seçilməyib.");
            if (days < 1 || days > 30)
                throw new BusinessException("İcarə müddəti 1 ilə 30 gün arasında olmalıdır.");

            var car = _cars.GetById(carId);
            if (car == null)
                throw new BusinessException("Seçilən avtomobil bazada tapılmadı.");
            if (_customers.GetById(customerId) == null)
                throw new BusinessException("Seçilən müştəri bazada tapılmadı.");

            // Qayda 1: Avtomobil hazırda icarədədirsə ikinci dəfə verilməsin
            var activeCarRental = _rentals.GetActiveRentalByCar(carId);
            if (!car.IsAvailable || activeCarRental != null)
                throw new BusinessException($"Bu avtomobil hazırda '{activeCarRental?.CustomerName ?? "başqa müştəri"}' tərəfindən icarəyə götürülüb!");

            // Qayda 2: Bir müştərinin üzərində eyni anda maksimum 2 aktiv avtomobil ola bilər
            int activeCustomerCount = _rentals.GetActiveCountByCustomer(customerId);
            if (activeCustomerCount >= 2)
                throw new BusinessException("Bu müştərinin üzərində artıq maksimum limit olan 2 aktiv icarə var. Yeni avtomobil üçün əvvəlkini təhvil verməlidir.");

            var rental = new Rental
            {
                CarId = carId,
                CustomerId = customerId,
                RentDate = DateTime.Now,
                Days = days,
                TotalPrice = car.DailyPrice * days,
                ReturnDate = null
            };

            _rentals.Add(rental);
            _cars.SetAvailability(carId, false);
        }

        public void ReturnCar(int rentalId, int carId)
        {
            if (rentalId <= 0)
                throw new BusinessException("Təhvil almaq üçün cədvəldən aktiv icarə sətri seçin.");

            _rentals.ReturnCar(rentalId, DateTime.Now);
            _cars.SetAvailability(carId, true);
        }
    }
}
