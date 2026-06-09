using Microsoft.AspNetCore.SignalR;
using PetShopProj.Models;

namespace PetShopProj.Hubs
{
    /// <summary>
    /// SignalR Hub for broadcasting call center support events (new calls, edits, deletions) to agent client sessions.
    /// Strongly typed with the client-side contract <see cref="ICallCenterHub"/>.
    /// </summary>
    public class CallCenterHub : Hub<ICallCenterHub>
    {
        /// <summary>
        /// Broadcasts a newly received support call to all operators in the "CallCenters" room group.
        /// </summary>
        /// <param name="newCall">The call ticket that was created.</param>
        public async Task NewCallReceivedAsync(Call newCall) => 
            await Clients.Group("CallCenters").NewCallReceivedAsync(newCall);

        /// <summary>
        /// Broadcasts a call deletion event to all operators in the "CallCenters" room group.
        /// </summary>
        public async Task CallDeletedAsync() =>
            await Clients.Group("CallCenters").CallDeletedAsync();

        /// <summary>
        /// Broadcasts an updated support call details to all operators in the "CallCenters" room group.
        /// </summary>
        /// <param name="editCall">The support call ticket that was modified.</param>
        public async Task CallEditedAsync(Call editCall) =>
            await Clients.Group("CallCenters").CallEditedAsync(editCall);

        /// <summary>
        /// Registers the current client session connection ID into the "CallCenters" group to receive real-time updates.
        /// </summary>
        public async Task JoinCallCenters() => 
            await Groups.AddToGroupAsync(Context.ConnectionId, "CallCenters");
    }
}
