using System.Threading.Tasks;

namespace Microsoft.Vroom.Helpers;

public interface IAnalyticsHttpClientFactory
{
	Task<IAnalyticsHttpClient> CreateHttpClientForRequest(Request request);
}
