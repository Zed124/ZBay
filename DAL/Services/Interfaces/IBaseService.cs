using DAL.Entities;

namespace DAL.Services.Interfaces;

public interface IBaseService<T> where T : BaseEntity
{
    IQueryable<T> GetAll();
    T GetById(int? id);
    void Add(T entity);
    void Update(T entity);
    void Delete(T entity);
}
