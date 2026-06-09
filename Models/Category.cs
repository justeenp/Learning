namespace PetShopProj.Models
{
    /// <summary>
    /// Represents a catalog category database entity (e.g. Mammal, Fish, Birds).
    /// </summary>
    public class Category
    {
        /// <summary>
        /// Gets or sets the unique database ID of the category.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Gets or sets the name of the category.
        /// </summary>
        public string Name { get; set; } = null!;

        /// <summary>
        /// Gets or sets the collection of animals belonging to this category.
        /// </summary>
        public virtual ICollection<Animal> Animals { get; set; } = new HashSet<Animal>();
    }
}