using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.SRP.WithSRP {
    public class BeerReportGenerator(BeerInventory inventory) {

        /// <summary>
        /// Builds formatted report lines from the provided inventory (e.g., "Beer: Stout").
        /// </summary>
        /// <returns>A list of human‑readable lines.</returns>
        public List<string> GenerateReportLines() {
            var data = new List<string>();
            foreach (var beerName in inventory.GetAll()) {
                data.Add($"Beer: {beerName}");
            }
            return data;
        }
    }
}
