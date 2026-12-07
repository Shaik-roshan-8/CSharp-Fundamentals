using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography;
namespace Stocks
{
    class Program
    {
        static void ShowChange(object sender, PriceChangedEventArgs e)
        {
            Console.WriteLine($"Price went from {e.OldPrice} to {e.NewPrice} and change percentage is {e.PercentageChange:F2} %");
        }
        static void ConsoleLogger(object sender, PriceChangedEventArgs e)
        {
            Console.WriteLine($"{e.OldPrice}-->{e.NewPrice}({e.PercentageChange:F2}%)");
        }
        static void AlertService(object sender, PriceChangedEventArgs e)
        {
            double percentage = (double)(e.NewPrice - e.OldPrice) / e.OldPrice * 100;
            if (Math.Abs(percentage) > 5)
            {
                Console.WriteLine($"ALERT: big move of {percentage:F2}%");
            }

        }
        public static void Main()
        {
            Stock s = new Stock(100);
            s.PriceChanged += ShowChange;
            s.PriceChanged += ConsoleLogger;
            s.PriceChanged += AlertService;
            HighLowTracker H = new HighLowTracker(100);
            s.PriceChanged += H.TrackPrice;
            Random rnd = new Random();
            for (int i = 0; i < 50; i++)
            {
                if(i == 25)
                {
                    s.PriceChanged -= AlertService; // unsubscribing to method when the value reached to 25 , so we wont get notified after 25 rounds . 
                                                    // stock class dont have to change anything , it is not depended on any subscriber .
                }
                double move = rnd.NextDouble() * 16 - 8;
                double newprice = s.Price * (1 + move / 100);
                s.Price = (int)newprice;
                s.Price = 120;
                s.Price = 120;
                s.Price = 150;
                s.Price = 200;

            }


        }
        public class PriceChangedEventArgs : EventArgs
        {
            public int OldPrice { get; }
            public int NewPrice { get; }

            public double PercentageChange { get; }

            public PriceChangedEventArgs(int oldNumber, int newNumber)
            {
                OldPrice = oldNumber;
                NewPrice = newNumber;
                PercentageChange = (double)(newNumber - oldNumber) / oldNumber * 100;
            }
        }
        class Stock
        {
            private int _price = 0;
            public int Price
            {
                get
                {
                    return _price;
                }
                set
                {
                    if (_price == value)
                    {
                        return;
                    }
                    else
                    {
                        int oldPrice = _price;
                        _price = value;
                        OnPriceChanged(new PriceChangedEventArgs(oldPrice, _price));

                    }
                }
            }
            public Stock(int price)
            {
                _price = price;
            }

            public event EventHandler<PriceChangedEventArgs> PriceChanged;
            protected void OnPriceChanged(PriceChangedEventArgs args)
            {
                PriceChanged?.Invoke(this, args);
            }


        }
        class HighLowTracker
        {
            public int High { get; private set; }
            public int Low { get; private set; }

            public HighLowTracker(int startingprice)
            {
                High = startingprice;
                Low = startingprice;
            }
            public void TrackPrice(object sender, PriceChangedEventArgs e)
            {
                if (e.NewPrice > High)
                {
                    High = e.NewPrice;
                }
                if (e.NewPrice < Low)
                {
                    Low = e.NewPrice;
                }

                Console.WriteLine($"High: {High}, Low: {Low}");
            }

        }
    }
  

}