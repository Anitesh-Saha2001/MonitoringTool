using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MonitoringTool.Models
{
    public class TErpTask
    {
        [Key]
        public int ITaskId { get; set; }

        [MaxLength(200)]
        public string STaskName { get; set; } = null!;

        [MaxLength(500)]
        public string? STaskDescription { get; set; }

        public int? ITaskTypeId { get; set; }

        [ForeignKey(nameof(ITaskTypeId))]
        public virtual TErpTaskType? ITaskType { get; set; }

        [MaxLength(50)]
        public string? ActivityType { get; set; }

        [MaxLength(450)]
        public string? SCrtdBy { get; set; }

        public DateTime? DtCrtdOn { get; set; }

        [MaxLength(450)]
        public string? SUpdBy { get; set; }

        public DateTime? DtUpdOn { get; set; }

        public bool? IsActive { get; set; } = true;

        public virtual ICollection<TErpTaskAlignment> TErpTaskAlignments { get; set; } = new List<TErpTaskAlignment>();
    }
}
