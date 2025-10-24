using System.Collections.Generic;
namespace ContractMonthlyClaim.Models {
    public class Department {
        public int DepartmentID { get; set; }
        public string Name { get; set; }

        public List<User> Users { get; set; }
    }
}
