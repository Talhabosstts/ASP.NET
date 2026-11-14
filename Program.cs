using Microsoft.EntityFrameworkCore;
using TALHA.Data1;

namespace TALHA
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews();
            builder.Services.AddDbContext<ApplicatonDbContext>
                (options => options.UseSqlServer
                (builder.Configuration.GetConnectionString
                ("SQLKEY")
                ));

            var app = builder.Build();
            app.MapControllers();
            
            app.Run();
        }
    }
}
