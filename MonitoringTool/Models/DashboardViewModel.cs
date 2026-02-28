namespace MonitoringTool.Models
{
    public class DashboardViewModel
    {
        public List<DashboardTaskItem> TaskList { get; set; } = new List<DashboardTaskItem>();

        
        public int TotalPendingTasks { get; set; }
        public int TodaysPendingTasks { get; set; }

        public int MissedPendingTasks { get; set; }

        public int TotalInProgressTasks { get; set; }

        // Pagination
        public int TotalRecords { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int PageSize { get; set; }
        public int TotalUnfilteredCount { get; set; }
    }
    
}
