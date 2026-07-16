using Library.Dtos;
using Library.Models;

namespace Library.Repository.Interfaces;
public interface IUserRepository
{
    void Add(User user);
    void Update(User user);
    void Delete(User user);
    List<User> GetAll();
    User? GetById(int id);
    bool UserExists(int id);
    bool EmailExists(string email, int? ignoredUserId = null);
    bool UserNameExists(string userName, int? ignoredUserId = null);
    void SaveChanges();
    bool NationalCodeExists(string nationalCode, int? ignoredUserId = null);
    User? GetByNationalCode(string nationalCode);
}
