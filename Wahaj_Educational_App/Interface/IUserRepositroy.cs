using Wahaj_Educational_App.Entites;

namespace Wahaj_Educational_App.Interface;

public interface IUserRepositroy
{
    
    // Create
    Task<AppUser> AddAsync(AppUser user);

    // Read
    Task<AppUser?> GetByIdAsync(Guid id);
    Task<AppUser?> GetByPhoneAsync(string phoneNumber);
    Task<List<AppUser>> GetAllAsync();

    // Update
    Task<AppUser> UpdateAsync(AppUser user);

    // Delete (Hard Delete)
    Task<bool> DeleteAsync(Guid id);

    // Soft Delete (اختياري إذا لديك خاصية IsDeleted)
    Task<bool> SoftDeleteAsync(Guid id);
    Task<bool> EmailExistsAsync(string email);
    Task<bool> PhoneExistsAsync(string phoneNumber);
}

    