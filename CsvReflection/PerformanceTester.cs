using System.Diagnostics;

namespace CsvReflection
{
    public class PerformanceTester
    {
        private readonly int _iterations;

        public PerformanceTester(int iterations)
        {
            _iterations = iterations;
        }

        public long MeasureTime(Action action)
        {
            var sw = Stopwatch.StartNew();
            for (int i = 0; i < _iterations; i++)
            {
                action();
            }
            sw.Stop();
            return sw.ElapsedMilliseconds;
        }

        public double MeasureSingleRun(Action action)
        {
            var sw = Stopwatch.StartNew();
            action();
            sw.Stop();
            return sw.Elapsed.TotalMilliseconds;
        }
    }
}
