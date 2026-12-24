using DemoAspNet.Models;
using Microsoft.EntityFrameworkCore;

namespace DemoAspNet.Entities;
public class PizzaDb : DbContext
{
    public PizzaDb(DbContextOptions options) : base(options) { }
    public DbSet<Pizza> Pizzas { get; set; } = null!;
}
