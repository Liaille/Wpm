using Microsoft.AspNetCore.Mvc;
using Wpm.Management.Api.Application;

namespace Wpm.Management.Api.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ManagementController(ILogger<ManagementController> logger,
                                      ManagementApplicationService applicationService,
                                      ICommandHandler<SetWeightCommand> commandHandler) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Post(CreatePetCommand command)
        {
            logger.LogInformation("Received command to create pet: {Command}", command);
            await applicationService.Handle(command);
            return Ok();
        }

        [HttpPut]
        public async Task<IActionResult> Put(SetWeightCommand command)
        {
            logger.LogInformation("Received command to set pet weight: {Command}", command);
            await commandHandler.Handle(command);
            return Ok();
        }
    }
}
