using ConsumeNarutoAPI.Controllers.Interfaces;
using ConsumeNarutoAPI.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NarutoAPI.Models.Dtos;
using NarutoModels.Dtos;
using System.Data.SqlTypes;

namespace ConsumeNarutoAPI.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ConsumeNarutoAPIController : ControllerBase, IConsumeNarutoAPIController
    {
        #region ServicesDependencyInjection
        private readonly IConsumeNarutoAPIService _consumeNarutoAPIService;

        public ConsumeNarutoAPIController(IConsumeNarutoAPIService consumeNarutoAPIService)
        {
            _consumeNarutoAPIService = consumeNarutoAPIService;
        }
        #endregion


        [HttpGet("team/{id}")]
        public async Task<ActionResult<TeamDTO>> GetTeamByIdAsync(int id)
        {
            try
            {
               var team = await _consumeNarutoAPIService.GetTeamByIdAsync(id);

                return Ok(team);
            }
            catch(Exception ex)
            {
                return Problem(ex.Message);
            }
        }


        [HttpGet("village/{id}")]
        public async Task<ActionResult<VillageDTO>> GetVillageByIdAsync(int id)
        {
            try
            {
                var village = await _consumeNarutoAPIService.GetVillageByIdAsync(id);

                return Ok(village);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

        [HttpGet("clan/{id}")]
        public async Task<ActionResult<ClanDTO>> GetClanByIdAsync(int id)
        {
            try
            {
                var clan = await _consumeNarutoAPIService.GetClanByIdAsync(id);

                return Ok(clan);
            }
            catch (Exception ex)
            {
                return Problem(ex.Message);
            }
        }

    }
}
