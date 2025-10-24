using System;
namespace ContractMonthlyClaim.Models {
    public class Attachment {
        public int AttachmentID { get; set; }
        public int ClaimID { get; set; }
        public string FileName { get; set; }
        public string FileType { get; set; }
        public string FilePath { get; set; }
        public int UploadedBy { get; set; }
        public DateTime UploadedAt { get; set; }

        public Claim Claim { get; set; }
    }
}
