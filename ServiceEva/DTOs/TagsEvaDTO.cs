using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceEva.DTOs
{
    public class TagsEvaDTO
    {
        public string _id { get; set; }
        public string workspaceId { get; set; }
        public Tags[] tags { get; set; }
    }

    public class Tags
    {
        public string name { get; set; }
        public string color { get; set; }
        public string _id { get; set; }
    }

}
