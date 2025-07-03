using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.DTOs
{
    public class LogDTO
    {
        public string? CODCOLIGADA { get; set; }
        public int ID { get; set; }
        public string? ORIGEM { get; set; }
        public string? JSONENVIO { get; set; }
        public string? JSONRETORNO { get; set; }
        public string? STATUS { get; set; }
    }
}
