namespace ApiEnCouches.DataAccess
{
    using ApiEnCouches.DataAccess.Entity;

    using Microsoft.EntityFrameworkCore;

    public class AppDbContext : DbContext
    {
        public DbSet<Room> Rooms =>  Set<Room>();
        public DbSet<User> Users =>  Set<User>();
        public DbSet<Slot> Slots =>  Set<Slot>();
        
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
    }
}