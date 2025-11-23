using Microsoft.EntityFrameworkCore;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ToDoAppLibrary.DTO
{
    public class ToDoListDBContext : DbContext
    {
        #region Sigleton Implementation

        private static readonly object _lock = new();

        private static ToDoListDBContext? _instance;

        private ToDoListDBContext(DbContextOptions<ToDoListDBContext> options)
            : base(options)
        {
        }
        public static void Initialize()
        {
            if (_instance != null) return;
            lock (_lock)
            {
                if (_instance == null)
                {
                    string connectionString = "Server=ZAINAB;Database=ToDoList;Trusted_Connection=True;TrustServerCertificate=True;";

                    var optionsBuilder = new DbContextOptionsBuilder<ToDoListDBContext>();
                    optionsBuilder.UseSqlServer(connectionString);

                    var options = optionsBuilder.Options;

                    _instance = new ToDoListDBContext(options);
                }
            }
        }
        public static ToDoListDBContext Instance
        {
            get
            {
                if (_instance == null)
                    throw new InvalidOperationException("ToDoListDBContext not initialized. Call ToDoListDBContext.Initialize(options) before accessing Instance.");
                return _instance;
            }
        }
        #endregion
        public DbSet<Task> Task { get; set; }

        #region Task Methods

        public List<Task> GetAllTask()
        {
            return Task.ToList();
        }

        public Task GetTaskById(int id)
        {
            return Task.FirstOrDefault(c => c.ID == id);
        }

        public void AddTask(Task task)
        {
            Task.Add(task);
            SaveChanges();
        }

        public void AddTask(string title, string description, Boolean isDone)
        {
            Task newTask = new Task()
            {
                Title = title,
                Description = description,
                IsDone = isDone
            };
            Task.Add(newTask);
            SaveChanges();
        }

        public void UpdateTask(Task task)
        {
            Task.Update(task);
            SaveChanges();
        }

        public void DeleteTask(int id)
        {
            var task = GetTaskById(id);
            if (task != null)
            {
                Task.Remove(task);
                SaveChanges();
            }
        }


        #endregion

    }
}
