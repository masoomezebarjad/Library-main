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
        bool userExists = _context.Users.Any(u => u.Id == id);
        return userExists;
    }
    public bool UserNameExists(string userName, int? ignoreduserId = null) /// this means : you can only enter username as input
    {                                                                      /// and put nothing for id part , it will be null 
        bool userNameExists = _context.Users.Any(u => u.UserName == userName && u.Id != ignoreduserId);
        return userNameExists;
    }
    public bool EmailExists(string email, int? ignoreduserId = null)
    {
        bool emailExists = _context.Users.Any(u => u.Email == email && u.Id != ignoreduserId);
        return emailExists;
    }

    /// main body:
    public void Add(User user)
    {   
        _context.Users.Add(user);
    }

    public bool Delete(int id)
    {
        var user = _context.Users.Find(id);
        if (user == null)
        {
            return false;
        }
        _context.Users.Remove(user);
        return true;
    }

    public List<User> GetAll()
    {
        var all = _context.Users.ToList();
        return all;
    }

    public User? GetById(int id)
    {
        var user = _context.Users.Find(id);
        return user;
    }

    public void Update( User user)
    {
        _context.Users.Update(user);
    }
    public void SaveChanges()
    {
        _context.SaveChanges();
    }

    public bool NationalCodeExists(string nationalCode, int? ignoredUserId = null)
    {
        var nationalCodeExists = _context.Users.Any(u => u.NationalCode == nationalCode && u.Id != ignoredUserId);
        return nationalCodeExists;
    }

    public User? GetByNationalCode(string nationalCode)
    {
        var user = _context.Users.SingleOrDefault(u => u.NationalCode == nationalCode);
        return user ;
    }
}
