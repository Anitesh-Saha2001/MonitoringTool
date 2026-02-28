using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MonitoringTool.Models
{
    public class TErpTaskAlignment
    {
        [Key]
        public int IAlignmentId { get; set; }

        public int? ITaskId { get; set; }
        public TErpTask? ITask { get; set; }

        public int? IInstanceId { get; set; }
        public TErpInstance? IInstance { get; set; }

        // map to DB column ProjectId (your FK)
        [ForeignKey(nameof(Project))]
        public int? ProjectId { get; set; }
        public Project? Project { get; set; }

        public DateTime? DtStartDate { get; set; }
        public DateTime? DtEndDate { get; set; }

        public string? SCronExpression { get; set; }

        [MaxLength(450)]
        public string? SCrtdBy { get; set; }
        public DateTime? DtCrtdOn { get; set; }

        [MaxLength(450)]
        public string? SUpdBy { get; set; }
        public DateTime? DtUpdOn { get; set; }

        public int? FrequencyType { get; set; }     
        public TimeSpan? ExecutionTime { get; set; }
        public string? ExtraConfigJson { get; set; }

        public ICollection<TErpTaskLog> TErpTaskLogs { get; set; } = new List<TErpTaskLog>();
    }
}
