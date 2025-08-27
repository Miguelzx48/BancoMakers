using BancoMakers.Infraestructura.Interfaces.Persistencia;
using BancoMakers.Infraestructura.Interfaces.Repositorio;
using Microsoft.EntityFrameworkCore.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BancoMakers.Infraestructura.Persistencia
{
    public class UnitOfWork : IAsyncDisposable, IUnitOfWork
    {
        private readonly BancoDbContext _ctx;
        private readonly IPrestamoRepositorio _prestamoRepositorio;
        private IDbContextTransaction? _trx;
        private bool disposed = false;

        public UnitOfWork(BancoDbContext ctx, IPrestamoRepositorio prestamoRepositorio)
        {
            _ctx = ctx;
            _prestamoRepositorio = prestamoRepositorio;
        }

        public async Task BeginTransactionAsync(CancellationToken ct = default) 
            => _trx = await _ctx.Database.BeginTransactionAsync(ct);
        
        public async Task<int> SaveChangesAsync(CancellationToken ct = default) => await _ctx.SaveChangesAsync();

        public async Task CommitAsync(CancellationToken ct = default)
        {            
            await _ctx.SaveChangesAsync();
            await _trx.CommitAsync();                        
        }

        public async Task RollbackAsync(CancellationToken ct = default) => await _trx.RollbackAsync(ct);
        
        public ValueTask DisposeAsync() => _ctx.DisposeAsync();
    }
}
