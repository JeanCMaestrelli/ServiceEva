using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.DTOs.RM
{
    public class UsersRmDTO
    {
        public int codcoligada { get; set; }
        public string? chapa { get; set; }
        public string? name { get; set; }
        public bool active { get; set; }
        public string? email { get; set; }
        public string? tag { get; set; }
        public string? supervisor_nome { get; set; }
        public string? supervisor_email { get; set; }
        public string? supervisor_celular { get; set; }
        public string? supervisor_cargo { get; set; }
        public string? supervisor_dtnasc { get; set; }
        public string? supervisor_cpf { get; set; }
        public string? idarea { get; set; }
        public string? area { get; set; }
        public string? location { get; set; }
        public string? level { get; set; }
        public string? rg { get; set; }
        public string? cpf { get; set; }
        public string? country { get; set; }
        public string? education { get; set; }
        public string? department { get; set; }
        public string? idjob { get; set; }
        public string? job_title { get; set; }
        public string? nickname { get; set; }
        public string? sex { get; set; }
        public string? gender { get; set; }
        public bool remove_supervisor { get; set; }
        public string? termination_reason { get; set; }
        public string? termination_cause { get; set; }
        public DateTime birth_date { get; set; }
        public DateTime? termination_date { get; set; }
        public DateTime admission_date { get; set; }
        public DateTime last_career_move_date { get; set; }
        public string? tipopessoa { get; set; }
        public DateTime dataalteracao { get; set; }
        public string? ccusto { get; set; }
        public string? diretoriaid { get; set; }
        public string? diretoria { get; set; }
        public string? consimagem { get; set; }
        public string? celular { get; set; }

    }

    public class Param
    {
        public string? CODCOLIGADA { get; set; }
        public string? ORIGEM { get; set; }
        public string? IDEXTERNO { get; set; }
        public string? INDINTERNO { get; set; }
        public string? RECCREATEDBY { get; set; }
        public DateTime RECCREATEDON { get; set; }
        public string? RECMODIFIEDBY { get; set; }
        public DateTime RECMODIFIEDON { get; set; }
        public string? DEMITIDO { get; set; }
        public DateTime ULTIMAATUDALIZACAO { get; set; }
        public bool IMPORTADO { get; set; }
    }
}
