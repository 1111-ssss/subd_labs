using Microsoft.EntityFrameworkCore;
using System.IO;

namespace lab2.Model;

public class PhoneBookContext : DbContext
{
    public DbSet<Person> People => Set<Person>();
    public DbSet<Telephone> Phones => Set<Telephone>();
    public DbSet<TypeTel> Types => Set<TypeTel>();
    public DbSet<Oplata> Payments => Set<Oplata>();
    public DbSet<OplataFull> PaymentDetails => Set<OplataFull>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        DotNetEnv.Env.Load(Path.Combine(AppContext.BaseDirectory, ".env"));
        var connection = Environment.GetEnvironmentVariable("ConnectionString");
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Укажите ConnectionString в файле .env рядом с приложением.");
        options.UseSqlServer(connection);
    }

    protected override void OnModelCreating(ModelBuilder model)
    {
        var person = model.Entity<Person>();
        person.ToTable("People").HasKey(p => p.IDPeople);
        person.Property(p => p.Family).HasMaxLength(50);
        person.Property(p => p.Name).HasMaxLength(50);
        person.Property(p => p.SecName).HasMaxLength(50).IsRequired(false);
        person.Property(p => p.Birthday).HasColumnType("date");
        person.Property(p => p.Notes).HasMaxLength(200)
            .HasDefaultValue(Person.DefaultNotes);

        var type = model.Entity<TypeTel>();
        type.ToTable("TypeTel").HasKey(t => t.IDType);
        type.Property(t => t.TypeTelName).HasColumnName("TypeTel").HasMaxLength(50);

        var phone = model.Entity<Telephone>();
        phone.ToTable("Tel").HasKey(t => t.IDTel);
        phone.Ignore(t => t.TypeName);
        phone.Property(t => t.Number).HasMaxLength(20);
        phone.Property(t => t.AbonentPlata).HasPrecision(10, 2);
        phone.Property(t => t.Stoimost_Min).HasPrecision(10, 2);
        phone.HasOne<Person>().WithMany().HasForeignKey(t => t.IDPeople)
            .OnDelete(DeleteBehavior.Restrict);
        phone.HasOne<TypeTel>().WithMany().HasForeignKey(t => t.IDType)
            .OnDelete(DeleteBehavior.Restrict);

        var payment = model.Entity<Oplata>();
        payment.ToTable("Oplata").HasKey(o => o.IDOplata);
        payment.Property(o => o.Date_Start).HasColumnType("date");
        payment.Property(o => o.Date_End).HasColumnType("date");
        payment.HasOne<Telephone>().WithMany().HasForeignKey(o => o.IDTel)
            .OnDelete(DeleteBehavior.Restrict);

        var details = model.Entity<OplataFull>();
        details.HasNoKey().ToView("View_Oplata_Full");
        details.Ignore(o => o.Total);
        details.Property(o => o.AbonentPlata).HasPrecision(10, 2);
        details.Property(o => o.Stoimost_Min).HasPrecision(10, 2);
    }

    // shortcut: синхронная загрузка малого учебного набора; для больших данных перейти на async.
    public List<Telephone> LoadPhones(int personId) =>
        (from phone in Phones.AsNoTracking()
         join type in Types on phone.IDType equals type.IDType
         where phone.IDPeople == personId
         orderby phone.IDTel
         select new Telephone
         {
             IDTel = phone.IDTel, IDPeople = phone.IDPeople,
             IDType = phone.IDType, Number = phone.Number,
             TypeName = type.TypeTelName, AbonentPlata = phone.AbonentPlata,
             Stoimost_Min = phone.Stoimost_Min
         }).ToList();
}
