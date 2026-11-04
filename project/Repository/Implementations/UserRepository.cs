using Library.Data;
using Library.Repository.Interfaces;
using Library.Models;

namespace Library.Repository.Implementations;

public class UserRepository : IUserRepository
{
    private readonly LibraryDbContext _context;
    public UserRepository(LibraryDbContext context)
    {
        _context = context;
    }

    /// Error handling:
    public bool UserExists(int id)
    {
        bool userExists = _context.Users.Any(u => u.Id == id && u.IsDelete == false);
        return userExists;
    }
    public bool IsDeleted(string? nationalCode = null, int? id = null)
    {
        if (nationalCode != null)
        {
            return _context.Users.Any(u => u.NationalCode == nationalCode && u.IsDelete == true);
        }

        if (id != null && id > 0)
        {
            return _context.Users.Any(u => u.Id == id && u.IsDelete == true);
        }
        return false;
    }
    public bool UserNameExists(string userName, int? ignoredUserId = null)
    {
        bool userNameExists = _context.Users.Any(u => (u.UserName == userName && u.IsDelete == false) && u.Id != ignoredUserId);
        return userNameExists;
    }
    public bool EmailExists(string email, int? ignoredUserId = null)
    {
        bool emailExists = _context.Users.Any(u => (u.Email == email && u.IsDelete == false) && u.Id != ignoredUserId);
        return emailExists;
    }
    public bool NationalCodeExists(string nationalCode, int? ignoredUserId = null)
    {
        var nationalCodeExists = _context.Users.Any(u => (u.NationalCode == nationalCode && u.IsDelete == false) &&
                                                    u.Id != ignoredUserId);
        return nationalCodeExists;
    }


    /// main body:
    public void Add(User user)
    {
        _context.Users.Add(user);
    }
    public List<User> GetAllDeleted()
    {
        var all = _context.Users.Where(u => u.IsDelete == true).ToList();
        return all;
    }
    public List<User> GetAllNotDeleted()
    {
        var users = _context.Users.Where(u => u.IsDelete == false).ToList();
        return users;
    }
    public User? GetById(int id)
    {
        var user = _context.Users.FirstOrDefault(u => u.Id == id);
        return user;
    }
    public User? GetByNationalCode(string nationalCode)
    {
        var user = _context.Users.SingleOrDefault(u => u.NationalCode == nationalCode);
        return user;
    }
    public void Update(User user)
    {
        _context.Users.Update(user);
    }
    public void SaveChanges()
    {
        _context.SaveChanges();
    }
}
