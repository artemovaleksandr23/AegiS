using AeagiS.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AeagiS.Services
{
    interface IAuthService
    {
        Task<bool> Register(string email, string password);
        Task<bool> Login(string email, string password);
    }
}
public class LocalAuthService : IAuthService
{
    public Task<bool> Register(string email, string password)
    {
        // Временная заглушка - потом заменит напарник
        return Task.FromResult(true);
    }

    public Task<bool> Login(string email, string password)
    {
        // Временная заглушка
        return Task.FromResult(true);
    }
}
