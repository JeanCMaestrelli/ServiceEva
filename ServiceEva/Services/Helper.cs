

using CognyWorkerService.DTOs;
using CognyWorkerService.DTOs.RM;
using CognyWorkerServiceService.Context;
using Dapper;
using Microsoft.SqlServer.Server;
using Newtonsoft.Json;
using System.Text;

namespace CognyWorkerService.Services
{
    public class Helper
    {
        static string? query;
        static int ID = 0;
        static string hoje = DateTime.Now.Year + "-" + DateTime.Now.Month + "-" + DateTime.Now.Day +
                    " " + DateTime.Now.Hour + ":" + DateTime.Now.Minute + ":" + DateTime.Now.Second;
        private readonly DapperContext _context;
        public Helper(DapperContext context)
        {
            _context = context;
        }

        public string JsonPrettify(string json)
        {
            using (var stringReader = new StringReader(json))
            using (var stringWriter = new StringWriter())
            {
                var jsonReader = new JsonTextReader(stringReader);
                var jsonWriter = new JsonTextWriter(stringWriter) { Formatting = Newtonsoft.Json.Formatting.Indented };
                jsonWriter.WriteToken(jsonReader);
                return stringWriter.ToString();
            }
        }

        public void InsertLog(string CODCOLIGADA, string ORIGEM, string JSONENVIO, string JSONRETORNO, string STATUS)
        {
            try
            {
                query = "select Max(id) as id from ZMDPARAMLIDESLOG";

                var connection = _context.CreateConnection();
                var result = connection.Query<LogDTO>(query);

                ID = result.FirstOrDefault().ID;
                ID += 1;

                string RECCREATEDBY = ORIGEM;
                string RECCREATEDON = hoje;
                string RECMODIFIEDBY = ORIGEM;
                string RECMODIFIEDON = hoje;

                query = "insert into ZMDPARAMLIDESLOG (" +
                    "CODCOLIGADA,ID,ORIGEM,JSONENVIO,JSONRETORNO,STATUS,RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON)" +
                    " values ('" + CODCOLIGADA + "','" + ID + "','" + ORIGEM + "','" + JSONENVIO + "','" + JSONRETORNO + "'," +
                    "'" + STATUS + "','" + RECCREATEDBY + "','" + RECCREATEDON + "','" + RECMODIFIEDBY + "','" + RECMODIFIEDON + "')";

                var execute = connection.Execute(query);

                connection.Close();
                connection.Dispose();

            }
            catch (Exception ex)
            {
                LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao inserir log,\n\nExeption: {ex.Message}\n", "Error_QultureImports");
            }
        }

        public (bool ExisteNoMetaDados, bool Postar) ConsultarUsuarioImportado(UsersRmDTO usuario,string Origem)
        {
            //Tuple<bool, bool> retorno = new Tuple<bool, bool>(false, false);
            (bool ExisteRM, bool Postar) retorno;
            try
            {
                var query = $"select * from ZMDPARAMSOLEXTERNALID " +
                    $"where " +
                    $"codcoligada = '{usuario.codcoligada}' and " +
                    $"origem = '{Origem.Trim()}' and " +
                    $"indinterno = '{usuario.chapa.Trim()}' ";

                using (var connection = _context.CreateConnection())
                {
                    var ZMDPARAMSOLEXTERNALID = connection.Query<Param>(query);
                    connection.Close();
                    connection.Dispose();

                    if (ZMDPARAMSOLEXTERNALID != null)
                    {
                        if (ZMDPARAMSOLEXTERNALID.Count() > 0)
                        {
                            //usuario já integrado anteriormente
                            //PFUNC.DATAALTERACAO > ZMDPARAMSOLEXTERNALID.DATAALTERACAO

                            var RECMODIFIEDON = ZMDPARAMSOLEXTERNALID.FirstOrDefault().RECMODIFIEDON;

                            var subir = DateTime.Compare(usuario.last_career_move_date, RECMODIFIEDON);
                            if (subir == 1)
                            {
                                //( Existe,Postar )
                                retorno = (true, true);
                                return retorno;
                            }

                            //( Existe, Nao Postar )
                            retorno = (true, false);
                            return retorno;

                        }

                        //integrar usuario novo
                        //(Nao Existe, Postar )
                        return retorno = (false, true);//insert usuario
                    }
                }
            }
            catch (Exception ex)
            {
                LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao ConsultarUsuarioImportado, Query: {query}\n\nExeption: {ex.Message}\n", "QultureImports");
            }

            return (false, false);
        }

        public void LogIntegracaoCtrl(string texto, string nomearq,string job = "")
        {
            try
            {
                string PathLog = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory) + "Logs";
                string ArquivoLog = $"\\{nomearq}_{DateTime.Now.ToString("dd.MM.yy")}.txt";
                
                if (!Directory.Exists(PathLog))
                    Directory.CreateDirectory(PathLog);


                if(!string.IsNullOrEmpty(job))
                {
                    PathLog = PathLog + "\\" + job;
                    if (!Directory.Exists(PathLog))
                        Directory.CreateDirectory(PathLog);
                }

                if (!Directory.Exists(PathLog+"\\"+ DateTime.Now.ToString("dd.MM.yy")))
                    Directory.CreateDirectory(PathLog + "\\" + DateTime.Now.ToString("dd.MM.yy"));

                string caminho = PathLog + "\\" + DateTime.Now.ToString("dd.MM.yy") + ArquivoLog;
                var log = System.IO.File.AppendText(caminho);
                log.Flush();
                log.WriteLine(texto);
                log.Close();
                log.Dispose();
                log = null;
            }
            catch(Exception ex) 
            {
                var a = ex.Message;
            }
            
        }
        public void LogIntegracaoCtrlLog(string texto, string nomearq)
        {
            try
            {
                string PathLog = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory) + "Logs";
                string ArquivoLog = $"\\{nomearq}_{DateTime.Now.ToString("dd.MM.yy")}.txt";
                string caminho = PathLog + ArquivoLog;
                if (!Directory.Exists(PathLog))
                    Directory.CreateDirectory(PathLog);
                var log = System.IO.File.AppendText(caminho);
                log.WriteLine(texto.ToString());
                log.Close();
                log.Dispose();
                log = null;
            }
            catch (Exception ex)
            {
                var a = ex.Message;
            }

        }
    }

    
}
