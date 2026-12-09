using System;
using System.IO;
using System.Reflection;

namespace Belus.Common
{
    public static class ResourceExtractor
    {
        public static byte[] GetEmbeddedResourceAsBytes(string resourceName)
        {
            Assembly assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
            return GetEmbeddedResourceAsBytes(assembly, resourceName);
        }

        public static byte[] GetEmbeddedResourceAsBytes(Assembly assembly, string resourceName)
        {
            using (Stream? stream = assembly.GetManifestResourceStream(resourceName))
            {
                if (stream is null)
                {
                    throw new FileNotFoundException($"Resource '{resourceName}' not found. Make sure the name is correct and its Build Action is set to 'Embedded Resource'.");
                }

                using (MemoryStream ms = new MemoryStream())
                {
                    stream.CopyTo(ms);
                    return ms.ToArray();
                }
            }
        }

        public static IEnumerable<string> GetEmbeddedResourceNames()
        {
            Assembly assembly = Assembly.GetEntryAssembly() ?? Assembly.GetExecutingAssembly();
            return GetEmbeddedResourceNames(assembly);
        }

        public static IEnumerable<string> GetEmbeddedResourceNames(Assembly assembly)
        {
            // Ask the assembly for a list of EVERY embedded resource it contains
            string[] resourceNames = assembly.GetManifestResourceNames();

            return resourceNames;
        }
    }
}
