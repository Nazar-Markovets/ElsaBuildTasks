using System;
using System.Reflection;
using Microsoft.Build.Utilities;

namespace CustomTask.Assertations.Elsa
{
    internal abstract class ElsaAssertVersion : TypeAssertations
    {
        public TaskLoggingHelper Logger { get; }
        protected Assembly Assembly { get; }


        protected ElsaAssertVersion(Assembly elsaCoreAssembly, TaskLoggingHelper logger)
        {
            Logger = logger;
            Assembly = elsaCoreAssembly;
        }
        
        protected abstract string SupportedAssemblyVersion { get; }
        
        protected bool IsSupported
        {
            get
            {
                string version = Assembly.GetName().Version?.ToString();
                bool found = string.Equals(SupportedAssemblyVersion, version, StringComparison.OrdinalIgnoreCase);
                if (!found)
                {
                    string infoVersion = version ?? Assembly?.GetCustomAttribute<AssemblyFileVersionAttribute>()?.Version;
                    found = infoVersion != null && infoVersion.Equals(SupportedAssemblyVersion,  StringComparison.OrdinalIgnoreCase);
                }

                return found;
            }
        }
    }
}