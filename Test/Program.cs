using EitanBusInfrastructure;
using ViewModel;

namespace Test
{
    public class Program
    {
        static void Main(string[] args)
        {
            // CITIES
            CitiesDB cdb = new();
            CitiesList cList = cdb.SelectAll();

            foreach (Cities c in cList)
                Console.WriteLine(c.City_name + ", " + c.Region.Id);

            Cities cityToUpdate = cList[0];
            cityToUpdate.Transliteration += "yyy";
            cdb.Update(cityToUpdate);

            int a = cdb.SaveChanges();
            Console.WriteLine($"{a} rows were updated");
            Console.WriteLine(cityToUpdate.Transliteration);


            // DAYS IN WEEK
            DaysInWeekDB ddb = new();
            DaysInWeekList dList = ddb.SelectAll();

            foreach (DaysInWeek d in dList)
                Console.WriteLine(d.Day);

            DaysInWeek dayToUpdate = dList[6];
            dayToUpdate.Day += "yyyy";
            ddb.Update(dayToUpdate);

            int b = ddb.SaveChanges();
            Console.WriteLine($"{b} rows were updated");
            Console.WriteLine(dayToUpdate.Day);

            // INSERT
            DaysInWeek brandNewDay = new DaysInWeek()
            {
                Day = "brand new day"
            };

            ddb.Insert(brandNewDay);
            int c1 = ddb.SaveChanges();

            Console.WriteLine($"{c1} rows inserted:");

            foreach (DaysInWeek d in ddb.SelectAll())
                Console.WriteLine(d.Day);


            // BUS STOPS
            BusStopsDB bdb = new();
            BusStopsList bList = bdb.SelectAll();

            foreach (BusStops bs in bList)
                Console.WriteLine(bs.Stop_name + ", " + bs.Stop_number);

            BusStops stopToUpdate = bList[0];
            stopToUpdate.Stop_name += "yyyy";
            bdb.Update(stopToUpdate);

            int d1 = bdb.SaveChanges();
            Console.WriteLine($"{d1} rows were updated");
            Console.WriteLine(stopToUpdate.Stop_name);


            // PROFILE
            ProfileDB pdb = new();
            ProfileList pList = pdb.SelectAll();

            foreach (Profile p in pList)
                Console.WriteLine(p.City);

            Profile profileToUpdate = pList[0];
            profileToUpdate.First_name += "yyyy";
            pdb.Update(profileToUpdate);

            int e = pdb.SaveChanges();
            Console.WriteLine($"{e} rows were updated");
            Console.WriteLine(profileToUpdate.First_name);


            // BUS LINES
            BusLinesDB bldb = new();
            BusLinesList blList = bldb.SelectAll();

            foreach (BusLines bl in blList)
                Console.WriteLine(bl.City_id);

            BusLines busLineToUpdate = blList[0];
            busLineToUpdate.Frequency_minutes += 1;
            bldb.Update(busLineToUpdate);

            int f = bldb.SaveChanges();
            Console.WriteLine($"{f} rows were updated");
            Console.WriteLine(busLineToUpdate.Frequency_minutes);


            // BUS LINE STOPS
            BusLineStopsDB bsldb = new();
            BusLineStopsList blsList = bsldb.SelectAll();

            foreach (BusLineStops bls in blsList)
                Console.WriteLine(bls.Line_number);

            BusLineStops busLineStopToUpdate = blsList[0];
            busLineStopToUpdate.Stop_order += 1;
            bsldb.Update(busLineStopToUpdate);

            int g = bsldb.SaveChanges();
            Console.WriteLine($"{g} rows were updated");
            Console.WriteLine(busLineStopToUpdate.Stop_order);


            // ROADS
            RoadsDB rdb = new();
            RoadsList rList = rdb.SelectAll();

            foreach (Roads r in rList)
                Console.WriteLine(r.Profile_id.First_name);


            // CITY REPRESENTATIVE
            CityRepresentativeDB crdb = new();
            CityRepresentativeList crList = crdb.SelectAll();

            foreach (CityRepresentative cr in crList)
                Console.WriteLine(cr.Phone_number);

            CityRepresentative representativeToUpdate = crList[0];
            representativeToUpdate.Phone_number += "1";
            crdb.Update(representativeToUpdate);

            int h = crdb.SaveChanges();
            Console.WriteLine($"{h} rows were updated");
            Console.WriteLine(representativeToUpdate.Phone_number);


            // REGIONS
            RegionsDB rsdb = new();
            RegionsList rsList = rsdb.SelectAll();

            foreach (Regions rs in rsList)
                Console.WriteLine(rs.Region_name);

            Regions regionToUpdate = rsList[0];
            regionToUpdate.Region_name += "yyyy";
            rsdb.Update(regionToUpdate);

            int i = rsdb.SaveChanges();
            Console.WriteLine($"{i} rows were updated");
            Console.WriteLine(regionToUpdate.Region_name);
        }
    }
}