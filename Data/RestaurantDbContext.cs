using Microsoft.EntityFrameworkCore;
using RestaurantOrderSystem.Models;
using RestaurantOrderSystem.Services;

namespace RestaurantOrderSystem.Data;

public class RestaurantDbContext : DbContext
{
    public RestaurantDbContext(DbContextOptions<RestaurantDbContext> options) : base(options)
    {
    }
    public DbSet<User> Users => Set<User>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
    public DbSet<Dish> Dishes => Set<Dish>();
    public DbSet<RestaurantTable> Tables => Set<RestaurantTable>();
    public DbSet<Customer> Customers => Set<Customer>();
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>().HasIndex(user => user.Username).IsUnique();
        modelBuilder.Entity<RestaurantTable>().ToTable("Tables");
        modelBuilder.Entity<RestaurantTable>().HasIndex(table => table.Number).IsUnique();
        modelBuilder.Entity<Order>()
            .HasMany(order => order.Items)
            .WithOne(item => item.Order)
            .HasForeignKey(item => item.OrderId)
            .OnDelete(DeleteBehavior.Cascade);
        modelBuilder.Entity<Dish>().Property(dish => dish.Price).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<Order>().Property(order => order.TotalAmount).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<OrderItem>().Property(item => item.UnitPrice).HasColumnType("decimal(10,2)");
        modelBuilder.Entity<OrderItem>().Property(item => item.LineTotal).HasColumnType("decimal(10,2)");
        Seed(modelBuilder);
    }
    private static void Seed(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasData(
            new User { Id = 1, FullName = "Адміністратор ресторану", Username = "admin", PasswordHash = PasswordHasher.Hash("admin123"), Role = UserRole.Admin, CreatedAt = new DateTime(2026, 1, 1, 10, 0, 0) },
            new User { Id = 2, FullName = "Офіціант", Username = "waiter", PasswordHash = PasswordHasher.Hash("waiter123"), Role = UserRole.Waiter, CreatedAt = new DateTime(2026, 1, 1, 10, 5, 0) });

        modelBuilder.Entity<Customer>().HasData(
            new Customer { Id = 1, FullName = "Іван Петренко", Phone = "+380501112233", Notes = "Любить столик біля вікна" },
            new Customer { Id = 2, FullName = "Олена Коваль", Phone = "+380671234567", Notes = "Постійний клієнт" },
            new Customer { Id = 3, FullName = "Марко Савчук", Phone = "+380931010101", Notes = "Замовляє без гострого" });

        modelBuilder.Entity<RestaurantTable>().HasData(
            new RestaurantTable { Id = 1, Number = 1, Seats = 2, Status = TableStatus.Free },
            new RestaurantTable { Id = 2, Number = 2, Seats = 4, Status = TableStatus.Occupied },
            new RestaurantTable { Id = 3, Number = 3, Seats = 6, Status = TableStatus.Reserved },
            new RestaurantTable { Id = 4, Number = 4, Seats = 4, Status = TableStatus.Free });

        modelBuilder.Entity<Dish>().HasData(
     new Dish
     {
         Id = 1,
         Name = "Борщ український",
         Category = "Перші страви",
         Price = 145m,
         Description = "Насичений борщ із яловичиною, сметаною та зеленню.",
         ImagePath = "pack://application:,,,/Resources/Images/borsh.png",
         IsAvailable = true
     },

     new Dish
     {
         Id = 2,
         Name = "Карбонара",
         Category = "Паста",
         Price = 235m,
         Description = "Паста з беконом, вершковим соусом, жовтком і пармезаном.",
         ImagePath = "pack://application:,,,/Resources/Images/carbonara.png",
         IsAvailable = true
     },

     new Dish
     {
         Id = 3,
         Name = "Цезар з куркою",
         Category = "Салати",
         Price = 205m,
         Description = "Салат романо, куряче філе, грінки, пармезан і соус цезар.",
         ImagePath = "pack://application:,,,/Resources/Images/caesar.png",
         IsAvailable = true
     },

     new Dish
     {
         Id = 4,
         Name = "Стейк рібай",
         Category = "Гарячі страви",
         Price = 620m,
         Description = "Соковитий рібай середнього просмаження з ароматним маслом.",
         ImagePath = "pack://application:,,,/Resources/Images/steak.png",
         IsAvailable = true
     },

     new Dish
     {
         Id = 5,
         Name = "Лимонад ягідний",
         Category = "Напої",
         Price = 115m,
         Description = "Освіжаючий домашній лимонад із міксом ягід і м'ятою.",
         ImagePath = "pack://application:,,,/Resources/Images/lemonade.png",
         IsAvailable = true
     },

     new Dish
     {
         Id = 6,
         Name = "Піца Маргарита",
         Category = "Піца",
         Price = 245m,
         Description = "Тонке тісто, томатний соус, моцарела та свіжий базилік.",
         ImagePath = "pack://application:,,,/Resources/Images/margarita.png",
         IsAvailable = true
     },

     new Dish
     {
         Id = 7,
         Name = "Суші Філадельфія",
         Category = "Суші",
         Price = 335m,
         Description = "Роли з лососем, вершковим сиром, огірком та авокадо.",
         ImagePath = "pack://application:,,,/Resources/Images/sushi.png",
         IsAvailable = true
     },

     new Dish
     {
         Id = 8,
         Name = "Чізкейк",
         Category = "Десерти",
         Price = 155m,
         Description = "Класичний вершковий чізкейк із ягідним соусом.",
         ImagePath = "pack://application:,,,/Resources/Images/cheesecake.png",
         IsAvailable = true
     },

     new Dish
     {
         Id = 9,
         Name = "Лате",
         Category = "Напої",
         Price = 85m,
         Description = "Еспресо з ніжним молоком і тонкою молочною пінкою.",
         ImagePath = "pack://application:,,,/Resources/Images/latte.png",
         IsAvailable = true
     },

     new Dish
     {
         Id = 10,
         Name = "Бургер BBQ",
         Category = "Бургери",
         Price = 275m,
         Description = "Яловича котлета, сир чедер, соус BBQ, карамелізована цибуля.",
         ImagePath = "pack://application:,,,/Resources/Images/burger.png",
         IsAvailable = true
     });

        modelBuilder.Entity<Order>().HasData(
            new Order { Id = 1, CustomerId = 1, TableId = 2, UserId = 2, Status = OrderStatus.InProgress, CreatedAt = new DateTime(2026, 5, 19, 12, 0, 0), UpdatedAt = new DateTime(2026, 5, 19, 12, 20, 0), TotalAmount = 350m });

        modelBuilder.Entity<OrderItem>().HasData(
            new OrderItem { Id = 1, OrderId = 1, DishId = 1, Quantity = 1, UnitPrice = 145m, LineTotal = 145m },
            new OrderItem { Id = 2, OrderId = 1, DishId = 3, Quantity = 1, UnitPrice = 205m, LineTotal = 205m });
    }
}
