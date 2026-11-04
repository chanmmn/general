using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DoFactory.GangOfFour.Observer.RealWorld
{
    /// <summary>
    /// MainApp startup class for Real-World
    /// Observer Design Pattern — parallelized version.
    /// </summary>
    class MainApp
    {
        /// <summary>
        /// Entry point into console application.
        /// </summary>
        static void Main()
        {
            // Create IBM stock and attach investors
            IBM ibm = new IBM("IBM", 120.00);
            ibm.Attach(new Investor("Sorros"));
            ibm.Attach(new Investor("Berkshire"));

            // Change price, which notifies investors.
            // Price changes stay sequential (each depends on prior state),
            // but all investors for a given change are notified in parallel.
            ibm.Price = 120.10;
            ibm.Price = 121.00;
            ibm.Price = 120.50;
            ibm.Price = 120.75;

            // Wait for user
            Console.Read();
        }
    }

    // "Subject"

    abstract class Stock
    {
        protected string symbol;
        protected double price;

        // List + lock replaces ArrayList so Attach/Detach stay thread-safe
        // while Notify() dispatches to observers concurrently.
        private readonly List<Investor> investors = new List<Investor>();
        private readonly object investorsLock = new object();

        // Constructor
        public Stock(string symbol, double price)
        {
            this.symbol = symbol;
            this.price = price;
        }

        public void Attach(Investor investor)
        {
            lock (investorsLock)
            {
                investors.Add(investor);
            }
        }

        public void Detach(Investor investor)
        {
            lock (investorsLock)
            {
                investors.Remove(investor);
            }
        }

        public void Notify()
        {
            Investor[] snapshot;
            lock (investorsLock)
            {
                snapshot = investors.ToArray();
            }

            // Notify every investor concurrently instead of one-by-one.
            Parallel.ForEach(snapshot, investor => investor.Update(this));

            Console.WriteLine("");
        }

        // Properties
        public double Price
        {
            get { return price; }
            set
            {
                price = value;
                Notify();
            }
        }

        public string Symbol
        {
            get { return symbol; }
            set { symbol = value; }
        }
    }

    // "ConcreteSubject"

    class IBM : Stock
    {
        // Constructor
        public IBM(string symbol, double price)
            : base(symbol, price)
        {
        }
    }

    // "Observer"

    interface IInvestor
    {
        void Update(Stock stock);
    }

    // "ConcreteObserver"

    class Investor : IInvestor
    {
        private string name;
        private Stock stock;

        // Constructor
        public Investor(string name)
        {
            this.name = name;
        }

        public void Update(Stock stock)
        {
            Console.WriteLine("Notified {0} of {1}'s " +
                "change to {2:C}", name, stock.Symbol, stock.Price);
        }

        // Property
        public Stock Stock
        {
            get { return stock; }
            set { stock = value; }
        }
    }
}
