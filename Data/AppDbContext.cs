using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

namespace AIDashboard.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    
    // This matches the Table name in your database
    public DbSet<DeviceInventory> Devices { get; set; }
}

[Table("device_inventory")]
public class DeviceInventory
{
    public int Id { get; set; }
    [Column("device_name")]
    public string DeviceName { get; set; }
    // You can add the rest of the columns here if you need to access them via EF Core
    // For this app, we primarily use Dapper for the raw SQL, so just the class existence is enough.
}