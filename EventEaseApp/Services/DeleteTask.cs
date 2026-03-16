using EventEaseApp.Models;
using System.Collections.Generic;

namespace EventEaseApp.Services
{
    public class TaskServices
    {
        private readonly List<TaskItem> _tasks = new();

        public List<TaskItem> GetTasks() => _tasks;

        public void AddTask(string title)
        {
            var newTask = new TaskItem
            {
                Id = _tasks.Count + 1,
                Title = title,
                IsCompleted = false
            };
            _tasks.Add(newTask);
        }

        public void ToggleTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
            }
        }

        public void DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                _tasks.Remove(task);
            }
        }
    }
}
