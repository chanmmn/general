using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;

namespace DoFactory.GangOfFour.Builder.RealWorld
{
    /// <summary>
    /// MainApp startup class for Real-World
    /// Builder Design Pattern — parallelized version.
    /// </summary>
    public class MainApp
    {
        // Guards Console output so concurrently-built vehicles don't
        // interleave their printed lines.
        private static readonly object consoleLock = new object();

        /// <summary>
        /// Entry point into console application.
        /// </summary>
        public static void Main()
        {
            Shop shop = new Shop();

            VehicleBuilder[] builders = new VehicleBuilder[]
            {
                new ScooterBuilder(),
                new CarBuilder(),
                new MotorCycleBuilder()
            };

            // Each builder works on its own Vehicle instance with no shared
            // state, so the three vehicles can be built concurrently
            // instead of one after another.
            Parallel.ForEach(builders, builder =>
            {
                shop.Construct(builder);

                lock (consoleLock)
                {
                    builder.Vehicle.Show();
                }
            });

            // Wait for user
            Console.Read();
        }
    }

    // "Director"

    class Shop
    {
        // Builder uses a complex series of steps
        public void Construct(VehicleBuilder vehicleBuilder)
        {
            // BuildFrame must run first - it creates the Vehicle instance
            // that the remaining steps write into.
            vehicleBuilder.BuildFrame();

            // Engine, wheels, and doors are independent parts of the same
            // vehicle, so they can be built concurrently once the frame
            // (and therefore the Vehicle) exists.
            Parallel.Invoke(
                () => vehicleBuilder.BuildEngine(),
                () => vehicleBuilder.BuildWheels(),
                () => vehicleBuilder.BuildDoors()
            );
        }
    }

    // "Builder"

    abstract class VehicleBuilder
    {
        protected Vehicle vehicle;

        // Property
        public Vehicle Vehicle
        {
            get{ return vehicle; }
        }

        public abstract void BuildFrame();
        public abstract void BuildEngine();
        public abstract void BuildWheels();
        public abstract void BuildDoors();
    }

    // "ConcreteBuilder1"

    class MotorCycleBuilder : VehicleBuilder
    {
        public override void BuildFrame()
        {
            vehicle = new Vehicle("MotorCycle");
            vehicle["frame"] = "MotorCycle Frame";
        }

        public override void BuildEngine()
        {
            vehicle["engine"] = "500 cc";
        }

        public override void BuildWheels()
        {
            vehicle["wheels"] = "2";
        }

        public override void BuildDoors()
        {
            vehicle["doors"] = "0";
        }
    }

    // "ConcreteBuilder2"

    class CarBuilder : VehicleBuilder
    {
        public override void BuildFrame()
        {
            vehicle = new Vehicle("Car");
            vehicle["frame"] = "Car Frame";
        }

        public override void BuildEngine()
        {
            vehicle["engine"] = "2500 cc";
        }

        public override void BuildWheels()
        {
            vehicle["wheels"] = "4";
        }

        public override void BuildDoors()
        {
            vehicle["doors"] = "4";
        }
    }

    // "ConcreteBuilder3"

    class ScooterBuilder : VehicleBuilder
    {
        public override void BuildFrame()
        {
            vehicle = new Vehicle("Scooter");
            vehicle["frame"] = "Scooter Frame";
        }

        public override void BuildEngine()
        {
            vehicle["engine"] = "50 cc";
        }

        public override void BuildWheels()
        {
            vehicle["wheels"] = "2";
        }

        public override void BuildDoors()
        {
            vehicle["doors"] = "0";
        }
    }

    // "Product"

    class Vehicle
    {
        private string type;

        // ConcurrentDictionary replaces Hashtable so BuildEngine/BuildWheels/
        // BuildDoors can safely write different keys from different threads
        // at the same time.
        private ConcurrentDictionary<string, object> parts = new ConcurrentDictionary<string, object>();

        // Constructor
        public Vehicle(string type)
        {
            this.type = type;
        }

        // Indexer (i.e. smart array)
        public object this[string key]
        {
            get{ return parts.TryGetValue(key, out object value) ? value : null; }
            set{ parts[key] = value; }
        }

        public void Show()
        {
            Console.WriteLine("\n---------------------------");
            Console.WriteLine("Vehicle Type: {0}", type);
            Console.WriteLine(" Frame  : {0}", parts["frame"]);
            Console.WriteLine(" Engine : {0}", parts["engine"]);
            Console.WriteLine(" #Wheels: {0}", parts["wheels"]);
            Console.WriteLine(" #Doors : {0}", parts["doors"]);
        }
    }
}
