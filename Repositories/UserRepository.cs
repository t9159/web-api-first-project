using Entities;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
namespace Repositories
{
    public class UserRepository:IUserRepository
    {
        StoreDBContext _context;
        
        public UserRepository(StoreDBContext context)
        {
            _context = context;
        }

        public async Task<User> AddUser(User user) 
        {
            await _context.Users.AddAsync(user);
            await _context.Orders.Include(o=>o.OrderItems).ThenInclude(oi=>oi.Product).FirstOrDefaultAsync();
            await _context.SaveChangesAsync();

            return user;
        }
        public async Task<User> GetUser(int id)
        {
            User user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
            return user;
        }
        public async Task<User> GetUser(LoginUser loginUser)
        {
            User user = await _context.Users.FirstOrDefaultAsync(u => u.Email == loginUser.Email && u.Password == loginUser.Password);
            return user;
        }
    
        public async Task UpdateUser(int id, User updateUserDetails)
        {
            updateUserDetails.Id = id;
            _context.Users.Update(updateUserDetails);
            await _context.SaveChangesAsync();
        }
    }
}
