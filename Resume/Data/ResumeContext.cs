using Microsoft.EntityFrameworkCore;
using Resume.Models;
namespace Resume.Data;
public class ResumeContext : DbContext
{


    public ResumeContext(DbContextOptions<ResumeContext>options)
    : base(options)
    {

    }
    public DbSet<User> User {get; set;}
}