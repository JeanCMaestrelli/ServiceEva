using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceEva.DTOs
{
    public class UserEvaDTO
    {
        public string _id { get; set; }
        public string firstName { get; set; }
        public string lastName { get; set; }
        public string cellPhoneNumber { get; set; }
        public string personalEmail { get; set; }
        public string email { get; set; }
        public Additionalfields additionalFields { get; set; }
        public string externalId { get; set; }
        public string admissionDate { get; set; }
        public string terminationDate { get; set; }
        public string[] tags { get; set; }
        
    }

    public class Additionalfields
    {
        public string nome_do_lider { get; set; }
        public string email_do_lider { get; set; }
        public string cargo { get; set; }
        public string celular_do_gestor { get; set; }
        public string local_de_trabalho { get; set; }
        public string data_de_nascimento { get; set; }
        public string consentimento { get; set; }     
    }

}
