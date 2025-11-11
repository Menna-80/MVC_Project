using ELearningProject.Context;
using Microsoft.EntityFrameworkCore;

namespace ELearningProject.Repository
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        FacultyContext context;
        DbSet<T> dbSet;
        public GenericRepository(FacultyContext _context)
        {
            context = _context;
            dbSet = context.Set<T>();
        }
        public void Add(T entity)
        {
            dbSet.Add(entity);
        }

        public void Delete(T entity)
        {
            dbSet.Remove(entity);
        }

        public List<T> GetAll()
        {
          return  dbSet.ToList();
        }

        public T? GetById(int id)
        {
          return  dbSet.Find(id);
        }

        public void SaveChanges()
        {
          context.SaveChanges();
        }

        public void Update(T entity)
        {
            dbSet.Update(entity);
        }
        public IQueryable<T> GetQueryable()
        {
            return dbSet.AsQueryable();
        }

        public void DeleteRange(IEnumerable<T> entity)
        {
            dbSet.RemoveRange(entity);
        }
    }
}
