using ConsoleAppAirlineManagementSystem.Models;
using ConsoleAppAirlineManagementSystem.Repositories;

namespace ConsoleAppAirlineManagementSystem.Services
{
    public class AdminService : IAdminService
    {
        private readonly IAdminRepository _repo;

        public AdminService(IAdminRepository repo)
        {
            _repo = repo;
        }

        public AdminModel Login(string username, string password)
        {
            return _repo.Login(username, password);
        }
    }
}
