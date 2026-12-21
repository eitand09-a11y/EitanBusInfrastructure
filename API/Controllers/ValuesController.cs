using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EitanBusInfrastructure;
using ViewModel;

namespace API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class ValuesController : ControllerBase
    {
            //[ActionName("Bus Lines")]
        // Selector
        [HttpGet]        
        public BusLinesList SelectAllBusLines()
        {
            BusLinesDB db = new BusLinesDB();
            BusLinesList busLines = db.SelectAll();
            return busLines;
        }
        // Insert
        [HttpPost]
        public int InsertBusLine(BusLines busLines)
        {
            BusLinesDB db = new BusLinesDB();
            db.Insert(busLines);
            int x = db.SaveChanges();
            return x;
        }
        // Update
        [HttpPut]
        public int UpdateBusLine(BusLines busLines)
        {
            BusLinesDB db = new BusLinesDB();
            db.Update(busLines);
            int x = db.SaveChanges();
            return x;
        }
        // Delete
        [HttpDelete]
        public int DeleteBusLine(int id)
        {
            BusLinesDB db = new BusLinesDB();
            db.Delete(new BusLines() { Id = id});
            int x = db.SaveChanges();
            return x;
        }

            //[ActionName("Bus Line Stops")]
        // Selector
        [HttpGet]
        public BusLineStopsList SelectAllBusLineStops()
        {
            BusLineStopsDB db = new BusLineStopsDB();
            BusLineStopsList busLineStops = db.SelectAll();
            return busLineStops;
        }
        // Insert
        [HttpPost]
        public int InsertBusLineStop(BusLineStops busLineStops)
        {
            Console.WriteLine("!!! INSERT BUS LINE STOP CALLED !!!");

            BusLineStopsDB db = new BusLineStopsDB();
            db.Insert(busLineStops);
            int x = db.SaveChanges();
            return x;
        }
        // Update
        [HttpPut]
        public int UpdateBusLineStop(BusLineStops busLineStops)
        {
            BusLineStopsDB db = new BusLineStopsDB();
            db.Update(busLineStops);
            int x = db.SaveChanges();
            return x;
        }
        // Delete
        [HttpDelete]
        public int DeleteBusLineStop(int id)
        {
            BusLineStopsDB db = new BusLineStopsDB();
            db.Delete(new BusLineStops() { Id = id });
            int x = db.SaveChanges();
            return x;
        }


            //[ActionName("Bus Stops")]
        // Selector
        [HttpGet]
        public BusStopsList SelectAllBusStops()
        {
            BusStopsDB db = new BusStopsDB();
            BusStopsList busStops = db.SelectAll();
            return busStops;
        }
        // Insert
        [HttpPost]
        public int InsertBusStop(BusStops busStops)
        {
            BusStopsDB db = new BusStopsDB();
            db.Insert(busStops);
            int x = db.SaveChanges();
            return x;
        }
        // Update
        [HttpPut]
        public int UpdateBusStop(BusStops busStops)
        {
            BusStopsDB db = new BusStopsDB();
            db.Update(busStops);
            int x = db.SaveChanges();
            return x;
        }
        // Delete
        [HttpDelete]
        public int DeleteBusStop(int id)
        {
            BusStopsDB db = new BusStopsDB();
            db.Delete(new BusStops() { Id = id });
            int x = db.SaveChanges();
            return x;
        }


            //[ActionName("Cities")]
        // Selector
        [HttpGet]
        public CitiesList SelectAllCities()
        {
            CitiesDB db = new CitiesDB();
            CitiesList cities = db.SelectAll();
            return cities;
        }
        // Insert
        [HttpPost]
        public int InsertCity(Cities cities)
        {
            CitiesDB db = new CitiesDB();
            db.Insert(cities);
            int x = db.SaveChanges();
            return x;
        }
        // Update
        [HttpPut]
        public int UpdateCity(Cities cities)
        {
            CitiesDB db = new CitiesDB();
            db.Update(cities);
            int x = db.SaveChanges();
            return x;
        }
        // Delete
        [HttpDelete]
        public int DeleteCity(int id)
        {
            CitiesDB db = new CitiesDB();
            db.Delete(new Cities() { Id = id });
            int x = db.SaveChanges();
            return x;
        }


            //[ActionName("City Representative")]
        // Selector
        [HttpGet]
        public CityRepresentativeList SelectAllCityRepresentatives()
        {
            CityRepresentativeDB db = new CityRepresentativeDB();
            CityRepresentativeList cityRepresentative = db.SelectAll();
            return cityRepresentative;
        }
        // Insert
        [HttpPost]
        public int InsertCityRepresentative(CityRepresentative cityRepresentative)
        {
            CityRepresentativeDB db = new CityRepresentativeDB();
            db.Insert(cityRepresentative);
            int x = db.SaveChanges();
            return x;
        }
        // Update
        [HttpPut]
        public int UpdateCityRepresentative(CityRepresentative cityRepresentative)
        {
            CityRepresentativeDB db = new CityRepresentativeDB();
            db.Update(cityRepresentative);
            int x = db.SaveChanges();
            return x;
        }
        // Delete
        [HttpDelete]
        public int DeleteCityRepresentative(int id)
        {
            CityRepresentativeDB db = new CityRepresentativeDB();
            db.Delete(new CityRepresentative() { Id = id });
            int x = db.SaveChanges();
            return x;
        }


            //[ActionName("Days In Week")]
        // Selector
        [HttpGet]
        public DaysInWeekList SelectAllDaysInWeek()
        {
            DaysInWeekDB db = new DaysInWeekDB();
            DaysInWeekList daysInWeek = db.SelectAll();
            return daysInWeek;
        }
        // Insert
        [HttpPost]
        public int InsertDayInWeek(DaysInWeek daysInWeek)
        {
            DaysInWeekDB db = new DaysInWeekDB();
            db.Insert(daysInWeek);
            int x = db.SaveChanges();
            return x;
        }
        // Update
        [HttpPut]
        public int UpdateDayInWeek(DaysInWeek daysInWeek)
        {
            DaysInWeekDB db = new DaysInWeekDB();
            db.Update(daysInWeek);
            int x = db.SaveChanges();
            return x;
        }
        // Delete
        [HttpDelete]
        public int DeleteDayInWeek(int id)
        {
            DaysInWeekDB db = new DaysInWeekDB();
            db.Delete(new DaysInWeek() { Id = id });
            int x = db.SaveChanges();
            return x;
        }


            //[ActionName("Profile")]
        // Selector
        [HttpGet]
        public ProfileList SelectAllProfiles()
        {
            ProfileDB db = new ProfileDB();
            ProfileList profile = db.SelectAll();
            return profile;
        }
        // Insert
        [HttpPost]
        public int InsertProfile(Profile profile)
        {
            ProfileDB db = new ProfileDB();
            db.Insert(profile);
            int x = db.SaveChanges();
            return x;
        }
        // Update
        [HttpPut]
        public int UpdateProfile(Profile profile)
        {
            ProfileDB db = new ProfileDB();
            db.Update(profile);
            int x = db.SaveChanges();
            return x;
        }
        // Delete
        [HttpDelete]
        public int DeleteProfile(int id)
        {
            ProfileDB db = new ProfileDB();
            db.Delete(new Profile() { Id = id });
            int x = db.SaveChanges();
            return x;
        }


            //[ActionName("Regions")]
        // Selector
        [HttpGet]
        public RegionsList SelectAllRegions()
        {
            RegionsDB db = new RegionsDB();
            RegionsList regions = db.SelectAll();
            return regions;
        }
        // Insert
        [HttpPost]
        public int InsertRegion(Regions regions)
        {
            RegionsDB db = new RegionsDB();
            db.Insert(regions);
            int x = db.SaveChanges();
            return x;
        }
        // Update
        [HttpPut]
        public int UpdateRegion(Regions regions)
        {
            RegionsDB db = new RegionsDB();
            db.Update(regions);
            int x = db.SaveChanges();
            return x;
        }
        // Delete
        [HttpDelete]
        public int DeleteRegion(int id)
        {
            RegionsDB db = new RegionsDB();
            db.Delete(new Regions() { Id = id });
            int x = db.SaveChanges();
            return x;
        }


            //[ActionName("Roads")]
        // Selector
        [HttpGet]
        public RoadsList SelectAllRoads()
        {
            RoadsDB db = new RoadsDB();
            RoadsList roads = db.SelectAll();
            return roads;
        }
        // Insert
        [HttpPost]
        public int InsertRoad(Roads roads)
        {
            Console.WriteLine("!!! INSERT BUS LINE STOP CALLED !!!");

            RoadsDB db = new RoadsDB();
            db.Insert(roads);
            int x = db.SaveChanges();
            return x;
        }
        // Update
        [HttpPut]
        public int UpdateRoad(Roads roads)
        {
            RoadsDB db = new RoadsDB();
            db.Update(roads);
            int x = db.SaveChanges();
            return x;
        }
        // Delete
        [HttpDelete]
        public int DeleteRoad(int id)
        {
            RoadsDB db = new RoadsDB();
            db.Delete(new Roads() { Id = id });
            int x = db.SaveChanges();
            return x;
        }


        [HttpPost]
        public IActionResult Login(LoginRequest request)
        {
            CityRepresentativeDB representativeDB =
                new CityRepresentativeDB();

            CityRepresentativeList representatives =
                representativeDB.SelectAll();

            CityRepresentative representative =
                representatives.Find(p =>
                    p.Email == request.Email &&
                    p.Pass == request.Pass &&   
                    p.Is_active);

            if (representative != null)
            {
                return new JsonResult(new LoginResult
                {
                    User = representative,
                    IsRepresentative = true
                });
            }

            ProfileDB profileDB = new ProfileDB();

            ProfileList profiles = profileDB.SelectAll();

            Profile profile = profiles.Find(p =>
                p.Email == request.Email &&
                p.Pass == request.Pass &&
                p.Is_active);

            if (profile != null)
            {
                return new JsonResult(new LoginResult
                {
                    User = representative,
                    IsRepresentative = true
                });
            }

            return new JsonResult(null);
        }
    }
}
