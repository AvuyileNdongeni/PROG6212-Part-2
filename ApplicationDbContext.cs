using Microsoft.EntityFrameworkCore;
using ContractMonthlyClaim.Models;

namespace ContractMonthlyClaim.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<Claim> Claims { get; set; }
        public DbSet<ClaimItem> ClaimItems { get; set; }
        public DbSet<Attachment> Attachments { get; set; }
        public DbSet<ApprovalLog> ApprovalLogs { get; set; }
        public DbSet<WorkflowState> WorkflowStates { get; set; }
    }
}
