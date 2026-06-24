using Library.Models;

namespace Library.Repository.Interfaces;
public interface IUserRepository
{
    void Add(User user);
    void Update ( User user);
    bool Delete (int id);
    List<User> GetAll();
    User? GetById (int id);
    bool UserExists(int id);
    bool EmailExists (string email , int? ignoreduserId = null);
    bool UserNameExists (string userName , int? ignoreduserId = null);
    void SaveChanges();
    bool NationalCodeExists(string nationalCode , int? ignoredUserId = null);
    User? GetByNationalCode(string nationalCode);
}
