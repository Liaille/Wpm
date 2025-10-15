using Wpm.Management.Api.Infrastructure;
using Wpm.Management.Domain;
using Wpm.Management.Domain.Entities;
using Wpm.Management.Domain.ValueObjects;

namespace Wpm.Management.Api.Application
{
    public class ManagementApplicationService(IBreedService breedService,
                                              ManagementDbContext dbContext)
    {
        /// <summary>
        /// 向数据库中添加新的宠物
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task Handle(CreatePetCommand command)
        {
            BreedId breedId = new(command.BreedId, breedService);
            Pet newPet = new(command.Id,
                             command.Name,
                             command.Age,
                             command.Color,
                             command.Sex,
                             breedId);
            await dbContext.Pets.AddAsync(newPet);
            await dbContext.SaveChangesAsync();
        }
    }
}
