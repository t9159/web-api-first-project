using Entities;
//This using isn't used in this file: you can remove it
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
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return user;
        }

        //The assignment asks all functions to use async/await: mark this method async and await FirstOrDefaultAsync()
        public Task<User> GetUser(LoginUser loginUser)
        {
            Task<User> user = _context.Users.FirstOrDefaultAsync(u => u.Email == loginUser.Email && u.Password == loginUser.Password);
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
