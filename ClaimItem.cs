namespace ContractMonthlyClaim.Models {
    public class ClaimItem {
        public int ItemID { get; set; }
        public int ClaimID { get; set; }
        public string Description { get; set; }
        public int Quantity { get; set; }
        public decimal UnitCost { get; set; }
        public decimal LineTotal { get; set; }

        public Claim Claim { get; set; }
    }
}
