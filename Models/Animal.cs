namespace PetShopProj.Models
{
    /// <summary>
    /// Represents an animal database entity in the pet shop catalog.
    /// </summary>
    public class Animal
    {
        /// <summary>
        /// Gets or sets the unique database ID of the animal.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the display name of the animal.
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        /// Gets or sets the age of the animal.
        /// </summary>
        public int Age { get; set; }

        /// <summary>
        /// Gets or sets the image file path relative to the animal images upload directory.
        /// </summary>
        public string PicturePath { get; set; } = null!;

        /// <summary>
        /// Gets or sets the text description of the animal.
        /// </summary>
        public string? Description { get; set; }

        /// <summary>
        /// Gets or sets the category ID associated with this animal.
        /// </summary>
        public int CategoryId { get; set; }

        /// <summary>
        /// Gets or sets the category navigation property.
        /// </summary>
        public virtual Category Category { get; set; } = null!;

        /// <summary>
        /// Gets or sets the collection of user comments associated with the animal.
        /// </summary>
        public virtual ICollection<Comment> Comments { get; set; } = new HashSet<Comment>();
    }
}