namespace _2._9
{
    internal class Program
    {
        private static Random _random = new Random();
        private static async Task<int> DammiUnNumeroAsync()
        {
            await Task.Delay(10000);
            return _random.Next(1, 100);
        }
        static async Task Main()
        {
            var t1 = DammiUnNumeroAsync();
            var t2 = DammiUnNumeroAsync();
            var t3 = DammiUnNumeroAsync();
            await Task.WhenAll(t1, t2, t3);
            Console.WriteLine(t1.Result + t2.Result + t3.Result);
        }
    }
} 