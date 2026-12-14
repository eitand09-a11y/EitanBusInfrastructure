using EitanBusInfrastructure;
using Service;
using System.Security.Cryptography.X509Certificates;
using System.Threading.Tasks;

namespace TestService
{
    public class Program
    {
        static async Task Main(string[] args)
        {
            BusService busService = new BusService();

            // DAYS IN WEEK
            DaysInWeekList daysInWeeks = await busService.GetAllDaysInWeek();
            Console.WriteLine(daysInWeeks.Count);

            DaysInWeek day = new DaysInWeek
            {
                Day = "Sunday"
            };

            int insertDay = await busService.InsertADayInWeek(day);
            Console.WriteLine("Insert Day In Week: " + insertDay);

            day.Day = "Monday";
            int updateDay = await busService.UpdateADayInWeek(day);
            Console.WriteLine("Update Day In Week: " + updateDay);

            // REGIONS
            RegionsList regions = await busService.GetAllRegions();
            Console.WriteLine(regions.Count);

            Regions region = new Regions
            {
                Region_name = "מרכז"
            };

            int insertRegion = await busService.InsertARegion(region);
            Console.WriteLine("Insert Region: " + insertRegion);

            region.Region_name = "צפון";
            int updateRegion = await busService.UpdateARegion(region);
            Console.WriteLine("Update Region: " + updateRegion);

            // CITIES
            CitiesList cities = await busService.GetAllCities();
            Console.WriteLine(cities.Count);

            Cities city = new Cities
            {
                
                City_name = "1ראשון לציון מזרח",
                Transliteration = "1Rishon LeZion Mezrach",
                Region = regions.First(),
                Population = 1260000,
                Cordinates = "11.9730,34.7925"
            };

            int insertCity = await busService.InsertACity(city);
            Console.WriteLine("Insert City: " + insertCity);

            city.Population = 270000;
            int updateCity = await busService.UpdateACity(city);
            Console.WriteLine("Update City: " + updateCity);

            // BUS STOPS
            BusStopsList busStops = await busService.GetAllBusStops();
            Console.WriteLine(busStops.Count);

            BusStops busStop = new BusStops
            {
                Stop_name = "תחנה מרכזית",
                Stop_number = "1001",
                Longitude = "34.7925",
                Latitude = "31.9730"
            };

            int insertBusStop = await busService.InsertABusStop(busStop);
            Console.WriteLine("Insert Bus Stop: " + insertBusStop);

            busStop.Stop_name = "תחנה מרכזית חדשה";
            int updateBusStop = await busService.UpdateABusStop(busStop);
            Console.WriteLine("Update Bus Stop: " + updateBusStop);

            // BUS LINES
            BusLinesList busLines = await busService.GetAllBusLines();
            Console.WriteLine(busLines.Count);

            BusLines busLine = new BusLines
            {
                Line_number = 100,
                City_id = cities.First(),
                Average_daily_passangers = 500,
                Frequency_minutes = 15,
                Is_forward = true,
                Start_stop = busStops.First(),
                End_stop = busStops.Last()
            };

            int insertBusLine = await busService.InsertABusLine(busLine);
            Console.WriteLine("Insert Bus Line: " + insertBusLine);

            busLine.Frequency_minutes = 20;
            int updateBusLine = await busService.UpdateABusLine(busLine);
            Console.WriteLine("Update Bus Line: " + updateBusLine);

            // BUS LINE STOPS
            BusLineStopsList busLineStops = await busService.GetAllBusLineStops();
            Console.WriteLine(busLineStops.Count);

            BusLineStops busLineStop = new BusLineStops
            {
                Line_number = busLines.Last(),
                Stop_number = busStops.Last(),
                Stop_order = 1
            };

            int insertBusLineStop = await busService.InsertABusLineStop(busLineStop);
            Console.WriteLine("Insert Bus Line Stop: " + insertBusLineStop);

            busLineStop.Stop_order = 2;
            int updateBusLineStop = await busService.UpdateABusLineStop(busLineStop);
            Console.WriteLine("Update Bus Line Stop: " + updateBusLineStop);

            Console.WriteLine();
            Console.WriteLine("Bus Line Stop ID: " + busLineStop.Id);
            Console.WriteLine();

            // PROFILES
            ProfileList profiles = await busService.GetAllProfiles();
            Console.WriteLine(profiles.Count);

            Profile profile = new Profile
            {
                First_name = "David",
                Last_name = "Cohen",
                Phone_number = "0501234567",
                Email = "david@example.com",
                Pass = "Test1234",
                Is_active = true,
                City = cities.Last()
            };

            int insertProfile = await busService.InsertAProfile(profile);
            Console.WriteLine("Insert Profile: " + insertProfile);

            profile.Phone_number = "0507654321";
            int updateProfile = await busService.UpdateAProfile(profile);
            Console.WriteLine("Update Profile: " + updateProfile);

            // CITY REPRESENTATIVE
            CityRepresentativeList cityRepresentatives = await busService.GetAllCityRepresentatives();
            Console.WriteLine(cityRepresentatives.Count);

            CityRepresentative representative = new CityRepresentative
            {
                First_name = "Moshe",
                Last_name = "Levi",
                Phone_number = "0521234567",
                Email = "moshe@example.com",
                Pass = "Test1234",
                Is_active = true,
                City = cities.First()
            };

            int insertRepresentative = await busService.InsertACityRepresentative(representative);
            Console.WriteLine("Insert City Representative: " + insertRepresentative);

            representative.Phone_number = "0527654321";
            int updateRepresentative = await busService.UpdateACityRepresentative(representative);
            Console.WriteLine("Update City Representative: " + updateRepresentative);

            // ROADS
            RoadsList roads = await busService.GetAllRoads();
            Console.WriteLine(roads.Count);

            Roads road = new Roads
            {
                Start_latitude = "31.9730",
                Start_longitude = "34.7925",
                End_latitude = "31.9750",
                End_longitude = "34.7950",
                Arrival_time = new TimeOnly(8, 30),
                Day = daysInWeeks.First(),
                Profile_id = profiles.First()
            };

            int insertRoad = await busService.InsertARoad(road);
            Console.WriteLine("Insert Road: " + insertRoad);

            road.Arrival_time = new TimeOnly(9, 30);
            int updateRoad = await busService.UpdateARoad(road);
            Console.WriteLine("Update Road: " + updateRoad);

        }
    }
}
