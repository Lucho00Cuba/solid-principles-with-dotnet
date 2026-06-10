using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.SRP.WithSRP {
    public class BeerInventory {
        private List<string> _beerNames = new List<string>();

        /// <summary>
        /// Adds a beer to the collection.
        /// </summary>
        /// <param name="beerName">Beer name to add to the inventory.</param>
        public void AddBeer(string beerName) => this._beerNames.Add(beerName);

        /// <summary>
        /// Returns all beer names currently stored in the inventory.
        /// </summary>
        /// <returns>A list containing the stored beer names.</returns>
        public List<string> GetAll() => this._beerNames;
    }
}
