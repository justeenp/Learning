using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using PetShopProj.Data;
using PetShopProj.Hubs;
using PetShopProj.Models;

namespace PetShopProj.Controllers
{
    /// <summary>
    /// Test Justeeed
    /// MVC Controller for rendering support call center pages and processing support request forms.
    /// Provides action methods to view call listings, detailed ticket info, and standard edit/delete options.
    /// </summary>
    public class CallsController : Controller
    {
        readonly PetDbContext _ctx;
        readonly IHubContext<CallCenterHub, ICallCenterHub> _signalrHub;

        /// <summary>
        /// Initializes a new instance of the <see cref="CallsController"/> class.
        /// </summary>
        /// <param name="context">The database context.</param>
        /// <param name="signalrHub">The SignalR Hub context for real-time notifications.</param>
        public CallsController(PetDbContext context,
            IHubContext<CallCenterHub, ICallCenterHub> signalrHub)
        {
            _signalrHub = signalrHub;
            _ctx = context;
        }

        /// <summary>
        /// Renders the support calls index dashboard view listing all calls.
        /// </summary>
        public async Task<IActionResult> Index() => View(await _ctx.Calls.ToListAsync());

        /// <summary>
        /// REST-like API endpoint to fetch a JSON list of all calls.
        /// </summary>
        [HttpGet]
        public IActionResult GetCalls()
        {
            var res = _ctx.Calls.ToList();
            return Ok(res);
        }

        /// <summary>
        /// Renders the details page for a specific support call.
        /// </summary>
        /// <param name="id">The ID of the support call.</param>
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || _ctx.Calls == null)
                return NotFound();

            var call = await _ctx.Calls.FirstOrDefaultAsync(m => m.Id == id);
            if (call == null)
                return NotFound();

            return View(call);
        }

        /// <summary>
        /// Renders the support call creation form view.
        /// </summary>
        public IActionResult Create() => View();

        /// <summary>
        /// Handles the POST submission to create a new support call, saves it, and triggers a real-time SignalR push.
        /// </summary>
        /// <param name="call">The support call model details.</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Name,Email,Problem,CallTime,Answered,AnswerTime")] Call call)
        {
            if (ModelState.IsValid)
            {
                _ctx.Add(call);
                await _ctx.SaveChangesAsync();
                
                // Broadcast to CallCenters group using SignalR
                await _signalrHub.Clients.Group("CallCenters").NewCallReceivedAsync(call);
                return RedirectToAction(nameof(Index));
            }
            return View(call);
        }

        /// <summary>
        /// Renders the edit form for a support call.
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
        /// Updates a support call, persists modifications, and notifies clients via SignalR.
        /// </summary>
        /// <param name="id">The ID of the support call.</param>
        /// <param name="call">The updated support call details.</param>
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
                    _ctx.Update(call);
                    await _ctx.SaveChangesAsync();
                    
                    // Broadcast editing to active operator views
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
        /// Deletes a support call by ID and broadcasts updates to the UI in real-time.
        /// </summary>
        /// <param name="id">The ID of the support call to delete.</param>
        public async Task<IActionResult> Delete(int? id)
        {
            try
            {
                var call = await _ctx.Calls.Where(c => c.Id == id).FirstOrDefaultAsync();
                if (call == null) return BadRequest();

                _ctx.Calls.Remove(call);
                if (await _ctx.SaveChangesAsync() > 0)
                {
                    // Broadcast deletion to operators
                    await _signalrHub.Clients.Group("CallCenters").CallDeletedAsync();
                    return RedirectToAction(nameof(Index));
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
        /// Action to confirm deletion of a call (alternate endpoint).
        /// </summary>
        /// <param name="id">The ID of the support call to delete.</param>
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            if (_ctx.Calls == null)
                return Problem("Entity set 'PetDbContext.Calls' is null.");
            var call = await _ctx.Calls.FindAsync(id);
            if (call != null)
                _ctx.Calls.Remove(call);

            await _ctx.SaveChangesAsync();
            await _signalrHub.Clients.Group("CallCenters").CallDeletedAsync();
            return RedirectToAction(nameof(Index));
        }

        /// <summary>
        /// Checks if a support call exists in the database.
        /// </summary>
        bool CallExists(int id) => _ctx.Calls.Any(e => e.Id == id);
    }
}