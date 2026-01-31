using Informatics.FinancingDepartmentClient.Models;

namespace Informatics.FinancingDepartmentClient.Interfaces;

public interface ICarService
{
    Task<IEnumerable<Car>> GetAllCarsAsync();  // Fetch all cars
    Task<Car?> GetCarByIdAsync(int id);  // Get a specific car by ID
}
