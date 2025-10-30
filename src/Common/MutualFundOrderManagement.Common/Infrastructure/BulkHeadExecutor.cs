using System;
using System.Threading;
using System.Threading.Tasks;

namespace MutualFundOrderManagement.Common.Infrastructure
{
    /// <summary>
    /// Implements the bulk head pattern by isolating resources for different service domains
    /// Each service gets its own dedicated thread pool and resource allocation
    /// </summary>
    public class BulkHeadExecutor
    {
        private readonly TaskScheduler _taskScheduler;
        private readonly SemaphoreSlim _semaphore;
        private readonly string _serviceName;

        public BulkHeadExecutor(string serviceName, int maxConcurrency = 10)
        {
            _serviceName = serviceName;
            _semaphore = new SemaphoreSlim(maxConcurrency, maxConcurrency);
            
            // Create dedicated thread pool for this service
            var threadPool = new LimitedConcurrencyLevelTaskScheduler(maxConcurrency);
            _taskScheduler = threadPool;
        }

        public async Task<T> ExecuteAsync<T>(Func<Task<T>> operation, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            
            try
            {
                return await Task.Factory.StartNew(
                    async () => await operation(),
                    cancellationToken,
                    TaskCreationOptions.DenyChildAttach,
                    _taskScheduler
                ).Unwrap();
            }
            finally
            {
                _semaphore.Release();
            }
        }

        public async Task ExecuteAsync(Func<Task> operation, CancellationToken cancellationToken = default)
        {
            await _semaphore.WaitAsync(cancellationToken);
            
            try
            {
                await Task.Factory.StartNew(
                    async () => await operation(),
                    cancellationToken,
                    TaskCreationOptions.DenyChildAttach,
                    _taskScheduler
                ).Unwrap();
            }
            finally
            {
                _semaphore.Release();
            }
        }
    }

    /// <summary>
    /// Task scheduler that limits the number of concurrent tasks
    /// </summary>
    public class LimitedConcurrencyLevelTaskScheduler : TaskScheduler
    {
        private readonly LinkedList<Task> _tasks = new LinkedList<Task>();
        private readonly int _maxDegreeOfParallelism;
        private int _delegatesQueuedOrRunning = 0;

        public LimitedConcurrencyLevelTaskScheduler(int maxDegreeOfParallelism)
        {
            if (maxDegreeOfParallelism < 1) throw new ArgumentOutOfRangeException(nameof(maxDegreeOfParallelism));
            _maxDegreeOfParallelism = maxDegreeOfParallelism;
        }

        protected sealed override void QueueTask(Task task)
        {
            lock (_tasks)
            {
                _tasks.AddLast(task);
                if (_delegatesQueuedOrRunning < _maxDegreeOfParallelism)
                {
                    ++_delegatesQueuedOrRunning;
                    NotifyThreadPoolOfPendingWork();
                }
            }
        }

        private void NotifyThreadPoolOfPendingWork()
        {
            ThreadPool.UnsafeQueueUserWorkItem(_ =>
            {
                try
                {
                    while (true)
                    {
                        Task item;
                        lock (_tasks)
                        {
                            if (_tasks.Count == 0)
                            {
                                --_delegatesQueuedOrRunning;
                                break;
                            }

                            item = _tasks.First!.Value;
                            _tasks.RemoveFirst();
                        }

                        TryExecuteTask(item);
                    }
                }
                finally
                {
                    // ignored
                }
            }, null);
        }

        protected sealed override bool TryExecuteTaskInline(Task task, bool taskWasPreviouslyQueued)
        {
            if (!taskWasPreviouslyQueued)
                return TryExecuteTask(task);

            if (TryDequeue(task))
                return TryExecuteTask(task);

            return false;
        }

        protected sealed override bool TryDequeue(Task task)
        {
            lock (_tasks) return _tasks.Remove(task);
        }

        public sealed override int MaximumConcurrencyLevel => _maxDegreeOfParallelism;

        protected override IEnumerable<Task> GetScheduledTasks()
        {
            bool lockTaken = false;
            try
            {
                Monitor.TryEnter(_tasks, ref lockTaken);
                if (lockTaken) return _tasks;
                else throw new NotSupportedException();
            }
            finally
            {
                if (lockTaken) Monitor.Exit(_tasks);
            }
        }
    }
}