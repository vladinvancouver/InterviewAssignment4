using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Belus.DataAccess;
using InterviewAssignment4.Business.Rules;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace InterviewAssignment4.Server.BackgroundServices
{
    /// <summary>
    /// This service creates demo data.
    /// </summary>
    public class CreateDemoDataBackgroundService : BackgroundService
    {
        //Demo accounts only
        private const string DemoPassword = "Password123!";

        private readonly ILogger _logger;
        private readonly StorageService _storageService;

        public CreateDemoDataBackgroundService(ILogger<CreateDemoDataBackgroundService> logger, StorageService storageService)
        {
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _storageService = storageService ?? throw new ArgumentNullException(nameof(storageService));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            await Task.CompletedTask;

            //Ensure the work of this service is processed in parallel with other services by offloading the execution of it to the thread pool.
            _ = Task.Run(() => DoWorkAsync(stoppingToken));
        }

        private async Task DoWorkAsync(CancellationToken stoppingToken)
        {
            await RoomRules.AddAsync(_storageService, "101");
            await RoomRules.AddAsync(_storageService, "Main Conference Room");
            await RoomRules.AddAsync(_storageService, "Cypress Room");
            await RoomRules.AddAsync(_storageService, "17 North");
            await RoomRules.AddAsync(_storageService, "17 East");

            await UserRules.AddAsync(_storageService, "alice", "Alice Johnson", DemoPassword);
            await UserRules.AddAsync(_storageService, "bob", "Bob Smith", DemoPassword);
        }

        public override async Task StopAsync(CancellationToken stoppingToken)
        {
            // Run your graceful clean-up actions
            await Task.CompletedTask;
        }
    }
}
