namespace TimeManagementSystem.Models
{
    public class TimeEntry
    {
        private int _id;
        private int _taskId;
        private int _userId;
        private DateTime _startTime;
        private DateTime _endTime;
        private decimal _duration;
        private string _description = string.Empty;
        private DateTime _entryDate;
        private string? _taskTitle;

        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }

        public int TaskId
        {
            get { return _taskId; }
            set { _taskId = value; }
        }

        public int UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }

        public DateTime StartTime
        {
            get { return _startTime; }
            set { _startTime = value; }
        }

        public DateTime EndTime
        {
            get { return _endTime; }
            set { _endTime = value; }
        }

        public decimal Duration
        {
            get { return _duration; }
            set { _duration = value; }
        }

        public string Description
        {
            get { return _description; }
            set { _description = value; }
        }

        public DateTime EntryDate
        {
            get { return _entryDate; }
            set { _entryDate = value; }
        }

        public string? TaskTitle
        {
            get { return _taskTitle; }
            set { _taskTitle = value; }
        }
    }
}
