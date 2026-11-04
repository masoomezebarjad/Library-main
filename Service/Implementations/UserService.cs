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

        var userIsDeleted = _userRepository.IsDeleted(newUser.NationalCode);
        // now we will send info to the front for account being restored.
        if (userIsDeleted)
        {
            return ServiceResult<User>.Failure
                (ErrorStatus.Conflict,
                "user_previously_deleted",
                "an account with this national code was previously deleted. please restore your account. ");
        }

        var userExists = _userRepository.NationalCodeExists(newUser.NationalCode);
        if (userExists)
        {
            return ServiceResult<User>.Failure(
                ErrorStatus.Conflict,
                "user_already_exists",
                "this user has registered before! ");
        }

        if (newUser.Email != null)
        {
            var emailExists = _userRepository.EmailExists(newUser.Email);
            if (emailExists)
            {
                return ServiceResult<User>.Failure(ErrorStatus.Conflict, "duplicate_email");
            }
        }

        var userNameExists = _userRepository.UserNameExists(newUser.UserName);
        if (userNameExists)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Conflict, "duplicate_username");
        }


        if (newUser.Password.Length < 6)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Validation, "Weak_password");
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
    public ServiceResult<User> GetById(int id)
    {
        if (id < 0)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Validation, "invalide_id", "please enter a valid id. ");
        }
        var user = _userRepository.GetById(id);
        if (user == null)
        {
            return ServiceResult<User>.Failure(ErrorStatus.NotFound, "user_not_exist", "such user doesn't exist. ");
        }
        if (user.IsDelete)
        {
            return ServiceResult<User>.Failure(ErrorStatus.NotFound, "user_is_deleted", "user has priviously been deleted. ");
        }
        return ServiceResult<User>.Ok(user);
    }
    public ServiceResult<User> GetByNationalCode(string nationalCode)
    {
        if (string.IsNullOrWhiteSpace(nationalCode))
        {
            return ServiceResult<User>.Failure(ErrorStatus.Validation,
                                               "invalid_nationalCode",
                                               "please enter a valid nationalCode");
        }

        var user = _userRepository.GetByNationalCode(nationalCode);
        if (user == null)
        {
            return ServiceResult<User>.Failure(ErrorStatus.NotFound, "user_not_exist");
        }

        if (user.IsDelete)
        {
            return ServiceResult<User>.Failure(ErrorStatus.NotFound, "user_is_deleted");
        }
        return ServiceResult<User>.Ok(user);
    }
    public ServiceResult<List<User>> GetAll()
    {
        var allUsers = _userRepository.GetAllNotDeleted();
        if (allUsers.Count == 0)
        {
            return ServiceResult<List<User>>.Ok(allUsers, "the list is empty");
        }
        return ServiceResult<List<User>>.Ok(allUsers);
    }
    public ServiceResult<User> Update(int id, UserRegistrationDto updateUser)
    {
        if (id < 0)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Validation, "invalid_id", "please enter a valid id. ");
        }

        var user = _userRepository.GetById(id);
        if (user == null)
        {
            return ServiceResult<User>.Failure(ErrorStatus.NotFound, "user_not_exist");
        }

        if (user.IsDelete)
        {
            return ServiceResult<User>.Failure(ErrorStatus.NotFound,
                                               "user_is_deleted",
                                               "user has previously been deleted. restore the account. ");
        }

        var userNameExists = _userRepository.UserNameExists(updateUser.UserName, id);
        if (userNameExists)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Conflict,
                                               "duplicate_username",
                                               "This UserName already exist, pick another one ...");
        }

        if (updateUser.Email != null)
        {
            var emailExists = _userRepository.EmailExists(updateUser.Email, id);
            if (emailExists)
            {
                return ServiceResult<User>.Failure(ErrorStatus.Conflict,
                                                   "duplicate_email",
                                                   "This email already exists, enter another one...");
            }

        }

        var nationalCodeExists = _userRepository.NationalCodeExists(updateUser.NationalCode, id);
        if (nationalCodeExists)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Conflict, "duplicate_nationalCode", "this nationalcode already Exists , please enter another one! ");
        }

        if (updateUser.Password.Length < 8)
        {
            return ServiceResult<User>.Failure(ErrorStatus.Validation, "invalid_password", "Weak password, password must have at least 8 character!");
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
    public ServiceResult Delete(int id)
    {
        if (id < 0)
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_id");
        }
        var user = _userRepository.GetById(id);
        if (user == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "user_not_found");
        }
        if (user.IsDelete)
        {
            return ServiceResult.Failure(
                ErrorStatus.Conflict,
                "user_already_deleted",
                "user has previously deleted, restore the account. ");
        }
        user.IsDelete = true;
        _userRepository.Update(user);
        _userRepository.SaveChanges();
        return ServiceResult.Ok("user deleted successfuly.");
    }
    protected ServiceResult Restore(User? user)
    {
        if (user == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "user_not_exist");
        }

        if (!user.IsDelete)
        {
            return ServiceResult.Failure(ErrorStatus.Conflict, "user_not_deleted");
        }

        List<string> duplicateList = new();

        var userNameExists = _userRepository.UserNameExists(user.UserName);
        if (userNameExists)
        {
            duplicateList.Add("username");
        }

        if (user.Email != null)
        {
            var emailExists = _userRepository.EmailExists(user.Email);
            if (emailExists)
            {
                duplicateList.Add("email");
            }
        }

        if (duplicateList.Count > 0)
        {
            return ServiceResult.Failure(ErrorStatus.Conflict, "duplicate_user_information", duplicateList: duplicateList);
        }

        user.IsDelete = false;
        _userRepository.Update(user);
        _userRepository.SaveChanges();
        return ServiceResult.Ok("user restored successfuly! ");

    }
    public ServiceResult RestoreById(int id)
    {
        if (id < 0)
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_id");
        }
        var user = _userRepository.GetById(id);

        return Restore(user);
    }
    public ServiceResult RestoreByNationalCode(string nationalCode)
    {
        if (string.IsNullOrWhiteSpace(nationalCode))
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "Invalid_entery");
        }
        var user = _userRepository.GetByNationalCode(nationalCode);

        return Restore(user);
    }
    public ServiceResult ChangeDeletedUserName(string username, string nationalCode)
    {
        if (string.IsNullOrWhiteSpace(username))
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_username");
        }
        if (string.IsNullOrWhiteSpace (nationalCode))
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_nationalCode");
        }

        var user = _userRepository.GetByNationalCode(nationalCode);
        if (user == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "user_not_exist");
        }
        if (!user.IsDelete)
        {
            return ServiceResult.Failure(ErrorStatus.Conflict, "user_not_deleted");
        }

        if (_userRepository.UserNameExists(user.UserName))
        {
            return ServiceResult.Failure(ErrorStatus.Conflict, "previous_username_valid");
        }

        var userNameExists = _userRepository.UserNameExists(username);
        if (userNameExists)
        {
            return ServiceResult.Failure(ErrorStatus.Conflict, "username_already_taken");
        }

        user.UserName = username;
        _userRepository.Update(user);
        _userRepository.SaveChanges();
        return ServiceResult.Ok();
    }
    public ServiceResult ChangeDeletedEmail(string email, string nationalCode)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_email");
        }
        if (string.IsNullOrWhiteSpace(nationalCode))
        {
            return ServiceResult.Failure(ErrorStatus.Validation, "invalid_nationalCode");
        }
        var user = _userRepository.GetByNationalCode(nationalCode);
        if (user == null)
        {
            return ServiceResult.Failure(ErrorStatus.NotFound, "user_not_exist");
        }
        if (!user.IsDelete)
        {
            return ServiceResult.Failure(ErrorStatus.Conflict, "user_not_deleted");
        }

        if (user.Email != null && _userRepository.EmailExists(user.Email))
        {
            return ServiceResult.Failure(ErrorStatus.Conflict, "previous_email_valid");
        }

        var emailExists = _userRepository.EmailExists(email);
        if (emailExists)
        {
            return ServiceResult.Failure(ErrorStatus.Conflict, "Email_already_taken");
        }

        user.Email = email;
        _userRepository.Update(user);
        _userRepository.SaveChanges();
        return ServiceResult.Ok();
    }

}
