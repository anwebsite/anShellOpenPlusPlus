using System;
using System.IO;

namespace AnShellOpenPP.Core
{
    public static class VariableExpander
    {
        public static string Expand(string template, string targetPath)
        {
            if (string.IsNullOrEmpty(template))
                return template;

            var fullPath = targetPath ?? "";
            var dir = "";
            var fileNameNoExt = "";
            var fileName = "";
            var ext = "";

            try
            {
                if (Directory.Exists(fullPath))
                {
                    dir = Path.GetDirectoryName(fullPath) ?? fullPath;
                    fileNameNoExt = Path.GetFileName(fullPath);
                    fileName = fileNameNoExt;
                    ext = "";
                }
                else
                {
                    dir = Path.GetDirectoryName(fullPath) ?? "";
                    fileNameNoExt = Path.GetFileNameWithoutExtension(fullPath);
                    fileName = Path.GetFileName(fullPath);
                    ext = Path.GetExtension(fullPath);
                }
            }
            catch { }

            var result = template;
            result = result.Replace("%path%", fullPath);
            result = result.Replace("%dir%", dir);
            result = result.Replace("%file%", fileNameNoExt);
            result = result.Replace("%filename%", fileName);
            result = result.Replace("%ext%", ext);
            // Also support uppercase variants
            result = result.Replace("%PATH%", fullPath);
            result = result.Replace("%DIR%", dir);
            result = result.Replace("%FILE%", fileNameNoExt);
            result = result.Replace("%FILENAME%", fileName);
            result = result.Replace("%EXT%", ext);

            return result;
        }
    }
}
