using BenchmarkDotNet.Attributes;
using BenchmarkDotNet.Running;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.Extensions.Logging;
using System;
using System.Text;

namespace benchmarkDotNet5
{
    public class benchmark
    {
        public static void Main(string[] args)
        {
            BenchmarkRunner.Run<MyBenchmark>();
        }
    }
    public class NoLogger : ILogger
    {
        public void Log<TState>(LogLevel logLevel, EventId eventId, TState state, Exception? exception, Func<TState, Exception?, string> formatter)
        {
            // do the formatting if logLevel is enabled
            if (IsEnabled(logLevel))
            {
                string msg = formatter(state, exception);
            }
        }

        public bool IsEnabled(LogLevel logLevel) => true;

        public IDisposable BeginScope<TState>(TState state) => default;
    }

    [MemoryDiagnoser]
    public partial class MyBenchmark
    {
        readonly string test_str = string.Empty;

        public MyBenchmark()
        {
            test_str = "This is a string.";
        }

        public static ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
        {
            builder.AddSimpleConsole();
        });

        //public static ILoggerFactory loggerFactory = LoggerFactory.Create(builder =>
        //{
        //    // no output
        //});

        //public static ILoggerFactory loggerFactory = NullLoggerFactory.Instance;

        private ILogger _logger = loggerFactory.CreateLogger<MyBenchmark>();

        //private ILogger _logger = new NoLogger();

        [Benchmark]
        public string StringConcat()
        {
            return string.Concat(1, '-', 1, '-', 2025);
        }

        [Benchmark]
        public string StringConcatToString()
        {
            return string.Concat(1.ToString(), '-', 1.ToString(), '-', 2025.ToString());
        }

        [Benchmark]
        public string StringBuilderConcatExample()
        {
            var sb = new StringBuilder();
            sb.Append(2025);
            sb.Append('-');
            sb.Append(1);
            sb.Append('-');
            sb.Append(1);
            return sb.ToString();
        }

        [Benchmark]
        public string StringFormatExample()
        {
            return string.Format("{0}-{1}-{2}", 2025, 1, 1);
        }

        [Benchmark]
        public string StringInterpolationExample()
        {
            // 4+4+4+18
            return string.Format($"{2025}-{1}-{1}");
        }


        ///////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////
        // trace - these should NOT output to console
        [Benchmark]
        public void LoggerTraceString()
        {
            String str = "2025-1-1: " + test_str;
            _logger.LogWarning(str);
        }

        [Benchmark]
        public void LoggerTraceStructured()
        {
            Int32 year = 2025;
            Int32 month = 1;
            Int32 day = 1;
            String str = test_str;
            _logger.LogTrace("{Year}-{Month}-{Day}: {String}", year, month, day, str);
        }

        [Benchmark]
        public void LoggerTraceInterpolated()
        {
            Int32 year = 2025;
            Int32 month = 1;
            Int32 day = 1;
            String str = test_str;
            _logger.LogTrace($"{year}-{month}-{day}: {str}");
        }

        [Benchmark]
        public void LoggerTraceSourceGenerator() => LoggerTraceSourceGenerator(2025, 1, 1, test_str);



        ///////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////
        // warning - these should output to console
        [Benchmark]
        public void LoggerWarningString()
        {
            String str = "2025-1-1: " + test_str;
            _logger.LogWarning(str);
        }

        [Benchmark]
        public void LoggerWarningStructured()
        {
            Int32 year = 2025;
            Int32 month = 1;
            Int32 day = 1;
            String str = test_str;
            _logger.LogWarning("{Year}-{Month}-{Day}: {String}", year, month, day, str);
        }

        [Benchmark]
        public void LoggerWarningInterpolated()
        {
            Int32 year = 2025;
            Int32 month = 1;
            Int32 day = 1;
            String str = test_str;
            _logger.LogWarning($"{year}-{month}-{day}: {str}");
        }

        [Benchmark]
        public void LoggerWarningSourceGenerator() => LoggerWarningSourceGenerator(2025, 1, 1, test_str);

        ///////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////
        ///////////////////////////////////////////////////////////////////////////////////////
        [LoggerMessage(Message = "{year}-{month}-{day}: {str}", Level = LogLevel.Trace, EventId = 1)]
        public partial void LoggerTraceSourceGenerator(Int32 year, Int32 month, Int32 day, String str);

        [LoggerMessage(Message = "{year}-{month}-{day}: {str}", Level = LogLevel.Warning, EventId = 1)]
        public partial void LoggerWarningSourceGenerator(Int32 year, Int32 month, Int32 day, String str);
    }

}
