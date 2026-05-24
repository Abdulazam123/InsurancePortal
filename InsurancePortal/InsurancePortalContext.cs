using Microsoft.EntityFrameworkCore;
using InsurancePortal.Models;

namespace InsurancePortal.Data
{
    public class InsurancePortalContext : DbContext
    {
        public InsurancePortalContext(DbContextOptions<InsurancePortalContext> options)
            : base(options)
        {
        }

        public DbSet<Insuree> Insuree { get; set; }
    }
}
