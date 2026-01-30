using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Reflection;
using Microsoft.Build.Framework;
using Microsoft.Build.Utilities;
using CustomTask.Assertations.Elsa._2._13._0._0;
using CustomTask.Exceptions;

namespace CustomTask
{
    [SuppressMessage("ReSharper", "UnusedType.Global")]
    public class ElsaValidateTask : Task
    {
        [Required] public string AssemblyPath { get; set; }

        public string Configuration { get; set; }
        
        public override bool Execute()
        {
            AssertExceptions exceptions = new AssertExceptions();
            try
            {
                string runtimeDir = Path.GetDirectoryName(typeof(object).Assembly.Location)!;
                string runningProjectDir = Path.GetDirectoryName(AssemblyPath);

                if (string.IsNullOrEmpty(runningProjectDir))
                {
                    Log.LogError($"{nameof(AssemblyPath)} is not set");
                    return false;
                }
                
                
                Assembly runningProjectAssembly = Assembly.LoadFrom(AssemblyPath);
                if (runningProjectAssembly.Location.Contains(runningProjectAssembly.ManifestModule.Name))
                {
                    AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
                    {
                        if (string.IsNullOrEmpty(runningProjectDir))
                            return null;
                    
                        var assemblyName = new AssemblyName(args.Name).Name;
                        var path = Path.Combine(runningProjectDir, assemblyName + ".dll");
                        if (File.Exists(path))
                            return Assembly.LoadFrom(path);
                        return null;
                    };
                    
                    
                    string elsaCoreLocation = runningProjectAssembly.Location.Replace(runningProjectAssembly.ManifestModule.Name, "Elsa.Core.dll");
                    string elsaAbstractionsLocation = runningProjectAssembly.Location.Replace(runningProjectAssembly.ManifestModule.Name, "Elsa.Abstractions.dll");
                    string monoLocation = runningProjectAssembly.Location.Replace(runningProjectAssembly.ManifestModule.Name, "Mono.Cecil.dll");
                    
                    List<string> assemblyPaths = new List<string>();

                    assemblyPaths.AddRange(Directory.GetFiles(runtimeDir, "*.dll"));
                    assemblyPaths.AddRange(Directory.GetFiles(runningProjectDir, "*.dll"));
                    assemblyPaths.Add(elsaCoreLocation);
                    assemblyPaths.Add(elsaAbstractionsLocation);
                    assemblyPaths.Add(monoLocation);

                    PathAssemblyResolver resolver = new PathAssemblyResolver(assemblyPaths.Distinct());
                    using MetadataLoadContext mlc = new MetadataLoadContext(resolver);
                    Assembly elsaCoreAssembly = mlc.LoadFromAssemblyPath(elsaCoreLocation);
                    Assembly elsaAbstractionAssembly = mlc.LoadFromAssemblyPath(elsaAbstractionsLocation);
                    
                    if (File.Exists(elsaCoreLocation))
                    {
                        Log.LogMessage(MessageImportance.High, elsaCoreLocation);
                        Log.LogMessage(MessageImportance.High, elsaCoreAssembly.FullName);
                        
                        Log.LogMessage(MessageImportance.High, elsaAbstractionsLocation);
                        Log.LogMessage(MessageImportance.High, elsaAbstractionAssembly.FullName);
                        
                        var coreVersion = elsaCoreAssembly.GetName().Version?.ToString();
                        var abstractionsVersion = elsaAbstractionAssembly.GetName().Version?.ToString();
                        Log.LogMessage(MessageImportance.High, $"Found Elsa Core Version: {coreVersion}");
                        Log.LogMessage(MessageImportance.High, $"Found Elsa Abstractions Version: {abstractionsVersion}");

                        ElsaPostSuspendAssertations elsaPostSuspendAssertations = new ElsaPostSuspendAssertations(elsaCoreAssembly, Log);
                        ElsaWorkflowInstanceAssertations elsaWorkflowInstanceAssertations = new ElsaWorkflowInstanceAssertations(elsaAbstractionAssembly, Log);
                        exceptions.Append(elsaPostSuspendAssertations.AssertPostSuspendTask());
                        exceptions.Append(elsaWorkflowInstanceAssertations.AssertPostSuspendTask());
                    }
                }

            }
            catch(Exception e)
            {
                Log.LogError($"Failed to build the project. Not expected exceptions. {e.Message}, {e.StackTrace}");
                return false;
            }

            foreach (string message in exceptions.GetMessages())
                Log.LogError(message);
            
            return true;
        }
        
        /*
         * public override bool Execute()
        {
            AssertExceptions exceptions = new AssertExceptions();
            try
            {
                Assembly runtimeAssembly = Assembly.LoadFrom(AssemblyPath);
                if (runtimeAssembly.Location.Contains(runtimeAssembly.ManifestModule.Name))
                {
                    string folder = runtimeAssembly.Location.Replace(runtimeAssembly.ManifestModule.Name, string.Empty);
                    
                    // AppDomain.CurrentDomain.AssemblyResolve += (sender, args) =>
                    // {
                    //     if (string.IsNullOrEmpty(folder))
                    //         return null;
                    //
                    //     var assemblyName = new AssemblyName(args.Name).Name;
                    //     var path = Path.Combine(folder, assemblyName + ".dll");
                    //     if (File.Exists(path))
                    //         return Assembly.LoadFrom(path);
                    //     return null;
                    // };
                    
                    
                    string elsaLocation = runtimeAssembly.Location.Replace(runtimeAssembly.ManifestModule.Name, "Elsa.Core.dll");
                    if (File.Exists(elsaLocation))
                    {
                        Log.LogMessage(MessageImportance.High, elsaLocation);
                        Assembly elsaAssembly = Assembly.LoadFrom(elsaLocation);
                        
                        Log.LogMessage(MessageImportance.High, elsaAssembly.FullName);
                        
                        var version = elsaAssembly.GetName().Version?.ToString();
                        Log.LogMessage(MessageImportance.High, $"Found Elsa Version: {version}");

                        ElsaPostSuspendAssertations elsa = new ElsaPostSuspendAssertations(elsaAssembly);
                        exceptions.Append(elsa.AssertPostSuspendTask());
                    }
                }

            }
            catch(Exception e)
            {
                Log.LogError($"Failed to build the project. Not expected exceptions. {e.Message}, {e.StackTrace}");
                return false;
            }

            foreach (string message in exceptions.GetMessages())
                Log.LogError(message);
            
            return true;
        }
         */
    }
}


