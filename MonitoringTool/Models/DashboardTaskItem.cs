public class DashboardTaskItem
{
    public int AlignmentId { get; set; }
    public int TaskID { get; set; }
    public string TaskName { get; set; }
    public string TaskDescription { get; set; }
    public string Status { get; set; }
    public int StatusCode { get; set; }
    public string PreStatus { get; set; }
    public string PostStatus { get; set; }

    public string Frequency { get; set; }
    public DateTime? LastChecked { get; set; }

   
    public string InstanceName { get; set; }
    public string ProjectName { get; set; }
}
