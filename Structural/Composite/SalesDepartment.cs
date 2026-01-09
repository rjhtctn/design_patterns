using System.Collections.Generic;

namespace Composite
{
    public class SalesDepartment : Department
    {
        public override string GetName() => "Sales";

        public override List<string> GetEmployees()
        {
            return new List<string> { "E4", "E5", "E6" };
        }

        public override Dictionary<string, string> GetReports()
        {
            return new Dictionary<string, string> { { "Sales_R1", "Data2" } };
        }
    }
}