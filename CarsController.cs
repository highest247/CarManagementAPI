using CarManagementAPI.Data;
using CarManagementAPI.DTOs;
using CarManagementAPI.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarManagementAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CarsController : ControllerBase
{
    private readonly CarManagementContext _context;
    public CarsController(CarManagementContext context) // when.NET creates the car controller it's
                                                        // dependency injection supplies the CarManage instance
    {
        _context = context;
    }

[HttpGet]
public async Task<IActionResult> GetAllCars()
{
    var cars = await _context.Cars.ToListAsync();

    var response = cars.Select(car => new CarResponseDto
    {
        Id = car.Id,
        Make = car.Make,
        Model = car.Model,
        Year = car.Year,
        Price = car.Price,
        Mileage = car.Mileage,
        Color = car.Color
    }).ToList();

    return Ok(response);
}

    [HttpGet("{id}")]
    public async Task<IActionResult> GetCarById(int id)
    {
        var car = await _context.Cars.FindAsync(id);

        if (car == null)
        {
            return NotFound("Car not found");
        }

        var response = new CarResponseDto
        {
            Id = car.Id,
            Make = car.Make,
            Model = car.Model,
            Year = car.Year,
            Price = car.Price,
            Mileage = car.Mileage,
            Color = car.Color
        };

        return Ok(response);
    }

    [HttpPost]
    public async Task<IActionResult> AddCar([FromBody] CreateCarDto newCar)
    {
        var car = new Car
        {
            Make = newCar.Make,
            Model = newCar.Model,
            Year = newCar.Year,
            Price = newCar.Price,
            Mileage = newCar.Mileage,
            Color = newCar.Color
        };

        _context.Cars.Add(car);

        await _context.SaveChangesAsync();

        var response = new CarResponseDto
        {
            Id = car.Id,
            Make = car.Make,
            Model = car.Model,
            Year = car.Year,
            Price = car.Price,
            Mileage = car.Mileage,
            Color = car.Color
        };

        return CreatedAtAction(
            nameof(GetCarById),
            new { id = car.Id },
            response
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCar(int id, [FromBody] UpdateCarDto updatedCar)
    {
        var car = await _context.Cars.FindAsync(id);

        if (car == null)
        {
            return NotFound("Car not found");
        }

        car.Make = updatedCar.Make;
        car.Model = updatedCar.Model;
        car.Year = updatedCar.Year;
        car.Price = updatedCar.Price;
        car.Mileage = updatedCar.Mileage;
        car.Color = updatedCar.Color;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCar(int id)
    {
    var car = await _context.Cars.FindAsync(id);

        if (car == null)
        {
            return NotFound("Car not found");
        }

        _context.Cars.Remove(car);

        await _context.SaveChangesAsync();

        return NoContent();
    }
}
