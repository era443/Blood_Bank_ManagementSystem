using System;
using System.Collections.Generic;
using System.IO;
using System.Xml.Serialization;

namespace Blood_Bank_ManagementSystem
{
    public class Donor
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string FatherName { get; set; }
        public string MotherName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Email { get; set; }
        public string Mobile { get; set; }
        public string Gender { get; set; }
        public string City { get; set; }
        public string BloodGroup { get; set; }
        public string Address { get; set; }
    }

    public static class DataStore
    {
        private static readonly string DonorsFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "donors.xml");
        private static readonly string StockFile = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "stock.xml");

        public static List<Donor> LoadDonors()
        {
            if (!File.Exists(DonorsFile))
                return new List<Donor>();

            try
            {
                var ser = new XmlSerializer(typeof(List<Donor>));
                using var fs = File.OpenRead(DonorsFile);
                return (List<Donor>)ser.Deserialize(fs);
            }
            catch
            {
                return new List<Donor>();
            }
        }

        public static void SaveDonors(List<Donor> donors)
        {
            var ser = new XmlSerializer(typeof(List<Donor>));
            using var fs = File.Create(DonorsFile);
            ser.Serialize(fs, donors);
        }

        public static Dictionary<string, int> LoadStock()
        {
            if (!File.Exists(StockFile))
                return InitializeEmptyStock();

            try
            {
                var ser = new XmlSerializer(typeof(List<StockItem>));
                using var fs = File.OpenRead(StockFile);
                var list = (List<StockItem>)ser.Deserialize(fs);
                var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (var it in list)
                    dict[it.BloodGroup] = it.Units;
                return dict;
            }
            catch
            {
                return InitializeEmptyStock();
            }
        }

        public static void SaveStock(Dictionary<string, int> stock)
        {
            var list = new List<StockItem>();
            foreach (var kv in stock)
                list.Add(new StockItem { BloodGroup = kv.Key, Units = kv.Value });
            var ser = new XmlSerializer(typeof(List<StockItem>));
            using var fs = File.Create(StockFile);
            ser.Serialize(fs, list);
        }

        private static Dictionary<string, int> InitializeEmptyStock()
        {
            var groups = new[] { "A+", "A-", "B+", "B-", "AB+", "AB-", "O+", "O-" };
            var dict = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (var g in groups)
                dict[g] = 0;
            return dict;
        }

        public class StockItem
        {
            public string BloodGroup { get; set; }
            public int Units { get; set; }
        }
    }
}
