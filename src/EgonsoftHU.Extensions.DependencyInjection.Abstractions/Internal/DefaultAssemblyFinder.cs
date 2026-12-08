// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace EgonsoftHU.Extensions.DependencyInjection.Internal
{
    internal sealed class DefaultAssemblyFinder : AssemblyFinder
    {
        internal override IEnumerable<string> FindAssemblies(DefaultAssemblyRegistryOptions options)
        {
            using IDisposable? scope = Logger.Here();

            List<string> prefixes =
#if LANGVERSION12_0_OR_GREATER
                [.. options.AssemblyFileNamePrefixes, nameof(EgonsoftHU)]
#else
                new(options.AssemblyFileNamePrefixes) { nameof(EgonsoftHU) }
#endif
                ;

            var fileNamePrefixes =
                prefixes
                    .Select(
                        prefix =>
                        {
                            string fileNamePrefix = $"{prefix}.";
                            Log.AddSearchPattern(Logger, $"{fileNamePrefix}{DllSearchPattern}");

                            return fileNamePrefix;
                        }
                    )
                    .ToList();

            if (options.AssemblyFilePredicate is not null)
            {
                Log.AddAssemblyFilePredicate(Logger);
            }

            return
                Directory
                    .EnumerateFiles(AppContext.BaseDirectory, AllFilesSearchPattern, SearchOption.AllDirectories)
                    .Where(filePath => String.Equals(Path.GetExtension(filePath), DllFileExtension, StringComparison.OrdinalIgnoreCase))
                    .Where(
                        filePath =>
                        {
                            string fileFullPath = Path.GetFullPath(filePath);
                            string fileName = Path.GetFileNameWithoutExtension(fileFullPath);

                            return
                                fileNamePrefixes.Any(
                                    fileNamePrefix => fileName.StartsWith(fileNamePrefix, StringComparison.OrdinalIgnoreCase)
                                )
                                ||
                                options.AssemblyFilePredicate?.Invoke(fileFullPath) is true;
                        }
                    );
        }
    }
}
