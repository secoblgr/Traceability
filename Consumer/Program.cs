using Consumer.Consumers;
using MassTransit;
using NLog.Extensions.Logging;
using Shared;

var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddMassTransit(configurator =>
{
    configurator.AddConsumer<ExampleMessageConsumers>();

    configurator.UsingRabbitMq((context, _configurator) =>
    {
        _configurator.Host("amqps://rirsttty:JwB9ACAt6yEohPLnPBDV-3FdcY5jSCTv@kebnekaise.lmq.cloudamqp.com/rirsttty");
        _configurator.ReceiveEndpoint("exapmle-message-queue",e =>
        
            e.ConfigureConsumer<ExampleMessageConsumers>(context));
    });
});

builder.Logging.ClearProviders();
builder.Logging.AddNLog();

var host = builder.Build();
host.Run();