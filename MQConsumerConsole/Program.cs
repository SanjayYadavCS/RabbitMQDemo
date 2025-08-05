using Newtonsoft.Json;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace MQConsumerConsole
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var factory = new ConnectionFactory()
            {
                HostName = "localhost",
                UserName = "guest",
                Password = "guest",

            };



            var connection = factory.CreateConnection();
             var channel = connection.CreateModel();
            var consumer = new EventingBasicConsumer(channel);
            consumer.Received += (model, ea) =>
            {
                Task.Delay(500).Wait();
                var message = Encoding.UTF8.GetString(ea.Body.ToArray());
                Debug.Print(message);
                Debug.WriteLine($"==========>");
            };

            channel.BasicConsume("PushNotification", true,"Tesdt", consumer);

            Console.ReadKey();
        }


        private static void Consumer_Received(object sender, BasicDeliverEventArgs e)
        {
            var s = sender;
            var arg = e;
        }


    }

}
