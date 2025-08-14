using System;
using System.Collections.Generic;
using System.Linq;

namespace Lab_14
{
    internal class Booking
    {
        public DateTime Start { get; }
        public DateTime End { get; }

        public Booking(DateTime start, DateTime end)
        {
            if (end < start)
                throw new ArgumentException("End date must not be before start date.");
            Start = start;
            End = end;
        }
    }

    internal class Program
    {
         
        static int[] AggregateBookingsPerDay(List<Booking> bookings, int year, int month)
        {
            int daysInMonth = DateTime.DaysInMonth(year, month);
            int[] counts = new int[daysInMonth];

            foreach (var booking in bookings)
            {
                   
                var start = booking.Start < new DateTime(year, month, 1) ? new DateTime(year, month, 1) : booking.Start;
                var end = booking.End > new DateTime(year, month, daysInMonth) ? new DateTime(year, month, daysInMonth) : booking.End;

                if (start.Month != month || end.Month != month)
                    continue;  

                for (var day = start.Day; day <= end.Day; day++)
                {
                    counts[day - 1]++;
                }
            }
            return counts;
        }

        
        static List<Booking> MergeBookings(List<Booking> bookings)
        {
            if (bookings.Count == 0) return new List<Booking>();

            var sorted = bookings.OrderBy(b => b.Start).ToList();
            var merged = new List<Booking> { sorted[0] };

            foreach (var current in sorted.Skip(1))
            {
                var last = merged.Last();
                if (current.Start <= last.End.AddDays(1))  
                {
                    var newEnd = current.End > last.End ? current.End : last.End;
                    merged[merged.Count - 1] = new Booking(last.Start, newEnd);
                }
                else
                {
                    merged.Add(current);
                }
            }
            return merged;
        }

        static void Main(string[] args)
        {
            
            var bookings = new List<Booking>
            {
                new Booking(new DateTime(2025, 8, 2), new DateTime(2025, 8, 5)),
                new Booking(new DateTime(2025, 8, 4), new DateTime(2025, 8, 7)),
                new Booking(new DateTime(2025, 8, 10), new DateTime(2025, 8, 12))
            };

            int year = 2025, month = 8;

            
            var dailyCounts = AggregateBookingsPerDay(bookings, year, month);
            Console.WriteLine("Daily booking counts (overlaps counted):");
            for (int i = 0; i < dailyCounts.Length; i++)
                Console.WriteLine($"{i + 1}: {dailyCounts[i]}");

           
            var merged = MergeBookings(bookings);
            var mergedCounts = AggregateBookingsPerDay(merged, year, month);
            Console.WriteLine("\nDaily booking counts (merged, no double-counting):");
            for (int i = 0; i < mergedCounts.Length; i++)
                Console.WriteLine($"{i + 1}: {mergedCounts[i]}");
        }
    }
}
