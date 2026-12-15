using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SharedClassLibrary
{
    public class InstanceCounter
    {
        // Singleton instance
        private static readonly Lazy<InstanceCounter> _instance = new Lazy<InstanceCounter>(() => new InstanceCounter());

        // ConcurrentDictionary to track instance counts
        private readonly ConcurrentDictionary<Type, long> _classInstanceCounts = new ConcurrentDictionary<Type, long>();

        private long _totalInstanceCount;

        public long TotalInstanceCount => Interlocked.Read(ref _totalInstanceCount);


        // Private constructor for Singleton
        private InstanceCounter() { }

        /// <summary>
        /// Gets the Singleton instance.
        /// </summary>
        public static InstanceCounter Instance => _instance.Value;

        /// <summary>
        /// Increments the count for a specific class type.
        /// </summary>
        public void Increment(Type communicationDTO)
        {
            _classInstanceCounts.AddOrUpdate(communicationDTO, 1, (key, oldValue) => oldValue + 1);
            Interlocked.Increment(ref _totalInstanceCount);
        }

        /// <summary>
        /// Decrements the count for a specific class type. Ensures the count does not go below zero.
        /// </summary>
        public void Decrement(Type communicationDTO)
        {
            _classInstanceCounts.AddOrUpdate(communicationDTO, 0, (key, oldValue) =>
            {
                long newValue = oldValue - 1;
                Interlocked.Decrement(ref _totalInstanceCount);
                return Math.Max(0, newValue); // Ensure count doesn't go below zero
            });
        }

        /// <summary>
        /// Gets the count of instances for a specific class type.
        /// </summary>
        public long GetCount(Type communicationDTO)
        {
            return _classInstanceCounts.TryGetValue(communicationDTO, out var count) ? count : 0;
        }

        /// <summary>
        /// Gets the total count of all instances across all class types.
        /// </summary>
        public long GetTotalCount()
        {
            return Interlocked.Read(ref _totalInstanceCount);
        }
    }
}
