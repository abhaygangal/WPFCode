using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Strxr.Trader.Common.Utils
{
    public class SlidingCollection<T>
    {
        private readonly Queue<T> _messages;

        public SlidingCollection(int limit)
        {
            MaxLimit = limit;
            _messages = new Queue<T>(MaxLimit);
        }

        public int MaxLimit { get; }

        public void AddMessage(T message)
        {
            // Remove the oldest message if the limit is reached
            if (_messages.Count == MaxLimit)
            {
                _messages.Dequeue();
            }

            // Add the new message to the end
            _messages.Enqueue(message);
        }

        public List<T> GetLastNMessages(int n)
        {
            n = Math.Min(n, _messages.Count);
            return _messages.Take(n).Reverse().ToList();
        }
    }
}
