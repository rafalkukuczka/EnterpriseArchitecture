using System.Text.Json;
using Application.Abstractions;
using Domain.Common;
using Domain.Orders;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Persistence;

public class AppDbContext : DbContext, IAppDbContext
{
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Order>(builder =>
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.CreatedAtUtc).IsRequired();
            builder.Navigation(x => x.Items).UsePropertyAccessMode(PropertyAccessMode.Field);
            builder.HasMany(x => x.Items).WithOne().OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<OrderItem>(builder =>
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.ProductCode).HasMaxLength(80).IsRequired();
            builder.Property(x => x.Quantity).IsRequired();
        });

        modelBuilder.Entity<OutboxMessage>(builder =>
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Type).HasMaxLength(200).IsRequired();
            builder.Property(x => x.Payload).IsRequired();
            builder.HasIndex(x => x.ProcessedOnUtc);
        });
    }

    public override async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        var events = ChangeTracker
            .Entries<AggregateRoot>()
            .SelectMany(x => x.Entity.Events)
            .ToList();

        foreach (var e in events)
        {
            OutboxMessages.Add(new OutboxMessage
            {
                Id = Guid.NewGuid(),
                Type = e.GetType().Name,
                Payload = JsonSerializer.Serialize(e, e.GetType()),
                OccurredOnUtc = e.OccurredOnUtc
            });
        }

        var result = await base.SaveChangesAsync(ct);

        foreach (var entity in ChangeTracker.Entries<AggregateRoot>())
            entity.Entity.ClearEvents();

        return result;
    }
}
