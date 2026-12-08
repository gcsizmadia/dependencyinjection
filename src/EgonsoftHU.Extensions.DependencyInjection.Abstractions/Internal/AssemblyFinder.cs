// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System.Collections.Generic;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace EgonsoftHU.Extensions.DependencyInjection.Internal
{
    internal abstract class AssemblyFinder
    {
        protected const string AllFilesSearchPattern = "*";

        protected const string DllFileExtension = ".dll";

        protected const string DllSearchPattern = "*.dll";

        internal static AssemblyFinder Instance { get; } = new DefaultAssemblyFinder();

        protected ILogger Logger = NullLogger.Instance;

        internal AssemblyFinder WithLogging(ILoggerFactory loggerFactory)
        {
            Logger = loggerFactory.CreateLogger(GetType());

            return this;
        }

        internal abstract IEnumerable<string> FindAssemblies(DefaultAssemblyRegistryOptions options);
    }
}
