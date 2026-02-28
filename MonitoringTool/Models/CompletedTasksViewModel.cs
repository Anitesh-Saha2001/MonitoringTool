namespace MonitoringTool.Models
{
    public class CompletedTasksViewModel
    {
        public int PageSize { get; set; }
        public int CurrentPage { get; set; }
        public int TotalPages { get; set; }
        public int TotalCompletedTasks { get; set; }
        public List<CompletedTaskItem> TaskList { get; set; }
    }


}
