using Library.Dtos;
using Library.Models;

namespace Library.Repository.Interfaces;

public interface IUserRepository
{
    bool UserExists(int id);
    bool EmailExists(string email, int? ignoredUserId = null);
    bool UserNameExists(string userName, int? ignoredUserId = null);
    bool IsDeleted(string? nationalCode = null, int? id = null);
    bool NationalCodeExists(string nationalCode, int? ignoredUserId = null);


    void Add(User user);
    void Update(User user);
    List<User> GetAllDeleted();
    List<User> GetAllNotDeleted();
    User? GetById(int id);
    User? GetByNationalCode(string nationalCode);
    void SaveChanges();
}
