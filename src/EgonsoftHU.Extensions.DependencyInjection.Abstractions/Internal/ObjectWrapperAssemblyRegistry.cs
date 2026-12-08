// Copyright © 2022-2026 Gabor Csizmadia
// This code is licensed under MIT license (see LICENSE for details)

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace EgonsoftHU.Extensions.DependencyInjection.Internal
{
    internal sealed class ObjectWrapperAssemblyRegistry : IAssemblyRegistry
    {
        private readonly object assemblyRegistry;
        private readonly MethodInfo getAssembliesMethod;

        internal static ObjectWrapperAssemblyRegistry Create(object assemblyRegistry)
        {
            TypeInfo typeInfo = assemblyRegistry.GetType().GetTypeInfo();

            MethodInfo? getAssembliesMethod =
                typeInfo
                    .GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly)
                    .SingleOrDefault(
                        methodInfo =>
                        String.Equals(nameof(IAssemblyRegistry.GetAssemblies), methodInfo.Name, StringComparison.OrdinalIgnoreCase)
                        &&
                        methodInfo.GetParameters().Length == 0
                        &&
                        typeof(IEnumerable<Assembly>).IsAssignableFrom(methodInfo.ReturnType)
                    );

            if (getAssembliesMethod is null)
            {
                var ex = new ArgumentException($"Expected method not found in type. Type=[{typeInfo.FullName}]", nameof(assemblyRegistry));
                ex.Data["ExpectedMethod.IsPublic"] = true;
                ex.Data["ExpectedMethod.IsStatic"] = false;
                ex.Data["ExpectedMethod.ReturnType"] = typeof(IEnumerable<Assembly>);
                ex.Data["ExpectedMethod.Name"] = nameof(IAssemblyRegistry.GetAssemblies);
                ex.Data["ExpectedMethod.GetParameter().Length"] = 0;

                throw ex;
            }

            return new(assemblyRegistry, getAssembliesMethod);
        }

        private ObjectWrapperAssemblyRegistry(object assemblyRegistry, MethodInfo getAssembliesMethod)
        {
            this.assemblyRegistry = assemblyRegistry;
            this.getAssembliesMethod = getAssembliesMethod;
        }

        public IEnumerable<Assembly> GetAssemblies()
        {
            return
                getAssembliesMethod.Invoke(assemblyRegistry, null) is IEnumerable<Assembly> result
                    ? result
#if LANGVERSION12_0_OR_GREATER
                    : []
#else
                    : Array.Empty<Assembly>()
#endif
                    ;
        }
    }
}
