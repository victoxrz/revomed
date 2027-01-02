using Domain.Entities;
using Domain.Entities.Users;
using Domain.Entities.Visits;
using Domain.Enums;
using Infrastructure.Identity;
using Microsoft.AspNetCore.DataProtection.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class PostgresDbContext(DbContextOptions<PostgresDbContext> options)
    : IdentityUserContext<Account, int>(options),
        IDataProtectionKeyContext
{
    public DbSet<StaffProfile> StaffProfiles { get; set; }
    public DbSet<Patient> Patients { get; set; }
    public DbSet<PatientLink> PatientLinks { get; set; }
    public DbSet<Medic> Medics { get; set; }
    public DbSet<Visit> Visits { get; set; }
    public DbSet<Triage> Triages { get; set; }
    public DbSet<VisitTemplate> Templates { get; set; }
    public DbSet<VisitSuggestion> Suggestions { get; set; }

    public DbSet<DataProtectionKey> DataProtectionKeys { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.HasPostgresExtension("pg_trgm");
        modelBuilder.HasPostgresExtension("unaccent");

        // Identity tables use the account-centric naming.
        modelBuilder.Entity<Account>().ToTable("Accounts");
        modelBuilder.Entity<IdentityUserClaim<int>>().ToTable("AccountClaims");
        modelBuilder.Entity<IdentityUserLogin<int>>().ToTable("AccountLogins");
        modelBuilder.Entity<IdentityUserToken<int>>().ToTable("AccountTokens");

        modelBuilder.Entity<Account>(e =>
        {
            e.Property(a => a.Email).IsRequired();
            e.Property(a => a.UserName).IsRequired();
            e.Property(a => a.Role)
                .HasConversion(
                    role => role.ToString().ToUpperInvariant(),
                    value => Enum.Parse<UserRole>(value, ignoreCase: true)
                )
                .HasMaxLength(20)
                .IsRequired();
        });

        modelBuilder.Entity<StaffProfile>(e =>
        {
            e.ToTable("StaffProfiles");
            e.HasKey(p => p.AccountId);
            e.Property(p => p.AccountId).ValueGeneratedNever();
            e.Property(p => p.FirstName).HasMaxLength(100);
            e.Property(p => p.LastName).HasMaxLength(100);
            e.HasOne<Account>()
                .WithOne()
                .HasForeignKey<StaffProfile>(p => p.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Patient>(e =>
        {
            e.Property(p => p.FirstName).HasMaxLength(100);
            e.Property(p => p.LastName).HasMaxLength(100);
            e.Property(p => p.Gender).HasColumnType("smallint");
            e.Property(p => p.ContactPhone).HasMaxLength(20);
            e.Property(p => p.ContactEmail).HasMaxLength(256);
            e.Property(p => p.Idnp).HasMaxLength(13);
            e.Property(p => p.BloodType).HasColumnType("smallint");
            e.Property(p => p.InsurancePolicy).HasMaxLength(30);
            e.Property(p => p.StreetAddress).HasMaxLength(200);
            e.Property(p => p.Country).HasMaxLength(2).IsFixedLength();

            e.HasIndex(p => p.Idnp)
                .HasDatabaseName(DbConstraints.Patients.IdnpUniqueIndex)
                .IsUnique()
                .HasFilter("\"Idnp\" IS NOT NULL");

            e.ToTable(t =>
            {
                t.HasCheckConstraint(
                    "CK_Patients_Idnp_Digits",
                    "\"Idnp\" IS NULL OR \"Idnp\" ~ '^[0-9]{13}$'"
                );
                t.HasCheckConstraint(
                    "CK_Patients_Country_Iso",
                    "\"Country\" IS NULL OR \"Country\" ~ '^[A-Z]{2}$'"
                );
                t.HasCheckConstraint("CK_Patients_Birthday_Min", "\"Birthday\" >= DATE '1900-01-01'");
            });
        });

        modelBuilder.Entity<PatientLink>().HasQueryFilter(e => e.EndedAt == null);
        modelBuilder.Entity<PatientLink>(e =>
        {
            e.ToTable("PatientLinks");
            e.Property(l => l.Relationship).HasColumnType("smallint");

            e.HasIndex(l => new { l.PatientId, l.AccountId })
                .HasDatabaseName(DbConstraints.PatientLinks.ActivePairUniqueIndex)
                .IsUnique()
                .HasFilter("\"EndedAt\" IS NULL");

            e.HasIndex(l => l.AccountId).HasDatabaseName(DbConstraints.PatientLinks.AccountIndex);

            e.HasOne(p => p.Patient)
                .WithMany()
                .HasForeignKey(l => l.PatientId)
                .HasConstraintName(DbConstraints.PatientLinks.PatientForeignKey)
                .OnDelete(DeleteBehavior.NoAction);

            e.HasOne<Account>()
                .WithMany()
                .HasForeignKey(l => l.AccountId)
                .HasConstraintName(DbConstraints.PatientLinks.AccountForeignKey)
                .OnDelete(DeleteBehavior.NoAction);
        });

        modelBuilder.Entity<Triage>(e =>
        {
            e.HasOne(t => t.Patient)
                .WithMany()
                .HasForeignKey(t => t.PatientId)
                .HasConstraintName(DbConstraints.Triages.PatientForeignKey);
        });

        modelBuilder.Entity<VisitTemplate>(e =>
        {
            e.HasIndex(e => e.Name).IsUnique();
            e.ToTable(t =>
                t.HasCheckConstraint("CK_VisitTemplate_Name_NotEmpty", "char_length(\"Name\") >= 1")
            );
        });

        modelBuilder.Entity<Visit>(e =>
        {
            e.HasOne(e => e.Patient)
                .WithMany()
                .HasForeignKey(e => e.PatientId)
                .HasConstraintName(DbConstraints.Visits.PatientForeignKey)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            e.HasOne(e => e.Medic)
                .WithMany()
                .HasForeignKey(e => e.MedicId)
                .HasPrincipalKey(m => m.AccountId)
                .OnDelete(DeleteBehavior.NoAction)
                .IsRequired();

            e.HasOne(e => e.Template)
                .WithMany()
                .HasForeignKey(e => e.TemplateId)
                .HasConstraintName(DbConstraints.Visits.TemplateForeignKey)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired();

            e.HasOne(e => e.Triage)
                .WithMany()
                .HasForeignKey(e => e.TriageId)
                .HasConstraintName(DbConstraints.Visits.TriageForeignKey)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
        });

        modelBuilder.Entity<VisitSuggestion>(e =>
        {
            e.HasOne(e => e.Visit)
                .WithMany()
                .HasForeignKey(e => e.VisitId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            e.HasOne<VisitTemplate>()
                .WithMany()
                .HasForeignKey(e => e.TemplateId)
                .OnDelete(DeleteBehavior.Cascade)
                .IsRequired();

            e.HasIndex(e => new { e.TitlePath, e.Value }).IsUnique();
        });
    }

    private void UpdateTimestamps()
    {
        var entries = ChangeTracker.Entries<IAuditable>();

        foreach (var e in entries)
        {
            if (e.State == EntityState.Added)
            {
                var now = DateTime.UtcNow;
                e.Entity.CreatedAt = now;
                e.Entity.UpdatedAt = now;
            }

            if (e.State == EntityState.Modified)
                e.Entity.UpdatedAt = DateTime.UtcNow;
        }
    }

    public override int SaveChanges(bool acceptAllChangesOnSuccess)
    {
        UpdateTimestamps();
        return base.SaveChanges(acceptAllChangesOnSuccess);
    }

    public override Task<int> SaveChangesAsync(
        bool acceptAllChangesOnSuccess,
        CancellationToken cancellationToken = default
    )
    {
        UpdateTimestamps();
        return base.SaveChangesAsync(acceptAllChangesOnSuccess, cancellationToken);
    }
}
