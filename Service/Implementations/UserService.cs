using Library.Dtos;
using Library.Models;
using Library.Repository.Interfaces;
using Library.Results;
using Library.Service.Interfaces;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.Data.SqlClient;

namespace Library.Service.Implementations;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    public UserService(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public ServiceResult<User> Add(UserRegistrationDto newUser)
    {
        var emailExists = _userRepository.EmailExists(newUser.Email);
        if (emailExists)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Conflict, "duplicate_email");
        }

        var userNameExists = _userRepository.UserNameExists(newUser.UserName);
        if (userNameExists)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Conflict, "duplicate_username");
        }

        var nationalCodeExists = _userRepository.NationalCodeExists(newUser.NationalCode);
        if (nationalCodeExists)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Conflict, "duplicate_nationalCode");
        }

        User user = new();
        user.Name = newUser.Name;
        user.Password = newUser.Password;
        user.Email = newUser.Email;
        user.UserName = newUser.UserName;
        user.NationalCode = newUser.NationalCode;
        _userRepository.Add(user);
        _userRepository.SaveChanges();
        return ServiceResult<User>.Ok(user, "User registered successfuly. ");
    }

    public ServiceResult Delete (int id)
    {
        var user = _userRepository.GetById(id);
        if (user == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound,"user_not_found");
        }
        _userRepository.Delete(user);
        _userRepository.SaveChanges();
        return ServiceResult.Ok("user deleted successfuly. ");
    }

    public ServiceResult<List<User>> GetAll()
    {
        var allUsers = _userRepository.GetAll();
        if (allUsers.Count == 0)
        {
            return ServiceResult<List<User>>.Failure(ErrorStatus.NotFound,"user_not_found");
        }
        return ServiceResult<List<User>>.Ok(allUsers);
    }

    public ServiceResult<User> GetById(int id)
    {
        var user = _userRepository.GetById(id);
        if (user == null)
        {
            return ServiceResult<User>.Failure(ErrorStatus.NotFound, "user_not_found");
        }
        return ServiceResult<User>.Ok(user);
    }

    public ServiceResult<User> GetByNationalCode(string nationalCode)
    {
        var user = _userRepository.GetByNationalCode(nationalCode);
        if (user == null)
        {
            return ServiceResult<User>.Failure(ErrorStatus.NotFound, "user_not_found");
        }
        return ServiceResult<User>.Ok(user);
    }

    public ServiceResult<User> Update(int id, UserRegistrationDto updateUser)
    {
        var user = _userRepository.GetById(id);
        if (user == null)
        {
            return ServiceResult<User>.Failure(ErrorStatus.NotFound, "user_not_found");
        }

        var userNameExists = _userRepository.UserNameExists(updateUser.UserName, id);
        if (userNameExists)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Conflict,"duplicate_username", "This UserName already exist, pick another one ...");
        }

        var emailExists = _userRepository.EmailExists(updateUser.Email, id);
        if (emailExists)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Conflict,"duplicate_email" ,"This email already exists, enter another one...");
        }

        var nationalCodeExists = _userRepository.NationalCodeExists(updateUser.NationalCode, id);
        if (nationalCodeExists)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Conflict, "duplicate_nationalCode","this nationalcode already Exists , please enter another one! ");
        }

        if (updateUser.Password.Length < 8)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Validation,"invalid_password", "Weak password, password must have at least 8 character!");
        }

        user.Name = updateUser.Name;
        user.Password = updateUser.Password;
        user.Email = updateUser.Email;
        user.UserName = updateUser.UserName;
        user.NationalCode = updateUser.NationalCode;
        _userRepository.Update(user);
        _userRepository.SaveChanges();
        return ServiceResult<User>.Ok(user);   /// if you have password hash in your table , don't return all of the object.

    }
}
