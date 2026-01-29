using System;
using System.Collections.Generic;
using ConsoleAppAirlineManagementSystem.Models;

namespace ConsoleAppAirlineManagementSystem.Services
{
    public interface IFlightService
    {
        List<FlightModel> GetAllFlights();
        FlightModel GetFlightById(int id);

        void AddFlight(string fno, string dep, string arr,
                       DateTime ddate, TimeSpan dtime,
                       DateTime adate, TimeSpan atime);

        void UpdateSchedule(int scheduleId, TimeSpan dep, TimeSpan arr);

        bool AirportExists(string airportCode);
    }
}
