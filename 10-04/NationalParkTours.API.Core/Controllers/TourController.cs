using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NationalParkTours.API.Core.DataAccess.Core;
using NationalParkTours.API.Core.DataAccess.Core.Models;
using NationalParkTours.DTO;
using NationalParkTours.WebUtil;
using System.Net;

namespace NationalParkTours.API.Controllers
{
    [Authorize]
    [ApiController]
    [ApiExplorerSettings(GroupName = "modern")]
    [Route("api/tour")]
    public class TourController : ControllerBase
    {
        private readonly AppDbContextCore _context;

        public TourController(AppDbContextCore context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <summary>
        /// Gets a list of all tours
        /// </summary>
        /// <param name="freeOnly">Show free tours only?</param>
        /// <returns>List of all matching tours</returns>
        [HttpGet]
        public List<TourWithIdandUrlDto> GetAllTours([FromQuery] bool freeOnly = false)
        {
            var query = _context.Tours.AsQueryable();
            if (freeOnly) query = query.Where(i => i.Price == 0.0m);

            var results = query.ToList().Select(i => new TourWithIdandUrlDto
            {
                TourId = i.TourId,
                Name = i.Name,
                Description = i.Description,
                Price = i.Price,
                Url = $"{Request.Scheme + "://" + Request.Host}/api/tour/{UrlHelper.Encode(i.Name)}",
            });

            return results.ToList();
        }

        /// <summary>
        /// Gets a specific tour by ID
        /// </summary>
        /// <param name="id">Tour ID</param>
        /// <returns>Tour</returns>
        [HttpGet("~/api/tour/{id:identity}")]
        public ActionResult<TourDto> Get(int id)
        {
            var item = _context.Tours
                .Where(i => i.TourId == id)
                .Select(i => new TourDto
                {
                    Name = i.Name,
                    Description = i.Description,
                    Price = i.Price
                })
                .FirstOrDefault();

            if (item == null)
            {
                var problemDetails = new ProblemDetails
                {
                    Status = StatusCodes.Status404NotFound,
                    Title = "Tour Not Found",
                    Detail = $"No tour with id {id} exists.",
                    Instance = HttpContext?.Request?.Path
                };
                return NotFound(problemDetails);
            }

            return Ok(item);
        }

        /// <summary>
        /// Gets a specific tour by name
        /// </summary>
        /// <param name="name">All or part of the tour name</param>
        /// <returns>Tour</returns>
        [HttpGet("~/api/tour/{name}")]
        public TourDto Get(string name)
        {
            var item = _context.Tours
                .Where(i => i.Name.Contains(name))
                .Select(i => new TourDto
                {
                    Name = i.Name,
                    Description = i.Description,
                    Price = i.Price
                })
                .FirstOrDefault();

            return item;
        }

        [HttpPost("~/api/tour/search")]
        public IActionResult PostSearch(TourSearchRequestDto request)
        {
            if (request.MinPrice > request.MaxPrice)
            {
                return BadRequest("MinPrice must be less than MaxPrice");
            }

            var query = _context.Tours
                .Select(i => new TourDto
                {
                    Name = i.Name,
                    Description = i.Description,
                    Price = i.Price
                }).Where(i => i.Price <= request.MaxPrice
                              && i.Price >= request.MinPrice);

            return Ok(query.ToList());
        }

        /// <summary>
        /// Creates a new tour and adds it to the database.
        /// </summary>
        /// <param name="dto">The data transfer object containing the details of the tour to create. Must not be null and must include a
        /// valid name and description.</param>
        /// <returns>An <see cref="IHttpActionResult"/> representing the result of the operation.  Returns <see
        /// cref="BadRequest"/> if the input is invalid, or <see cref="CreatedAtRoute"/> with the created tour's details
        /// if the operation is successful.</returns>
        [HttpPost("{dto?}")]
        public IActionResult Post(TourDto dto)
        {
            if (dto == null)
                return BadRequest("Tour data is required.");

            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Description))
                return BadRequest("Name and Description are required.");

            var tour = new Tour
            {
                Name = dto.Name,
                Description = dto.Description,
                Price = dto.Price
            };

            _context.Tours.Add(tour);
            _context.SaveChanges();

            // Optionally return the created tour with its new ID
            return CreatedAtRoute(
                routeName: "DefaultApi", // Specify a valid route name
                routeValues: new { id = tour.TourId },
                value: new TourDto
                {
                    Name = tour.Name,
                    Description = tour.Description,
                    Price = tour.Price
                }
            );
        }

        /// <summary>
        /// Updates the details of an existing tour with the specified ID.
        /// </summary>
        /// <remarks>The <paramref name="dto"/> parameter must include non-empty values for both the
        /// <c>Name</c> and <c>Description</c> properties. If the specified tour ID does not exist, the method returns a
        /// <see cref="NotFound"/> result.</remarks>
        /// <param name="id">The unique identifier of the tour to update.</param>
        /// <param name="dto">An object containing the updated tour details, including name, description, and price.</param>
        /// <returns>An <see cref="IHttpActionResult"/> indicating the result of the operation: <list type="bullet">
        /// <item><description><see cref="BadRequest"/> if the provided data is invalid or
        /// incomplete.</description></item> <item><description><see cref="NotFound"/> if no tour with the specified ID
        /// exists.</description></item> <item><description><see cref="Ok"/> with the updated tour details if the
        /// operation is successful.</description></item> </list></returns>
        [HttpPut("~/api/tour/{id:int}")]
        public IActionResult Put(int id, TourDto dto)
        {
            if (dto == null)
                return BadRequest("Tour data is required.");

            var tour = _context.Tours.FirstOrDefault(t => t.TourId == id);
            if (tour == null)
                return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Name) || string.IsNullOrWhiteSpace(dto.Description))
                return BadRequest("Name and Description are required.");

            tour.Name = dto.Name;
            tour.Description = dto.Description;
            tour.Price = dto.Price;

            _context.SaveChanges();

            return Ok(new TourDto
            {
                Name = tour.Name,
                Description = tour.Description,
                Price = tour.Price
            });
        }

        /// <summary>
        /// Deletes a specific tour by ID.
        /// </summary>
        /// <param name="id">The unique identifier of the tour to delete.</param>
        /// <returns>An <see cref="IHttpActionResult"/> indicating the result of the operation: <list type="bullet">
        /// <item><description><see cref="NotFound"/> if no tour with the specified ID exists.</description></item>
        /// <item><description><see cref="StatusCode(HttpStatusCode.NoContent)"/> if the deletion is successful.</description></item>
        /// </list></returns>
        [HttpDelete("~/api/tour/{id:int}")]
        public IActionResult Delete(int id)
        {
            var tour = _context.Tours.FirstOrDefault(t => t.TourId == id);
            if (tour == null)
                return NotFound();

            _context.Tours.Remove(tour);
            _context.SaveChanges();

            return StatusCode((int)HttpStatusCode.NoContent); // 204 No Content
        }
    }
}