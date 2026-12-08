// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

#if !LANGVERSION12_0_OR_GREATER
using System;
#endif
using System.Collections.Generic;
using System.Reflection;

namespace EgonsoftHU.Extensions.DependencyInjection.Internal
{
    internal sealed class EmptyAssemblyRegistry : IAssemblyRegistry
    {
        internal static readonly EmptyAssemblyRegistry Instance = new();

        private EmptyAssemblyRegistry()
        {
        }

        public IEnumerable<Assembly> GetAssemblies()
        {
            return
#if LANGVERSION12_0_OR_GREATER
                []
#else
                Array.Empty<Assembly>()
#endif
                ;
        }
    }
}
