using Microsoft.Azure.WebJobs;
using Microsoft.Extensions.Logging;
using Azure.Data.Tables;

namespace QueueToTableFunction
{
    public static class QueueToTableTrigger
    {
        [FunctionName("QueueToTableTrigger")]
        public static void Run(
            [QueueTrigger("myqueue-items", Connection = "AzureWebJobsStorage")] string myQueueItem,
            ILogger log)
        {
            log.LogInformation($"Queue item: {myQueueItem}");

            // Placeholder for Table Storage
            var tableName = "cosmicworks-products";
            var connectionString = "UseYourConnectionStringHere"; // dummy
            var tableClient = new TableClient(connectionString, tableName);

            log.LogInformation($"Pretend we wrote '{myQueueItem}' to Table '{tableName}'");
        }
    }
}
