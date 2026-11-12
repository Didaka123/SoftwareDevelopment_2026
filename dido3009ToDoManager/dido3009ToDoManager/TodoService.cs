using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace dido3009ToDoManager
{
    internal class TodoService
    {
        //private readonly List<TodoItem> todos = new List<TodoItem>();
        //private int nextId = 1;

        private readonly TodoStorage storage;
        private readonly FileStorage fileStorage;

        public TodoService(FileStorage file)
        {
            fileStorage = file;
            this.storage = fileStorage.Load();
        }
        public IReadOnlyList<TodoItem> GetAll()
        {
            return storage.Todos;
        }

        public void Add(string title, string description, DateTime dueDate)
        {
            TodoItem todoItem = new TodoItem(storage.NextId, title, description, dueDate);
            storage.Todos.Add(todoItem);
            storage.NextId++;

            fileStorage.Save(storage);
        }

        public TodoItem FindById(int id)
        {
            foreach (TodoItem todo in storage.Todos)
            {
                if (todo.Id == id)
                {
                    return todo;
                }
            }

            return null;
        }

        public void Complete(int id)
        {
            TodoItem completedTask = FindById(id);

            if (completedTask == null)
                throw new ArgumentException("Няма задача с такова ID");

            completedTask.Completed();
            fileStorage.Save(storage);
        }

        public void Delete(int id)
        {
            TodoItem deleteTask = FindById(id);

            if (deleteTask == null)
                throw new ArgumentException("Няма задача с такова ID");

            storage.Todos.Remove(deleteTask);
            fileStorage.Save(storage);

        }
    } 
}
