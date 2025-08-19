using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DependencyInjection
{
    internal class Program
    {
        static void Main(string[] args)
        {
            IServiceCollection services = new ServiceCollection();

            services.AddTransient<NotificationService>();
            services.AddTransient<IMessageService, EmailService>();
            services.AddTransient<ILogger, ConsoleLogger>();
            services.AddTransient<IDatabase, PostgresDataBase>();

            var serviceProvider = services.BuildServiceProvider();

            var notificationService = serviceProvider.GetRequiredService<NotificationService>();

            notificationService.Notify();
        }
    }

    class NotificationService
    {
        private readonly IMessageService _messageService;

        public NotificationService(IMessageService messageService)
        {
            _messageService = messageService;
        }

        public void Notify()
        {
            _messageService.SendMessage("сообщение");
        }

        public void NotifyAll()
        {
            _messageService.SendMessage("сообщение");
        }
    }

    interface IMessageService
    {
        void SendMessage(string message);
    }

    class EmailService : IMessageService 
    {
        private readonly ILogger _logger;
        private readonly IDatabase _database;

        public EmailService(ILogger logger, IDatabase database) 
        { 
            _logger = logger;
            _database = database;
        }

        public void SendMessage(string message)
        {
            Console.WriteLine("Email - " + message);

            _database.Save();
            _logger.Log("сообщение успешно отправлено");
        }
    }

    class TelegramService
    {
        public void SendMessage(string message)
        {
            Console.WriteLine("Telegram - " + message);
        }
    }

    class ConsoleLogger : ILogger
    {
        public void Log(string message)
        {
            Console.WriteLine(message);
        }
    }

    class PostgresDataBase : IDatabase
    {
        private readonly ILogger _logger;

        public PostgresDataBase(ILogger logger)
        {
            _logger = logger;
        }   

        public void Save()
        {
            Console.WriteLine("Данные сохранены");
            _logger.Log("Операция прошла успешно");
        }
    }
}
