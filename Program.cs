using System;
using System.Collections.Generic;
using System.Linq;
using MovieTicketBookingSystem.Exceptions;
using MovieTicketBookingSystem.Interfaces;
using MovieTicketBookingSystem.Models;
using MovieTicketBookingSystem.Services;

namespace MovieTicketBookingSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            DataService dataService = new DataService();

            List<Movie> movies = dataService.LoadMovies();
            List<Theater> theaters = dataService.LoadTheaters();
            List<Show> shows = dataService.LoadShows();
            List<Customer> customers = dataService.LoadCustomers();

            INotificationService notificationService =
                new EmailNotificationService();

            BookingService bookingService =
                new BookingService(notificationService);

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine();
                Console.WriteLine("========================================");
                Console.WriteLine("MOVIE TICKET BOOKING SYSTEM");
                Console.WriteLine("========================================");
                Console.WriteLine("1. View Movies");
                Console.WriteLine("2. View Customers");
                Console.WriteLine("3. Book Ticket");
                Console.WriteLine("4. View Booking History");
                Console.WriteLine("5. Exit");
                Console.Write("Choose Option : ");

                int option = int.Parse(Console.ReadLine());

                try
                {
                    switch (option)
                    {
                        case 1:

                            Console.WriteLine();

                            foreach (Movie movie in movies)
                            {
                                Console.WriteLine($"Movie Id : {movie.MovieId}");
                                Console.WriteLine($"Movie Name : {movie.MovieName}");
                                Console.WriteLine($"Language : {movie.Language}");
                                Console.WriteLine($"Duration : {movie.Duration}");
                                Console.WriteLine($"Ticket Price : ₹{movie.TicketPrice}");
                                Console.WriteLine();
                            }

                            break;

                        case 2:

                            Console.WriteLine();

                            foreach (Customer customer in customers)
                            {
                                Console.WriteLine($"Customer Id : {customer.CustomerId}");
                                Console.WriteLine($"Customer Name : {customer.CustomerName}");
                                Console.WriteLine($"Wallet Balance : ₹{customer.WalletBalance}");
                                Console.WriteLine();
                            }

                            break;

                        case 3:

                            Console.WriteLine();
                            Console.WriteLine("Available Customers");

                            foreach (Customer customer in customers)
                            {
                                Console.WriteLine(
                                    $"{customer.CustomerId}. {customer.CustomerName}");
                            }

                            Console.Write("Choose Customer Id : ");
                            int customerId =
                                int.Parse(Console.ReadLine());

                            Customer selectedCustomer =
                                customers.FirstOrDefault(
                                    c => c.CustomerId == customerId);

                            bookingService.ValidateCustomer(
                                selectedCustomer);

                            Console.WriteLine();
                            Console.WriteLine("Available Movies");

                            foreach (Movie movie in movies)
                            {
                                Console.WriteLine(
                                    $"{movie.MovieId}. {movie.MovieName}");
                            }

                            Console.Write("Choose Movie Id : ");
                            int movieId =
                                int.Parse(Console.ReadLine());

                            Movie selectedMovie =
                                movies.FirstOrDefault(
                                    m => m.MovieId == movieId);

                            bookingService.ValidateMovie(
                                selectedMovie);

                            Console.WriteLine();
                            Console.WriteLine("Available Shows");

                            var movieShows =
                                shows.Where(
                                    s => s.MovieId == movieId);

                            foreach (Show show in movieShows)
                            {
                                Console.WriteLine(
                                    $"{show.ShowId}. {show.ShowTime}");
                            }

                            Console.Write("Choose Show Id : ");
                            int showId =
                                int.Parse(Console.ReadLine());

                            Show selectedShow =
                                shows.FirstOrDefault(
                                    s => s.ShowId == showId);

                            bookingService.ValidateShow(
                                selectedShow);

                            Console.Write("Enter Ticket Count : ");

                            int ticketCount =
                                int.Parse(Console.ReadLine());

                            bookingService.ValidateTicketCount(
                                ticketCount);

                            decimal amount =
                                selectedMovie.TicketPrice *
                                ticketCount;

                            Console.WriteLine();
                            Console.WriteLine(
                                $"Movie Price : ₹{selectedMovie.TicketPrice}");

                            Console.WriteLine(
                                $"Ticket Count : {ticketCount}");

                            Console.WriteLine(
                                $"Amount : ₹{amount}");

                            Console.WriteLine();
                            Console.WriteLine(
                                $"Customer Balance : ₹{selectedCustomer.WalletBalance}");

                            Console.WriteLine(
                                $"Required Amount : ₹{amount}");

                            bookingService.ValidateBalance(
                                selectedCustomer.WalletBalance,
                                amount);

                            Console.WriteLine();
                            Console.WriteLine("1. UPI");
                            Console.WriteLine("2. Card");
                            Console.Write("Choose Option : ");

                            int paymentChoice =
                                int.Parse(Console.ReadLine());

                            IPaymentService paymentService;

                            if (paymentChoice == 1)
                            {
                                paymentService =
                                    new UpiPaymentService();
                            }
                            else
                            {
                                paymentService =
                                    new CardPaymentService();
                            }

                            paymentService.ProcessPayment(amount);

                            selectedCustomer.WalletBalance -= amount;

                            Theater selectedTheater =
                                theaters.FirstOrDefault(
                                    t => t.TheaterId ==
                                    selectedShow.TheaterId);

                            bookingService.SaveBooking(
                                selectedCustomer,
                                selectedMovie,
                                selectedTheater,
                                selectedShow,
                                ticketCount,
                                amount);

                            Console.WriteLine();
                            Console.WriteLine(
                                "Booking Completed Successfully");

                            break;

                        case 4:

                            bookingService.ViewBookingHistory();

                            break;

                        case 5:

                            exit = true;

                            Console.WriteLine(
                                "Application Closed");

                            break;

                        default:

                            Console.WriteLine(
                                "Invalid Option");

                            break;
                    }
                }
                catch (BookingException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                catch (Exception ex)
                {
                    Console.WriteLine(
                        "Error : " + ex.Message);
                }
            }
        }
    }
}