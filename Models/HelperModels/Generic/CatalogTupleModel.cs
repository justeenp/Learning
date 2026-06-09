using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PetShopProj.Models.HelperModels.Generic
{
    /// <summary>
    /// Generic helper tuple model that wraps categories dropdown options and the selected category items.
    /// Implements <see cref="ITuple"/>.
    /// </summary>
    /// <typeparam name="IEs">Type representing dropdown option elements.</typeparam>
    /// <typeparam name="IEc">Type representing selected category elements.</typeparam>
    public class CatalogTupleModel<IEs, IEc> : ITuple
    {
        /// <summary>
        /// Gets options for rendering the category filter dropdown list.
        /// </summary>
        [DisplayName("Item1")]
        public IEs CategoriesOptions { get; private set; }

        /// <summary>
        /// Gets the current filtered category object or list.
        /// </summary>
        [DisplayName("Item2")]
        public IEc SelectedCategory { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogTupleModel{IEs, IEc}"/> class.
        /// </summary>
        /// <param name="categoriesOptions">Dropdown category choices.</param>
        /// <param name="selectedCategory">Selected category state.</param>
        public CatalogTupleModel(IEs categoriesOptions, IEc selectedCategory)
        {
            CategoriesOptions = categoriesOptions;
            SelectedCategory = selectedCategory;
        }

        /// <summary>
        /// Indexed access getter for ITuple elements.
        /// </summary>
        public object? this[int index] => GetType().GetProperties()[index];

        /// <summary>
        /// Gets the length of the tuple.
        /// </summary>
        public int Length => GetType().GetProperties().Length - typeof(ITuple).GetMethods().Length;
    }
}