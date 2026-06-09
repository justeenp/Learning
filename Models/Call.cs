using System.ComponentModel.DataAnnotations;

namespace PetShopProj.Models
{
    /// <summary>
    /// Represents a customer support call ticket entity.
    /// Used for tracking visitor issues in the call center view.
    /// </summary>
    public class Call
    {
        /// <summary>
        /// Gets or sets the unique ID of the support call ticket.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the customer name submitting the support request.
        /// </summary>
        [Required]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Gets or sets the contact email address of the customer.
        /// </summary>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        /// <summary>
        /// Gets or sets the text description of the support problem or feedback.
        /// </summary>
        [Required]
        public string Problem { get; set; } = null!;

        /// <summary>
        /// Gets or sets the timestamp when the support call was created.
        /// </summary>
        public DateTime CallTime { get; set; } = DateTime.UtcNow;

        /// <summary>
        /// Gets or sets a value indicating whether the ticket has been answered or closed by an operator.
        /// </summary>
        public bool Answered { get; set; } = false;

        /// <summary>
        /// Gets or sets the timestamp when the ticket was answered.
        /// </summary>
        public DateTime AnswerTime { get; set; } = DateTime.MinValue;
    }
}