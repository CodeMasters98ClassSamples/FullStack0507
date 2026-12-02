using Microsoft.Extensions.Hosting;
using Serilog;
using Serilog.Enrichers;

namespace FullStack0507.MySharedPresentation.Extensions;

public static class SerilogExtensions
{
    /// <summary>
    /// Wires Serilog as the logging provider of the host and reads the sinks
    /// (Console + rolling File) from the "Serilog" section of configuration.
    /// Call it as early as possible, right after the builder is created,
    /// so bootstrap / startup failures are logged too.
    /// </summary>
    public static TBuilder AddMySerilog<TBuilder>(this TBuilder builder) where TBuilder : IHostApplicationBuilder
    {
        //Sink arguments are resolved from configuration, so the same code
        //works in Development (console + file) and in stage/production.
        //Bootstrap logger: catches failures that happen before the real logger is built
        //(e.g. malformed appsettings.json or a missing connection string).
        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .CreateBootstrapLogger();

        //Replace the default Microsoft logging providers with Serilog.
        builder.Services.AddSerilog((services, loggerConfiguration) => loggerConfiguration
            .ReadFrom.Configuration(builder.Configuration)
            .ReadFrom.Services(services)
            //Every log event carries the machine and thread that produced it -> useful for the file sink.
            .Enrich.FromLogContext()
            .Enrich.WithMachineName()
            .Enrich.WithThreadId());

        return builder;
    }
}
