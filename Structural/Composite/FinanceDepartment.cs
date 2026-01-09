using System.Collections.Generic;

namespace Composite
{
    public class FinanceDepartment : Department
    {
        public override string GetName() => "Finance";

        public override List<string> GetEmployees()
        {
            return new List<string> { "E1", "E2", "E3" };
        }

        public override Dictionary<string, string> GetReports()
        {
            return new Dictionary<string, string> { { "Finance_R1", "Data1" } };
        }
    }
}