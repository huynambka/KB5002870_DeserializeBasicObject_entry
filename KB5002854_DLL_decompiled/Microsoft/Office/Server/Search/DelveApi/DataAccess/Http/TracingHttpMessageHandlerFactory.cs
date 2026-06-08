using System;
using System.Net.Http;

namespace Microsoft.Office.Server.Search.DelveApi.DataAccess.Http;

public static class TracingHttpMessageHandlerFactory
{
	public static Func<HttpMessageHandler, string, HttpMessageHandler> HttpMessageHandler { get; set; }

	public static HttpMessageHandler GetHttpMessageHandler(HttpMessageHandler innerHandler, string httpMessageType)
	{
		if (HttpMessageHandler == null)
		{
			return innerHandler;
		}
		return HttpMessageHandler(innerHandler, httpMessageType);
	}
}
