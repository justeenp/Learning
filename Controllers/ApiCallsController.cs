using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PetShopProj.Data;
using PetShopProj.Hubs;
using PetShopProj.Models;

namespace PetShopProj.Controllers
{
    /// <summary>
    /// Web API Controller for handling call center support request data.
    /// Provides asynchronous endpoints to query, create, edit, and delete support calls,
    /// and triggers real-time updates to connected clients using a SignalR Hub.
    /// </summary>
    [ApiController]
    [Route("api/calls")]
    public class ApiCallsController : Controller
    {
        readonly ICallCenterContext _ctx;
        readonly IHubContext<CallCenterHub, ICallCenterHub> _signalrHub;

        /// <summary>
        /// Initializes a new instance of the <see cref="ApiCallsController"/> class.
        /// </summary>
        /// <param name="hubContext">The hub context for pushing real-time SignalR notifications.</param>
        /// <param name="ctx">The database context representing the call center data.</param>
        public ApiCallsController(IHubContext<CallCenterHub, ICallCenterHub> hubContext,
            ICallCenterContext ctx)
        {
            _signalrHub = hubContext;
            _ctx = ctx;
        }

        /// <summary>
        /// Retrieves all support calls from the database.
        /// </summary>
        /// <returns>A list of all support calls.</returns>
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var calls = await _ctx.Calls.ToListAsync();
            return Ok(calls);
        }

        /// <summary>
        /// Asynchronously deletes a support call by ID and broadcasts the deletion event to all CallCenter SignalR clients.
        /// </summary>
        /// <param name="id">The ID of the support call to delete.</param>
        [HttpDelete("{id:int}")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var call = await _ctx.Calls.Where(c => c.Id == id).FirstOrDefaultAsync();
                if (call == null) return BadRequest();

                _ctx.Calls.Remove(call);
                if (await ((DbContext)_ctx).SaveChangesAsync() > 0)
                {
                    // Push live notification via SignalR to group
                    await _signalrHub.Clients.Group("CallCenters").CallDeletedAsync();
                    return Ok(new { success = true, deletedCall = call });
                }
                else
                    return BadRequest("Database Error");
            }
            catch
            {
                return StatusCode(500);
            }
        }

        /// <summary>
        /// Renders the support call creation view.
        /// </summary>
        public IActionResult Create() => View();

        /// <summary>
        /// Inserts a new support call record and notifies active call center clients in real-time.
        /// </summary>
        /// <param name="call">The support call details bound from the request.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Email,Problem,CallTime,Answered,AnswerTime")] Call call)
        {
            if (ModelState.IsValid)
            {
                ((PetDbContext)_ctx).Add(call);
                await ((PetDbContext)_ctx).SaveChangesAsync();
                
                // Broadcast the new call event to connected agents
                await _signalrHub.Clients.Group("CallCenters").NewCallReceivedAsync(call);
                return RedirectToAction(nameof(Index));
            }
            return View(call);
        }

        /// <summary>
        /// Fetches a specific support call details for editing.
        /// </summary>
        /// <param name="id">The ID of the support call to edit.</param>
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null || _ctx.Calls == null)
                return NotFound();

            var call = await _ctx.Calls.FindAsync(id);
            if (call == null)
                return NotFound();
            return View(call);
        }

        /// <summary>
        /// Updates support call details and notifies call center operators about the changes.
        /// </summary>
        /// <param name="id">The ID of the support call to update.</param>
        /// <param name="call">The updated support call instance.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Email,Problem,CallTime,Answered,AnswerTime")] Call call)
        {
            if (id != call.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    ((PetDbContext)_ctx).Update(call);
                    await ((PetDbContext)_ctx).SaveChangesAsync();
                    
                    // Broadcast editing to clients
                    await _signalrHub.Clients.Group("CallCenters").CallEditedAsync(call);
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!CallExists(call.Id))
                        return NotFound();
                    else
                        throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(call);
        }

        /// <summary>
        /// Verifies whether a support call with the specified ID exists.
        /// </summary>
        private bool CallExists(int id) => _ctx.Calls.Any(e => e.Id == id);
    }
}
