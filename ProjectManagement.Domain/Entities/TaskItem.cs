using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectManagement.Domain.Entities
{
    public class TaskItem : BaseEntity
    {
        public string Title { get; set; }

        public string Description { get; set; }

        public string Status { get; set; }

        public DateTime DueDate { get; set; }

        public int Priority { get; set; }

        public int ProjectId { get; set; }

        public Project Project { get; set; }
    }
}
