using MyApp.Domain.Entities;

namespace MyApp.Application.Services;

public class UserService
{
    List<User> users = new List<User>();

    public void CreateUser(User u)
    {
        users.Add(u);
    }

    public List<User> GetUsers()
    {
        return users;
    }

    public void UpdateUser(int id, string f, string l, string a)
    {
        foreach (var item in users)
        {
            if (item.Id == id)
            {
                item.FirstName = f;
                item.LastName = l;
                item.Address = a;
            }
        }
    }

    public void DeleteUser(int id)
    {
        for (int i = 0; i < users.Count; i++)
        {
            if (users[i].Id == id)
            {
                users.RemoveAt(i);
                break;
            }
        }
    }
}