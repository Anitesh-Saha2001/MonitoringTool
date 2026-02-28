using System;
using System.ComponentModel.DataAnnotations;

namespace MonitoringTool.Models
{
    public class Project
    {
        [Key]
        public int ProjectId { get; set; }

        [Required, StringLength(200)]
        public string? ProjectName { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [MaxLength(450)]
        public string? CreatedBy { get; set; }

        public DateTime? DtCrtdOn { get; set; }

        [MaxLength(450)]
        public string? SUpdBy { get; set; }

        public DateTime? DtUpdOn { get; set; }

        public bool? IsActive { get; set; } = true;

        public virtual ICollection<ProjectMember> Members { get; set; } = new List<ProjectMember>();
    }
}