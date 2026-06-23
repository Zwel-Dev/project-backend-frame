using EpicWorld.Application.Common.Interfaces;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace EpicWorld.Application.Common.Behaviours;

/// <summary>
/// Opt-in marker: a command implementing this runs inside a single database
/// transaction (unit of work) — so multi-step mutations (e.g. wallet debit +
/// booking + ledger entry) commit atomically or roll back together.
/// </summary>
public interface ITransactionalRequest;

/// <summary>
/// Wraps <see cref="ITransactionalRequest"/> commands in a DB transaction:
/// commit on success, rollback on any exception. Queries and unmarked commands
/// pass straight through (no transaction opened — so nothing touches the DB
/// unless the request actually needs it).
/// </summary>
public class TransactionBehaviour<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : notnull
{
    private readonly IAppDbContext _db;
    private readonly ILogger<TransactionBehaviour<TRequest, TResponse>> _logger;

    public TransactionBehaviour(
        IAppDbContext db,
        ILogger<TransactionBehaviour<TRequest, TResponse>> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task<TResponse> Handle(
        TRequest request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        if (request is not ITransactionalRequest || _db.Database.CurrentTransaction is not null)
        {
            return await next();
        }

        await using var transaction = await _db.Database.BeginTransactionAsync(cancellationToken);
        try
        {
            var response = await next();
            await transaction.CommitAsync(cancellationToken);
            return response;
        }
        catch
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogWarning("Rolled back transaction for {Request}", typeof(TRequest).Name);
            throw;
        }
    }
}
