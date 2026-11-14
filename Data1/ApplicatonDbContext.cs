using Microsoft.EntityFrameworkCore;
using TALHA.Models.Entity;

namespace TALHA.Data1
{
    public class ApplicatonDbContext : DbContext

    {
        public ApplicatonDbContext(
               DbContextOptions<ApplicatonDbContext> options)
            : base(options)
        {
        }
        public DbSet<StudentModels> stuents { get; set; }



    }
}
