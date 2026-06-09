namespace PetShopProj.Models
{
    /// <summary>
    /// Represents a user comment database entity associated with a catalog animal.
    /// </summary>
    public class Comment
    {
        /// <summary>
        /// Gets or sets the unique database ID of the comment.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the text content of the comment.
        /// </summary>
        public string Content { get; set; } = null!;

        /// <summary>
        /// Gets or sets the animal ID this comment belongs to.
        /// </summary>
        public int AnimalId { get; set; }

        /// <summary>
        /// Gets or sets the associated animal navigation property.
        /// </summary>
        public virtual Animal Animal { get; set; } = null!;
    }
}