using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;
using CustomTask.Exceptions;
using Microsoft.Build.Utilities;
using Task = System.Threading.Tasks.Task;

using Mono.Cecil;
using Mono.Cecil.Cil;

namespace CustomTask.Assertations.Elsa._2._13._0._0
{
    internal sealed partial class ElsaPostSuspendAssertations : ElsaAssertVersion
    {
        protected override string SupportedAssemblyVersion => "2.13.0.0";

        public ElsaPostSuspendAssertations(Assembly elsaCoreAssembly, TaskLoggingHelper logger) : base(elsaCoreAssembly, logger) { }
        
        [SuppressMessage("ReSharper", "ConvertTypeCheckPatternToNullCheck")]
        public AssertValidation AssertPostSuspendTask()
        {
            if(CheckPostSuspendHandler() is AssertValidation c1) return c1;
            if (IL_CheckPostSuspendHandlerInvocation() is AssertValidation c3) return c3;
 
            return AssertValidation.Success;
        }

        private AssertValidation CheckPostSuspendHandler()
        {
            Type postSuspendHandlerType = Assembly.GetType(WorkflowFinishedHandlerNames.ClassFullName);

            if (postSuspendHandlerType == null)
                return new AssertValidation($"Type {WorkflowFinishedHandlerNames.ClassFullName} not found");

            MethodInfo method = postSuspendHandlerType.GetMethod(
                WorkflowFinishedHandlerNames.ClassMethod,
                BindingFlags.NonPublic | BindingFlags.Instance);

            if (method == null)
                return new AssertValidation($"Method not found {WorkflowFinishedHandlerNames.MethodFullName}");
            
            if (TypeNotEqual(method.ReturnType, typeof(Task)))
                return new AssertValidation($"Method {WorkflowFinishedHandlerNames.MethodFullName} does not return {typeof(Task).FullName}. Actual type: {method.ReturnType.FullName}");

            var parameters = method.GetParameters();
            if (parameters.Length != 2 ||
                parameters[0].ParameterType.FullName != "Elsa.Events.WorkflowExecutionFinished" ||
                TypeNotEqual(parameters[1].ParameterType, typeof(CancellationToken)))
            {
                return new AssertValidation($"Method {WorkflowFinishedHandlerNames.MethodFullName} has incorrect parameters");
            }

            return AssertValidation.Success;
        }
        

        private AssertValidation IL_CheckPostSuspendHandlerInvocation()
        {
            ModuleDefinition module = ModuleDefinition.ReadModule(Assembly.Location);
            if(module == null)
                return new AssertValidation($"Module {Assembly.Location} not found");
            
            TypeDefinition handlerType = module.GetType(WorkflowFinishedHandlerNames.ClassFullName);
            MethodDefinition handlerMethod = handlerType.Methods.First(m => m.Name == WorkflowFinishedHandlerNames.ClassMethod);

            CustomAttribute asyncAttribute = handlerMethod.CustomAttributes.FirstOrDefault(a =>
                a.AttributeType.FullName == typeof(AsyncStateMachineAttribute).FullName);

            if (asyncAttribute != null)
            {
                TypeReference stateMachineType = (TypeReference)asyncAttribute.ConstructorArguments[0].Value;
                TypeDefinition smTypeDef = module.GetType(stateMachineType.FullName);

                var moveNext = smTypeDef.Methods.First(m => m.Name == "MoveNext");

                // if ProcessRegisteredTasksAsync calls
                var callsProcessRegisteredTasks = moveNext.Body.Instructions
                    .OfType<Instruction>()
                    .Any(instr =>
                        instr.Operand is MethodReference mr &&
                        mr.Name == WorkflowExecutionContextNames.ClassMethod
                    );

                if(callsProcessRegisteredTasks)
                    return AssertValidation.Success;
                
                return new AssertValidation($"{WorkflowFinishedHandlerNames.MethodFullName} does not invoke {WorkflowExecutionContextNames.ClassMethod}");
            }
            return AssertValidation.Success;
        }
    }
}