using EitanBusInfrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Service
{
    public interface IBusService
    {
        // Bus Lines
        public Task<BusLinesList> GetAllBusLines();
        public Task<int> DeleteABusLine(int id);
        public Task<int> UpdateABusLine(BusLines b);
        public Task<int> InsertABusLine(BusLines b);

        // Bus Line Stops
        public Task<BusLineStopsList> GetAllBusLineStops();
        public Task<int> DeleteABusLineStop(int id);
        public Task<int> InsertABusLineStop(BusLineStops b);
        public Task<int> UpdateABusLineStop(BusLineStops b);

        // Bus Stops
        public Task<BusStopsList> GetAllBusStops();
        public Task<int> DeleteABusStop(int id);
        public Task<int> InsertABusStop(BusStops b);
        public Task<int> UpdateABusStop(BusStops b);

        // Cities
        public Task<CitiesList> GetAllCities();
        public Task<int> DeleteACity(int id);
        public Task<int> InsertACity(Cities b);
        public Task<int> UpdateACity(Cities b);

        // City Representatives
        public Task<CityRepresentativeList> GetAllCityRepresentatives();
        public Task<int> DeleteACityRepresentative(int id);
        public Task<int> InsertACityRepresentative(CityRepresentative b);
        public Task<int> UpdateACityRepresentative(CityRepresentative b);

        // Days In Week
        public Task<DaysInWeekList> GetAllDaysInWeek();
        public Task<int> DeleteADayInWeek(int id);
        public Task<int> InsertADayInWeek(DaysInWeek b);
        public Task<int> UpdateADayInWeek(DaysInWeek b);
        
        // Profiles
        public Task<ProfileList> GetAllProfiles();
        public Task<int> DeleteAProfile(int id);
        public Task<int> InsertAProfile(Profile b);
        public Task<int> UpdateAProfile(Profile b);

        // Regions
        public Task<RegionsList> GetAllRegions();
        public Task<int> DeleteARegion(int id);
        public Task<int> InsertARegion(Regions b);
        public Task<int> UpdateARegion(Regions b);

        // Roads
        public Task<RoadsList> GetAllRoads();
        public Task<int> DeleteARoad(int id);
        public Task<int> InsertARoad(Roads b);
        public Task<int> UpdateARoad(Roads b);

        // LOGIN
        Task<LoginResult> Login(string email, string pass);
    }
}
