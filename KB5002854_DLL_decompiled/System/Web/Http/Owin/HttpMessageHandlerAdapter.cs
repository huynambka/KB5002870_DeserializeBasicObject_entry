using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Runtime.ExceptionServices;
using System.Security.Principal;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Controllers;
using System.Web.Http.ExceptionHandling;
using System.Web.Http.Hosting;
using System.Web.Http.Owin.ExceptionHandling;
using System.Web.Http.Owin.Properties;
using Microsoft.Owin;

namespace System.Web.Http.Owin;

public class HttpMessageHandlerAdapter : OwinMiddleware, IDisposable
{
	private readonly HttpMessageHandler _messageHandler;

	private readonly HttpMessageInvoker _messageInvoker;

	private readonly IHostBufferPolicySelector _bufferPolicySelector;

	private readonly IExceptionLogger _exceptionLogger;

	private readonly IExceptionHandler _exceptionHandler;

	private readonly CancellationToken _appDisposing;

	private bool _disposed;

	public HttpMessageHandler MessageHandler => _messageHandler;

	public IHostBufferPolicySelector BufferPolicySelector => _bufferPolicySelector;

	public IExceptionLogger ExceptionLogger => _exceptionLogger;

	public IExceptionHandler ExceptionHandler => _exceptionHandler;

	public CancellationToken AppDisposing => _appDisposing;

	public HttpMessageHandlerAdapter(OwinMiddleware next, HttpMessageHandlerOptions options)
		: base(next)
	{
		if (options == null)
		{
			throw new ArgumentNullException("options");
		}
		_messageHandler = options.MessageHandler;
		if (_messageHandler == null)
		{
			throw new ArgumentException(Error.Format(OwinResources.TypePropertyMustNotBeNull, typeof(HttpMessageHandlerOptions).Name, "MessageHandler"), "options");
		}
		_messageInvoker = new HttpMessageInvoker(_messageHandler);
		_bufferPolicySelector = options.BufferPolicySelector;
		if (_bufferPolicySelector == null)
		{
			throw new ArgumentException(Error.Format(OwinResources.TypePropertyMustNotBeNull, typeof(HttpMessageHandlerOptions).Name, "BufferPolicySelector"), "options");
		}
		_exceptionLogger = options.ExceptionLogger;
		if (_exceptionLogger == null)
		{
			throw new ArgumentException(Error.Format(OwinResources.TypePropertyMustNotBeNull, typeof(HttpMessageHandlerOptions).Name, "ExceptionLogger"), "options");
		}
		_exceptionHandler = options.ExceptionHandler;
		if (_exceptionHandler == null)
		{
			throw new ArgumentException(Error.Format(OwinResources.TypePropertyMustNotBeNull, typeof(HttpMessageHandlerOptions).Name, "ExceptionHandler"), "options");
		}
		_appDisposing = options.AppDisposing;
		if (_appDisposing.CanBeCanceled)
		{
			_appDisposing.Register(OnAppDisposing);
		}
	}

	[Obsolete("Use the HttpMessageHandlerAdapter(OwinMiddleware, HttpMessageHandlerOptions) constructor instead.")]
	public HttpMessageHandlerAdapter(OwinMiddleware next, HttpMessageHandler messageHandler, IHostBufferPolicySelector bufferPolicySelector)
		: this(next, CreateOptions(messageHandler, bufferPolicySelector))
	{
	}

	public override Task Invoke(IOwinContext context)
	{
		if (context == null)
		{
			throw new ArgumentNullException("context");
		}
		IOwinRequest request = context.Request;
		IOwinResponse response = context.Response;
		if (request == null)
		{
			throw Error.InvalidOperation(OwinResources.OwinContext_NullRequest);
		}
		if (response == null)
		{
			throw Error.InvalidOperation(OwinResources.OwinContext_NullResponse);
		}
		return InvokeCore(context, request, response);
	}

	private async Task InvokeCore(IOwinContext context, IOwinRequest owinRequest, IOwinResponse owinResponse)
	{
		CancellationToken cancellationToken = owinRequest.CallCancelled;
		bool bufferInput = _bufferPolicySelector.UseBufferedInputStream((object)context);
		if (!bufferInput)
		{
			owinRequest.DisableBuffering();
		}
		HttpContent requestContent = ((owinRequest.Body.CanSeek || !bufferInput) ? CreateStreamedRequestContent(owinRequest) : (await CreateBufferedRequestContentAsync(owinRequest, cancellationToken)));
		HttpRequestMessage request = CreateRequestMessage(owinRequest, requestContent);
		MapRequestProperties(request, context);
		SetPrincipal(owinRequest.User);
		HttpResponseMessage response = null;
		bool callNext;
		try
		{
			response = await _messageInvoker.SendAsync(request, cancellationToken);
			if (response == null)
			{
				throw Error.InvalidOperation(OwinResources.SendAsync_ReturnedNull);
			}
			if (IsSoftNotFound(request, response))
			{
				callNext = true;
			}
			else
			{
				callNext = false;
				if (response.Content == null || await ComputeContentLengthAsync(request, response, owinResponse, cancellationToken))
				{
					if (!_bufferPolicySelector.UseBufferedOutputStream(response))
					{
						owinResponse.DisableBuffering();
					}
					else if (response.Content != null)
					{
						response = await BufferResponseContentAsync(request, response, cancellationToken);
					}
					if (await PrepareHeadersAsync(request, response, owinResponse, cancellationToken))
					{
						await SendResponseMessageAsync(request, response, owinResponse, cancellationToken);
					}
				}
			}
		}
		finally
		{
			HttpRequestMessageExtensions.DisposeRequestResources(request);
			request.Dispose();
			response?.Dispose();
		}
		if (callNext && ((OwinMiddleware)this).Next != null)
		{
			await ((OwinMiddleware)this).Next.Invoke(context);
		}
	}

	private static HttpContent CreateStreamedRequestContent(IOwinRequest owinRequest)
	{
		return new StreamContent(new NonOwnedStream(owinRequest.Body));
	}

	private static async Task<HttpContent> CreateBufferedRequestContentAsync(IOwinRequest owinRequest, CancellationToken cancellationToken)
	{
		int? contentLength = owinRequest.GetContentLength();
		MemoryStream buffer = (contentLength.HasValue ? new MemoryStream(contentLength.Value) : new MemoryStream());
		cancellationToken.ThrowIfCancellationRequested();
		using (StreamContent copier = new StreamContent(owinRequest.Body))
		{
			await copier.CopyToAsync(buffer);
		}
		buffer.Position = 0L;
		owinRequest.Body = buffer;
		return new ByteArrayContent(buffer.GetBuffer(), 0, (int)buffer.Length);
	}

	private static HttpRequestMessage CreateRequestMessage(IOwinRequest owinRequest, HttpContent requestContent)
	{
		HttpRequestMessage httpRequestMessage = new HttpRequestMessage(new HttpMethod(owinRequest.Method), owinRequest.Uri);
		try
		{
			httpRequestMessage.Content = requestContent;
			foreach (KeyValuePair<string, string[]> item in (IEnumerable<KeyValuePair<string, string[]>>)owinRequest.Headers)
			{
				if (!httpRequestMessage.Headers.TryAddWithoutValidation(item.Key, item.Value))
				{
					requestContent.Headers.TryAddWithoutValidation(item.Key, item.Value);
				}
			}
			return httpRequestMessage;
		}
		catch
		{
			httpRequestMessage.Dispose();
			throw;
		}
	}

	private static void MapRequestProperties(HttpRequestMessage request, IOwinContext context)
	{
		request.SetOwinContext(context);
		HttpRequestContext val = (HttpRequestContext)(object)new OwinHttpRequestContext(context, request);
		HttpRequestMessageExtensions.SetRequestContext(request, val);
	}

	private static void SetPrincipal(IPrincipal user)
	{
		if (user != null)
		{
			Thread.CurrentPrincipal = user;
		}
	}

	private static bool IsSoftNotFound(HttpRequestMessage request, HttpResponseMessage response)
	{
		if (response.StatusCode == HttpStatusCode.NotFound && request.Properties.TryGetValue<bool>(HttpPropertyKeys.NoRouteMatched, out var value) && value)
		{
			return true;
		}
		return false;
	}

	private async Task<HttpResponseMessage> BufferResponseContentAsync(HttpRequestMessage request, HttpResponseMessage response, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		ExceptionDispatchInfo exceptionInfo;
		try
		{
			await response.Content.LoadIntoBufferAsync();
			return response;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception source)
		{
			exceptionInfo = ExceptionDispatchInfo.Capture(source);
		}
		ExceptionContext exceptionContext = new ExceptionContext(exceptionInfo.SourceException, OwinExceptionCatchBlocks.HttpMessageHandlerAdapterBufferContent, request, response);
		await ExceptionLoggerExtensions.LogAsync(_exceptionLogger, exceptionContext, cancellationToken);
		HttpResponseMessage errorResponse = await ExceptionHandlerExtensions.HandleAsync(_exceptionHandler, exceptionContext, cancellationToken);
		response.Dispose();
		if (errorResponse == null)
		{
			exceptionInfo.Throw();
			return null;
		}
		response = errorResponse;
		cancellationToken.ThrowIfCancellationRequested();
		Exception errorException;
		try
		{
			await response.Content.LoadIntoBufferAsync();
			return response;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			errorException = ex3;
		}
		ExceptionContext errorExceptionContext = new ExceptionContext(errorException, OwinExceptionCatchBlocks.HttpMessageHandlerAdapterBufferError, request, response);
		await ExceptionLoggerExtensions.LogAsync(_exceptionLogger, errorExceptionContext, cancellationToken);
		response.Dispose();
		return HttpRequestMessageExtensions.CreateResponse(request, HttpStatusCode.InternalServerError);
	}

	private Task<bool> PrepareHeadersAsync(HttpRequestMessage request, HttpResponseMessage response, IOwinResponse owinResponse, CancellationToken cancellationToken)
	{
		HttpResponseHeaders headers = response.Headers;
		HttpContent content = response.Content;
		bool flag = headers.TransferEncodingChunked == true;
		HttpHeaderValueCollection<TransferCodingHeaderValue> transferEncoding = headers.TransferEncoding;
		if (content != null)
		{
			HttpContentHeaders headers2 = content.Headers;
			if (!flag)
			{
				return ComputeContentLengthAsync(request, response, owinResponse, cancellationToken);
			}
			headers2.ContentLength = null;
		}
		if (flag && transferEncoding.Count == 1)
		{
			transferEncoding.Clear();
		}
		return Task.FromResult(result: true);
	}

	private Task<bool> ComputeContentLengthAsync(HttpRequestMessage request, HttpResponseMessage response, IOwinResponse owinResponse, CancellationToken cancellationToken)
	{
		_ = response.Headers;
		HttpContent content = response.Content;
		HttpContentHeaders headers = content.Headers;
		Exception exception;
		try
		{
			_ = headers.ContentLength;
			return Task.FromResult(result: true);
		}
		catch (Exception ex)
		{
			exception = ex;
		}
		return HandleTryComputeLengthExceptionAsync(exception, request, response, owinResponse, cancellationToken);
	}

	private async Task<bool> HandleTryComputeLengthExceptionAsync(Exception exception, HttpRequestMessage request, HttpResponseMessage response, IOwinResponse owinResponse, CancellationToken cancellationToken)
	{
		ExceptionContext exceptionContext = new ExceptionContext(exception, OwinExceptionCatchBlocks.HttpMessageHandlerAdapterComputeContentLength, request, response);
		await ExceptionLoggerExtensions.LogAsync(_exceptionLogger, exceptionContext, cancellationToken);
		owinResponse.StatusCode = 500;
		SetHeadersForEmptyResponse((IDictionary<string, string[]>)owinResponse.Headers);
		return false;
	}

	private Task SendResponseMessageAsync(HttpRequestMessage request, HttpResponseMessage response, IOwinResponse owinResponse, CancellationToken cancellationToken)
	{
		owinResponse.StatusCode = (int)response.StatusCode;
		owinResponse.ReasonPhrase = response.ReasonPhrase;
		IDictionary<string, string[]> headers = (IDictionary<string, string[]>)owinResponse.Headers;
		foreach (KeyValuePair<string, IEnumerable<string>> header in response.Headers)
		{
			headers[header.Key] = header.Value.AsArray();
		}
		HttpContent content = response.Content;
		if (content == null)
		{
			SetHeadersForEmptyResponse(headers);
			return TaskHelpers.Completed();
		}
		foreach (KeyValuePair<string, IEnumerable<string>> header2 in content.Headers)
		{
			headers[header2.Key] = header2.Value.AsArray();
		}
		return SendResponseContentAsync(request, response, owinResponse, cancellationToken);
	}

	private static void SetHeadersForEmptyResponse(IDictionary<string, string[]> headers)
	{
		headers["Content-Length"] = new string[1] { "0" };
	}

	private async Task SendResponseContentAsync(HttpRequestMessage request, HttpResponseMessage response, IOwinResponse owinResponse, CancellationToken cancellationToken)
	{
		cancellationToken.ThrowIfCancellationRequested();
		Exception exception;
		try
		{
			await response.Content.CopyToAsync(owinResponse.Body);
			return;
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			exception = ex2;
		}
		ExceptionContext exceptionContext = new ExceptionContext(exception, OwinExceptionCatchBlocks.HttpMessageHandlerAdapterStreamContent, request, response);
		await ExceptionLoggerExtensions.LogAsync(_exceptionLogger, exceptionContext, cancellationToken);
		await AbortResponseAsync();
	}

	private static Task AbortResponseAsync()
	{
		return TaskHelpers.Canceled();
	}

	private static HttpMessageHandlerOptions CreateOptions(HttpMessageHandler messageHandler, IHostBufferPolicySelector bufferPolicySelector)
	{
		if (messageHandler == null)
		{
			throw new ArgumentNullException("messageHandler");
		}
		if (bufferPolicySelector == null)
		{
			throw new ArgumentNullException("bufferPolicySelector");
		}
		HttpMessageHandlerOptions httpMessageHandlerOptions = new HttpMessageHandlerOptions();
		httpMessageHandlerOptions.MessageHandler = messageHandler;
		httpMessageHandlerOptions.BufferPolicySelector = bufferPolicySelector;
		httpMessageHandlerOptions.ExceptionLogger = (IExceptionLogger)(object)new EmptyExceptionLogger();
		httpMessageHandlerOptions.ExceptionHandler = (IExceptionHandler)(object)new DefaultExceptionHandler();
		httpMessageHandlerOptions.AppDisposing = CancellationToken.None;
		return httpMessageHandlerOptions;
	}

	protected virtual void Dispose(bool disposing)
	{
		if (disposing)
		{
			OnAppDisposing();
		}
	}

	public void Dispose()
	{
		Dispose(disposing: true);
		GC.SuppressFinalize(this);
	}

	private void OnAppDisposing()
	{
		if (!_disposed)
		{
			_messageInvoker.Dispose();
			_disposed = true;
		}
	}
}
