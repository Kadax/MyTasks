using System.ComponentModel.DataAnnotations;

namespace MyTaskAPI.Model.Reports
{
    public class ReportFilterDTO
    {
        public List<int>? statusIds { get; set; }

        public List<int>? typeIds { get; set; }

        public bool? isFixed { get; set; }

        [Required]
        public DateTime? periodStart { get; set; }

        public DateTime? periodEnd { get; set; }

        public bool includeArchived { get; set; } = false;
    }
}
