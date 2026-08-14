using Microsoft.EntityFrameworkCore;
using payyadevara.Data;
using payyadevara.Models;

namespace payyadevara.Repositories;

public class UsersRepository(ProjectContext context) : IUsersRepository
{
    public Users? GetById(int userID) =>
        context.Users.SingleOrDefault(user => user.UserID == userID);

    public bool EmailExists(string email) =>
        context.Users.Any(user => user.Email == email);

    public Users Add(Users user)
    {
        context.Users.Add(user);
        context.SaveChanges();
        return user;
    }
}
