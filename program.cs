using System;

namespace Glanida_ScenarioA   
{

    public abstract class Vehicle
    {
        private string vehicleID;
        private string modelName;

        public string VehicleID
        {
            get { return vehicleID; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Vehicle ID cannot be empty.");
                vehicleID = value;
            }
        }

        public string ModelName
        {
            get { return modelName; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Model Name cannot be empty.");
                modelName = value;
            }
        }

        public Vehicle(string vehicleID, string modelName)
        {
            VehicleID = vehicleID;
            ModelName = modelName;
        }

        public abstract double CalculateRange();
    }

    public class ElectricBus : Vehicle
    {
        private double batteryPercentage;

        public double BatteryPercentage
        {
            get { return batteryPercentage; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Battery percentage must be between 0 and 100.");
                batteryPercentage = value;
            }
        }

        public ElectricBus(string id, string model, double battery)
            : base(id, model)
        {
            BatteryPercentage = battery;
        }

        public override double CalculateRange()
        {
            if (BatteryPercentage < 5)
                throw new InvalidOperationException("Battery critically low (<5%).");

            return BatteryPercentage * 2; // 1% = 2 km
        }
    }

    public class GasPoweredVan : Vehicle
    {
        private double fuelLevel;

        public double FuelLevel
        {
            get { return fuelLevel; }
            set
            {
                if (value < 0 || value > 100)
                    throw new ArgumentException("Fuel level must be between 0 and 100.");
                fuelLevel = value;
            }
        }

        public GasPoweredVan(string id, string model, double fuel)
            : base(id, model)
        {
            FuelLevel = fuel;
        }

        public override double CalculateRange()
        {
            if (FuelLevel < 5)
                throw new InvalidOperationException("Fuel critically low (<5%).");

            return FuelLevel * 5; // 1% = 5 km
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Console.WriteLine("=== Green-Transit Fleet Manager ===\n");

                Vehicle bus = new ElectricBus("EB101", "EcoVolt X", 60);
                Vehicle van = new GasPoweredVan("GV202", "TransitMax", 45);

                Console.WriteLine($"Bus Range: {bus.CalculateRange()} km");
                Console.WriteLine($"Van Range: {van.CalculateRange()} km");
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("Input Error: " + ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine("Operation Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Unexpected Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("\nSystem Shutdown.");
            }
        }
    }
}
