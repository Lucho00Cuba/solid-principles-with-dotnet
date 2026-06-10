using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.SRP.WithSRP {
    public class ReportFileWriter {
        /// <summary>
        /// Saves the given report lines to a text file.
        /// </summary>
        /// <param name="filePath">Destination file path (will be created or overwritten).</param>
        /// <param name="reportLines">Lines to write, one per row.</param>
        public void SaveToFile(string filePath, List<string> reportLines) {
            using var writer = new StreamWriter(filePath);
            foreach (var line in reportLines) {
                writer.WriteLine(line);
            }
        }
    }
}
