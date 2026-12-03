using System.Text.Json.Serialization;

namespace TodoManager_ThreeLayer_Final
{

    public class TodoItem
    {
        private string title;
        private bool isCompleted;

        public int Id { get; private set; }
        public string Title
        {
            get
            {
                return title;
            }
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Trim().Length < 3)
                    throw new ArgumentException("Заглавието е задължително и трябва да е повече от 2 символа");

                title = value;
            }
        }
        public string Description { get; set; }
        public DateTime DueDate { get; set; }

        public bool IsCompleted
        {
            get
            {
                return isCompleted;
            }
            private set
            {
                isCompleted = value;
            }
        }
        
        [JsonIgnore]
        public string Status
        {
            get
            {
                if (isCompleted) return "Завършена";
                else if (DueDate.Date < DateTime.Today) return "Пресрочена";
                else return "Незавършена";
                
            }
        }

        [JsonConstructor]
        public TodoItem(int id, string title, string description, DateTime dueDate, bool isCompleted)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Id трябва да е положително число");

            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            IsCompleted = isCompleted;

        }

        public TodoItem(int id, string title, string description, DateTime dueDate)
        {
            if (id <= 0)
                throw new ArgumentOutOfRangeException(nameof(id), "Id трябва да е положително число");

            if (dueDate.Date < DateTime.Today)
                throw new ArgumentException("Крайната дата не трябва да е в миналото");

            Id = id;
            Title = title;
            Description = description;
            DueDate = dueDate;
            IsCompleted = false;

        }
        
        public void Completed()
        {
            if (IsCompleted)
                throw new InvalidOperationException(
                    "Задачата вече е завършена.");

            isCompleted = true;
        }

        public override string ToString()
        {
            //var status = IsCompleted ? "Завършена" : "Незавършена";

            return $"{Id}. {Title} | {Description} | {DueDate:d} | {Status}";
        }
    }
}
