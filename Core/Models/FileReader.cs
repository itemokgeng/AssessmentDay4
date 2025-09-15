using LogicLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Models
{
    public class FileReader
    {
        public static Grid ReadingFile(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("File Notr Found", path);

            var lines = File.ReadAllLines(path)
                            .Where(line => !string.IsNullOrWhiteSpace(line))
                            .ToArray();

            try
            {
                var cells = lines
                            .Select(line => line.ToCharArray())
                            .ToArray();

                return new Grid(cells);
            }
            catch (Exception ex)
            {

                throw new InvalidGridException("Failed tp parse grid from file", ex);
            }
        }
    }
}
