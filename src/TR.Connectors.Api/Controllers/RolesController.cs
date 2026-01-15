using Microsoft.AspNetCore.Mvc;
using TR.Connectors.Api.Requests;
using TR.Connectors.Api.Responses;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/v1/roles")]
    public class RolesController : ControllerBase
    {
        /// <summary>
        /// Авторизация
        /// </summary>
        /// <param name="request">LoginRequest</param>
        /// <returns>TokenResponse</returns>
        [HttpPost("all")]
        public async Task<RoleResponse> AllAsync(LoginRequest request)
        {
            return new RoleResponse
            {
                data = new List<RoleResponseData>
                {

                }
            };
        }
    }
}