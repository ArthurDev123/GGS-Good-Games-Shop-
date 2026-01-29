using ApplicationCore.Domain.Repositories;
using NHibernate;

namespace Infrastructure.UnitOfWork;

public class NHUnitOfWork : IUnitOfWork
{
    private readonly ISession _session;
    private ITransaction? _transaction;

    public NHUnitOfWork(ISession session)
    {
        _session = session;
    }

    public void SaveChanges()
    {
        // Si no hay transacción activa, crear una temporal para hacer commit
        if (_transaction == null || !_transaction.IsActive)
        {
            using (var tempTransaction = _session.BeginTransaction())
            {
                _session.Flush();
                tempTransaction.Commit();
            }
        }
        else
        {
            // Si hay transacción activa, solo hacer flush
            _session.Flush();
        }
    }

    public void BeginTransaction()
    {
        _transaction = _session.BeginTransaction();
    }

    public void Commit()
    {
        _transaction?.Commit();
        _transaction?.Dispose();
        _transaction = null;
    }

    public void Rollback()
    {
        _transaction?.Rollback();
        _transaction?.Dispose();
        _transaction = null;
    }

    public void Dispose()
    {
        _transaction?.Dispose();
        _session?.Dispose();
    }
}
