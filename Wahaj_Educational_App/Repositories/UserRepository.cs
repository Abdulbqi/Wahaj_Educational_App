using Microsoft.EntityFrameworkCore;
using Wahaj_Educational_App.Data;
using Wahaj_Educational_App.Entites;
using Wahaj_Educational_App.Interface;

namespace Wahaj_Educational_App.Repositories;

public class UserRepository : IUserRepositroy
{
      private readonly DataContext _context;

    public UserRepository(DataContext context)
    {
        _context = context;
    }

    public async Task<AppUser> AddAsync(AppUser user)
    {
        user.Id = Guid.NewGuid();
        user.isVerified = false;
        user.isActive = true;
        user.isDeleted = false;
        
        await _context.Users.AddAsync(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<AppUser?> GetByIdAsync(Guid id)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Id == id && u.isDeleted == false);
    }

    public async Task<AppUser?> GetByPhoneAsync(string phoneNumber)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.PhoneNumber == phoneNumber && u.isDeleted == false);
    }

    public async Task<List<AppUser>> GetAllAsync()
    {
        return await _context.Users
            .Where(u => u.isDeleted == false)
            .ToListAsync();
    }

    public async Task<AppUser> UpdateAsync(AppUser user)
    {
        _context.Users.Update(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> SoftDeleteAsync(Guid id)
    {
        var user = await GetByIdAsync(id);
        if (user == null) return false;

        user.isDeleted = true;
        user.isActive = false;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<AppUser?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(u => u.Email == email && u.isDeleted == false);
    }

    public async Task<bool> PhoneExistsAsync(string phoneNumber)
    {
        return await _context.Users
            .AnyAsync(u => u.PhoneNumber == phoneNumber && u.isDeleted == false);
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        return await _context.Users
            .AnyAsync(u => u.Email == email && u.isDeleted == false);
    }
    
}