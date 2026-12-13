namespace AsyncAwaitSample1
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            

            Console.WriteLine("Hello, World!");
            await AsyncOperationsExecutor.ExecuteSequentiallyAsync();
            Console.WriteLine("Sequential execution completed!");
            await AsyncOperationsExecutor.ExecuteConcurrentlyAsync();
            Console.WriteLine("Concurrent execution completed!");
            await AsyncOperationsExecutor.ExecuteUsingWhenAllAsync();
            Console.WriteLine("Using WhenAll execution completed!");
            await AsyncOperationsExecutor.ExecuteUsingWhenAnyAsync();
            Console.WriteLine("Using WhenAny execution completed!");
            await AsyncOperationsExecutor.ExecuteUsingCancellationToken();
            Console.WriteLine("Using CancellationToken execution completed!");
            await AsyncOperations.DemonstrateTaskRunVsTaskFactoryStartNew();
            Console.WriteLine("Task.Run vs Task.Factory.StartNew demonstration completed!");


        }
    }
}
