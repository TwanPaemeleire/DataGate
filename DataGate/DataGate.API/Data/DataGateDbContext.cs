using DataGate.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace DataGate.API.Data;

public class DataGateDbContext : IdentityDbContext<Organisation, IdentityRole<Guid>, Guid>
{
    public DbSet<DataSubject> DataSubjects => Set<DataSubject>();
    public DbSet<RetrievalRequest> RetrievalRequests => Set<RetrievalRequest>();
    public DbSet<RetrievalRequestItem> RetrievalRequestItems => Set<RetrievalRequestItem>();
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

    public DbSet<Group> Groups => Set<Group>();
    public DataGateDbContext(DbContextOptions<DataGateDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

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

        // One retrieval request can contain multiple items
        builder.Entity<RetrievalRequest>()
               .HasMany(r => r.Items)
               .WithOne(i => i.RetrievalRequest)
               .HasForeignKey(i => i.RetrievalRequestId)
               .OnDelete(DeleteBehavior.Cascade);

        // Each request item references one data subject
        builder.Entity<RetrievalRequestItem>()
               .HasOne(i => i.DataSubject)
               .WithMany()
               .HasForeignKey(i => i.DataSubjectId)
               .OnDelete(DeleteBehavior.Restrict);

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
    }
}