using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Http;
using System.Web.Http.Batch;
using System.Web.OData.Extensions;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OData;

namespace System.Web.OData.Batch;

public class DefaultODataBatchHandler : ODataBatchHandler
{
	public DefaultODataBatchHandler(HttpServer httpServer)
		: base(httpServer)
	{
	}

	public override async Task<HttpResponseMessage> ProcessBatchAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		ValidateRequest(request);
		IList<ODataBatchRequestItem> subRequests = await ParseBatchRequestsAsync(request, cancellationToken);
		string preferHeader = RequestPreferenceHelpers.GetRequestPreferHeader(request);
		if ((preferHeader != null && preferHeader.Contains("odata.continue-on-error")) || !HttpRequestMessageExtensions.GetConfiguration(request).HasEnabledContinueOnErrorHeader())
		{
			base.ContinueOnError = true;
		}
		else
		{
			base.ContinueOnError = false;
		}
		try
		{
			return await CreateResponseMessageAsync(await ExecuteRequestMessagesAsync(subRequests, cancellationToken), request, cancellationToken);
		}
		finally
		{
			foreach (ODataBatchRequestItem item in subRequests)
			{
				HttpRequestMessageExtensions.RegisterForDispose(request, item.GetResourcesForDisposal());
				HttpRequestMessageExtensions.RegisterForDispose(request, (IDisposable)item);
			}
		}
	}

	public virtual async Task<IList<ODataBatchResponseItem>> ExecuteRequestMessagesAsync(IEnumerable<ODataBatchRequestItem> requests, CancellationToken cancellationToken)
	{
		if (requests == null)
		{
			throw Error.ArgumentNull("requests");
		}
		IList<ODataBatchResponseItem> responses = new List<ODataBatchResponseItem>();
		try
		{
			foreach (ODataBatchRequestItem request in requests)
			{
				ODataBatchResponseItem responseItem = await request.SendRequestAsync(((HttpBatchHandler)this).Invoker, cancellationToken);
				responses.Add(responseItem);
				if (responseItem != null && !responseItem.IsResponseSuccessful() && !base.ContinueOnError)
				{
					break;
				}
			}
		}
		catch
		{
			foreach (ODataBatchResponseItem item in responses)
			{
				item?.Dispose();
			}
			throw;
		}
		return responses;
	}

	public virtual async Task<IList<ODataBatchRequestItem>> ParseBatchRequestsAsync(HttpRequestMessage request, CancellationToken cancellationToken)
	{
		if (request == null)
		{
			throw Error.ArgumentNull("request");
		}
		IServiceProvider requestContainer = request.CreateRequestContainer(base.ODataRouteName);
		ServiceProviderServiceExtensions.GetRequiredService<ODataMessageReaderSettings>(requestContainer).BaseUri = GetBaseUri(request);
		ODataMessageReader reader = await request.Content.GetODataMessageReaderAsync(requestContainer, cancellationToken);
		HttpRequestMessageExtensions.RegisterForDispose(request, (IDisposable)reader);
		List<ODataBatchRequestItem> requests = new List<ODataBatchRequestItem>();
		ODataBatchReader batchReader = reader.CreateODataBatchReader();
		Guid batchId = Guid.NewGuid();
		while (batchReader.Read())
		{
			if ((int)batchReader.State == 2)
			{
				IList<HttpRequestMessage> changeSetRequests = await batchReader.ReadChangeSetRequestAsync(batchId, cancellationToken);
				foreach (HttpRequestMessage item in changeSetRequests)
				{
					BatchHttpRequestMessageExtensions.CopyBatchRequestProperties(item, request);
					item.DeleteRequestContainer(dispose: false);
				}
				requests.Add(new ChangeSetRequestItem(changeSetRequests));
			}
			else if ((int)batchReader.State == 1)
			{
				HttpRequestMessage operationRequest = await batchReader.ReadOperationRequestAsync(batchId, bufferContentStream: true, cancellationToken);
				BatchHttpRequestMessageExtensions.CopyBatchRequestProperties(operationRequest, request);
				operationRequest.DeleteRequestContainer(dispose: false);
				requests.Add(new OperationRequestItem(operationRequest));
			}
		}
		return requests;
	}
}
