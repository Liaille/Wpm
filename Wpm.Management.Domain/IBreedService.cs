using Wpm.Management.Domain.Entities;

namespace Wpm.Management.Domain
{
    /// <summary>
    /// 宠物品种服务接口
    /// </summary>
    public interface IBreedService
    {
        Breed GetBreed(Guid breadId);
    }
}
