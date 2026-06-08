using System.Net;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

internal sealed class AadGraphResponse<T>
{
	private readonly T content;

	private readonly HttpStatusCode statusCode;

	public T Content => content;

	public HttpStatusCode StatusCode => statusCode;

	public AadGraphResponse(T content, HttpStatusCode statusCode)
	{
		this.content = content;
		this.statusCode = statusCode;
	}
}
