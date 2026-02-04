using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Models;

namespace api.Interfaces
{
    public interface IThucDonRepository
    {
        Task<List<ThucDon>> GetAllAsync();
        Task<ThucDon?> GetByIdAsync(int id);
        Task<ThucDon> AddAsync(ThucDon thucDonModel);
        Task<ThucDon?> UpdateAsync(int id, ThucDon thucDonModel);
        Task<ThucDon?> DeleteAsync(int id);
    }
}