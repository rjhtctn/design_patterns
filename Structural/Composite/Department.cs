using System.Collections.Generic;

namespace Composite
{
    public abstract class Department
    {
        public abstract string GetName();
        public abstract List<string> GetEmployees();
        public abstract Dictionary<string, string> GetReports();
    }
}