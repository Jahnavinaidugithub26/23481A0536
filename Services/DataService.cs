using System;
using System.Collections.Generic;
using System.IO;
using MovieTicketBookingSystem.Models;

namespace MovieTicketBookingSystem.Services
{
    public class DataService
    {
        public List<Movie> LoadMovies()
        {
            List<Movie> movies = new List<Movie>();

            foreach (string line in File.ReadAllLines(Path.Combine("Data", "movies.txt")))
            {
                string[] data = line.Split('|');

                movies.Add(new Movie
                {
                    MovieId = int.Parse(data[0]),
                    MovieName = data[1],
                    Language = data[2],
                    Duration = int.Parse(data[3]),
                    TicketPrice = decimal.Parse(data[4])
                });
            }

            return movies;
        }

        public List<Theater> LoadTheaters()
        {
            List<Theater> theaters = new List<Theater>();

            foreach (string line in File.ReadAllLines(Path.Combine("Data", "theaters.txt")))
            {
                string[] data = line.Split('|');

                theaters.Add(new Theater
                {
                    TheaterId = int.Parse(data[0]),
                    TheaterName = data[1],
                    Location = data[2]
                });
            }

            return theaters;
        }

        public List<Show> LoadShows()
        {
            List<Show> shows = new List<Show>();

            foreach (string line in File.ReadAllLines(Path.Combine("Data", "shows.txt")))
            {
                string[] data = line.Split('|');

                shows.Add(new Show
                {
                    ShowId = int.Parse(data[0]),
                    MovieId = int.Parse(data[1]),
                    TheaterId = int.Parse(data[2]),
                    ShowTime = data[3]
                });
            }

            return shows;
        }

        public List<Customer> LoadCustomers()
        {
            List<Customer> customers = new List<Customer>();

            foreach (string line in File.ReadAllLines(Path.Combine("Data", "customers.txt")))
            {
                string[] data = line.Split('|');

                customers.Add(new Customer
                {
                    CustomerId = int.Parse(data[0]),
                    CustomerName = data[1],
                    WalletBalance = decimal.Parse(data[2])
                });
            }

            return customers;
        }
    }
}