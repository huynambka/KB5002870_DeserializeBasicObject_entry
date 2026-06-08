using System.Threading.Tasks;

namespace Microsoft.Office.Server.Search.Query.Http;

public interface IHttpRequestHandler
{
	Task Execute(HttpListenerContextBase context);
}
