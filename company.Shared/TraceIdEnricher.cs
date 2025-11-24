using Serilog.Core;
using Serilog.Events;
using System.Diagnostics;

namespace company.Shared;

public class TraceIdEnricher : ILogEventEnricher
{
    public void Enrich(LogEvent logEvent, ILogEventPropertyFactory propertyFactory)
    {
        var traceId = Activity.Current?.TraceId.ToString() ?? "No Trace Started";
        logEvent.AddPropertyIfAbsent(propertyFactory.CreateProperty("trace_id", traceId));
    }
}
