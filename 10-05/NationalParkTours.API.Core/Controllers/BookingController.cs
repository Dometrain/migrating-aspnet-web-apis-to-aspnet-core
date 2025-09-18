using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using NationalParkTours.API.Core.DataAccess.Core;
using NationalParkTours.API.Core.DataAccess.Core.Models;
using System.Net;

namespace NationalParkTours.API.Controllers
{
    [Authorize]
    [ApiController]
    [ApiExplorerSettings(GroupName = "modern")]
    [Route("api/[controller]")]
    [EnableRateLimiting("5-per-min")]
    public class BookingController : ControllerBase
    {
        private readonly AppDbContextCore _context;

        public BookingController(AppDbContextCore context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        [HttpGet]
        /// <summary>
        /// Retrieves a queryable collection of bookings, including their associated tours.
        /// </summary>
        /// <remarks>This method returns a queryable collection, allowing further filtering,  sorting, or
        /// projection to be performed before executing the query.</remarks>
        /// <returns>An <see cref="IQueryable{T}"/> of <see cref="Booking"/> objects,  where each booking includes its related
        /// tour information.</returns>
        [OutputCache(PolicyName = "60Sec")]
        public IQueryable<Booking> GetBookings()
        {
            return _context.Bookings.Include(i => i.Tour);
        }

        /// <summary>
        /// Retrieves a booking by its unique identifier.
        /// </summary>
        /// <remarks>This method performs an asynchronous lookup for a booking in the database. If a
        /// booking with the specified <paramref name="id"/> exists, it is returned with an HTTP 200 OK response.  If no
        /// booking is found, an HTTP 404 Not Found response is returned.</remarks>
        /// <param name="id">The unique identifier of the booking to retrieve. Must be a positive integer.</param>
        /// <returns>An <see cref="IHttpActionResult"/> containing the booking if found, or a <see cref="NotFoundResult"/> if no
        /// booking exists with the specified identifier.</returns>
        [HttpGet("{id?}")]
        public async Task<ActionResult<Booking>> GetBooking(int id)
        {
            Booking booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            return Ok(booking);
        }

        /// <summary>
        /// Updates an existing booking in the database with the specified ID.
        /// </summary>
        /// <remarks>This method validates the provided booking data and ensures that the <paramref
        /// name="id"/> matches the <see cref="Booking.BookingId"/>.  If the booking does not exist, a <see
        /// cref="NotFound"/> result is returned. If a concurrency conflict occurs, the exception is rethrown.</remarks>
        /// <param name="id">The unique identifier of the booking to update. Must match the <see cref="Booking.BookingId"/> of the
        /// provided <paramref name="booking"/>.</param>
        /// <param name="booking">The updated booking data. The <see cref="Booking.BookingId"/> property must match the <paramref name="id"/>
        /// parameter.</param>
        /// <returns>An <see cref="IHttpActionResult"/> indicating the result of the operation: <list type="bullet">
        /// <item><description><see cref="BadRequest"/> if the model state is invalid or the <paramref name="id"/> does
        /// not match the <see cref="Booking.BookingId"/>.</description></item> <item><description><see
        /// cref="NotFound"/> if no booking with the specified <paramref name="id"/> exists.</description></item>
        /// <item><description><see cref="StatusCode(HttpStatusCode.NoContent)"/> if the update is
        /// successful.</description></item> </list></returns>
        [HttpPut("{id?}/{booking?}")]
        public async Task<IActionResult> PutBooking(int id, Booking booking)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            if (id != booking.BookingId)
            {
                return BadRequest();
            }

            _context.Entry(booking).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!BookingExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return StatusCode((int)HttpStatusCode.NoContent);
        }

        /// <summary>
        /// Creates a new booking and adds it to the database.
        /// </summary>
        /// <remarks>The method validates the provided <paramref name="booking"/> object against the model
        /// state.  If the model state is invalid, the method returns a 400 (Bad Request) response with details about
        /// the validation errors. If the booking is successfully created, the method returns a 201 (Created) response
        /// with the created booking entity  and a location header pointing to the resource's URI.</remarks>
        /// <param name="booking">The booking entity to be created. Must be a valid <see cref="Booking"/> object.</param>
        /// <returns>An <see cref="IHttpActionResult"/> representing the result of the operation.  If successful, returns a
        /// response with status code 201 (Created) and the created booking entity.  If the model state is invalid,
        /// returns a response with status code 400 (Bad Request).  If a conflict occurs due to a duplicate entry,
        /// returns a response with status code 409 (Conflict).</returns>
        /// <exception cref="HttpResponseException">Thrown with status code 409 (Conflict) if a database constraint violation occurs, such as a duplicate entry.</exception>
        //[DbUpdateExceptionFilter]
        [HttpPost("{booking?}")]
        public async Task<ActionResult<Booking>> PostBooking(Booking booking)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            _context.Bookings.Add(booking);

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                if (!(ex?.InnerException?.InnerException is SqlException sqlException))
                    throw;

                if (sqlException.Number == 2627)
                    return Conflict("A conflict occurred (duplicate entry).");
            }

            return CreatedAtRoute("DefaultApi", new { id = booking.BookingId }, booking);
        }

        [HttpDelete("{id?}")]
        public async Task<IActionResult> DeleteBooking(int id)
        {
            Booking booking = await _context.Bookings.FindAsync(id);
            if (booking == null)
            {
                return NotFound();
            }

            _context.Bookings.Remove(booking);
            await _context.SaveChangesAsync();

            return Ok(booking);
        }

        private bool BookingExists(int id)
        {
            return _context.Bookings.Count(e => e.BookingId == id) > 0;
        }
    }
}