using Microsoft.AspNetCore.Mvc;
using Wpm.Clinic.Api.Application;
using Wpm.Clinic.Api.Commands;

namespace Wpm.Clinic.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClinicController(ILogger<ClinicController> logger, ClinicApplicationService applicationService) : ControllerBase
    {
        [HttpPost("Start")]
        public async Task<IActionResult> Post(StartConsultationCommand command)
        {
            try
            {
                var id = await applicationService.Handle(command);
                return Ok(id);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error starting consultation for patient {PatientId}", command.PatientId);
                return BadRequest();
            }
        }

        [HttpPost("End")]
        public async Task<IActionResult> Post(EndConsultationCommand command)
        {
            try
            {
                await applicationService.Handle(command);
                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error ending consultation {ConsultationId}", command.ConsultationId);
                return BadRequest();
            }
        }

        [HttpPut("Diagnosis")]
        public async Task<IActionResult> Put(SetDiagnosisCommand command)
        {
            try
            {
                await applicationService.Handle(command);
                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error setting diagnosis for consultation {ConsultationId}", command.ConsultationId);
                return BadRequest();
            }
        }

        [HttpPut("Treatment")]
        public async Task<IActionResult> Put(SetTreatmentCommand command)
        {
            try
            {
                await applicationService.Handle(command);
                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error setting treatment for consultation {ConsultationId}", command.ConsultationId);
                return BadRequest();
            }
        }

        [HttpPut("Weight")]
        public async Task<IActionResult> Put(SetWeightCommand command)
        {
            try
            {
                await applicationService.Handle(command);
                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error setting weight for consultation {ConsultationId}", command.ConsultationId);
                return BadRequest();
            }
        }

        [HttpPut("AdministerDrug")]
        public async Task<IActionResult> Put(AdministerDrugCommand command)
        {
            try
            {
                await applicationService.Handle(command);
                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error administering drug for consultation {ConsultationId}", command.ConsultationId);
                return BadRequest();
            }
        }

        [HttpPut("RegisterVitalSigns")]
        public async Task<IActionResult> Put(RegisterVitalSignsCommand command)
        {
            try
            {
                await applicationService.Handle(command);
                return Ok();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error registering vital signs for consultation {ConsultationId}", command.ConsultationId);
                return BadRequest();
            }
        }
    }
}
