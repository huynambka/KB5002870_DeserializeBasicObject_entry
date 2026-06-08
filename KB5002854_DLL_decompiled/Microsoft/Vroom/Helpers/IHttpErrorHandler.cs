using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

public interface IHttpErrorHandler
{
	Task<AnalyticsWebRequestException> CreateAnalyticsException(HttpResponseMessage responseMessage, Request request, IDictionary<string, string> monitoringProperties);
}
