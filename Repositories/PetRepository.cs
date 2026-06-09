using PetShopProj.Data;
using PetShopProj.Models;

namespace PetShopProj.Repositories
{
    /// <summary>
    /// Implements the <see cref="IRepository"/> interface using Entity Framework Core and SQL Server.
    /// Provides data management capabilities for animal catalogs and support calls.
    /// </summary>
    public class PetRepository : IRepository
    {
        readonly PetDbContext _ctx;

        /// <summary>
        /// Initializes a new instance of the <see cref="PetRepository"/> class.
        /// </summary>
        /// <param name="context">The database context mapping to the backend database tables.</param>
        public PetRepository(PetDbContext context) => _ctx = context;

        /// <summary>
        /// Adds a new animal record to the database, enforcing a unique name constraint.
        /// </summary>
        public void AddAnimal(Animal animal)
        {
            // Verify if there is already an animal with the same name before inserting
            if (!_ctx.Animals!.Any(a => a.Name == animal.Name))
            {
                _ctx.Animals!.Add(animal);
                SaveChanges();
            }
        }

        /// <summary>
        /// Returns all animals currently stored in the database.
        /// </summary>
        IEnumerable<Animal> GetAnimals() => _ctx.Animals!;

        /// <summary>
        /// Retrieves the most popular animals determined by comment counts.
        /// </summary>
        public IEnumerable<Animal> GetMostPopularAnimals(int count) =>
            GetAnimals().OrderBy(a => -a.Comments?.Count).Take(count);

        /// <summary>
        /// Queries and filters categories by name. Retrieves all categories if parameter is "All".
        /// </summary>
        public IEnumerable<Category> GetCategory(string categoryName = "All")
        {
            var categories = _ctx.Categories!;
            return (categoryName == "All") ? categories : categories.Where(c => c.Name == categoryName);
        }

        /// <summary>
        /// Retrieves an animal record by its ID.
        /// </summary>
        public Animal? GetAnimal(int id) => _ctx.Animals!.FirstOrDefault(a => a.Id == id);

        /// <summary>
        /// Appends a user comment to a specific animal record.
        /// </summary>
        public void AddComment(int animalId, string comment)
        {
            var animal = GetAnimal(animalId);
            if (animal != null)
            {
                animal.Comments!.Add(new Comment { Content = comment });
                SaveChanges();
            }
        }

        /// <summary>
        /// Retrieves a category by its unique ID.
        /// </summary>
        public Category? GetCategoryById(int id) => _ctx.Categories!.FirstOrDefault(c => c.Id == id);

        /// <summary>
        /// Deletes an animal by its ID, cascade deleting all comments associated with it first.
        /// </summary>
        public void DeleteAnimal(int id)
        {
            var animal = GetAnimal(id);
            if (animal != null)
            {
                // Explicitly delete dependent comments to satisfy EF relationships
                foreach (var comment in animal.Comments!)
                    _ctx.Comments!.Remove(comment);

                _ctx.Animals!.Remove(animal);
            }
            SaveChanges();
        }

        /// <summary>
        /// Synchronously saves all changes made in this context to the database.
        /// </summary>
        public void SaveChanges() => _ctx.SaveChanges();

        /// <summary>
        /// Searches for animals whose names contain the specified string, case-insensitive.
        /// </summary>
        public IEnumerable<Animal> SearchAnimals(string text) =>
            _ctx.Animals!.Where(a => a.Name!.ToUpper().Contains(text.ToUpper()));

        /// <summary>
        /// Deletes a category if it exists and contains no associated animal items.
        /// </summary>
        public void DeleteCategory(int id)
        {
            var category = GetCategoryById(id);
            if (category != null && category!.Animals!.Count == 0)
            {
                _ctx.Categories!.Remove(category);
                SaveChanges();
            }
        }

        /// <summary>
        /// Creates a new category entity, verifying it does not duplicate an existing name.
        /// </summary>
        public void AddCategory(Category newCategory)
        {
            if (_ctx.Categories!.Any(c => c.Name == newCategory.Name)) return;

            _ctx.Categories!.Add(newCategory);
            SaveChanges();
        }

        /// <summary>
        /// Queues a support call ticket request for saving.
        /// </summary>
        public void AddCall(Call model)
        {
            if (model != null)
                _ctx.Add(model);            
        }

        /// <summary>
        /// Asynchronously saves pending database updates.
        /// </summary>
        public Task<int> SaveChangesAsync() => _ctx.SaveChangesAsync();
    }
}