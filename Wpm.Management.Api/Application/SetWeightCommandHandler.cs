using Wpm.Management.Api.Infrastructure;
using Wpm.Management.Domain;
using Wpm.Management.Domain.Events;

namespace Wpm.Management.Api.Application
{
    public class SetWeightCommandHandler: ICommandHandler<SetWeightCommand>
    {
        private readonly ManagementDbContext dbContext;
        private readonly IBreedService breedService;

        public SetWeightCommandHandler(ManagementDbContext dbContext, IBreedService breedService)
        {
            this.dbContext = dbContext;
            this.breedService = breedService;

            DomainEvents.PetWeightUpdated.Subscribe((onPetWeightUpdated) =>
            {
                // 这里向消息代理或服务总线发送消息
            });
        }

        /// <summary>
        /// 设置宠物体重
        /// </summary>
        /// <param name="command"></param>
        /// <returns></returns>
        public async Task Handle(SetWeightCommand command)
        {
            var pet = await dbContext.Pets.FindAsync(command.Id);
            pet?.SetWeight(command.Weight, breedService);
            await dbContext.SaveChangesAsync();
        }
    }
}
