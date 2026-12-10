using Microsoft.EntityFrameworkCore;
using CarManagementAPI.Models;

namespace CarManagementAPI.Data;

public class CarManagementContext : DbContext
{
    public CarManagementContext(DbContextOptions<CarManagementContext> options)
        : base(options)
    {
    }

    public DbSet<Car> Cars { get; set; }
}