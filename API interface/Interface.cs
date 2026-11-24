using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;
using EitanBusInfrastructure;

namespace API_interface
{
    public class Interface
    {
        string uri;
        public HttpClient client;
        public Interface()
        {
            uri = "http://localhost:5191";
            client = new HttpClient();
        }

        public async Task<BusLinesList> GetAllBusLines()
        {
            return await client.GetFromJsonAsync<BusLinesList>(uri + "/api/values/SelectAllBusLine");
        }
        public async Task<int> DeleteABusLine(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteBusLine/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateABusLine(BusLines b)
        {
            return (await client.PutAsJsonAsync<BusLines>(uri + "/api/values/UpdateBusLine", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertABusLine(BusLines b)
        {
            return (await client.PostAsJsonAsync<BusLines>(uri + "/api/values/InsertBusLines", b)).IsSuccessStatusCode ? 1 : 0;
        }
    }
}
