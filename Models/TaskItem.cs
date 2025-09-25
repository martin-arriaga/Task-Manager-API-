// models define my data structure 
// what a task actually looks like 
// blueprint of my data 
// EF Core (Entity Framework) will map this class to a database table 
namespace TaskManagerAPI.Models
{
    public class TaskItem
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public bool isCompleted { get; set;}
        public DateTime DueDate { get; set;}


       
    }
}