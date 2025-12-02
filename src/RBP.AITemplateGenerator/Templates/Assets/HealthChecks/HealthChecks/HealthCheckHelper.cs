using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;

// Assuming AppDbContext is in this namespace. If not, add the correct using statement.
// using RBP.AITemplateGenerator.Infrastructure.Persistence;

namespace RBP.AITemplateGenerator.HealthChecks
{
    public static class HealthCheckHelper
    {
        private static IServiceProvider? _serviceProvider;

        public static void Configure(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public static Task WriteResponse(HttpContext context, HealthReport result)
        {
            context.Response.ContentType = "application/json";
            var dllVersion = FileVersionInfo.GetVersionInfo(Assembly.GetExecutingAssembly().Location).ProductVersion ?? "N/A";
            var currentEnvironment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "ASPNETCORE_ENVIRONMENT Not Available";

            // This part of the code has a dependency on AppDbContext, which is not yet defined.
            // I will comment it out for now and will uncomment it when I have the AppDbContext implementation.
            // if (_serviceProvider != null)
            // {
            //     using (var scope = _serviceProvider.CreateScope())
            //     {
            //         var contextDb = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            //
            //         if (!contextDb.Database.CanConnect())
            //         {
            //             var builder = new SqlConnectionStringBuilder(contextDb.Database.GetDbConnection().ConnectionString)
            //             {
            //                 Password = "****"
            //             };
            //             var connectionString = builder.ToString();
            //
            //             var detail = new List<DataItem> { new("ConnectionString", connectionString) };
            //             var resultItem = new List<ResultItem> { new(HealthStatus.Unhealthy.ToString(), "Database connection failed", 0, detail) };
            //             return context.Response.WriteAsJsonAsync(new HealthResult(
            //                 HealthStatus.Unhealthy.ToString().ToUpper(),
            //                 result.TotalDuration.TotalMilliseconds,
            //                 Environment.MachineName,
            //                 currentEnvironment,
            //                 dllVersion,
            //                 resultItem));
            //         }
            //     }
            // }

            return context.Response.WriteAsJsonAsync(new HealthResult(
                result.Status.ToString().ToUpper(),
                result.TotalDuration.TotalMilliseconds,
                Environment.MachineName,
                currentEnvironment,
                dllVersion,
                result.Entries.Select(r => new ResultItem(
                    r.Value.Status.ToString(),
                    r.Value.Description ?? "No description",
                    r.Value.Duration.Milliseconds,
                    r.Value.Data.Select(s => new DataItem(s.Key, s.Value))))));
        }
    }
}
