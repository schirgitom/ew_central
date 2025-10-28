using DBContext.Model;
using DBContext.Repository;
using DBContext.Repository.Impl;
using Model;

namespace DBContext.UnitOfWork
{
    public interface IUnitOfWork
    {
        DBContext Context { get; }

        ICustomerRepository Customers { get; }

        IEnergyDeviceRepository EnergyDevices { get; }

        Task<int> SaveChangesAsync();


    }
}
