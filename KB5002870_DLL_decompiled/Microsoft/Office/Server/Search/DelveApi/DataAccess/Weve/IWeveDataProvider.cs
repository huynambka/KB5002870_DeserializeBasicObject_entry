using System.Net.Http;
using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Weve;

internal interface IWeveDataProvider
{
	Task<HttpResponseMessage> GetWeveRawThroughProxy(string queryParameters, bool useDev = false);

	Task<HttpResponseMessage> PostWeveRawThroughProxy(string queryParameters, bool useDev = false);
}
