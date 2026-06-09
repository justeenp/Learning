using PetShopProj.Models;

namespace PetShopProj.Hubs
{
    /// <summary>
    /// Contract defining client-side event handlers triggered by the CallCenter SignalR hub server.
    /// </summary>
    public interface ICallCenterHub
    {
        /// <summary>
        /// Triggered when a new support call record is added to the system.
        /// </summary>
        /// <param name="newCall">The newly created support call details.</param>
        Task NewCallReceivedAsync(Call newCall);

        /// <summary>
        /// Triggered when a client successfully registers or joins the support channel group.
        /// </summary>
        Task JoinCallCenters();

        /// <summary>
        /// Triggered when a support call record is deleted.
        /// </summary>
        Task CallDeletedAsync();

        /// <summary>
        /// Triggered when support call details are updated.
        /// </summary>
        /// <param name="editCall">The updated support call instance.</param>
        Task CallEditedAsync(Call editCall);
    }
}