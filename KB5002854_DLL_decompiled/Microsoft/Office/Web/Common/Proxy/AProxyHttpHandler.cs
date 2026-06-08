using System;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Threading.Tasks;
using System.Web;
using System.Web.WebSockets;
using Microsoft.Office.Web.Common.HttpUtils;

namespace Microsoft.Office.Web.Common.Proxy;

public abstract class AProxyHttpHandler : HttpTaskAsyncHandler
{
	public override bool IsReusable => false;

	public override Task ProcessRequestAsync(HttpContext context)
	{
		HttpContextBase httpContext = new HttpContextWrapper(context);
		return ProcessRequestInternalAsync(httpContext);
	}

	internal async Task ProcessRequestInternalAsync(HttpContextBase httpContext)
	{
		if (httpContext.IsWebSocketRequest)
		{
			Log.TraceTag(4474143u, (LogCategory)478, Log.Level.Info, "ProxyHttpHandler: Web socket request received.");
			IWebSocketProxy wsProxy = CreateWebSocketProxy();
			ClientWebSocket outgoingSocket = await wsProxy.Connect(httpContext);
			if (outgoingSocket != null)
			{
				httpContext.AcceptWebSocketRequest((AspNetWebSocketContext wsContext) => wsProxy.ProcessRequestAsync(wsContext, outgoingSocket));
			}
		}
		else
		{
			Log.TraceTag(4474144u, (LogCategory)478, Log.Level.Info, "ProxyHttpHandler: Http request received.");
			await CreateHttpProxy().ProcessRequestAsync(httpContext);
		}
	}

	protected virtual IWebSocketProxy CreateWebSocketProxy()
	{
		return new WebSocketProxy(AdditionalOutgoingHeaders, CreateOutgoingUrl);
	}

	protected virtual IHttpProxy CreateHttpProxy()
	{
		return new HttpProxy(AdditionalOutgoingHeaders, CreateOutgoingUrl, UseResponseFlush(), AdditionalRequestHandling, AdditionalResponseHandling);
	}

	protected virtual IEnumerable<Tuple<string, string>> AdditionalOutgoingHeaders()
	{
		yield break;
	}

	protected abstract Uri CreateOutgoingUrl();

	protected abstract bool UseResponseFlush();

	protected virtual void AdditionalResponseHandling(HttpResponseBase incomingResponse, IHttpWebResponse outgoingResponse)
	{
	}

	protected virtual void AdditionalRequestHandling(IHttpWebRequest outgoingRequest)
	{
	}
}
