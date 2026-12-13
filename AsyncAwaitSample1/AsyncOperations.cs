namespace AsyncAwaitSample1
{
    internal class AsyncOperations
    {

        internal static async Task<int> GetValueAsync()
        {
            Console.WriteLine("Getting value...");
            await Task.Delay(2000);
            return 42;
        }

        internal static async Task<string> GetStringAsync()
        {
            Console.WriteLine("Getting string...");
            await Task.Delay(3000);
            return "Hai";
        }

        internal static async Task<int> GetValueWithCancellationAsync(CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine("Getting value with cancellation...");
                await Task.Delay(2000, cancellationToken);
                return 42;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine("GetValueWithCancellationAsync operation was cancelled.");
                return -1;
            }
           
        }

        internal static async Task<string> GetStringWithCancellationAsync(CancellationToken cancellationToken)
        {
            try
            {
                Console.WriteLine("Getting string with cancellation...");
                await Task.Delay(1000, cancellationToken);
                return "Operation completed successfully";
            }
            catch (OperationCanceledException)
            {
                return "Operation was cancelled";
            }
        }

       

        internal static async Task DemonstrateTaskRunVsTaskFactoryStartNew()
        {
            Console.WriteLine("=== Task.Run vs Task.Factory.StartNew Tradeoffs ===\n");
            Console.WriteLine($"Caller Thread ID: {Thread.CurrentThread.ManagedThreadId}\n");

            // 1. Task.Run approach
            // Always queues work to TaskScheduler.Default (the .NET ThreadPool).
            // Ignores TaskScheduler.Current, making it safer for offloading CPU work from UI/custom schedulers.
            Console.WriteLine("--- 1. Task.Run (Always ThreadPool) ---");
            Console.WriteLine("Tradeoff: Simple syntax, ignores TaskScheduler.Current, uses TaskScheduler.Default");
            var taskRun = Task.Run(() =>
            {
                Console.WriteLine($"Task.Run -> Thread ID: {Thread.CurrentThread.ManagedThreadId} | " +
                                  $"IsThreadPoolThread: {Thread.CurrentThread.IsThreadPoolThread} | " +
                                  $"IsBackground: {Thread.CurrentThread.IsBackground}");
                Thread.Sleep(500);
                return "Task.Run result";
            });
            Console.WriteLine($"Result: {await taskRun}\n");

            // 2. Task.Factory.StartNew (Default Behavior - No Options)
            // Reuses an existing ThreadPool worker thread when TaskScheduler.Current is TaskScheduler.Default.
            // Note: Unlike Task.Run, StartNew defaults to TaskScheduler.Current if no scheduler is passed.
            Console.WriteLine("--- 2. Task.Factory.StartNew (Default: Reuses ThreadPool) ---");
            Console.WriteLine("Tradeoff: Uses TaskScheduler.Current by default; reuses a ThreadPool worker thread");
            var taskFactoryDefault = Task.Factory.StartNew(() =>
            {
                Console.WriteLine($"StartNew (Default) -> Thread ID: {Thread.CurrentThread.ManagedThreadId} | " +
                                  $"IsThreadPoolThread: {Thread.CurrentThread.IsThreadPoolThread} | " +
                                  $"IsBackground: {Thread.CurrentThread.IsBackground}");
                Thread.Sleep(500);
                return "StartNew default result";
            });
            Console.WriteLine($"Result: {await taskFactoryDefault}\n");

            // 3. Task.Factory.StartNew with TaskCreationOptions.LongRunning
            // Hints to TaskScheduler.Default that this task will block for a long time.
            // To avoid starving the ThreadPool, it bypasses the pool and creates a brand-new,
            // dedicated background thread that is destroyed once the task completes.
            Console.WriteLine("--- 3. Task.Factory.StartNew (LongRunning: Dedicated Thread) ---");
            Console.WriteLine("Tradeoff: Bypasses ThreadPool to avoid starvation; creates a dedicated background thread");
            var taskFactoryLongRunning = Task.Factory.StartNew(() =>
            {
                Console.WriteLine($"StartNew (LongRunning) -> Thread ID: {Thread.CurrentThread.ManagedThreadId} | " +
                                  $"IsThreadPoolThread: {Thread.CurrentThread.IsThreadPoolThread} | " +
                                  $"IsBackground: {Thread.CurrentThread.IsBackground}");
                Thread.Sleep(500);
                return "StartNew LongRunning result";
            }, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
            Console.WriteLine($"Result: {await taskFactoryLongRunning}\n");

            // 4. Custom Scheduler Behavior (e.g., UI Thread / SynchronizationContext)
            // Because StartNew defaults to TaskScheduler.Current, calling it inside a custom scheduler
            // schedules work onto that specific scheduler/thread rather than the ThreadPool.
            Console.WriteLine("--- 4. Custom TaskScheduler ---");
            Console.WriteLine("Note: Passing a custom TaskScheduler (or inheriting TaskScheduler.Current) targets that scheduler's thread(s).");
            // Example: TaskScheduler.FromCurrentSynchronizationContext() (requires an active SynchronizationContext like WPF/WinForms)
            // Task.Factory.StartNew(() => { /* Runs on UI thread */ }, CancellationToken.None, TaskCreationOptions.None, uiScheduler);
            Console.WriteLine();

            // 5. Task Inlining Optimization
            // If the calling thread immediately blocks using .Wait() or .Result before a ThreadPool worker
            // picks up the task, the runtime may execute the task synchronously on the CALLING thread
            // to avoid unnecessary context-switching overhead.
            Console.WriteLine("--- 5. Task Inlining (.Wait() / .Result) ---");
            Console.WriteLine($"Calling .Wait() from Thread ID: {Thread.CurrentThread.ManagedThreadId}");
            var inlineTask = Task.Factory.StartNew(() =>
            {
                // Often prints the exact same Thread ID as the caller due to task inlining
                Console.WriteLine($"Inlined Task -> Executed on Thread ID: {Thread.CurrentThread.ManagedThreadId} | " +
                                  $"IsThreadPoolThread: {Thread.CurrentThread.IsThreadPoolThread}");
            });
            inlineTask.Wait();
            Console.WriteLine();

            Console.WriteLine("Summary: Use Task.Run for safe, simple ThreadPool offloading; use StartNew when you need LongRunning, custom schedulers, or fine-grained TaskCreationOptions.");
        }

    }
}
