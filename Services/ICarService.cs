using CarManagementAPI.DTOs;

namespace CarManagementAPI.Services
{
    public interface ICarService
    {
        Task<List<CarResponseDto>> GetAllCarsAsync();

        Task<CarResponseDto?> GetCarByIdAsync(int id);

        Task<CarResponseDto> CreateCarAsync(CreateCarDto newCar);

        Task<bool> UpdateCarAsync(int id, UpdateCarDto updatedCar);

        Task<bool> DeleteCarAsync(int id);
    }
}
