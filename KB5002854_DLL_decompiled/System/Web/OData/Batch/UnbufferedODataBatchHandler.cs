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

public class UnbufferedODataBatchHandler : ODataBatchHandler
{
	public UnbufferedODataBatchHandler(HttpServer httpServer)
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
		IServiceProvider requestContainer = request.CreateRequestContainer(base.ODataRouteName);
		ServiceProviderServiceExtensions.GetRequiredService<ODataMessageReaderSettings>(requestContainer).BaseUri = GetBaseUri(request);
		ODataMessageReader reader = await request.Content.GetODataMessageReaderAsync(requestContainer, cancellationToken);
		HttpRequestMessageExtensions.RegisterForDispose(request, (IDisposable)reader);
		ODataBatchReader batchReader = reader.CreateODataBatchReader();
		List<ODataBatchResponseItem> responses = new List<ODataBatchResponseItem>();
		Guid batchId = Guid.NewGuid();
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
			while (batchReader.Read())
			{
				ODataBatchResponseItem responseItem = null;
				if ((int)batchReader.State == 2)
				{
					responseItem = await ExecuteChangeSetAsync(batchReader, batchId, request, cancellationToken);
				}
				else if ((int)batchReader.State == 1)
				{
					responseItem = await ExecuteOperationAsync(batchReader, batchId, request, cancellationToken);
				}
				if (responseItem != null)
				{
					responses.Add(responseItem);
					if (!responseItem.IsResponseSuccessful() && !base.ContinueOnError)
					{
						break;
					}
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
		return await CreateResponseMessageAsync(responses, request, cancellationToken);
	}

	public virtual async Task<ODataBatchResponseItem> ExecuteOperationAsync(ODataBatchReader batchReader, Guid batchId, HttpRequestMessage originalRequest, CancellationToken cancellationToken)
	{
		if (batchReader == null)
		{
			throw Error.ArgumentNull("batchReader");
		}
		if (originalRequest == null)
		{
			throw Error.ArgumentNull("originalRequest");
		}
		cancellationToken.ThrowIfCancellationRequested();
		HttpRequestMessage operationRequest = await batchReader.ReadOperationRequestAsync(batchId, bufferContentStream: false);
		BatchHttpRequestMessageExtensions.CopyBatchRequestProperties(operationRequest, originalRequest);
		operationRequest.DeleteRequestContainer(dispose: false);
		OperationRequestItem operation = new OperationRequestItem(operationRequest);
		try
		{
			return await operation.SendRequestAsync(((HttpBatchHandler)this).Invoker, cancellationToken);
		}
		finally
		{
			HttpRequestMessageExtensions.RegisterForDispose(originalRequest, operation.GetResourcesForDisposal());
			HttpRequestMessageExtensions.RegisterForDispose(originalRequest, (IDisposable)operation);
		}
	}

	public virtual async Task<ODataBatchResponseItem> ExecuteChangeSetAsync(ODataBatchReader batchReader, Guid batchId, HttpRequestMessage originalRequest, CancellationToken cancellationToken)
	{
		if (batchReader == null)
		{
			throw Error.ArgumentNull("batchReader");
		}
		if (originalRequest == null)
		{
			throw Error.ArgumentNull("originalRequest");
		}
		Guid changeSetId = Guid.NewGuid();
		List<HttpResponseMessage> changeSetResponse = new List<HttpResponseMessage>();
		Dictionary<string, string> contentIdToLocationMapping = new Dictionary<string, string>();
		try
		{
			while (batchReader.Read() && (int)batchReader.State != 3)
			{
				if ((int)batchReader.State != 1)
				{
					continue;
				}
				HttpRequestMessage changeSetOperationRequest = await batchReader.ReadChangeSetOperationRequestAsync(batchId, changeSetId, bufferContentStream: false);
				BatchHttpRequestMessageExtensions.CopyBatchRequestProperties(changeSetOperationRequest, originalRequest);
				changeSetOperationRequest.DeleteRequestContainer(dispose: false);
				try
				{
					HttpResponseMessage response = await ODataBatchRequestItem.SendMessageAsync(((HttpBatchHandler)this).Invoker, changeSetOperationRequest, cancellationToken, contentIdToLocationMapping);
					if (response.IsSuccessStatusCode)
					{
						changeSetResponse.Add(response);
						continue;
					}
					ChangeSetRequestItem.DisposeResponses(changeSetResponse);
					changeSetResponse.Clear();
					changeSetResponse.Add(response);
					return new ChangeSetResponseItem(changeSetResponse);
				}
				finally
				{
					HttpRequestMessageExtensions.RegisterForDispose(originalRequest, HttpRequestMessageExtensions.GetResourcesForDisposal(changeSetOperationRequest));
					HttpRequestMessageExtensions.RegisterForDispose(originalRequest, (IDisposable)changeSetOperationRequest);
				}
			}
		}
		catch
		{
			ChangeSetRequestItem.DisposeResponses(changeSetResponse);
			throw;
		}
		return new ChangeSetResponseItem(changeSetResponse);
	}
}
