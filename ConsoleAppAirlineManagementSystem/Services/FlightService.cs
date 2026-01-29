using System;
using System.Collections.Generic;
using ConsoleAppAirlineManagementSystem.Models;
using ConsoleAppAirlineManagementSystem.Repositories;

namespace ConsoleAppAirlineManagementSystem.Services
{
    public class FlightService : IFlightService
    {
        private readonly IFlightRepository _repo;

        public FlightService(IFlightRepository repo)
        {
            _repo = repo;
        }

        public List<FlightModel> GetAllFlights()
        {
            return _repo.GetAllFlights();
        }

        public FlightModel GetFlightById(int id)
        {
            return _repo.GetFlightById(id);
        }

        public void AddFlight(string fno, string dep, string arr,
                              DateTime ddate, TimeSpan dtime,
                              DateTime adate, TimeSpan atime)
        {
            _repo.AddFlight(fno, dep, arr, ddate, dtime, adate, atime);
        }

        public void UpdateSchedule(int scheduleId, TimeSpan dep, TimeSpan arr)
        {
            _repo.UpdateSchedule(scheduleId, dep, arr);
        }

        public bool AirportExists(string airportCode)
        {
            return _repo.AirportExists(airportCode);
        }
    }
}
