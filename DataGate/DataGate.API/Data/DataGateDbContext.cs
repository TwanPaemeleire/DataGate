using DataGate.API.Constants;
using DataGate.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataGate.API.Data;

public class DataGateDbContext : IdentityDbContext<Organisation, IdentityRole<Guid>, Guid>
{
    public DbSet<DataSubject> DataSubjects => Set<DataSubject>();
    public DbSet<RetrievalRequest> RetrievalRequests => Set<RetrievalRequest>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<Group> Groups => Set<Group>();
    public DataGateDbContext(DbContextOptions<DataGateDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        // Set organisation name length limit
        builder.Entity<Organisation>()
               .Property(o => o.Name)
               .HasMaxLength(FieldLimits.OrganisationNameMaxLength);

        // A data subject belongs to one organisation
        builder.Entity<DataSubject>()
               .HasOne(d => d.Organisation)
               .WithMany()
               .HasForeignKey(d => d.OrganisationId)
               .OnDelete(DeleteBehavior.Restrict);

        // A data subject belongs to one group
        builder.Entity<DataSubject>()
               .HasOne(d => d.Group)
               .WithMany()
               .HasForeignKey(d => d.GroupId)
               .OnDelete(DeleteBehavior.Restrict);

        // Set data subject full name length limit
        builder.Entity<DataSubject>()
               .Property(d => d.FullName)
               .HasMaxLength(FieldLimits.FullNameMaxLength);

        // Set data subject additional info length limit
        builder.Entity<DataSubject>()
               .Property(d => d.AdditionalInfo)
               .HasMaxLength(FieldLimits.SubjectAdditionalInfoMaxLength);

        // A group belongs to one organisation
        builder.Entity<Group>()
               .HasOne(g => g.Organisation)
               .WithMany()
               .HasForeignKey(g => g.OrganisationId)
               .OnDelete(DeleteBehavior.Restrict);

        // A group name must be unique within an organisation
        builder.Entity<Group>()
               .HasIndex(g => new { g.OrganisationId, g.Name })
               .IsUnique();

        // Set a group name length limit
        builder.Entity<Group>()
               .Property(g => g.Name)
               .HasMaxLength(FieldLimits.GroupNameMaxLength);

        // The organisation making the retrieval request
        builder.Entity<RetrievalRequest>()
               .HasOne(r => r.RequestingOrganisation)
               .WithMany()
               .HasForeignKey(r => r.RequestingOrganisationId)
               .OnDelete(DeleteBehavior.Restrict);

        // The organisation whose data is being requested
        builder.Entity<RetrievalRequest>()
               .HasOne(r => r.TargetOrganisation)
               .WithMany()
               .HasForeignKey(r => r.TargetOrganisationId)
               .OnDelete(DeleteBehavior.Restrict);

        // The group whose data is being requested
        builder.Entity<RetrievalRequest>()
               .HasOne(r => r.Group)
               .WithMany()
               .HasForeignKey(r => r.GroupId)
               .OnDelete(DeleteBehavior.Restrict);

        // Set request comment length limit
        builder.Entity<RetrievalRequest>()
               .Property(r => r.Comment)
               .HasMaxLength(FieldLimits.RequestCommentMaxLength);

        // Set request decision comment length limit
        builder.Entity<RetrievalRequest>()
               .Property(r => r.DecisionComment)
               .HasMaxLength(FieldLimits.DecisionCommentMaxLength);

        // The organisation responsible for an audit action
        builder.Entity<AuditLog>()
               .HasOne(a => a.Organisation)
               .WithMany()
               .HasForeignKey(a => a.OrganisationId)
               .OnDelete(DeleteBehavior.Restrict);

        // Keep audit logs if a retrieval request is deleted
        builder.Entity<AuditLog>()
               .HasOne(a => a.RetrievalRequest)
               .WithMany()
               .HasForeignKey(a => a.RetrievalRequestId)
               .OnDelete(DeleteBehavior.SetNull);

        // Make audit log action property convert to string
        builder.Entity<AuditLog>()
               .Property(a => a.Action)
               .HasConversion<string>();
    }
}