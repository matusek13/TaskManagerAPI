using WebApplication1.Models;
using WebApplication1.Repositories;
namespace WebApplication1.Services
{
    public class TaskService
    {
        private readonly ITaskRepository _repository;

        public TaskService(ITaskRepository repository)
        {
            _repository = repository;
        }

        public List<TaskItem> GetAll()
        {
            return _repository.GetAll();
        }

        public TaskItem GetById(int id)
        {
            return _repository.GetById(id);
        }

        public void Create(string title)
        {
            var task = new TaskItem
            {
                Title = title,
                IsDone = false
            };

            _repository.Add(task);
        }
    }
}
