using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using System.Timers;

namespace MyTaskAPI.Model.Tasks
{
    public class MyTask
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }
        public string title { set; get; }
        public string? description { set; get; }

        public DateTime? deadline { set; get; }
        public int plannedTime { set;  get; }


        public bool? isArchive { set; get; }

        [Required]
        public int statusId { set; get; }

        [ForeignKey("statusId")]
        [JsonIgnore]
        public virtual Status? status { set; get; }

        public int orderNumber { set; get; } = 0;

        public int? executorId { set; get; }

        [ForeignKey("executorId")]
        public virtual ExecutorTask? executor { set; get; }

        public int totalTime { set; get; } = 0;

        public int? taskTypesId { set; get; }

        [ForeignKey("taskTypesId")]
        public virtual TypeTask? TypeTask { set; get; }



        [ForeignKey("taskTemplateId")]
        public virtual TaskTemplate? Template { set; get; }

        public bool? isFixed { set; get; }


        //[Required]
        public string? autorId { set; get; }

        [ForeignKey("autorId")]
        public virtual ApplicationUser? autor { set; get; }

        //[Required]
        public string? modifiedId { set; get; }

        [ForeignKey("modifiedId")]
        public virtual ApplicationUser? modified { set; get; }


        [Required]
        public DateTime createAt { set; get; } = DateTime.Now;

        [Required]
        public DateTime updateAt { set; get; } = DateTime.Now;

    }
}
