using System;
using System.Text.RegularExpressions;
using ConsoleAppAirlineManagementSystem.Services;

namespace ConsoleAppAirlineManagementSystem.Validations
{
    public class FlightValidator
    {
        private readonly IFlightService _service;

        public FlightValidator(IFlightService service)
        {
            _service = service;
        }

        // 1. Flight Number Validation
        public bool ValidateFlightNumber(string flightNo, out string message)
        {
            if (string.IsNullOrWhiteSpace(flightNo))
            {
                message = "Flight number cannot be empty.";
                return false;
            }

            // Example pattern: FW101, AI202
            if (!Regex.IsMatch(flightNo.Trim().ToUpper(), @"^[A-Z]{2}\d{3}$"))
            {
                message = "Flight number format should be like FW101 or AI202.";
                return false;
            }

            message = string.Empty;
            return true;
        }

        // 2. Airport Code Validation
        public bool ValidateAirport(string code, out string message)
        {
            if (string.IsNullOrWhiteSpace(code))
            {
                message = "Airport code cannot be empty.";
                return false;
            }

            code = code.Trim().ToUpper();

            if (code.Length != 3)
            {
                message = "Airport code must be exactly 3 characters.";
                return false;
            }

            if (!_service.AirportExists(code))
            {
                message = $"Airport code '{code}' does not exist.";
                return false;
            }

            message = string.Empty;
            return true;
        }

        // 3. Date Validation
        public bool ValidateDates(DateTime depDate, DateTime arrDate, out string message)
        {
            if (depDate.Date < DateTime.Today)
            {
                message = "Departure date cannot be in the past.";
                return false;
            }

            if (arrDate.Date < depDate.Date)
            {
                message = "Arrival date cannot be earlier than Departure date.";
                return false;
            }

            message = string.Empty;
            return true;
        }

        // 4. Time Validation
        public bool ValidateTimes(DateTime depDate, TimeSpan depTime,
                                  DateTime arrDate, TimeSpan arrTime,
                                  out string message)
        {
            if (depDate.Date == arrDate.Date && arrTime <= depTime)
            {
                message = "For the same day, Arrival time must be greater than Departure time.";
                return false;
            }

            message = string.Empty;
            return true;
        }

        // 5. Logical Validation
        public bool ValidateRoute(string dep, string arr, out string message)
        {
            if (dep.Trim().ToUpper() == arr.Trim().ToUpper())
            {
                message = "Departure and Arrival airports cannot be the same.";
                return false;
            }

            message = string.Empty;
            return true;
        }
    }
}
