using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TaskManagerAPI.Models;
/*
DbContext is the bridge between my c# code and the actual data base 
instead of writing raw sql queries, we use c# classes and LINQ and EntityFramework converts 
into SQL under the hood 
*/
namespace TaskManagerAPI.Data
{

    public class TaskDbContext : DbContext // creating custom DbContext 
    {
        // connection string, this is where database gets passed in 
        public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options) { }
        // represents a table in the database named Tasks 
        public DbSet<TaskItem> Tasks { get; set; } = null!;
    }
}