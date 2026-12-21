using EitanBusInfrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Json;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public class BusService : IBusService
    {
        string uri;
        public HttpClient client;
        public BusService()
        {
            uri = "http://localhost:5191";
            client = new HttpClient();
            client.Timeout = TimeSpan.FromMinutes(5);
        }

        #region Bus Lines
        public async Task<BusLinesList> GetAllBusLines()
        {
            return await client.GetFromJsonAsync<BusLinesList>(uri + "/api/values/SelectAllBusLines/");
        }
        public async Task<int> DeleteABusLine(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteBusLine/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertABusLine(BusLines b)
        {
            return (await client.PostAsJsonAsync<BusLines>(uri + "/api/values/InsertBusLine/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateABusLine(BusLines b)
        {
            return (await client.PutAsJsonAsync<BusLines>(uri + "/api/values/UpdateBusLine/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region Bus Line Stops
        public async Task<BusLineStopsList> GetAllBusLineStops()
        {
            return await client.GetFromJsonAsync<BusLineStopsList>(uri + "/api/values/SelectAllBusLineStops/");
        }
        public async Task<int> DeleteABusLineStop(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteBusLineStop/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertABusLineStop(BusLineStops b)
        {
            return (await client.PostAsJsonAsync<BusLineStops>(uri + "/api/values/InsertBusLineStop/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateABusLineStop(BusLineStops b)
        {
            return (await client.PutAsJsonAsync<BusLineStops>(uri + "/api/values/UpdateBusLineStop/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region Bus Stops
        public async Task<BusStopsList> GetAllBusStops()
        {
            return await client.GetFromJsonAsync<BusStopsList>(uri + "/api/values/SelectAllBusStops/");
        }
        public async Task<int> DeleteABusStop(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteBusStop/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertABusStop(BusStops b)
        {
            return (await client.PostAsJsonAsync<BusStops>(uri + "/api/values/InsertBusStop/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateABusStop(BusStops b)
        {
            return (await client.PutAsJsonAsync<BusStops>(uri + "/api/values/UpdateBusStop/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region Cities
        public async Task<CitiesList> GetAllCities()
        {
            return await client.GetFromJsonAsync<CitiesList>(uri + "/api/values/SelectAllCities/");
        }
        public async Task<int> DeleteACity(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteCity/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertACity(Cities b)
        {
            return (await client.PostAsJsonAsync<Cities>(uri + "/api/values/InsertCity/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateACity(Cities b)
        {
            return (await client.PutAsJsonAsync<Cities>(uri + "/api/values/UpdateCity/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region City Representatives
        public async Task<CityRepresentativeList> GetAllCityRepresentatives()
        {
            return await client.GetFromJsonAsync<CityRepresentativeList>(uri + "/api/values/SelectAllCityRepresentatives/");
        }
        public async Task<int> DeleteACityRepresentative(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteCityRepresentative/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertACityRepresentative(CityRepresentative b)
        {
            return (await client.PostAsJsonAsync<CityRepresentative>(uri + "/api/values/InsertCityRepresentative/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateACityRepresentative(CityRepresentative b)
        {
            return (await client.PutAsJsonAsync<CityRepresentative>(uri + "/api/values/UpdateCityRepresentative/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region Days In Week
        public async Task<DaysInWeekList> GetAllDaysInWeek()
        {
            return await client.GetFromJsonAsync<DaysInWeekList>(uri + "/api/values/SelectAllDaysInWeek/");
        }
        public async Task<int> DeleteADayInWeek(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteDayInWeek/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertADayInWeek(DaysInWeek b)
        {
            return (await client.PostAsJsonAsync<DaysInWeek>(uri + "/api/values/InsertDayInWeek/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateADayInWeek(DaysInWeek b)
        {
            return (await client.PutAsJsonAsync<DaysInWeek>(uri + "/api/values/UpdateDayInWeek/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region Profiles
        public async Task<ProfileList> GetAllProfiles()
        {
            return await client.GetFromJsonAsync<ProfileList>(uri + "/api/values/SelectAllProfiles/");
        }
        public async Task<int> DeleteAProfile(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteProfile/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertAProfile(Profile b)
        {
            return (await client.PostAsJsonAsync<Profile>(uri + "/api/values/InsertProfile/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateAProfile(Profile b)
        {
            return (await client.PutAsJsonAsync<Profile>(uri + "/api/values/UpdateProfile/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region Regions
        public async Task<RegionsList> GetAllRegions()
        {
            return await client.GetFromJsonAsync<RegionsList>(uri + "/api/values/SelectAllRegions/");
        }
        public async Task<int> DeleteARegion(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteRegion/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertARegion(Regions b)
        {
            return (await client.PostAsJsonAsync<Regions>(uri + "/api/values/InsertRegion/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateARegion(Regions b)
        {
            return (await client.PutAsJsonAsync<Regions>(uri + "/api/values/UpdateRegion/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region Roads
        public async Task<RoadsList> GetAllRoads()
        {
            return await client.GetFromJsonAsync<RoadsList>(uri + "/api/values/SelectAllRoads/");
        }
        public async Task<int> DeleteARoad(int id)
        {
            return (await client.DeleteAsync(uri + "/api/values/DeleteRoad/" + id)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> InsertARoad(Roads b)
        {
            return (await client.PostAsJsonAsync<Roads>(uri + "/api/values/InsertRoad/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        public async Task<int> UpdateARoad(Roads b)
        {
            return (await client.PutAsJsonAsync<Roads>(uri + "/api/values/UpdateRoad/", b)).IsSuccessStatusCode ? 1 : 0;
        }
        #endregion

        #region LOGION
        public async Task<LoginResult> Login(string email, string pass)
        {
            LoginRequest request = new LoginRequest
            {
                Email = email,
                Pass = pass
            };

            HttpResponseMessage response =
                await client.PostAsJsonAsync(
                    uri + "/api/values/Login/",
                    request);

            if (!response.IsSuccessStatusCode)
                return null;

            return await response.Content.ReadFromJsonAsync<LoginResult>();
        }
        #endregion

    }
}
