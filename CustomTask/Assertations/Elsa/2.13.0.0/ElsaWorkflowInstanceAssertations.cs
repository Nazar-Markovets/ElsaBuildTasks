using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using CustomTask.Exceptions;
using Microsoft.Build.Utilities;

namespace CustomTask.Assertations.Elsa._2._13._0._0
{
    internal sealed partial class ElsaWorkflowInstanceAssertations : ElsaAssertVersion
    {
        protected override string SupportedAssemblyVersion => "2.13.0.0";

        public ElsaWorkflowInstanceAssertations(Assembly elsaAbstractions, TaskLoggingHelper logger) : base(elsaAbstractions, logger) { }
        
        [SuppressMessage("ReSharper", "ConvertTypeCheckPatternToNullCheck")]
        public AssertValidation AssertPostSuspendTask()
        {
            if(CheckWorkflowInstanceContext() is AssertValidation c2) return c2;
 
            return AssertValidation.Success;
        }

        private AssertValidation CheckWorkflowInstanceContext()
        {
            Type workflowExecutionContextType = Assembly.GetType(WorkflowExecutionContextNames.ClassFullName);
            if (workflowExecutionContextType == null)
                return new AssertValidation($"Type {WorkflowExecutionContextNames.ClassFullName} not found");

            
            MethodInfo method = workflowExecutionContextType.GetMethod(
                WorkflowExecutionContextNames.ClassMethod,
                BindingFlags.Public | BindingFlags.Instance);

            if (method == null)
                return new AssertValidation($"Method not found {WorkflowExecutionContextNames.MethodFullName}");
            
            return AssertValidation.Success;
        }
        
    }
}