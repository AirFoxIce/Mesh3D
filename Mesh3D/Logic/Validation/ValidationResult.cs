using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mesh3D.Logic.Validation
{
    public class ValidationResult
    {
        private readonly List<string> _errors = new List<string>();

        public IReadOnlyList<string> Errors => _errors;

        public bool IsValid => !_errors.Any();

        public void AddError(string error)
        {
            _errors.Add(error);
        }
    }
}
