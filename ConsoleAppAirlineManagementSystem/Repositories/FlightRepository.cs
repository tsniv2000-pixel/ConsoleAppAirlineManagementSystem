using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using ConsoleAppAirlineManagementSystem.Models;

namespace ConsoleAppAirlineManagementSystem.Repositories
{
    public class FlightRepository : IFlightRepository
    {
        private readonly string _conn =
            "Server=DESKTOP-RP0JH7B\\SQLEXPRESS;Database=AirlineDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<FlightModel> GetAllFlights()
        {
            var list = new List<FlightModel>();

            using (SqlConnection con = new SqlConnection(_conn))
            {
                SqlCommand cmd = new SqlCommand("sp_GetAllFlights", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                var dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new FlightModel
                    {
                        FlightId = Convert.ToInt32(dr["FlightId"]),
                        FlightNumber = dr["FlightNumber"].ToString(),
                        DepAirport = dr["DepAirport"].ToString(),
                        DepDate = Convert.ToDateTime(dr["DepDate"]),
                        DepTime = (TimeSpan)dr["DepTime"],
                        ArrAirport = dr["ArrAirport"].ToString(),
                        ArrDate = Convert.ToDateTime(dr["ArrDate"]),
                        ArrTime = (TimeSpan)dr["ArrTime"]
                    });
                }
            }

            return list;
        }

        public FlightModel GetFlightById(int id)
        {
            using (SqlConnection con = new SqlConnection(_conn))
            {
                SqlCommand cmd = new SqlCommand("sp_GetFlightById", con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FlightId", id);

                con.Open();
                var dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    return new FlightModel
                    {
                        FlightId = Convert.ToInt32(dr["FlightId"]),
                        FlightNumber = dr["FlightNumber"].ToString(),
                        DepAirport = dr["DepAirport"].ToString(),
                        DepDate = Convert.ToDateTime(dr["DepDate"]),
                        DepTime = (TimeSpan)dr["DepTime"],
                        ArrAirport = dr["ArrAirport"].ToString(),
                        ArrDate = Convert.ToDateTime(dr["ArrDate"]),
                        ArrTime = (TimeSpan)dr["ArrTime"]
                    };
                }
            }

            return null;
        }

        public void AddFlight(string fno, string dep, string arr,
                              DateTime ddate, TimeSpan dtime,
                              DateTime adate, TimeSpan atime)
        {
            using (SqlConnection con = new SqlConnection(_conn))
            {
                SqlCommand cmd = new SqlCommand("sp_AddFlight", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@FlightNumber", fno);
                cmd.Parameters.AddWithValue("@DepAirport", dep);
                cmd.Parameters.AddWithValue("@ArrAirport", arr);
                cmd.Parameters.AddWithValue("@DepDate", ddate);
                cmd.Parameters.AddWithValue("@DepTime", dtime);
                cmd.Parameters.AddWithValue("@ArrDate", adate);
                cmd.Parameters.AddWithValue("@ArrTime", atime);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateSchedule(int scheduleId, TimeSpan dep, TimeSpan arr)
        {
            using (SqlConnection con = new SqlConnection(_conn))
            {
                SqlCommand cmd = new SqlCommand("sp_UpdateFlightSchedule", con);
                cmd.CommandType = CommandType.StoredProcedure;

                cmd.Parameters.AddWithValue("@ScheduleId", scheduleId);
                cmd.Parameters.AddWithValue("@DepTime", dep);
                cmd.Parameters.AddWithValue("@ArrTime", arr);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public bool AirportExists(string airportCode)
        {
            using (SqlConnection con = new SqlConnection(_conn))
            {
                SqlCommand cmd = new SqlCommand(
                    "SELECT COUNT(1) FROM Airport WHERE AirportCode = @code", con);

                cmd.Parameters.AddWithValue("@code", airportCode);

                con.Open();
                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
    }
}
