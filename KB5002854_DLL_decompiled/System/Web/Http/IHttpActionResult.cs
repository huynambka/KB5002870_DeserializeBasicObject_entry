using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http;

public interface IHttpActionResult
{
	Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken);
}
