using WebApplication1.Models;
namespace WebApplication1.Repositories;
    public class TaskRepository : ITaskRepository
    {
        private readonly List<TaskItem> _tasks = new();
        private int _id = 1;

        public List<TaskItem> GetAll() => _tasks;

        public TaskItem GetById(int id)
        {
            return _tasks.FirstOrDefault(x => x.Id == id);
        }

        public void Add(TaskItem task)
        {
            task.Id = _id++;
            _tasks.Add(task);
        }
    }