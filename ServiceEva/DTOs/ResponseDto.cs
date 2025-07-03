
namespace CognyWorkerService.DTOs
{
    public class ResponseDto
    {
        public bool IsOk { get; set; }
        public string? Error { get; set; }
    }

    public class ResponseDtoWithData<T>
    {
        public bool IsOk { get; set; }
        public string? Error { get; set; }
        public List<T>? Data { get; set; }
    }


    public class ResponseUpdateUserDTO
    {
        public int id { get; set; }
        public string? name { get; set; }
        public string? username { get; set; }
        public string? email { get; set; }
        public string? role { get; set; }
        public int company_id { get; set; }
        public Team[]? teams { get; set; }
        public DateTime created_at { get; set; }
        public bool is_leader { get; set; }
        public Preferences? preferences { get; set; }
        public MetadataR? metadata { get; set; }
        public bool active { get; set; }
        public object[]? leader_ids { get; set; }
        public object? atena_id { get; set; }
    }

    public class Preferences
    {
        public string? language { get; set; }
    }

    public class MetadataR
    {
        public string? tribo { get; set; }
        public string? chapter { get; set; }
        public string? qr_company_id { get; set; }
        public string? qr_contract_id { get; set; }
        public string? qr_user_id { get; set; }
        public string? departamento { get; set; }
        public string? data_de_admissao { get; set; }
        public string? filial { get; set; }
        public string? cargo { get; set; }
        public string? cpf { get; set; }
    }

    public class Team
    {
        public int id { get; set; }
        public int company_id { get; set; }
        public string? name { get; set; }
        public long created_at { get; set; }
    }


}
