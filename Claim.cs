using System;
using System.Collections.Generic;
namespace ContractMonthlyClaim.Models {
    public class Claim {
        public int ClaimID { get; set; }
        public int LecturerID { get; set; }
        public DateTime ClaimDate { get; set; }
        public DateTime PeriodStart { get; set; }
        public DateTime PeriodEnd { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; }
        public string Status { get; set; }
        public DateTime SubmittedAt { get; set; }
        public DateTime LastUpdatedAt { get; set; }

        public User Lecturer { get; set; }
        public List<ClaimItem> Items { get; set; }
        public List<Attachment> Attachments { get; set; }
        public List<ApprovalLog> ApprovalLogs { get; set; }
    }
}
