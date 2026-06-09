using PetShopProj.Models;

namespace PetShopProj.Repositories
{
    /// <summary>
    /// Contract defining database querying and state persistence operations for animals, categories, comments, and customer calls.
    /// </summary>
    public interface IRepository
    {
        /// <summary>
        /// Retrieves an animal by its unique ID.
        /// </summary>
        /// <param name="id">The unique ID of the animal.</param>
        /// <returns>The animal matching the ID, or null if not found.</returns>
        Animal? GetAnimal(int id);

        /// <summary>
        /// Searches for animals whose names contain the specified query string.
        /// </summary>
        /// <param name="text">The search query text.</param>
        /// <returns>A collection of matching animal records.</returns>
        IEnumerable<Animal> SearchAnimals(string text);

        /// <summary>
        /// Retrieves the specified number of top animals sorted by comment popularity.
        /// </summary>
        /// <param name="count">The maximum number of animals to retrieve.</param>
        /// <returns>A collection of popular animal records.</returns>
        IEnumerable<Animal> GetMostPopularAnimals(int count);

        /// <summary>
        /// Retrieves categories from the database. Can optionally filter by category name.
        /// </summary>
        /// <param name="categoryName">The name of the category to query (default is "All").</param>
        /// <returns>A collection of category records.</returns>
        IEnumerable<Category> GetCategory(string categoryName = "All");

        /// <summary>
        /// Retrieves a specific category by its unique ID.
        /// </summary>
        /// <param name="id">The category unique ID.</param>
        /// <returns>The category entity matching the ID, or null if not found.</returns>
        Category? GetCategoryById(int id);

        /// <summary>
        /// Adds a new animal record to the database if it doesn't already exist.
        /// </summary>
        /// <param name="animal">The animal entity to insert.</param>
        void AddAnimal(Animal animal);

        /// <summary>
        /// Removes an animal record and deletes all associated comments.
        /// </summary>
        /// <param name="id">The unique ID of the animal to delete.</param>
        void DeleteAnimal(int id);

        /// <summary>
        /// Appends a new comment to an animal.
        /// </summary>
        /// <param name="animalId">The ID of the animal to receive the comment.</param>
        /// <param name="comment">The comment text.</param>
        void AddComment(int animalId, string comment);

        /// <summary>
        /// Persists pending changes synchronously to the database.
        /// </summary>
        void SaveChanges();

        /// <summary>
        /// Inserts a new category into the database.
        /// </summary>
        /// <param name="newCategory">The category entity to insert.</param>
        void AddCategory(Category newCategory);

        /// <summary>
        /// Removes a category from the database by its ID.
        /// </summary>
        /// <param name="id">The category unique ID to delete.</param>
        void DeleteCategory(int id);

        /// <summary>
        /// Registers a new customer support call in the tracking database.
        /// </summary>
        /// <param name="model">The support call details.</param>
        void AddCall(Call model);

        /// <summary>
        /// Persists pending changes asynchronously to the database.
        /// </summary>
        /// <returns>The task representing the save operation containing the number of state entries written to the database.</returns>
        Task<int> SaveChangesAsync();
    }
}