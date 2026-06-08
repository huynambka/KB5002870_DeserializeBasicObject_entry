using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Net;
using System.Net.WebSockets;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using System.Web.WebSockets;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.Proxy;

internal class WebSocketProxy : IWebSocketProxy
{
	private readonly Func<IEnumerable<Tuple<string, string>>> _additionalOutgoingHeaders;

	private readonly Func<Uri> _createOutgoingUri;

	public WebSocketProxy(Func<IEnumerable<Tuple<string, string>>> additionalOutgoingHeaders, Func<Uri> createOutgoingUri)
	{
		_additionalOutgoingHeaders = additionalOutgoingHeaders;
		_createOutgoingUri = createOutgoingUri;
	}

	public async Task ProcessRequestAsync(AspNetWebSocketContext wsContext, ClientWebSocket outgoingSocket)
	{
		try
		{
			Log.TraceTag(17856719u, (LogCategory)478, Log.Level.Info, "Processing websocket request");
			int timeout = checked(Config.GetValue("RtcProxyTimeoutInSeconds", 120) * 1000);
			await ProcessRequestInternalAsync(wsContext.WebSocket, outgoingSocket, timeout).ConfigureAwait(continueOnCapturedContext: false);
		}
		catch (Exception ex)
		{
			if (IgnorableWebsocketError(ex))
			{
				Log.TraceTag(17856720u, (LogCategory)478, Log.Level.Info, $"Ignorable exception while proxying web socket request: {ex}");
			}
			else
			{
				ExceptionReporting.ReportExceptionTag(4474147u, (LogCategory)478, ex, "Exception while proxying web socket request");
			}
			if (ex.IsFatal())
			{
				throw;
			}
		}
		finally
		{
			outgoingSocket?.Dispose();
		}
	}

	public async Task<ClientWebSocket> Connect(HttpContextBase httpContext)
	{
		ClientWebSocket outgoingSocket = null;
		try
		{
			Uri uri = _createOutgoingUri();
			outgoingSocket = new ClientWebSocket();
			CopyRequestHeaders(httpContext.Request.Headers, outgoingSocket);
			Log.TraceTag(17856721u, (LogCategory)478, Log.Level.Verbose, "WebSocket is connecting");
			using CancellationTokenSource cts = new CancellationTokenSource();
			int timeout = checked(Config.GetValue("RtcProxyTimeoutInSeconds", 120) * 1000);
			TaskHelper.CancelIfNoProgress(cts, timeout).Report(value: true);
			await outgoingSocket.ConnectAsync(uri, cts.Token);
			Log.TraceTag(17856722u, (LogCategory)478, Log.Level.Verbose, "WebSocket has connected. Starting to send data.");
			ClientWebSocket result = outgoingSocket;
			outgoingSocket = null;
			return result;
		}
		catch (Exception ex)
		{
			ExceptionReporting.ReportExceptionTag(8778958u, (LogCategory)478, ex, "Exception while attempting to establish connection to remote endpoint");
			if (ex.IsFatal())
			{
				throw;
			}
			int statusCode = 500;
			try
			{
				if (ex is WebSocketException { InnerException: WebException { Response: HttpWebResponse response } })
				{
					statusCode = (int)response.StatusCode;
					try
					{
						response.Dispose();
					}
					catch (ObjectDisposedException)
					{
					}
					catch (Exception)
					{
						ExceptionReporting.ReportExceptionTag(17856723u, (LogCategory)478, ex, "Failed to dispose the websocket response");
						if (ex.IsFatal())
						{
							throw;
						}
					}
				}
			}
			catch (Exception)
			{
				ExceptionReporting.ReportExceptionTag(17856724u, (LogCategory)478, ex, "Failed to get statusCode");
				if (ex.IsFatal())
				{
					throw;
				}
			}
			try
			{
				httpContext.Response.Clear();
				httpContext.Response.StatusCode = statusCode;
			}
			catch (HttpException arg)
			{
				if (ex.IsFatal())
				{
					throw;
				}
				Log.TraceTag(17856725u, (LogCategory)478, Log.Level.Info, $"Exception while clearing response [{arg}]. Ignoring.");
			}
			httpContext.ApplicationInstance.CompleteRequest();
		}
		finally
		{
			outgoingSocket?.Dispose();
		}
		return null;
	}

	private static bool IgnorableWebsocketError(Exception e)
	{
		WebSocketException ex = e as WebSocketException;
		COMException ex2 = e as COMException;
		uint errorCode;
		if (ex != null)
		{
			errorCode = (uint)ex.ErrorCode;
		}
		else
		{
			if (ex2 == null)
			{
				return false;
			}
			errorCode = (uint)ex2.ErrorCode;
		}
		if (errorCode == 2147942438u || errorCode == 2147943395u || errorCode == 2147943629u)
		{
			return true;
		}
		return false;
	}

	private async Task ProcessRequestInternalAsync(WebSocket incomingSocket, ClientWebSocket outgoingSocket, int timeout)
	{
		using CancellationTokenSource cts = new CancellationTokenSource();
		IProgress<bool> progress = TaskHelper.CancelIfNoProgress(cts, timeout);
		progress.Report(value: true);
		Task task = ProxyUtils.CopyWebSocketMessagesAsync(incomingSocket, outgoingSocket, cts.Token, progress);
		Task task2 = ProxyUtils.CopyWebSocketMessagesAsync(outgoingSocket, incomingSocket, cts.Token, progress);
		await Task.WhenAll(task, task2).ConfigureAwait(continueOnCapturedContext: false);
	}

	private void CopyRequestHeaders(NameValueCollection incomingHeaders, ClientWebSocket outgoingSocket)
	{
		HashSet<string> hashSet = new HashSet<string>();
		List<Tuple<string, string>> list = new List<Tuple<string, string>>();
		foreach (Tuple<string, string> item in _additionalOutgoingHeaders())
		{
			if (item.Item2 != null)
			{
				list.Add(item);
			}
			else
			{
				hashSet.Add(item.Item1);
			}
		}
		foreach (string item2 in ProxyUtils.CopyableHeaders(incomingHeaders))
		{
			if (!hashSet.Contains(item2))
			{
				outgoingSocket.Options.SetRequestHeader(item2, incomingHeaders[item2]);
			}
		}
		foreach (Tuple<string, string> item3 in list)
		{
			outgoingSocket.Options.SetRequestHeader(item3.Item1, item3.Item2);
		}
	}
}
