using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace ToDoListApp.Models
{
    public class TaskItem
    {
        public int Id { get; set; }

        [Required,StringLength(100)]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        [Range(1,3,ErrorMessage = "Priority must be between 1 and 3")]
        public int Priority {  get; set; }

        public bool IsCompleted { get; set; } = false;

        public DateTime CreatedOnUtc { get; set; } = DateTime.UtcNow;
    }
}
