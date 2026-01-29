using ConsoleAppAirlineManagementSystem.Models;

namespace ConsoleAppAirlineManagementSystem.Services
{
    public interface IAdminService
    {
        AdminModel Login(string username, string password);
    }
}
