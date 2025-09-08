using DevExpress.ExpressApp.Design;
using DevExpress.ExpressApp.EFCore.DesignTime;
using DevExpress.ExpressApp.EFCore.Updating;
using DevExpress.Persistent.BaseImpl.EF;
using DevExpress.Persistent.BaseImpl.EF.PermissionPolicy;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using SimpleProjectManager.Module.BusinessObjects;

namespace project_manager.Module.BusinessObjects;

// Main DbContext used by XAF
[TypesInfoInitializer(typeof(project_managerContextInitializer))]
public class project_managerEFCoreDbContext : DbContext
{
    public project_managerEFCoreDbContext(DbContextOptions<project_managerEFCoreDbContext> options)
        : base(options) { }

    public DbSet<Customer> Customers { get; set; }
    public DbSet<Testimonial> Testimonials { get; set; }
    public DbSet<Project> Projects { get; set; }
    public DbSet<ProjectTask> ProjectTasks { get; set; }
    public DbSet<Employee> Employees { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Required for XAF change tracking
        modelBuilder.HasChangeTrackingStrategy(ChangeTrackingStrategy.ChangingAndChangedNotificationsWithOriginalValues);
        modelBuilder.UsePropertyAccessMode(PropertyAccessMode.PreferFieldDuringConstruction);

        // Optional: Explicit table mappings (good to avoid pluralization issues)
        modelBuilder.Entity<Employee>().ToTable("Employees");
        modelBuilder.Entity<Project>().ToTable("Projects");
        modelBuilder.Entity<ProjectTask>().ToTable("ProjectTasks");
        modelBuilder.Entity<Customer>().ToTable("Customers");
        modelBuilder.Entity<Testimonial>().ToTable("Testimonials");
        modelBuilder.Entity<FileData>().ToTable("FileData");
        modelBuilder.Entity<DashboardData>().ToTable("DashboardData");
    }
}

// Used by XAF Model Editor
public class project_managerContextInitializer : DbContextTypesInfoInitializerBase
{
    protected override DbContext CreateDbContext()
    {
        var optionsBuilder = new DbContextOptionsBuilder<project_managerEFCoreDbContext>()
            .UseSqlServer("Integrated Security=SSPI;Pooling=false;Data Source=(localdb)\\mssqllocaldb;Initial Catalog=SimpleProjectManager")
            .UseChangeTrackingProxies()
            .UseObjectSpaceLinkProxies();
        return new project_managerEFCoreDbContext(optionsBuilder.Options);
    }
}

// Used by EF Core tools at design time (migrations, scaffolding, etc.)
public class project_managerDesignTimeDbContextFactory : IDesignTimeDbContextFactory<project_managerEFCoreDbContext>
{
    public project_managerEFCoreDbContext CreateDbContext(string[] args)
    {
        // Throw new InvalidOperationException("Make sure that the database connection string and connection provider are correct. After that, uncomment the code below and remove this exception.");
        var optionsBuilder = new DbContextOptionsBuilder<project_managerEFCoreDbContext>();
        optionsBuilder.UseSqlServer("Integrated Security=SSPI;Pooling=false;Data Source=(localdb)\\mssqllocaldb;Initial Catalog=SimpleProjectManager");
        // Automatically implements the INotifyPropertyChanged interface in the business objects
        optionsBuilder.UseChangeTrackingProxies();
        optionsBuilder.UseObjectSpaceLinkProxies();
        return new project_managerEFCoreDbContext(optionsBuilder.Options);
    }
}
