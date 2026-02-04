using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.Helpers;
using api.Models;

namespace api.Interfaces
{
    public interface ILoTrinhAnRepository
    {
        Task<List<LoTrinhAn>> GetAllAsync(LTAQueryObjects query);
        Task<LoTrinhAn?> GetByIdAsync(int id);
        Task<LoTrinhAn> CreateAsync(LoTrinhAn loTrinhAn);
    }
}