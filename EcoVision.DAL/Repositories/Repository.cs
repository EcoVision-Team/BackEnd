using Microsoft.EntityFrameworkCore;
using EcoVision.DAL.Context;
using EcoVision.DAL.Interfaces;
namespace EcoVision.DAL.Repositories;
public sealed class Repository<T>(EcoVisionDbContext db):IRepository<T> where T:class { public async Task<T?> GetByIdAsync(Guid id,CancellationToken ct=default)=>await db.Set<T>().FindAsync([id],ct); public Task AddAsync(T entity,CancellationToken ct=default)=>db.Set<T>().AddAsync(entity,ct).AsTask(); public void Update(T entity)=>db.Set<T>().Update(entity); public void Remove(T entity)=>db.Set<T>().Remove(entity); }
