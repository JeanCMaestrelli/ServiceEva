
using CognyWorkerService.DTOs.RM;
using CognyWorkerService.Repository.RM;
using CognyWorkerService.Repository.Skore;
using CognyWorkerServiceService.Context;
using Dapper;

namespace CognyWorkerService.Services.Jobs
{
    public class EvaJob
    {
        private readonly DapperContext _context;
        private readonly EvaRepository EVAApi;
        private readonly RMRepository RMRepository;
        private readonly Helper Helper;
        int _Coligada = 0;
        private readonly IConfiguration _config;


        public EvaJob(EvaRepository EVARepository, RMRepository rMRepository, DapperContext context,
            Helper helper,IConfiguration config)
        {
            _context = context;
            EVAApi = EVARepository;
            RMRepository = rMRepository;
            Helper = helper;
            _config = config;
        }

        static Dictionary<string, string> nomeFantasiaMap = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "SIMBIOSE-AGRO", "SIMBIOSE" },
            { "BIOMA FAZENDA RIO GRANDE PR", "BIOMA" },
            { "ALADO LOGISTICA FAZENDA RIO GRANDE PR", "ALADO" },
            { "BIO JET MAQUINAS E EQUIPAMENTOS LTDA", "BIO JET" },
            { "BIO GRASS SEMENTES RIO VERDE GO", "BIO GRASS" },
            { "ANTERA PR2 LTDA", "ANTERA" },
            { "BIAGRO COMERCIO E DISTRIBUICAO DE INSUMOS", "BIAGRO" },
            { "RENTGO LOCADORA LTDA", "RENTGO" },
            { "SYNTALGAE", "SYNTALGAE" },
            { "COGNY CSC", "COGNY CSC" },
            { "LOCIS REAL STATE", "LOCIS" }
        };

        string ObterNomeFantasia(string nomeFantasia)
        {
            return nomeFantasiaMap.TryGetValue(nomeFantasia.Trim(), out var nome) ? nome : "CD LOGISTICO";
        }
        public void Execute()
        {

            int x = 0;

            try
            {
                Console.WriteLine($"Running EVAJob at {DateTime.Now.ToString()}");

                Helper.LogIntegracaoCtrlLog($" Running EVAJob at {DateTime.Now.ToString()}\n", $"RunningEVAJob_");

                // ########## PARÂMETROS DE INTEGRAÇÃO ###########
                var query = @"select CODCOLIGADA,nomefantasia as NOME 
                              from gcoligada 
                              where ativo = 'T' and codcoligada <> 0";

                var connection = _context.CreateConnection();
                var result = connection.Query<ParamDTO>(query);
                connection.Close();

                var paramList = new List<ParamDTO>();

                foreach (var par in result)
                {
                    paramList.Add(new ParamDTO
                    {
                        CODCOLIGADA = par.CODCOLIGADA,
                        NOME = ObterNomeFantasia(par.NOME)
                    });
                }
                // ###############################################

                if (result == null || result.Count() == 0)
                {
                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao consultar os parâmetros de integração.\n\n" +
                        $"Query: {query}", $"Error_EVAImports", "EVA");
                }

                foreach (var param in paramList)
                {
                    _Coligada = param.CODCOLIGADA;

                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ############## Importação EVA ##############\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");

                    param.TOKEN = _config.GetSection("EVA").GetSection("secretKey").Value;

                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Buscando Usuários do RM coligada {param.CODCOLIGADA}\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                    
                    var users = RMRepository.GetUsersRm(param).Result;

                    if (users.IsOk)
                    {
                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" OK, Resultado: {users.Data.Count} Usuários.\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                        
                        x = 0;

                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Verificando Tags.\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");

                        //pega os times do user e verifica se tem o id no metadados, se nao tiver cria
                        bool isOk = EVAApi.VerificarTags(users.Data, param);

                        if (!isOk)
                        {
                            Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ################################################\n", $"EVAImports_Col{_Coligada}_", "EVA");
                            continue;
                        }

                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Tags OK.\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");

                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Integrando Usuarios.\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                        
                        foreach (var user in users.Data)
                        {
                            x++;
                            //if (user.email == "contato@example.invalid")
                            //{
                            //    continue;
                            //}
                            var integracao = EVAApi.CreateUserEVA(user, x, param);

                        }
                        
                        Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Integração coligada {param.CODCOLIGADA} finalizada, integrados: {x}\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                    }

                    Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ################################################\n", $"EVAImports_Col{_Coligada}_", "EVA");
                }

                connection.Dispose();

            }
            catch (Exception e)
            {
                // if (x == 0)
                // {
                //     Console.WriteLine("erro");
                // }
                Helper.LogIntegracaoCtrlLog($" {DateTime.Now.ToString()} Error on execution {e.Message} \n", $"RunningEVAJob_");
                Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing CultureJob. " + e.Message, $"EVAImports_Col{_Coligada}_", "EVA");
                Console.WriteLine("Received an error when executing EVAJob. " + e.Message);
                Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + " ################################################\n", $"EVAImports_Col{_Coligada}_", "EVA");
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private bool a()
        {
            Thread.Sleep(1000);
            return true;
        }
    }
}
