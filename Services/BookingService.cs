using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using MovieTicketBookingSystem.Exceptions;
using MovieTicketBookingSystem.Interfaces;
using MovieTicketBookingSystem.Models;

namespace MovieTicketBookingSystem.Services
{
    public class BookingService
    {
        private readonly INotificationService notificationService;

        public BookingService(INotificationService notificationService)
        {
            this.notificationService = notificationService;
        }

        public void SaveBooking(
            Customer customer,
            Movie movie,
            Theater theater,
            Show show,
            int ticketCount,
            decimal amount)
        {
            Directory.CreateDirectory("Bookings");

            string bookingText =
$@"Customer : {customer.CustomerName}
Movie : {movie.MovieName}
Theater : {theater.TheaterName}
Show : {show.ShowTime}
Tickets : {ticketCount}
Amount : {amount}
Remaining Balance : {customer.WalletBalance}
Date : {DateTime.Now:yyyy-MM-dd}
--------------------------------

";

            File.AppendAllText(
                Path.Combine("Bookings", "bookings.txt"),
                bookingText);

            notificationService.SendNotification("Booking Successful");
        }

        public void ViewBookingHistory()
        {
            string path = Path.Combine("Bookings", "bookings.txt");

            Console.WriteLine();

            if (File.Exists(path))
            {
                Console.WriteLine(File.ReadAllText(path));
            }
            else
            {
                Console.WriteLine("No Bookings Found");
            }
        }

        public void ValidateCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new BookingException("Invalid Customer");
            }
        }

        public void ValidateMovie(Movie movie)
        {
            if (movie == null)
            {
                throw new BookingException("Invalid Movie");
            }
        }

        public void ValidateShow(Show show)
        {
            if (show == null)
            {
                throw new BookingException("Invalid Show");
            }
        }

        public void ValidateTicketCount(int ticketCount)
        {
            if (ticketCount <= 0)
            {
                throw new BookingException("Invalid Ticket Count");
            }
        }

        public void ValidateBalance(decimal balance, decimal amount)
        {
            if (balance < amount)
            {
                throw new BookingException("Insufficient Balance");
            }
        }
    }
}