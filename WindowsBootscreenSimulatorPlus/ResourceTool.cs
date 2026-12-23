using System.IO;
using System.IO.Compression;
using System.Text;

namespace WindowsBootscreenSimulatorPlus
{
    internal abstract class ResourceTool
    {
        private static readonly MemoryStream resDat = new(Properties.Resources.RES);

        public static byte[] GetBinaryResource(string filename)
        {
            // return empty array in unit test mode, because we're only testing if the structure of template registry remains intact
            if (AppDomain.CurrentDomain.GetAssemblies().Any(p => p.FullName?.Contains("test", StringComparison.InvariantCultureIgnoreCase) ?? false))
                return [];
            resDat.Seek(0, SeekOrigin.Begin);
            ZipArchive zip = new(resDat);
            foreach (var ent in zip.Entries)
            {
                if (ent.Name.Equals(filename, StringComparison.InvariantCultureIgnoreCase))
                {
                    byte[] decompressedData = new byte[ent.Length];
                    var zs = ent.Open();
                    zs.ReadExactly(decompressedData);
                    zs.Close();
                    return decompressedData;
                }
            }
            throw new FileNotFoundException($"The file {filename} is not present in the archive");
        }

        public static string GetTextResource(string filename)
        {
            return Encoding.UTF8.GetString(GetBinaryResource(filename));
        }
    }
}
