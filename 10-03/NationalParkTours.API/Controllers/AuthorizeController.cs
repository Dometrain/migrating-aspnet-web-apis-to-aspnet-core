using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Web.Http;
using NationalParkTours.API.DataAccess;
using NationalParkTours.DTO;
using NationalParkTours.API.Helpers;

namespace NationalParkTours.API.Controllers
{
    /// <summary>
    /// Provides endpoints for managing authorization of applications and generating tokens.
    /// </summary>
    /// <remarks>This controller allows clients to retrieve a list of authorized applications and request
    /// authorization tokens by providing valid credentials. It is designed to handle application-level authentication
    /// scenarios.</remarks>
    public class AuthorizeController : ApiController
    {
        private readonly AppDataContext _db = new AppDataContext();
        private readonly JwtTokenHelper _tokenHelper = new JwtTokenHelper();

        /// <summary>
        /// Retrieves a list of authorized applications with their names and token expiration details.
        /// </summary>
        /// <returns>A list of <see cref="AppDto"/> objects, where each object contains the name and token expiration 
        /// information of an authorized application. Returns an empty list if no authorized applications exist.</returns>
        public List<AppDto> Get()
        {
            return _db.AuthorizedApps
                    .Select(i => new AppDto
                    {
                        Name = i.Name,
                        TokenExpiration = i.TokenExpiration
                    }).ToList();
        }

        /// <summary>
        /// Processes an authorization request and generates a token for a valid application.
        /// </summary>
        /// <remarks>The method validates the provided application credentials against the database and
        /// ensures the token has not expired. If the credentials are valid, a new token is generated and
        /// returned.</remarks>
        /// <param name="request">The authorization request containing the application's token and secret.</param>
        /// <returns>An <see cref="IHttpActionResult"/> that represents the result of the operation: <list type="bullet">
        /// <item><description><see cref="BadRequest"/> if the request model is invalid.</description></item>
        /// <item><description><see cref="Unauthorized"/> if the provided credentials are invalid or
        /// expired.</description></item> <item><description><see cref="Ok"/> containing the generated token if the
        /// authorization is successful.</description></item> </list></returns>
        public IHttpActionResult Post(AuthorizeRequestDto request)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);

            var authApp = _db.AuthorizedApps
                .FirstOrDefault(i => i.AppToken == request.AppToken
                                     && i.AppSecret == request.AppSecret
                                     && DateTime.UtcNow < i.TokenExpiration);

            if (authApp == null) return Unauthorized();

            var token = _tokenHelper.CreateToken(authApp);
            return Ok(token);
        }
    }
}
