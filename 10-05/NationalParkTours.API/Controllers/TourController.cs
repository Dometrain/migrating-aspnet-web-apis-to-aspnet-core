using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using NationalParkTours.API.DataAccess;
using NationalParkTours.API.DataAccess.Models;
using NationalParkTours.DTO;
using NationalParkTours.WebUtil;

namespace NationalParkTours.API.Controllers
{
    [Authorize]
    [RoutePrefix("api/tour")]
    public class TourController : ApiController
    {
        private readonly AppDataContext _context = new AppDataContext();

        /// <summary>
        /// Gets a list of all tours
        /// </summary>
        /// <param name="freeOnly">Show free tours only?</param>
        /// <returns>List of all matching tours</returns>
        [HttpGet]
        public List<TourWithIdandUrlDto> GetAllTours(bool freeOnly = false)
        {
            var query = _context.Tours.AsQueryable();
            if (freeOnly) query = query.Where(i => i.Price == 0.0m);

            var results = query.ToList().Select(i => new TourWithIdandUrlDto
            {
                TourId = i.TourId,
                Name = i.Name,
                Description = i.Description,
                Price = i.Price,
                Url = $"{Request.RequestUri.Scheme + "://" + Request.RequestUri.Authority}/api/tour/{UrlHelper.Encode(i.Name)}",
            });

            return results.ToList();
        }

        /// <summary>
        /// Gets a specific tour by ID
        /// </summary>
        /// <param name="id">Tour ID</param>
        /// <returns>Tour</returns>
        [Route("{id:identity}")]
        public TourDto Get(int id)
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

            return item;
        }

        /// <summary>
        /// Gets a specific tour by name
        /// </summary>
        /// <param name="name">All or part of the tour name</param>
        /// <returns>Tour</returns>
        [Route("{name}")]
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

        /// <summary>
        /// Searches for tours that match the specified price range.
        /// </summary>
        /// <remarks>This method filters tours based on the price range provided in the <paramref
        /// name="request"/>.  The returned list includes only the name, description, and price of each matching
        /// tour.</remarks>
        /// <param name="request">The search criteria, including the minimum and maximum price range.  The <see
        /// cref="TourSearchRequestDto.MinPrice"/> must be less than or equal to  <see
        /// cref="TourSearchRequestDto.MaxPrice"/>.</param>
        /// <returns>A list of <see cref="TourDto"/> objects representing tours that fall within the specified price range.  If
        /// no tours match the criteria, an empty list is returned.</returns>
        /// <exception cref="HttpResponseException">Thrown if <paramref name="request"/> specifies a <see cref="TourSearchRequestDto.MinPrice"/>  that is
        /// greater than <see cref="TourSearchRequestDto.MaxPrice"/>.</exception>
        [Route("search")]
        public List<TourDto> PostSearch(TourSearchRequestDto request)
        {
            if (request.MinPrice > request.MaxPrice)
                throw new HttpResponseException(new HttpResponseMessage
                {
                    StatusCode = HttpStatusCode.BadRequest,
                    Content = new StringContent("MinPrice must be less than MaxPrice")
                });

            var query = _context.Tours
                .Select(i => new TourDto
                {
                    Name = i.Name,
                    Description = i.Description,
                    Price = i.Price
                }).Where(i => i.Price <= request.MaxPrice
                              && i.Price >= request.MinPrice);

            return query.ToList();
        }

        /// <summary>
        /// Creates a new tour and adds it to the database.
        /// </summary>
        /// <param name="dto">The data transfer object containing the details of the tour to create. Must not be null and must include a
        /// valid name and description.</param>
        /// <returns>An <see cref="IHttpActionResult"/> representing the result of the operation.  Returns <see
        /// cref="BadRequest"/> if the input is invalid, or <see cref="CreatedAtRoute"/> with the created tour's details
        /// if the operation is successful.</returns>
        [HttpPost]
        public IHttpActionResult Post(TourDto dto)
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
                content: new TourDto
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
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Put(int id, TourDto dto)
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
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var tour = _context.Tours.FirstOrDefault(t => t.TourId == id);
            if (tour == null)
                return NotFound();

            _context.Tours.Remove(tour);
            _context.SaveChanges();

            return StatusCode(HttpStatusCode.NoContent); // 204 No Content
        }
    }
}