using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Auth_ImgAPI.Repositories
{
    public class UserRepository<T> : IUserRepository<T> where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;
        public UserRepository(AppDbContext context){
            _context = context;
            _dbSet = context.Set<T>();
        }
        public async Task register(T entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }
        public async Task<T> getMe(int id) => await _dbSet.FindAsync(id);
        
    }
}
