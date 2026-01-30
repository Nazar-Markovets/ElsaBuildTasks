namespace CustomTask.Assertations.Elsa._2._13._0._0
{
    internal sealed partial class ElsaPostSuspendAssertations
    {
        internal static class WorkflowFinishedHandlerNames
        {
            internal static readonly string ClassName = "UpdateBookmarksAndRunPostTasks";
            internal static readonly string ClassMethod = "RunPostSuspensionTasksAsync";
            internal static readonly string ClassFullName = $"Elsa.Handlers.{ClassName}";
            internal static readonly string MethodFullName = $"{ClassFullName}.{ClassMethod}";
        }
        
        internal static class WorkflowExecutionContextNames
        {
            internal static readonly string ClassName = "WorkflowExecutionContext";
            internal static readonly string ClassMethod = "ProcessRegisteredTasksAsync";
            internal static readonly string ClassFullName = $"Elsa.Services.Models.{ClassName}";
            internal static readonly string MethodFullName = $"{ClassFullName}.{ClassMethod}";
        }
    }
}