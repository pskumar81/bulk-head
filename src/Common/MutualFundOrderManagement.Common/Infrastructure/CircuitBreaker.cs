using System;
using System.Threading.Tasks;

namespace MutualFundOrderManagement.Common.Infrastructure
{
    /// <summary>
    /// Circuit breaker pattern implementation for fault tolerance
    /// Prevents cascading failures by temporarily blocking calls to failing services
    /// </summary>
    public class CircuitBreaker
    {
        private readonly int _failureThreshold;
        private readonly TimeSpan _timeout;
        private int _failureCount;
        private DateTime _lastFailureTime;
        private CircuitBreakerState _state = CircuitBreakerState.Closed;

        public CircuitBreaker(int failureThreshold = 5, TimeSpan? timeout = null)
        {
            _failureThreshold = failureThreshold;
            _timeout = timeout ?? TimeSpan.FromMinutes(1);
        }

        public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation)
        {
            if (_state == CircuitBreakerState.Open)
            {
                if (DateTime.UtcNow - _lastFailureTime < _timeout)
                {
                    throw new CircuitBreakerOpenException("Circuit breaker is open");
                }
                
                _state = CircuitBreakerState.HalfOpen;
            }

            try
            {
                var result = await operation();
                
                if (_state == CircuitBreakerState.HalfOpen)
                {
                    _state = CircuitBreakerState.Closed;
                    _failureCount = 0;
                }
                
                return result;
            }
            catch (Exception)
            {
                _failureCount++;
                _lastFailureTime = DateTime.UtcNow;
                
                if (_failureCount >= _failureThreshold)
                {
                    _state = CircuitBreakerState.Open;
                }
                
                throw;
            }
        }

        public CircuitBreakerState State => _state;
    }

    public enum CircuitBreakerState
    {
        Closed,
        Open,
        HalfOpen
    }

    public class CircuitBreakerOpenException : Exception
    {
        public CircuitBreakerOpenException(string message) : base(message) { }
    }
}