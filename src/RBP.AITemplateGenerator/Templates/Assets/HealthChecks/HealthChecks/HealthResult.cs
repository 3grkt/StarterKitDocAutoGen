using System.Collections.Generic;

namespace RBP.AITemplateGenerator.HealthChecks
{
    public record HealthResult(string Status, double TotalDuration, string MachineName, string AspNetCoreEnviroment, string AssemblyVersion, IEnumerable<ResultItem> Results);
    public record ResultItem(string Status, string Description, int ResponseTime, IEnumerable<DataItem> Data);
    public record DataItem(string Label, object Value);
}
