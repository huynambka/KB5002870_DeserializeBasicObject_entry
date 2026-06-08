using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

public interface IAnalyticsHttpClient
{
	string WorkloadName { get; }

	Task<HttpResponseMessage> SendAsync(Request request, CancellationToken cancellationToken = default(CancellationToken));

	IDictionary<string, string> GetMonitoringProperties(HttpResponseMessage response);
}
