using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace System.Web.Http.Results;

public class ResponseMessageResult : IHttpActionResult
{
	private readonly HttpResponseMessage _response;

	public HttpResponseMessage Response => _response;

	public ResponseMessageResult(HttpResponseMessage response)
	{
		if (response == null)
		{
			throw new ArgumentNullException("response");
		}
		_response = response;
	}

	public virtual Task<HttpResponseMessage> ExecuteAsync(CancellationToken cancellationToken)
	{
		return Task.FromResult(_response);
	}
}
