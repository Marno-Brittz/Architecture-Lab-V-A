using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Sqlite;

namespace LabApi.Models;

public class LicenseContext : DbContext
{
    public DbSet<LicenseItem> LicenseItems{get; set;}


    protected override void OnConfiguring(DbContextOptionsBuilder options) => options.UseSqlite($"Data Source=DefaultConnection");

}