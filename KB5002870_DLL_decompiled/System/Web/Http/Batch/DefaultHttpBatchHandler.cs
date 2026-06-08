using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http.Properties;

namespace System.Web.Http.Batch;

public class DefaultHttpBatchHandler : HttpBatchHandler
{
	private const string MultiPartContentSubtype = "mixed";

	private const string MultiPartMixed = "multipart/mixed";

	private BatchExecutionOrder _executionOrder;

	public BatchExecutionOrder ExecutionOrder
	{
		get
		{
			return _executionOrder;
		}
		set
		{
			if (!Enum.IsDefined(typeof(BatchExecutionOrder), value))
			{
				throw new InvalidEnumArgumentException("value", (int)value, typeof(BatchExecutionOrder));
			}
			_executionOrder = value;
		}
	}

	public IList<string> SupportedContentTypes { get; private set; }

	public DefaultHttpBatchHandler(HttpServer httpServer)
		: base(httpServer)
	{
		ExecutionOrder = BatchExecutionOrder.Sequential;
		SupportedContentTypes = new List<string> { "multipart/mixed" };
	}

	public virtual Task<HttpResponseMessage> CreateResponseMessageAsync(IList<HttpResponseMessage> responses, HttpRequestMessage request, CancellationToken cancellationToken)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected O, but got Unknown
		if (responses == null)
		{
			throw Error.ArgumentNull("responses");
		}
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		MultipartContent multipartContent = new MultipartContent("mixed");
		foreach (HttpResponseMessage response in responses)
		{
			multipartContent.Add((HttpContent)new HttpMessageContent(response));
		}
		HttpResponseMessage httpResponseMessage = HttpRequestMessageExtensions.CreateResponse(request);
		httpResponseMessage.Content = multipartContent;
		return Task.FromResult(httpResponseMessage);
	}

	public override async Task<HttpResponseMessage> ProcessBatchAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		ValidateRequest(request);
		IList<HttpRequestMessage> subRequests = await ParseBatchRequestsAsync(request, cancellationToken);
		try
		{
			return await CreateResponseMessageAsync(await ExecuteRequestMessagesAsync(subRequests, cancellationToken), request, cancellationToken);
		}
		finally
		{
			foreach (HttpRequestMessage item in subRequests)
			{
				request.RegisterForDispose(item.GetResourcesForDisposal());
				request.RegisterForDispose(item);
			}
		}
	}

	public virtual async Task<IList<HttpResponseMessage>> ExecuteRequestMessagesAsync(IEnumerable<HttpRequestMessage> requests, CancellationToken cancellationToken)
	{
		if (requests == null)
		{
			throw Error.ArgumentNull("requests");
		}
		List<HttpResponseMessage> responses = new List<HttpResponseMessage>();
		try
		{
			switch (ExecutionOrder)
			{
			case BatchExecutionOrder.Sequential:
				foreach (HttpRequestMessage request in requests)
				{
					responses.Add(await base.Invoker.SendAsync(request, cancellationToken));
				}
				break;
			case BatchExecutionOrder.NonSequential:
				responses.AddRange(await Task.WhenAll(requests.Select((HttpRequestMessage request2) => base.Invoker.SendAsync(request2, cancellationToken))));
				break;
			}
		}
		catch
		{
			foreach (HttpResponseMessage item in responses)
			{
				item?.Dispose();
			}
			throw;
		}
		return responses;
	}

	public virtual async Task<IList<HttpRequestMessage>> ParseBatchRequestsAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		List<HttpRequestMessage> requests = new List<HttpRequestMessage>();
		cancellationToken.ThrowIfCancellationRequested();
		foreach (HttpContent httpContent in ((MultipartStreamProvider)(await HttpContentMultipartExtensions.ReadAsMultipartAsync(request.Content))).Contents)
		{
			cancellationToken.ThrowIfCancellationRequested();
			HttpRequestMessage innerRequest = await HttpContentMessageExtensions.ReadAsHttpRequestMessageAsync(httpContent);
			innerRequest.CopyBatchRequestProperties(request);
			requests.Add(innerRequest);
		}
		return requests;
	}

	public virtual void ValidateRequest(HttpRequestMessage request)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		if (request.Content == null)
		{
			throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BatchRequestMissingContent));
		}
		MediaTypeHeaderValue contentType = request.Content.Headers.ContentType;
		if (contentType == null)
		{
			throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.BadRequest, SRResources.BatchContentTypeMissing));
		}
		if (!SupportedContentTypes.Contains(contentType.MediaType, StringComparer.OrdinalIgnoreCase))
		{
			throw new HttpResponseException(request.CreateErrorResponse(HttpStatusCode.BadRequest, Error.Format(SRResources.BatchMediaTypeNotSupported, contentType.MediaType)));
		}
	}
}
