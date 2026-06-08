using System.Net.Http;
using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.MyAnalytics;

internal interface IMyAnalyticsDataProvider
{
	Task<HttpResponseMessage> GetProxy();

	Task<HttpResponseMessage> PostProxy();
}
