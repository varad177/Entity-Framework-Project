using System.Collections.Generic;
using EF_core_assignment.Models;

namespace EF_core_assignment.Services
{
    public interface IAssetService
    {
        Asset Create(Asset asset);
        Asset Update(Guid id, Asset asset);
        bool Delete(Guid id);
        Asset GetById(Guid id);
        IEnumerable<Asset> GetAll();
    }
}
