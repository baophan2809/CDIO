using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Helpers;
using api.Models;

namespace api.Interfaces
{
    public interface IUserRepository
    {
        Task<List<User>> GetAllUser(QueryObjectUser query);
        Task<User?> GetByIdAsync(string userName);
        Task<User> CreateAsync(User userModel);
        Task<User?> UpdateAsync(string userName, User userDto);
        Task<User?> DeleteAsync(string userName);
        Task<decimal> CalculateBMI(decimal chieuCao, decimal canNang);
        Task<User?> UpdateUserLoTrinhAn(string userName, int loTrinhAnId);
        Task<User?> RemoveUserLoTrinhAn(string userName);
    }
}