using System;
using ConsoleAppAirlineManagementSystem.Repositories;
using ConsoleAppAirlineManagementSystem.Services;

namespace ConsoleAppAirlineManagementSystem
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Welcome to FlyWithMe Airline System ===\n");

            Console.Write("Username: ");
            string username = Console.ReadLine();

            Console.Write("Password: ");
            string password = ReadPassword();

            IAdminService adminService =
                new AdminService(new AdminRepository());

            var admin = adminService.Login(username, password);

            if (admin == null)
            {
                Console.WriteLine("\nInvalid credentials. Access denied.");
                Console.ReadKey();
                return;
            }

            Console.Clear();
            Console.WriteLine($"Welcome {admin.Username}!\n");

            IFlightService flightService =
                new FlightService(new FlightRepository());

            while (true)
            {
                Console.WriteLine("=== FlyWithMe Airline Admin Dashboard ===");
                Console.WriteLine("1. List All Flights");
                Console.WriteLine("2. Search Flight by Id");
                Console.WriteLine("3. Add Flight");
                Console.WriteLine("4. Update Flight Schedule");
                Console.WriteLine("5. Exit");
                Console.Write("Enter your choice: ");

                if (!int.TryParse(Console.ReadLine(), out int choice))
                {
                    Console.WriteLine("Invalid input. Press any key...");
                    Console.ReadKey();
                    Console.Clear();
                    continue;
                }

                if (choice == 1)
                {
                    var flights = flightService.GetAllFlights();

                    Console.WriteLine("\nID | FlightNo | From -> To | Date | Time");
                    Console.WriteLine("--------------------------------------------");

                    foreach (var f in flights)
                    {
                        Console.WriteLine(
                            $"{f.FlightId} | {f.FlightNumber} | {f.DepAirport}->{f.ArrAirport} | {f.DepDate:yyyy-MM-dd} | {f.DepTime}"
                        );
                    }

                    Console.WriteLine("\nPress any key...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else if (choice == 2)
                {
                    Console.Write("Enter Flight Id: ");
                    int id = int.Parse(Console.ReadLine());

                    var f = flightService.GetFlightById(id);

                    if (f != null)
                    {
                        Console.WriteLine("\nFlight Details:");
                        Console.WriteLine($"Flight No : {f.FlightNumber}");
                        Console.WriteLine($"From      : {f.DepAirport}");
                        Console.WriteLine($"To        : {f.ArrAirport}");
                        Console.WriteLine($"Date      : {f.DepDate:yyyy-MM-dd}");
                        Console.WriteLine($"Time      : {f.DepTime}");
                    }
                    else
                    {
                        Console.WriteLine("\nFlight not found.");
                    }

                    Console.WriteLine("\nPress any key...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else if (choice == 3)
                {
                    Console.Write("Flight Number: ");
                    string fno = Console.ReadLine();

                    Console.Write("Departure Airport: ");
                    string dep = Console.ReadLine();

                    Console.Write("Arrival Airport: ");
                    string arr = Console.ReadLine();

                    Console.Write("Departure Date (yyyy-mm-dd): ");
                    DateTime ddate = DateTime.Parse(Console.ReadLine());

                    Console.Write("Departure Time (hh:mm): ");
                    TimeSpan dtime = TimeSpan.Parse(Console.ReadLine());

                    Console.Write("Arrival Date (yyyy-mm-dd): ");
                    DateTime adate = DateTime.Parse(Console.ReadLine());

                    Console.Write("Arrival Time (hh:mm): ");
                    TimeSpan atime = TimeSpan.Parse(Console.ReadLine());

                    flightService.AddFlight(fno, dep, arr, ddate, dtime, adate, atime);
                    Console.WriteLine("\nFlight added successfully.");

                    Console.WriteLine("\nPress any key...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else if (choice == 4)
                {
                    Console.Write("Enter Schedule Id: ");
                    int sid = int.Parse(Console.ReadLine());

                    Console.Write("New Departure Time (hh:mm): ");
                    TimeSpan ndt = TimeSpan.Parse(Console.ReadLine());

                    Console.Write("New Arrival Time (hh:mm): ");
                    TimeSpan nat = TimeSpan.Parse(Console.ReadLine());

                    flightService.UpdateSchedule(sid, ndt, nat);
                    Console.WriteLine("\nFlight schedule updated successfully.");

                    Console.WriteLine("\nPress any key...");
                    Console.ReadKey();
                    Console.Clear();
                }
                else if (choice == 5)
                {
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid choice.");
                    Console.ReadKey();
                    Console.Clear();
                }
            }
        }

        // Masked password input
        static string ReadPassword()
        {
            string password = "";
            ConsoleKeyInfo key;

            do
            {
                key = Console.ReadKey(true);

                if (key.Key == ConsoleKey.Backspace && password.Length > 0)
                {
                    password = password.Substring(0, password.Length - 1);
                    Console.Write("\b \b");
                }
                else if (!char.IsControl(key.KeyChar))
                {
                    password += key.KeyChar;
                    Console.Write("*");
                }
            }
            while (key.Key != ConsoleKey.Enter);

            Console.WriteLine();
            return password;
        }
    }
}
