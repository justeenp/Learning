using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace PetShopProj.Models.HelperModels.Generic
{
    /// <summary>
    /// Generic helper tuple model that wraps animal search results and the query filter title string.
    /// Implements <see cref="ITuple"/>.
    /// </summary>
    /// <typeparam name="IE">Type representing the collection of matching animal records.</typeparam>
    /// <typeparam name="s">Type representing the search query title.</typeparam>
    public class SearchTupleModel<IE, s> : ITuple
    {
        /// <summary>
        /// Gets the collection of animals matching the search term.
        /// </summary>
        [DisplayName("Item1")]
        public IE AnimalsByTitle { get; private set; }

        /// <summary>
        /// Gets the search filter query term.
        /// </summary>
        [DisplayName("Item2")]
        public s Title { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="SearchTupleModel{IE, s}"/> class.
        /// </summary>
        /// <param name="animalsByTxt">Matching query list.</param>
        /// <param name="title">Filter keyword title.</param>
        public SearchTupleModel(IE animalsByTxt, s title)
        {
            AnimalsByTitle = animalsByTxt;
            Title = title;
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