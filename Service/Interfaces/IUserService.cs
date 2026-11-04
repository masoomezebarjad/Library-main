using Library.Dtos;
using Library.Models;
using Library.Repository.Interfaces;
using Library.Results;

namespace Library.Service.Interfaces;

public interface IUserService
{
    ServiceResult<User> Add(UserRegistrationDto newUser);
    ServiceResult<User> GetById(int id);
    ServiceResult<User>  GetByNationalCode(string nationalCode);
    ServiceResult<List<User>> GetAll();
    ServiceResult<User> Update(int id, UserRegistrationDto updateUser);
    ServiceResult Delete(int id);
    ServiceResult RestoreByNationalCode(string nationalCode);
    ServiceResult RestoreById(int id);
    public ServiceResult ChangeDeletedUserName(string username, string nationalCode);
    public ServiceResult ChangeDeletedEmail(string email, string nationalCode);
}
