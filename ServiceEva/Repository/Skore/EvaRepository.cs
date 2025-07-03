using CognyWorkerService.DTOs;
using CognyWorkerService.DTOs.RM;
using CognyWorkerService.Services;
using CognyWorkerServiceService.Context;
using Dapper;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using ServiceEva.DTOs;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace CognyWorkerService.Repository.Skore
{
    public class EvaRepository
    {
        private readonly DapperContext _context;
        private readonly Helper _Helper;
        private readonly IConfiguration AppSettings;
        public EvaRepository(DapperContext context, Helper Helper, IConfiguration appSettings)
        {
            _context = context;
            _Helper = Helper;
            AppSettings = appSettings;
        }

        //
        public bool VerificarTags(List<UsersRmDTO> users, ParamDTO param)
        {
            bool isOk = true;

            ResponseDtoWithData<TagsEvaDTO> getTags = GetAllTags(param).Result;
            ResponseDtoWithData<TagsRmDTO> getTagsMeta = GetAllTagsMetadados(param.CODCOLIGADA);

            if (getTags.IsOk && getTagsMeta.IsOk)
            {

                var tags = getTags.Data.FirstOrDefault().tags.ToList();
                var tagsmeta = getTagsMeta.Data.ToList();

                var existe = tags.Find(x => x.name == param.NOME.Trim());
                if (existe != null)
                {
                    var existemeta = tagsmeta.Find(x => x.TAG.ToUpper() == param.NOME.Trim().ToUpper());
                    if (existemeta == null)
                    {
                        var res = CriarTagMetadados(param.CODCOLIGADA, param.CODCOLIGADA.ToString(), existe._id, existe.name.Trim().ToUpper());
                        tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                    }
                }
                else
                {
                    var res = CriarTagsEVA(param, param.NOME.Trim().ToUpper()).Result;
                    if (res.IsOk)
                    {
                        getTags = GetAllTags(param).Result;
                        tags = getTags.Data.FirstOrDefault().tags.ToList();

                        existe = tags.Find(x => x.name.Trim().ToUpper() == param.NOME.Trim().ToUpper());
                        if (existe != null)
                        {
                            var existemeta = tagsmeta.Find(x => x.TAG.ToUpper() == param.NOME.ToUpper());
                            if (existemeta == null)
                            {
                                CriarTagMetadados(param.CODCOLIGADA, param.CODCOLIGADA.ToString(), existe._id, existe.name.ToUpper());
                                tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                            }
                        }
                    }
                }

                existe = tags.Find(x => x.name == "BASE COMPLETA");
                if (existe != null)
                {
                    var existemeta = tagsmeta.Find(x => x.TAG.ToUpper() == "BASE COMPLETA");
                    if (existemeta == null)
                    {
                        var res = CriarTagMetadados(param.CODCOLIGADA, param.CODCOLIGADA.ToString(), existe._id, existe.name.Trim().ToUpper());
                        tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                    }
                }

                //Diretoria
                foreach (var user in users)
                {
                    if (string.IsNullOrEmpty(user.diretoria))
                    {
                        _Helper.LogIntegracaoCtrlLog($"Campo diretoria do funcionario {user.name}, de codigo {user.chapa} não preenchido.", $"ERROCADASTRO_Col{user.codcoligada}_");
                        continue;
                    }

                    existe = tags.Find(x => x.name == user.diretoria.Trim().ToUpper());
                    if (existe != null)
                    {
                        var existemeta = tagsmeta.Find(x => x.TAG == user.diretoria.Trim().ToUpper());
                        if (existemeta == null)
                        {
                            var res = CriarTagMetadados(param.CODCOLIGADA, user.diretoriaid, existe._id, existe.name.ToUpper());
                            tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                        }
                    }
                    else
                    {
                        var res = CriarTagsEVA(param, user.diretoria.Trim().ToUpper()).Result;
                        if (res.IsOk)
                        {
                            getTags = GetAllTags(param).Result;
                            tags = getTags.Data.FirstOrDefault().tags.ToList();

                            var existemeta = tagsmeta.Find(x => x.TAG.ToUpper() == user.diretoria.Trim().ToUpper());
                            if (existemeta == null)
                            {
                                CriarTagMetadados(param.CODCOLIGADA, user.diretoriaid, res.Data[0]._id, res.Data[0].name);
                                tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                            }
                        }
                    }

                }

                //Seção - area
                foreach (var user in users)
                {
                    if (string.IsNullOrEmpty(user.area))
                    {
                        _Helper.LogIntegracaoCtrlLog($"Departamento do funcionario {user.name}, de codigo {user.chapa} não preenchido.", $"ERROCADASTRO_Col{user.codcoligada}_");
                        continue;
                    }

                    existe = tags.Find(x => x.name == user.area.Trim().ToUpper());
                    if (existe != null)
                    {
                        var existemeta = tagsmeta.Find(x => x.TAG == user.area.Trim().ToUpper());
                        if (existemeta == null)
                        {
                            var res = CriarTagMetadados(param.CODCOLIGADA, user.idarea, existe._id, existe.name.ToUpper());
                            tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                        }
                    }
                    else
                    {
                        var res = CriarTagsEVA(param, user.area).Result;
                        if (res.IsOk)
                        {
                            getTags = GetAllTags(param).Result;
                            tags = getTags.Data.FirstOrDefault().tags.ToList();

                            var existemeta = tagsmeta.Find(x => x.TAG.ToUpper() == user.area.Trim().ToUpper());
                            if (existemeta == null)
                            {
                                CriarTagMetadados(param.CODCOLIGADA, user.idarea, res.Data[0]._id, user.area.Trim().ToUpper());
                                tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                            }
                        }
                    }
                }

                //Cargos -job_title
                foreach (var user in users)
                {
                    if (string.IsNullOrEmpty(user.job_title))
                    {
                        _Helper.LogIntegracaoCtrlLog($"Cargo do funcionario {user.name}, de codigo {user.chapa} não preenchido.", $"ERROCADASTRO_Col{user.codcoligada}_");
                        continue;
                    }

                    existe = tags.Find(x => x.name == user.job_title.Trim().ToUpper());
                    if (existe != null)
                    {
                        var existemeta = tagsmeta.Find(x => x.TAG == user.job_title.Trim().ToUpper());
                        if (existemeta == null)
                        {
                            var res = CriarTagMetadados(param.CODCOLIGADA, user.idjob, existe._id, existe.name.ToUpper());
                            tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                        }
                    }
                    else
                    {
                        var res = CriarTagsEVA(param, user.job_title).Result;
                        if (res.IsOk)
                        {
                            getTags = GetAllTags(param).Result;
                            tags = getTags.Data.FirstOrDefault().tags.ToList();

                            var existemeta = tagsmeta.Find(x => x.TAG.ToUpper() == user.job_title.Trim().ToUpper());
                            if (existemeta == null)
                            {
                                CriarTagMetadados(param.CODCOLIGADA, user.idjob, res.Data[0]._id, user.job_title.Trim().ToUpper());
                                tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                            }
                        }
                    }
                }

                //Liderança
                foreach (var user in users)
                {
                    if (string.IsNullOrEmpty(user.tag))
                    {
                        continue;
                    }

                    existe = tags.Find(x => x.name == user.tag.Trim().ToUpper());
                    if (existe != null)
                    {
                        var existemeta = tagsmeta.Find(x => x.TAG == user.tag.Trim().ToUpper());
                        if (existemeta == null)
                        {
                            var res = CriarTagMetadados(param.CODCOLIGADA, "0", existe._id, existe.name.ToUpper());
                            tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                        }
                    }
                    else
                    {
                        var res = CriarTagsEVA(param, user.tag.Trim().ToUpper()).Result;
                        if (res.IsOk)
                        {
                            getTags = GetAllTags(param).Result;
                            tags = getTags.Data.FirstOrDefault().tags.ToList();

                            var existemeta = tagsmeta.Find(x => x.TAG.ToUpper() == user.tag.Trim().ToUpper());
                            if (existemeta == null)
                            {
                                CriarTagMetadados(param.CODCOLIGADA, "0", res.Data[0]._id, user.tag.Trim().ToUpper());
                                tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                            }
                        }
                    }
                }

                foreach (var user in users)
                {
                    if (string.IsNullOrEmpty(user.tipopessoa))
                    {
                        _Helper.LogIntegracaoCtrlLog($"Tipo pessoa do funcionario {user.name}, de codigo {user.chapa} não preenchido.", $"ERROCADASTRO_Col{user.codcoligada}_");
                        continue;
                    }

                    existe = tags.Find(x => x.name == user.tipopessoa.Trim().ToUpper());
                    if (existe != null)
                    {
                        var existemeta = tagsmeta.Find(x => x.TAG == user.tipopessoa.Trim().ToUpper());
                        if (existemeta == null)
                        {
                            var res = CriarTagMetadados(param.CODCOLIGADA, "0", existe._id, existe.name.ToUpper());
                            tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                        }
                    }
                    else
                    {
                        var res = CriarTagsEVA(param, user.tipopessoa.Trim().ToUpper()).Result;
                        if (res.IsOk)
                        {
                            getTags = GetAllTags(param).Result;
                            tags = getTags.Data.FirstOrDefault().tags.ToList();

                            var existemeta = tagsmeta.Find(x => x.TAG.ToUpper() == user.tipopessoa.Trim().ToUpper());
                            if (existemeta == null)
                            {
                                CriarTagMetadados(param.CODCOLIGADA, "0", res.Data[0]._id, user.tipopessoa.Trim().ToUpper());
                                tagsmeta = GetAllTagsMetadados(param.CODCOLIGADA).Data.ToList();
                            }
                        }
                    }
                }
            }
            else if (!getTags.IsOk || !getTagsMeta.IsOk)
            {
                isOk = false;
            }

            return isOk;

        }

        public async Task<ResponseDtoWithData<TagsEvaDTO>> GetAllTags(ParamDTO param)
        {
            var client = new HttpClient();
            var resp = new HttpResponseMessage();
            TagsEvaDTO? retEVA;

            try
            {
                var sectionToken = "Bearer " + param.TOKEN;

                var baseurl = AppSettings.GetSection("EVA").GetSection("baseUrl").Value;

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                string url = baseurl + $"tags";

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                //##############################################
                resp = await client.GetAsync(url);
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        List<TagsEvaDTO> ret = new();
                        retEVA = JsonConvert.DeserializeObject<TagsEvaDTO>(jsonRetorno);
                        if (retEVA.tags.Length > 0)
                        {
                            ret.Add(retEVA);

                            return new ResponseDtoWithData<TagsEvaDTO>
                            {
                                IsOk = true,
                                Data = ret
                            };
                        }
                        else
                        {
                            return new ResponseDtoWithData<TagsEvaDTO>
                            {
                                IsOk = false,
                                Data = ret
                            };
                        }
                    }
                    else
                    {
                        _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro GetAllTags: {resp.RequestMessage}\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                        return new ResponseDtoWithData<TagsEvaDTO>
                        {
                            IsOk = false
                        };
                    }
                }
                else
                {
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro GetAllTags: {resp.RequestMessage}\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                    return new ResponseDtoWithData<TagsEvaDTO>
                    {
                        IsOk = false
                    };
                }

            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro GetAllTags: {e.Message}\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                Console.WriteLine("Erro GetAllTags: " + e.Message);
                return new ResponseDtoWithData<TagsEvaDTO>
                {
                    IsOk = false
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public ResponseDtoWithData<TagsRmDTO> GetAllTagsMetadados(int codcoligada)
        {
            var query = $"SELECT * FROM ZMD_ID_TAGS_EVA";
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var result = connection.Query<TagsRmDTO>(query);

                    connection.Close();
                    connection.Dispose();

                    return new ResponseDtoWithData<TagsRmDTO>
                    {
                        IsOk = true,
                        Data = result.ToList()
                    };
                }
            }
            catch (Exception ex)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao consultar usuários do RM: {ex.Message}\n", $"EVAImports_Col{codcoligada}_", "EVA");
                return new ResponseDtoWithData<TagsRmDTO>
                {
                    IsOk = false,
                    Error = ex.Message
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }

        }

        public bool CriarTagMetadados(int codcoligada, string idinterno, string idexterno, string TAG)
        {
            try
            {
                var connection = _context.CreateConnection();

                var queryInsert = "insert into ZMD_ID_TAGS_EVA " +
                        "(IDINTERNO,IDEXTERNO,TAG," +
                        "RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON) " +
                        "values" +
                        $"('{idinterno}','{idexterno}','{TAG}'," +
                        $"'INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}')";

                var result = connection.Execute(queryInsert);

                connection.Close();
                connection.Dispose();

                if (result != 1)
                {
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $"Erro ao inserir time no metadados!\n", $"EVAImports_Col{codcoligada}_", "EVA");
                    return false;
                }

                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Tag {TAG} inserido com sucesso!\n", $"EVAImports_Col{codcoligada}_", "EVA");

                return true;
            }
            catch (Exception ex)
            {
                if (ex.HResult != -2146232060)
                {
                    _Helper.InsertLog($"{codcoligada}", "EVA", "Erro ao time o usuario no metadados", "AtualizaUsuarioMetadados \n Exception: " + ex.Message, "E");
                }
                return false;
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public async Task<ResponseDtoWithData<Tags>> CriarTagsEVA(ParamDTO param, string tag)
        {
            var client = new HttpClient();
            var resp = new HttpResponseMessage();
            List<Tags>? retEVA;
            string nome = tag;

            try
            {
                var sectionToken = "Bearer " + param.TOKEN;

                var baseurl = AppSettings.GetSection("EVA").GetSection("baseUrl").Value;

                var json = new
                {
                    name = nome.Trim().ToUpper(),
                    color = "#EDE9FE"
                };

                var jsonEnvio = JsonConvert.SerializeObject(json);

                var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");

                contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                string url = baseurl + $"tags";

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                //##############################################
                resp = await client.PostAsync(url, contentString);
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        retEVA = new();
                        var retornoEVA = JsonConvert.DeserializeObject<Tags>(jsonRetorno);
                        if (retornoEVA != null)
                        {
                            retEVA.Add(retornoEVA);
                            return new ResponseDtoWithData<Tags>
                            {
                                IsOk = true,
                                Data = retEVA
                            };
                        }

                        return new ResponseDtoWithData<Tags>
                        {
                            IsOk = false,
                            Data = retEVA
                        };
                    }
                    else
                    {
                        return new ResponseDtoWithData<Tags>
                        {
                            IsOk = false,
                            Data = new List<Tags>()
                        };
                    }
                }
                else
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao criar time \"{nome}\" na api do EVA. " + resp.ReasonPhrase + "\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                    return new ResponseDtoWithData<Tags>
                    {
                        IsOk = false,
                        Data = new List<Tags>()
                    };
                }
            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao criar time na api do EVA. " + e.Message + "\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                Console.WriteLine("Erro ao requisitar token. " + e.Message);
                return new ResponseDtoWithData<Tags>
                {
                    IsOk = false,
                    Data = new List<Tags>()
                };
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        public Tuple<bool, UserEvaDTO> CreateUserEVA(UsersRmDTO user, int x, ParamDTO param)
        {

            var client = new HttpClient();

            UserEvaDTO? retEVA;

            try
            {
                var User = Mapper(user, param);

                if (User.firstName == null)
                {
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} ERRO AO MAPEAR USUARIO: {user.name}", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                    return new Tuple<bool, UserEvaDTO>(false, new UserEvaDTO());
                }

                var sectionToken = "Bearer " + param.TOKEN;

                var baseurl = AppSettings.GetSection("EVA").GetSection("baseUrl").Value;

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                var jsonEnvio = JsonConvert.SerializeObject(User);

                jsonEnvio = jsonEnvio.Replace("\"_id\":null,", "");

                var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");

                contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                string url = baseurl + $"employees";

                //##############################################
                HttpResponseMessage resp = client.PostAsync(url, contentString).Result;
                //##############################################
                
                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        retEVA = new UserEvaDTO();
                        var _retEVA = JsonConvert.DeserializeObject<UserEvaDTO>(jsonRetorno);
                        if (_retEVA != null)
                        {
                            return new Tuple<bool, UserEvaDTO>(true, _retEVA);
                        }

                        return new Tuple<bool, UserEvaDTO>(true, new UserEvaDTO());

                    }
                    else
                    {
                        return new Tuple<bool, UserEvaDTO>(false, new UserEvaDTO());
                    }
                }
                else 
                {
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing EVAJob. " +
                        $"ReasonPhrase: {resp.ReasonPhrase}\nColigada: {user.codcoligada} User: {user.name} Chapa: {user.chapa} ", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                }

                    return new Tuple<bool, UserEvaDTO>(false, new UserEvaDTO());

            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing EVAJob. " + e.Message, $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                Console.WriteLine("Received an error when executing EVAJob. " + e.Message);
                return new Tuple<bool, UserEvaDTO>(false, new UserEvaDTO());
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        /*public Tuple<bool, ResponseUpdateUserDTO> UpdateUserEVA(UsersRmDTO user, int x, ParamDTO param,bool email = false)
        {
            var client = new HttpClient();

            ResponseUpdateUserDTO? retEVA;

            try
            {
                var User = Mapper(user, param);

                if (User.firstName == null)
                {
                    return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
                }

                var sectionToken = param.TOKEN;

                var baseurl = AppSettings.GetSection("EVA").GetSection("baseUrl").Value;

                client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

                client.DefaultRequestHeaders.Add("Authorization", sectionToken);

                var jsonEnvio = JsonConvert.SerializeObject(User);

                jsonEnvio = jsonEnvio.Replace(",\"password\":\"123456\",\"role\":\"student\",\"language\":\"pt-BR\"", "");

                //var aux = jsonEnvio.IndexOf("\"username\":\"");
                //var aux2 = jsonEnvio.IndexOf("\"team_ids", aux);
                //var teste = jsonEnvio.Substring(aux, aux2-aux);
                //jsonEnvio = jsonEnvio.Replace(teste, "");

                var contentString = new StringContent(jsonEnvio, Encoding.UTF8, "application/json");

                contentString.Headers.ContentType = new MediaTypeHeaderValue("application/json");

                string url = "";

                var idUser = GetUsuarioByEmailorCPF(user, 0, param,false, email).Result;
                if(idUser.Item1)
                {
                    url = baseurl + $"/v1/users/{idUser.Item2.results[0].id}";
                }
                else 
                {
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Não foi possível localizar usuário no EVA pelo email {user.email}.", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                    _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário não foi atualizado.", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                    return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
                }

                //##############################################
                HttpResponseMessage resp = client.PatchAsync(url, contentString).Result;
                //##############################################

                if (resp.IsSuccessStatusCode)
                {
                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        retEVA = new ResponseUpdateUserDTO();
                        var _retEVA = JsonConvert.DeserializeObject<ResponseUpdateUserDTO>(jsonRetorno);
                        if (_retEVA != null)
                        {
                            return new Tuple<bool, ResponseUpdateUserDTO>(true, retEVA);
                        }

                        return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());

                    }
                    else
                    {
                        return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
                    }
                }
                else
                {

                    var jsonRetorno = resp.Content.ReadAsStringAsync().Result;

                    if (jsonRetorno != null && jsonRetorno != "")
                    {
                        var ret = JsonConvert.DeserializeObject<responseCreateDTO>(jsonRetorno);
                        _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing EVAJob. " + ret.message, $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                    }

                    return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
                }
            }
            catch (Exception e)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" {x} Received an error when executing EVAJob. " + e.Message, $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                Console.WriteLine("Received an error when executing EVAJob. " + e.Message);
                return new Tuple<bool, ResponseUpdateUserDTO>(false, new ResponseUpdateUserDTO());
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }*/

        /*public bool InserirUsuarioMetadados(SkListUserDTO Usuario, UsersRmDTO user, ParamDTO param)
        {
            try
            {
                var querySelect = "select INDINTERNO from ZMDPARAMSOLEXTERNALID where " +
                        $"CODCOLIGADA = '{user.codcoligada}' and ORIGEM = 'EVA' and " +
                        $"IDEXTERNO = '{Usuario.results.FirstOrDefault().id}'";


                using (var connection = _context.CreateConnection())
                {
                    var contem = connection.Query(querySelect);

                    if (contem.Count() == 0)
                    {
                        var queryInsert = "insert into ZMDPARAMSOLEXTERNALID " +
                                "(CODCOLIGADA,ORIGEM,IDEXTERNO,INDINTERNO," +
                                "RECCREATEDBY,RECCREATEDON,RECMODIFIEDBY,RECMODIFIEDON," +
                                "ULTIMAATUDALIZACAO,IMPORTADO) " +
                                "values" +
                                $"('{user.codcoligada}','EVA','{Usuario.results.FirstOrDefault().id}','{user.chapa.Trim()}'," +
                                $"'INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','INTEGRADOR','{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}'," +
                                $"'{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}','true')";

                        var result = connection.Execute(queryInsert);

                        if (result != 1)
                        {
                            _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} não atualizado!\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                        }
                    }
                    else
                    {
                        var queryUpdate = $"update ZMDPARAMSOLEXTERNALID set RECMODIFIEDBY = 'INTEGRADOR',RECMODIFIEDON = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}', " +
                           $"ULTIMAATUDALIZACAO = '{DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")}' ,IMPORTADO = 'true' " +
                           $"where CODCOLIGADA = '{user.codcoligada}' and ORIGEM = 'EVA' and idexterno = '{Usuario.results[0].id}'";

                        var result = connection.Execute(queryUpdate);

                        if (result != 1)
                        {
                            _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} não atualizado!\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                        }
                    }

                    connection.Close();
                    connection.Dispose();
                }

                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Usuário {user.name} atualizado com sucesso!\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                return true;
            }
            catch (Exception ex)
            {
                if (ex.HResult != -2146232060)
                {
                    _Helper.InsertLog($"{user.codcoligada}", "EVA", "Erro ao inserir o usuario no metadados", "AtualizaUsuarioMetadados \n Exception: " + ex.Message, "E");
                }
                return false;
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }*/


        private UserEvaDTO Mapper(UsersRmDTO usersRm, ParamDTO param)
        {
            try
            {
                List<TagsRmDTO> LstTagsRm = new();
                List<string> TagsEva = new();
                bool isOk = true;

                var Tags = GetAllTagsMetadados(param.CODCOLIGADA);

                if (Tags.IsOk)
                {
                    LstTagsRm = Tags.Data.ToList();
                }
                else
                {
                    return new UserEvaDTO();
                }

                TagsEva.Add(LstTagsRm.Find(x => x.TAG.ToUpper() == "BASE COMPLETA").IDEXTERNO); 

                TagsEva.Add(LstTagsRm.Find(x => x.TAG.ToUpper() == param.NOME.Trim().ToUpper()).IDEXTERNO);

                if (!string.IsNullOrEmpty(usersRm.diretoria))
                {
                    var diretoria = LstTagsRm.Find(x => x.TAG.ToUpper() == usersRm.diretoria.Trim().ToUpper());
                    if (diretoria != null)
                    {
                        TagsEva.Add(diretoria.IDEXTERNO);
                    }
                    else
                    {
                        isOk = false;
                    }
                }
                else
                {
                    isOk = false;
                }

                if (!string.IsNullOrEmpty(usersRm.area))
                {
                    var area = LstTagsRm.Find(x => x.TAG.ToUpper() == usersRm.area.Trim().ToUpper());
                    if (area != null)
                    {
                        TagsEva.Add(area.IDEXTERNO);
                    }
                    else
                    {
                        isOk = false;
                    }
                }
                else
                {
                    isOk = false;
                }

                if (!string.IsNullOrEmpty(usersRm.job_title))
                {
                    var jobtitle = LstTagsRm.Find(x => x.TAG.ToUpper() == usersRm.job_title.Trim().ToUpper());
                    if (jobtitle != null)
                    {
                        TagsEva.Add(jobtitle.IDEXTERNO);
                    }
                    else
                    {
                        isOk = false;
                    }
                }
                else
                {
                    isOk = false;
                }


                if (!string.IsNullOrEmpty(usersRm.tag))
                {
                    var lideranca = LstTagsRm.Find(x => x.TAG.ToUpper() == usersRm.tag.Trim().ToUpper());
                    if (lideranca != null)
                    {
                        TagsEva.Add(lideranca.IDEXTERNO);
                    }
                    else
                    {
                        isOk = false;
                    }
                }

                if (!string.IsNullOrEmpty(usersRm.tipopessoa))
                {
                    var tipopessoa = LstTagsRm.Find(x => x.TAG.ToUpper() == usersRm.tipopessoa.Trim().ToUpper());
                    if (tipopessoa != null)
                    {
                        TagsEva.Add(tipopessoa.IDEXTERNO);
                    }
                    else
                    {
                        isOk = false;
                    }
                }

                if (!isOk)
                {
                    return new UserEvaDTO();
                }

                var metadados = new Additionalfields()
                {
                    nome_do_lider  = usersRm.supervisor_nome,
                    email_do_lider = usersRm.supervisor_email,
                    cargo = usersRm.supervisor_cargo,
                    celular_do_gestor = usersRm.supervisor_celular,
                    data_de_nascimento = !String.IsNullOrEmpty(usersRm.supervisor_dtnasc) ? 
                    Convert.ToDateTime(usersRm.supervisor_dtnasc).ToString("yyyy-MM-ddTHH:mm:ss.000Z") : "",
                    consentimento = !String.IsNullOrEmpty(usersRm.consimagem) ? usersRm.consimagem : "NÃO",
                };

                //var celular = GetCelular(usersRm, param);

                var dados = new UserEvaDTO()
                {
                    firstName = usersRm.name.Trim().Split(' ')[0],
                    lastName = usersRm.name.Trim().Split(' ').Length > 1 ? string.Join(" ", usersRm.name.Trim().Split(' ').Skip(1)) : string.Empty,
                    cellPhoneNumber = string.IsNullOrEmpty(usersRm.celular) ? "5500000000000" : "55"+usersRm.celular,
                    admissionDate = usersRm.admission_date.ToString("yyyy-MM-ddTHH:mm:ss.000Z"),
                    terminationDate = !String.IsNullOrEmpty(usersRm.termination_date.ToString()) ?
                    Convert.ToDateTime(usersRm.termination_date).ToString("yyyy-MM-ddTHH:mm:ss.000Z") : "",
                    email = usersRm.email.Replace(" ", "").Trim(),
                    additionalFields = metadados,
                    personalEmail = usersRm.email.Replace(" ", "").Trim(),
                    externalId = usersRm.chapa,
                    tags = TagsEva.ToArray()
                };

                return dados;
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }

        private string GetCelular(UsersRmDTO usersRm, ParamDTO param)
        {
            try
            {
                using (var connection = _context.CreateConnection())
                {
                    var query = $@"SELECT 
                                CASE 
                                    WHEN REPLACE(REPLACE(REPLACE(REPLACE(TELEFONE1, '(', ''), ')', ''), '-', ''), ' ', '') LIKE '%9________' 
                                        THEN TELEFONE1
                                    WHEN REPLACE(REPLACE(REPLACE(REPLACE(TELEFONE2, '(', ''), ')', ''), '-', ''), ' ', '') LIKE '%9________' 
                                        THEN TELEFONE2
                                    WHEN REPLACE(REPLACE(REPLACE(REPLACE(TELEFONE3, '(', ''), ')', ''), '-', ''), ' ', '') LIKE '%9________' 
                                        THEN TELEFONE3
                                    ELSE NULL
                                END AS CELULAR
                            FROM PPESSOA 
                            INNER JOIN PFUNC ON PPESSOA.CODIGO = PFUNC.CODPESSOA
                            WHERE PFUNC.CODCOLIGADA = {param.CODCOLIGADA} AND PFUNC.CHAPA = '{usersRm.chapa}';";

                    var celular = connection.QueryFirstOrDefault<string>(query);

                    if (!string.IsNullOrEmpty(celular))
                    {
                        return "+55"+celular;
                    }
                    else
                    {
                        return string.Empty;
                    }
                }
            }
            catch (Exception ex)
            {
                _Helper.LogIntegracaoCtrl(DateTime.Now.ToString() + $" Erro ao obter celular do usuário {usersRm.name}: {ex.Message}\n", $"EVAImports_Col{param.CODCOLIGADA}_", "EVA");
                return string.Empty;
            }
            finally
            {
                GC.Collect();
                GC.WaitForPendingFinalizers();
            }
        }
    }
}
