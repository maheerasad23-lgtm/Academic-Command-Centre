using System;
using System.Collections.Generic;
using System.Linq;
using AcademicCommandCenter.Models;

public class TaskService
{
    private TaskRepository repo = new TaskRepository();

    public void AddTask(int userId, string title, string priority)
    {
        repo.AddTask(new UserTask
        {
            UserID = userId,
            Title = title,
            Priority = priority,
            Status = false,
            CreatedAt = DateTime.Now
        });
    }

    public List<UserTask> GetTasks(int userId)
    {
        return repo.GetTasks(userId);
    }

    public void CompleteTask(int id)
    {
        repo.CompleteTask(id);
    }

    public int GetCompletedTaskCount(int userId)
    {
        return repo.GetTasks(userId).Count(t => t.Status);
    }

    public int GetPendingTaskCount(int userId)
    {
        return repo.GetTasks(userId).Count(t => !t.Status);
    }

    public double GetCompletionRate(int userId)
    {
        var tasks = repo.GetTasks(userId);
        if (tasks.Count == 0) return 0;

        double done = tasks.Count(t => t.Status);
        return (done / tasks.Count) * 100;
    }
}
