using WebApplication1.Models;
namespace WebApplication1.Repositories
{
    public interface ITaskRepository
    {
        List<TaskItem> GetAll();
        TaskItem GetById(int id);
        void Add(TaskItem task);
    }
}
