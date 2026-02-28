using MonitoringTool.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MonitoringTool.Models
{
    public class TErpInstanceType
    {
        [Key]
        public int IInstanceTypeId { get; set; }

        [MaxLength(200)]
        public string? STypeName { get; set; }

        [MaxLength(200)]
        public string? SDescription { get; set; }

        [MaxLength(450)]
        public string? SCrtdBy { get; set; }

        public DateTime? DtCrtdOn { get; set; }

        [MaxLength(450)]
        public string? SUpdBy { get; set; }

        public DateTime? DtUpdOn { get; set; }

        public bool? IsActive { get; set; } = true;

        public virtual ICollection<TErpInstance> TErpInstances { get; set; }
                = new List<TErpInstance>();

        //public virtual ICollection<TErpTaskAlignment> TErpTaskAlignments { get; set; }
        //        = new List<TErpTaskAlignment>();

    }
}
