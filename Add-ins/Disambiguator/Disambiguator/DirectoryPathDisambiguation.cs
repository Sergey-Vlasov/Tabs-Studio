using System.Collections.Generic;
using System.IO;

namespace TabsStudioDisambiguator
{
    public static class DirectoryPathDisambiguation
    {
        public static string GetDirectoryPath(string path, uint level, char outputSeparatorChar)
        {
            List<string> splitted = Split(path);
            if (splitted == null || level == 0)
                return null;

            if (splitted.Count > level)
                splitted.RemoveRange(0, splitted.Count - (int)level);

            return string.Join(new string(outputSeparatorChar, 1), splitted);
        }

        public static uint SelectDisambiguationLevel(List<string> directoryPaths)
        {
            uint maxSplitLength = 0;
            foreach (string path in directoryPaths)
            {
                List<string> splitted = Split(path);
                if (splitted == null)
                    return 0;
                maxSplitLength = System.Math.Max(maxSplitLength, (uint)splitted.Count);
            }

            uint result = 0;
            uint maxCount = 1;
            for (uint i = 1; i <= maxSplitLength; ++i)
            {
                UniqueStringsCounter counter = new UniqueStringsCounter();
                foreach (string s in directoryPaths)
                    counter.Add(GetDirectoryPath(s, i, Path.DirectorySeparatorChar));
                uint count = counter.GetCount();
                if (count > maxCount)
                {
                    maxCount = count;
                    result = i;
                }
            }

            return result;
        }

        public static List<string> Split(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                return null;

            string[] result = path.Split(new[] { Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar }, System.StringSplitOptions.RemoveEmptyEntries);
            if (result.Length == 0)
                return null;

            return new List<string>(result);
        }
    }
}
