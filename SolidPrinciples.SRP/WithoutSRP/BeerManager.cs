using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.SRP.WithoutSRP {
    public class BeerManager {
        private List<string> _beerNames = new List<string>();

        /// <summary>
        /// Adds a beer name to the collection.
        /// </summary>
        /// <param name="beerName">Beer name to add to the in‑memory collection.</param>
        public void AddBeer(string beerName) => this._beerNames.Add(beerName);

        /// <summary>
        /// Returns all beer names currently stored in memory.
        /// </summary>
        /// <returns>A list containing the stored beer names.</returns>
        public List<string> GetAll() => this._beerNames;


        /// <summary>
        /// Builds formatted report lines from the current collection (e.g., "Beer: IPA").
        /// </summary>
        /// <returns>A list of human‑readable lines for reporting.</returns>
        public List<string> GenerateReportLines() {
            var data = new List<string>();
            foreach (var beerName in this._beerNames) {
                data.Add($"Beer: {beerName}");
            }
            return data;
        }

        /// <summary>
        /// Writes the generated report lines to a text file on disk.
        /// </summary>
        /// <param name="filePath">Destination file path (will be created or overwritten).</param>
        /// <remarks>
        /// This I/O concern living here is intentional to illustrate the SRP violation.
        /// </remarks>
        public void SaveReportToFile(string filePath) {
            using var writer = new StreamWriter(filePath);
            foreach (var line in this.GenerateReportLines()) {
                writer.WriteLine(line);
            }
        }
    }
}
