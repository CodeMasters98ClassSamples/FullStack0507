using FullStack0507.MySharedDomain.Entities;

namespace FullStack0507.MySharedInfrastructure.Seeder;

public interface IBaseSeeder<T> where T : IEntity
{
    IEnumerable<T> GetSeedData();
}
