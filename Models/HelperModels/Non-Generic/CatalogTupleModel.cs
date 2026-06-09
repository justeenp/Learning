using Microsoft.AspNetCore.Mvc.Rendering;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PetShopProj.Models.HelperModels.NonGeneric
{
    /// <summary>
    /// Non-generic helper tuple model that wraps categories SelectListItems dropdown options 
    /// and a collection of selected category items. Implements <see cref="ITuple"/>.
    /// </summary>
    public class CatalogTupleModel : ITuple
    {
        /// <summary>
        /// Gets the dropdown option list for filtering animal categories in views.
        /// </summary>
        [DisplayName("Item1")]
        public IEnumerable<SelectListItem> CategoriesOptions { get; private set; }

        /// <summary>
        /// Gets the filtered list of category items containing matching animals.
        /// </summary>
        [DisplayName("Item2")]
        public IEnumerable<Category> SelectedCategory { get; private set; }

        /// <summary>
        /// Initializes a new instance of the <see cref="CatalogTupleModel"/> class.
        /// </summary>
        /// <param name="categoriesOptions">Dropdown choice options.</param>
        /// <param name="selectedCategory">List of matching category details.</param>
        public CatalogTupleModel(
            IEnumerable<SelectListItem> categoriesOptions, 
            IEnumerable<Category> selectedCategory)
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