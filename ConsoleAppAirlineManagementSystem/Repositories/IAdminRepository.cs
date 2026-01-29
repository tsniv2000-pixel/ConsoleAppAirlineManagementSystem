using ConsoleAppAirlineManagementSystem.Models;

namespace ConsoleAppAirlineManagementSystem.Repositories
{
    public interface IAdminRepository
    {
        AdminModel Login(string username, string password);
    }
}
