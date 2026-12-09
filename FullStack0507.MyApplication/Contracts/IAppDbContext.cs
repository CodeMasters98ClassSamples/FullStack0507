using FullStack0507.MySharedApplication.Wrappers;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text;

namespace FullStack0507.MyApplication.Contracts;

public interface IAppDbContext : IDisposable, IAsyncDisposable
{
    Task<Result> TrySaveChangesAsync(CancellationToken cancellationToken = default);

    Task SaveChangesAsync(CancellationToken ct = default);

    //DbSet<TEntity> Set<TEntity>() where TEntity : class;

}
