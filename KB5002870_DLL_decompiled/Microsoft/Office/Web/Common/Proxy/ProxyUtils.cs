using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.WebSockets;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Office.Web.Common.Util;

namespace Microsoft.Office.Web.Common.Proxy;

internal static class ProxyUtils
{
	private const int BufferSize = 81920;

	public const string RtcProxyMachineHeader = "X-OfficeRtcProxy";

	internal static readonly HashSet<string> HopByHopHeaders = new HashSet<string>
	{
		"CONNECTION", "KEEP-ALIVE", "PROXY-AUTHENTICATE", "PROXY-AUTHORIZATION", "TE", "TRAILERS", "TRANSFER-ENCODING", "UPGRADE", "SEC-WEBSOCKET-KEY", "SEC-WEBSOCKET-EXTENSIONS",
		"SEC-WEBSOCKET-PROTOCOL", "SEC-WEBSOCKET-VERSION", "ACCEPT", "CONTENT-TYPE", "CONTENT-LENGTH", "DATE", "EXPECT", "HOST", "IF-MODIFIED-SINCE", "PROXY-CONNECTION",
		"RANGE", "REFERER", "TRANSFER-ENCODING", "USER-AGENT", "WWW-AUTHENTICATE"
	};

	public static async Task CopyStreamAsync(Stream input, Stream output, Func<Task> flush, CancellationToken token, IProgress<bool> progress)
	{
		byte[] buffer = new byte[81920];
		while (true)
		{
			int num;
			int bytesRead = (num = await input.ReadAsync(buffer, 0, buffer.Length, token).ConfigureAwait(continueOnCapturedContext: false));
			if (num <= 0)
			{
				break;
			}
			progress.Report(value: true);
			await output.WriteAsync(buffer, 0, bytesRead, token).ConfigureAwait(continueOnCapturedContext: false);
			progress.Report(value: true);
			if (flush == null)
			{
				continue;
			}
			try
			{
				await flush();
			}
			catch (Exception ex)
			{
				if (ex.IsFatal())
				{
					throw;
				}
				Log.TraceTag(4474178u, (LogCategory)478, Log.Level.Info, ex.ToString());
				break;
			}
			progress.Report(value: true);
		}
		progress.Report(value: true);
	}

	public static async Task CopyWebSocketMessagesAsync(WebSocket fromSocket, WebSocket toSocket, CancellationToken cancellationToken, IProgress<bool> progress)
	{
		byte[] buffer = new byte[81920];
		ArraySegment<byte> receiveSegment = new ArraySegment<byte>(buffer);
		WebSocketReceiveResult result;
		while (true)
		{
			result = await fromSocket.ReceiveAsync(receiveSegment, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			progress.Report(value: true);
			if (result.CloseStatus.HasValue)
			{
				break;
			}
			Log.TraceTag(4474180u, (LogCategory)478, Log.Level.Verbose, $"websocket message received. Length: {result.Count}");
			ArraySegment<byte> buffer2 = new ArraySegment<byte>(buffer, 0, result.Count);
			await toSocket.SendAsync(buffer2, result.MessageType, result.EndOfMessage, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
			progress.Report(value: true);
		}
		Log.TraceTag(4474179u, (LogCategory)478, Log.Level.Info, $"websocket closed. CloseStatus: {result.CloseStatus}, CloseStatusDescription: {result.CloseStatusDescription}");
		await toSocket.CloseOutputAsync(result.CloseStatus.Value, result.CloseStatusDescription, cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
		progress.Report(value: true);
		Log.TraceTag(4474181u, (LogCategory)478, Log.Level.Info, "websocket closed");
	}

	public static IEnumerable<string> CopyableHeaders(IEnumerable incomingHeaders)
	{
		return from string header in incomingHeaders
			where !HopByHopHeaders.Contains(header.ToUpperInvariant())
			select header;
	}
}
