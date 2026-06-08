using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Net.WebSockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Owin.Host.SystemWeb.Infrastructure;

namespace Microsoft.Owin.Host.SystemWeb.WebSockets;

internal class OwinWebSocketWrapper : IDisposable
{
	private const string TraceName = "Microsoft.Owin.Host.SystemWeb.WebSockets.OwinWebSocketWrapper";

	private readonly IDictionary<string, object> _environment;

	private readonly CancellationTokenSource _cancellationTokenSource;

	private readonly WebSocketContext _context;

	private readonly ITrace _trace;

	internal IDictionary<string, object> Environment => _environment;

	private WebSocket WebSocket => _context.WebSocket;

	internal OwinWebSocketWrapper(WebSocketContext context)
	{
		_trace = TraceFactory.Create("Microsoft.Owin.Host.SystemWeb.WebSockets.OwinWebSocketWrapper");
		_context = context;
		_cancellationTokenSource = new CancellationTokenSource();
		_environment = new ConcurrentDictionary<string, object>();
		_environment["websocket.SendAsync"] = new Func<ArraySegment<byte>, int, bool, CancellationToken, Task>(SendAsync);
		_environment["websocket.ReceiveAsync"] = new Func<ArraySegment<byte>, CancellationToken, Task<Tuple<int, bool, int>>>(ReceiveAsync);
		_environment["websocket.CloseAsync"] = new Func<int, string, CancellationToken, Task>(CloseAsync);
		_environment["websocket.CallCancelled"] = _cancellationTokenSource.Token;
		_environment["websocket.Version"] = "1.0";
		_environment[typeof(WebSocketContext).FullName] = _context;
	}

	internal Task SendAsync(ArraySegment<byte> buffer, int messageType, bool endOfMessage, CancellationToken cancel)
	{
		switch (messageType)
		{
		case 8:
			return RedirectSendToCloseAsync(buffer, cancel);
		case 9:
		case 10:
			return Utils.CompletedTask;
		default:
			return WebSocket.SendAsync(buffer, OpCodeToEnum(messageType), endOfMessage, cancel);
		}
	}

	internal async Task<Tuple<int, bool, int>> ReceiveAsync(ArraySegment<byte> buffer, CancellationToken cancel)
	{
		WebSocketReceiveResult nativeResult = await WebSocket.ReceiveAsync(buffer, cancel).ConfigureAwait(continueOnCapturedContext: false);
		if (nativeResult.MessageType == WebSocketMessageType.Close)
		{
			_environment["websocket.ClientCloseStatus"] = (int)(nativeResult.CloseStatus ?? WebSocketCloseStatus.NormalClosure);
			_environment["websocket.ClientCloseDescription"] = nativeResult.CloseStatusDescription ?? string.Empty;
		}
		return new Tuple<int, bool, int>(EnumToOpCode(nativeResult.MessageType), nativeResult.EndOfMessage, nativeResult.Count);
	}

	internal Task CloseAsync(int status, string description, CancellationToken cancel)
	{
		return WebSocket.CloseOutputAsync((WebSocketCloseStatus)status, description, cancel);
	}

	private Task RedirectSendToCloseAsync(ArraySegment<byte> buffer, CancellationToken cancel)
	{
		if (buffer.Array == null || buffer.Count == 0)
		{
			return CloseAsync(1000, string.Empty, cancel);
		}
		if (buffer.Count >= 2)
		{
			int status = (buffer.Array[buffer.Offset] << 8) | buffer.Array[buffer.Offset + 1];
			string description = Encoding.UTF8.GetString(buffer.Array, buffer.Offset + 2, buffer.Count - 2);
			return CloseAsync(status, description, cancel);
		}
		throw new ArgumentOutOfRangeException("buffer");
	}

	private static WebSocketMessageType OpCodeToEnum(int messageType)
	{
		return messageType switch
		{
			1 => WebSocketMessageType.Text, 
			2 => WebSocketMessageType.Binary, 
			8 => WebSocketMessageType.Close, 
			_ => throw new ArgumentOutOfRangeException("messageType", messageType, string.Empty), 
		};
	}

	private static int EnumToOpCode(WebSocketMessageType webSocketMessageType)
	{
		return webSocketMessageType switch
		{
			WebSocketMessageType.Text => 1, 
			WebSocketMessageType.Binary => 2, 
			WebSocketMessageType.Close => 8, 
			_ => throw new ArgumentOutOfRangeException("webSocketMessageType", webSocketMessageType, string.Empty), 
		};
	}

	internal void Cancel()
	{
		try
		{
			_cancellationTokenSource.Cancel(throwOnFirstException: false);
		}
		catch (ObjectDisposedException)
		{
		}
		catch (AggregateException error)
		{
			_trace.WriteError(Resources.Trace_WebSocketException, error);
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			_cancellationTokenSource.Dispose();
		}
	}
}
