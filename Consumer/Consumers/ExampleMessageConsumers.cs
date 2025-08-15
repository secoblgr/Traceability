using MassTransit;
using Shared;
using System.Diagnostics;

namespace Consumer.Consumers
{
    public class ExampleMessageConsumers(ILogger<ExampleMessageConsumers> logger) : IConsumer<ExampleMessage>
    {
        public Task Consume(ConsumeContext<ExampleMessage> context)
        {
            var correlationId = Guid.NewGuid();
            if (context.Headers.TryGetHeader("CorrelationId", out var _correlationId))
                correlationId = Guid.Parse(_correlationId.ToString());

            Trace.CorrelationManager.ActivityId = correlationId;
            logger.LogDebug("Consumer log !");
            Console.WriteLine($"Gelen Mesaj: {context.Message.Text}- CorrelatinoId = {(correlationId)}");
            return Task.CompletedTask;
        }
    }
}
