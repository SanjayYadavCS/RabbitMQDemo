using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;

namespace MQCunsumer
{
    public class Function1
    {
        private readonly ILogger _logger;

        public Function1(ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<Function1>();
        }

        [Function("Function1")]
        public void Run([RabbitMQTrigger("PushNotification", ConnectionStringSetting = "QueueConnection")] string myQueueItem)
        {
            //_logger.LogDebug($"C# Queue trigger function processed: {myQueueItem}");
            Task.Delay(9000).Wait();
            Debug.WriteLine(myQueueItem);
        }
    }
}
