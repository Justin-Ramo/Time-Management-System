namespace TimeManagementSystem.Models
{
    public class User
    {
        private int _id;
        private string _username = string.Empty;
        private string _password = string.Empty;
        private string _email = string.Empty;
        private string _role = "user";
        private DateTime _createdAt;
        private int _taskCount;
        private int _timeEntryCount;
        private decimal _totalHours;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public string Username
        {
            get { return _username; }
            set { _username = value; }
        }

        public string Password
        {
            get { return _password; }
            set { _password = value; }
        }

        public string Email
        {
            get { return _email; }
            set { _email = value; }
        }

        public string Role
        {
            get { return _role; }
            set { _role = value; }
        }

        public DateTime CreatedAt
        {
            get { return _createdAt; }
            set { _createdAt = value; }
        }

        public int TaskCount
        {
            get { return _taskCount; }
            set { _taskCount = value; }
        }

        public int TimeEntryCount
        {
            get { return _timeEntryCount; }
            set { _timeEntryCount = value; }
        }

        public decimal TotalHours
        {
            get { return _totalHours; }
            set { _totalHours = value; }
        }
    }
}
