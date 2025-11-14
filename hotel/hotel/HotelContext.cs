using Microsoft.EntityFrameworkCore;

public class HotelContext : DbContext
{
    public HotelContext(string connectionString) : base(new DbContextOptionsBuilder<HotelContext>()
        .UseNpgsql(connectionString).Options)
    { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Room>().HasDiscriminator<string>("RoomType")
            .HasValue<StandardRoom>("Standard")
            .HasValue<DeluxeRoom>("Deluxe")
            .HasValue<Suite>("Suite");
    }

    public DbSet<Room> Rooms { get; set; }
    public DbSet<Guest> Guests { get; set; }
    public DbSet<Reservation> Reservations { get; set; }
}