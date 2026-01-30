using System.Linq;
using System.Collections.Generic;

namespace CustomTask.Exceptions
{
    internal sealed class AssertExceptions
    {
        private readonly List<AssertValidation> _exceptions = new List<AssertValidation>();

        public void Append(AssertValidation validation)
        {
            if(validation == null) return;
            _exceptions.Add(validation);
        }
        
        public bool HasExceptions => _exceptions.Count > 0;
        
        public IEnumerable<string> GetMessages() => _exceptions.Select(x => x.Message);
    }
}