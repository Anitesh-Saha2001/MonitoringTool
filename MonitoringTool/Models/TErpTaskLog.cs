using MonitoringTool.Models;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MonitoringTool.Models
{
    public class TErpTaskLog
    {
        [Key]
        public int ILogId { get; set; }

        public int? IAlignmentId { get; set; }

        [ForeignKey(nameof(IAlignmentId))]
        public virtual TErpTaskAlignment? IAlignment { get; set; }

        [MaxLength(555)]
        public string? SPostStatus { get; set; }

        [MaxLength(555)]
        public string? SPreStatus { get; set; }

        public int? IStatus { get; set; }

        [MaxLength(450)]
        public string? SCrtdBy { get; set; }

        public DateTime? DtCrtdOn { get; set; }

        [MaxLength(450)]
        public string? SUpdBy { get; set; }

        public DateTime? DtUpdOn { get; set; }

        public DateTime? DtLogDate { get; set; }

        public DateTime? DtCompletedAt { get; set; }

    }
}
