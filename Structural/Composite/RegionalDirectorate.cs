using System.Collections.Generic;
using System.Linq;

namespace Composite
{
    public class RegionalDirectorate : Department
    {
        private readonly List<Department> _childDepartments;

        public RegionalDirectorate(List<Department> childDepartments)
        {
            _childDepartments = childDepartments;
        }

        public override string GetName()
        {
            return string.Join(", ", _childDepartments.Select(d => d.GetName()));
        }

        public override List<string> GetEmployees()
        {
            return _childDepartments.SelectMany(d => d.GetEmployees()).ToList();
        }

        public override Dictionary<string, string> GetReports()
        {
            return _childDepartments
                .SelectMany(d => d.GetReports())
                .ToDictionary(pair => pair.Key, pair => pair.Value);
        }
    }
}