using System;
using System.Collections.Generic;
using System.IO;
using System.Net.Http;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Threading.Tasks;

namespace SDE.CiudadAbierta
{
    [DataContract]
    public class AvisoMunicipal
    {
        [DataMember(Name = "id", IsRequired = true)]
        public int Id { get; set; }

        [DataMember(Name = "titulo", IsRequired = true)]
        public string Titulo { get; set; }

        [DataMember(Name = "detalle", IsRequired = true)]
        public string Detalle { get; set; }
    }

    public static class AvisosApi
    {
        private static readonly HttpClient Client = new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(10)
        };

        public static async Task<List<AvisoMunicipal>> ConsultarAsync(Uri endpoint)
        {
            using (var response = await Client.GetAsync(endpoint))
            {
                response.EnsureSuccessStatusCode();
                using (var json = await response.Content.ReadAsStreamAsync())
                {
                    var serializer = new DataContractJsonSerializer(typeof(List<AvisoMunicipal>));
                    return serializer.ReadObject(json) as List<AvisoMunicipal>
                        ?? throw new SerializationException("La API no devolvió una lista de avisos.");
                }
            }
        }
    }
}
