using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using Talabat.Core.Entities;

namespace Talabat.Infrastructure.Interceptor
{
    public class AuditInterceptor: SaveChangesInterceptor
    {
        public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
       DbContextEventData eventData,
       InterceptionResult<int> result,
       CancellationToken cancellationToken = default)
        {
            var context = eventData.Context;

            if (context == null)
                return base.SavingChangesAsync(eventData, result, cancellationToken);

            context.ChangeTracker.DetectChanges();

            var auditLogs = new List<AuditLog>();

            var entries = context.ChangeTracker.Entries()
                .Where(e => e.Entity is not AuditLog &&
                    (e.State == EntityState.Added ||
                     e.State == EntityState.Modified ||
                     e.State == EntityState.Deleted));

            foreach (var entry in entries)
            {
                var auditLog = new AuditLog
                {
                    UserId = "System",
                    EntityName = entry.Entity.GetType().Name,
                    EntityId = entry.Properties
                        .FirstOrDefault(p => p.Metadata.IsPrimaryKey())?
                        .CurrentValue?.ToString() ?? "Unknown",
                    Timestamp = DateTime.UtcNow
                };

                var oldValues = new Dictionary<string, object?>();
                var newValues = new Dictionary<string, object?>();

                if (entry.State == EntityState.Added)
                {
                    auditLog.Action = "Added";

                    foreach (var property in entry.Properties)
                    {
                        if (!property.Metadata.IsPrimaryKey())
                            newValues[property.Metadata.Name] = property.CurrentValue;
                    }
                }

                else if (entry.State == EntityState.Modified)
                {
                    auditLog.Action = "Modified";

                    foreach (var property in entry.Properties)
                    {
                        if (property.IsModified)
                        {
                            oldValues[property.Metadata.Name] = property.OriginalValue;
                            newValues[property.Metadata.Name] = property.CurrentValue;
                        }
                    }
                }

                else if (entry.State == EntityState.Deleted)
                {
                    auditLog.Action = "Deleted";

                    foreach (var property in entry.Properties)
                    {
                        if (!property.Metadata.IsPrimaryKey())
                            oldValues[property.Metadata.Name] = property.OriginalValue;
                    }
                }

                auditLog.OldValues = oldValues.Count > 0
                    ? JsonSerializer.Serialize(oldValues)
                    : null;

                auditLog.NewValues = newValues.Count > 0
                    ? JsonSerializer.Serialize(newValues)
                    : null;

                auditLogs.Add(auditLog);
            }

            context.Set<AuditLog>().AddRange(auditLogs);

            return base.SavingChangesAsync(eventData, result, cancellationToken);
        }
    }
}
