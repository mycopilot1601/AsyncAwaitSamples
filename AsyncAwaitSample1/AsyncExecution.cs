namespace AsyncAwaitSample1
{
    static class AsyncOperationsExecutor
    {
        public static async Task ExecuteSequentiallyAsync()
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            Console.WriteLine("Executing all operations Sequentially...");

            var value = await AsyncOperations.GetValueAsync();
            Console.WriteLine($"Value: {value}");

            var str = await AsyncOperations.GetStringAsync();
            Console.WriteLine($"String: {str}");

            stopwatch.Stop();
            Console.WriteLine("All Sequential operations completed!");
            Console.WriteLine($"Total execution time: {stopwatch.ElapsedMilliseconds}ms ({stopwatch.Elapsed.TotalSeconds:F2}s)");
        }
        public static async Task ExecuteConcurrentlyAsync()
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            Console.WriteLine("Executing all operations Concurrently...");

            var valueTask = AsyncOperations.GetValueAsync();
            var strTask = AsyncOperations.GetStringAsync();

            var value = await valueTask;
            var str = await strTask;

            stopwatch.Stop();
            Console.WriteLine("All Concurrent operations completed!");
            Console.WriteLine($"Total execution time: {stopwatch.ElapsedMilliseconds}ms ({stopwatch.Elapsed.TotalSeconds:F2}s)");
        }
        public static async Task ExecuteUsingWhenAllAsync()
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            Console.WriteLine("Executing all operations Using WhenAll...");

            var valueTask = AsyncOperations.GetValueAsync();
            var strTask = AsyncOperations.GetStringAsync();

            await Task.WhenAll(valueTask, strTask);


            stopwatch.Stop();
            Console.WriteLine("All operations Using WhenAll completed!");
            Console.WriteLine($"Total execution time: {stopwatch.ElapsedMilliseconds}ms ({stopwatch.Elapsed.TotalSeconds:F2}s)");
        }
        public static async Task ExecuteUsingWhenAnyAsync()
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            Console.WriteLine("Executing all operations Using WhenAny...");

            var valueTask = AsyncOperations.GetValueAsync();
            var strTask = AsyncOperations.GetStringAsync();

            await Task.WhenAny(valueTask, strTask);


            stopwatch.Stop();
            Console.WriteLine("All operations Using WhenAny completed!");
            Console.WriteLine($"Total execution time: {stopwatch.ElapsedMilliseconds}ms ({stopwatch.Elapsed.TotalSeconds:F2}s)");
        }
        public static async Task ExecuteUsingCancellationToken()
        {
            var stopwatch = System.Diagnostics.Stopwatch.StartNew();
            Console.WriteLine("Executing all operations Using CancellationToken...");

            var cancellationTokenSource = new CancellationTokenSource();
            cancellationTokenSource.CancelAfter(TimeSpan.FromSeconds(1)); // Cancel after 1 second
            var cancellationToken = cancellationTokenSource.Token;


            
            var valueTask = AsyncOperations.GetValueWithCancellationAsync(cancellationToken);
            var strTask = AsyncOperations.GetStringWithCancellationAsync(cancellationToken);

            await Task.WhenAll(valueTask, strTask);

            stopwatch.Stop();
            Console.WriteLine("All operations Using CancellationToken completed!");
            Console.WriteLine($"Total execution time: {stopwatch.ElapsedMilliseconds}ms ({stopwatch.Elapsed.TotalSeconds:F2}s)");
        }


    }
}



