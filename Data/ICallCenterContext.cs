using Microsoft.EntityFrameworkCore;
using PetShopProj.Models;

namespace PetShopProj.Data
{
    /// <summary>
    /// Represents the database context abstraction specifically for accessing Support Calls data.
    /// Enables decoupled context retrieval for call-center controller endpoints.
    /// </summary>
    public interface ICallCenterContext
    {
        /// <summary>
        /// Gets or sets the database set of support call entries.
        /// </summary>
        DbSet<Call> Calls { get; set; }
    }
}