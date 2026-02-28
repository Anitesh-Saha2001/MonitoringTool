namespace MonitoringTool.Models
{
    public static class TaskLogStatus
    {
        // canonical mapping used across app
        public const int Failed = 0;
        public const int Pending = 1;
        public const int InProgress = 2;
        public const int Completed = 3;
        public const int Missed = 4;
    }
}
