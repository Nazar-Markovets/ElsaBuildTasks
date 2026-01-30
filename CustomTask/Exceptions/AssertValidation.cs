using System.Runtime.CompilerServices;

namespace CustomTask.Exceptions
{
    public class AssertValidation
    {
        public AssertValidation(string message, [CallerMemberName] string memberName = default, [CallerFilePath] string filePath = default)
        {
            string clearFilePath = filePath?.Replace(".cs", string.Empty);
            string entryPoint = string.IsNullOrEmpty(clearFilePath) ? memberName : $"{clearFilePath}.{memberName}";
            Message = $"{entryPoint}: {message}";
        }


        public string Message { get; }

        public static AssertValidation Success => null;
    }
}