using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinkDev.Talabat.Domain.Contracts
{
    public interface IStoreDbContextInitialize
    {
        public Task UpdateDbAsync();
        public Task SeedAsync();
    }
}
