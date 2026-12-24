using DL;
using DL.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace BL
{
    public class RentalService
    {
        private readonly RentalRepository _rentalRepository;

        public RentalService(RentalRepository rentalRepository)
        {
            _rentalRepository = rentalRepository;
        }
        public bool DeleteRental(int rentalId)
        {
            return _rentalRepository.Delete(rentalId);
        }
        public List<Rental> GetAllRentals()
        {
            return _rentalRepository.GetAll();
        }

        public decimal CalculateTotal(Rental r)
        {
            decimal ukupno = r.PricePerDay * r.Days;
            if(r.Days > 7)
            {
                ukupno  = ukupno - ukupno * 0.1M;
            }
            return ukupno;
        }
        public decimal CalculateRevenue(List<Rental> rentals)
        {
            decimal totalRevenue = 0;
            foreach (var rental in rentals)
            {
                totalRevenue += CalculateTotal(rental);
            }
            return totalRevenue;
        }
        public bool AddRental(Rental rental)
        {
            if(string.IsNullOrEmpty(rental.Customer))
            {
                throw new ArgumentException("Invalid rental data.");
            }
            return _rentalRepository.Insert(rental);
        }
    }
}
