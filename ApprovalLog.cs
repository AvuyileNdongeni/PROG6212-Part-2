using System;
namespace ContractMonthlyClaim.Models {
    public class ApprovalLog {
        public int LogID { get; set; }
        public int ClaimID { get; set; }
        public int ActionBy { get; set; }
        public string Action { get; set; }
        public string Comment { get; set; }
        public DateTime ActionDate { get; set; }

        public Claim Claim { get; set; }
    }
}
