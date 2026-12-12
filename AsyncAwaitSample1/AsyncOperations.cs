namespace AsyncAwaitSample1
{
    internal class AsyncOperations
    {

        public static async Task<int> GetValueAsync()
        {
            Console.WriteLine("Getting value...");
            await Task.Delay(2000);
            return 42;
        }

        public static async Task<string> GetStringAsync()
        {
            Console.WriteLine("Getting string...");
            await Task.Delay(3000);
            return "Hai";
        }

        public static async Task<int> GetValueWithCancellationAsync(CancellationToken cancellationToken)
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
    }
}
