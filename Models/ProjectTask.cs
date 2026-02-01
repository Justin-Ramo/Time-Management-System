namespace TimeManagementSystem.Models
{
    public class ProjectTask
    {
        private int _id;
        private int _userId;
        private string _title = string.Empty;
        private string _description = string.Empty;
        private string _status = "pending";
        private string _priority = "medium";
        private decimal _estimatedHours;
        private decimal _actualHours;
        private DateTime _dueDate;
        private DateTime _createdAt;
        private string? _userName;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        public string Title
        {
            get { return _title; }
            set { _title = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public string Status
        {
            get { return _status; }
            set { _status = value; }
        }

        public string Priority
        {
            get { return _priority; }
            set { _priority = value; }
        }

        public decimal EstimatedHours
        {
            get { return _estimatedHours; }
            set { _estimatedHours = value; }
        }

        public decimal ActualHours
        {
            get { return _actualHours; }
            set { _actualHours = value; }
        }

        public DateTime DueDate
        {
            get { return _dueDate; }
            set { _dueDate = value; }
        }

        public DateTime CreatedAt
        {
            get { return _createdAt; }
            set { _createdAt = value; }
        }

        public string? UserName
        {
            get { return _userName; }
            set { _userName = value; }
        }
    }
}
