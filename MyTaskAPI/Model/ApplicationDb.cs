using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MyTaskAPI.Model.Tasks;


namespace MyTaskAPI.Model
{
    public class ApplicationDbContext : IdentityDbContext<
        ApplicationUser, ApplicationRole, string,
        IdentityUserClaim<string>, ApplicationUserRole, IdentityUserLogin<string>,
        IdentityRoleClaim<string>, IdentityUserToken<string>>
    {

      
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) :
            base(options)
        {
            AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);          

        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseNpgsql();


        public DbSet<Status> TaskStatuses { get; set; }

        public DbSet<ExecutorTask> Executors { set; get; }       

        public DbSet<MyTask> Tasks { set; get; }

        public DbSet<TimeSpent> TimeSpents { set; get; }

        public DbSet<TypeTask> TypeTasks { set; get; }

        public DbSet<TaskTemplate> Template { set; get; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<ApplicationUser>(b =>
            {
                // Each User can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                    .WithOne(e => e.User)
                    .HasForeignKey(ur => ur.UserId)
                    .IsRequired();
            });

            modelBuilder.Entity<ApplicationRole>(b =>
            {
                // Each Role can have many entries in the UserRole join table
                b.HasMany(e => e.UserRoles)
                    .WithOne(e => e.Role)
                    .HasForeignKey(ur => ur.RoleId)
                    .IsRequired();
            });                                                         

            modelBuilder.Entity<Status>().HasData(
                new Status { id = 1, name= "To Do",  createAt= new DateTime(), updateAt= new DateTime() },
                new Status { id = 2, name = "In Progress", createAt = new DateTime(), updateAt = new DateTime() },
                new Status { id = 3, name = "Blocked", createAt = new DateTime(), updateAt = new DateTime() },
                new Status { id = 4, name = "Testing", createAt = new DateTime(), updateAt = new DateTime() },
                new Status { id = 5, name = "Done", createAt = new DateTime(), updateAt = new DateTime() }
            );

            modelBuilder.Entity<TypeTask>().HasData(
                new TypeTask { id = 1, name = "Personal", color= "#CCFFCC" },
                new TypeTask { id = 2, name = "Dev", color = "#CCE5FF" },
                new TypeTask { id = 3, name = "Work", color = "#CCCCFF" }
            );




        }


    }       
}
