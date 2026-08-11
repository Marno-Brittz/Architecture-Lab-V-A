using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;

namespace LabApi.Models;

public class LicenseContext : DbContext
{
    public DbSet<LicenseItem> LicenseItems{get; set;} = null!;


    //protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlite($"Data Source=DefaultConnection");

    public LicenseContext(DbContextOptions<LicenseContext> options) : base(options){}

}