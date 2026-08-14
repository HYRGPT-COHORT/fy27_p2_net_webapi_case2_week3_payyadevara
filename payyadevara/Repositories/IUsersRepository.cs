
using payyadevara.Models;

namespace payyadevara.Repositories;

public interface IUsersRepository
{
    Users? GetById(int userID);
    bool EmailExists(string email);
    Users Add(Users user);
}