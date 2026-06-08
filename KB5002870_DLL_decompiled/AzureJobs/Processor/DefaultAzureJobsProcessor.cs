using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Threading.Tasks;
using AzureJobs.Batching;
using AzureJobs.Configuration;
using AzureJobs.Logging;
using AzureJobs.Messaging;
using AzureJobs.RemoteFunctions;
using AzureJobs.Results;
using AzureJobs.Utilities;

namespace AzureJobs.Processor;

public class DefaultAzureJobsProcessor : IAzureJobsProcessor
{
	public delegate void BatchPreProcess(BatchOperation batch);

	private const int c_defaultRetryVisibilityDisplaySeconds = 60;

	private readonly IMessageProvider m_poolProvider;

	private readonly IMessageProvider m_poisonPoolProvider;

	private readonly int m_maxRetrievalAttempts;

	private readonly TimeSpan m_leaseInterval;

	private readonly BatchPreProcess m_batchPreProcessDelegate;

	private readonly TimeSpan? m_retryVisibilityDisplay;

	public DefaultAzureJobsProcessor(IEnumerable<IMessageProvider> providers, IEnumerable<IMessageProvider> poisonProviders, int maximumRetrievalAttempts, TimeSpan leaseInterval, BatchPreProcess batchPreProcessDelegate, TimeSpan? retryVisibilityDisplay = null)
		: this(new MessageProviderPool(providers), new MessageProviderPool(poisonProviders), maximumRetrievalAttempts, leaseInterval, batchPreProcessDelegate, retryVisibilityDisplay)
	{
	}

	public DefaultAzureJobsProcessor(IMessageProvider provider, IMessageProvider poisonProviders, int maximumRetrievalAttempts, TimeSpan leaseInterval, BatchPreProcess batchPreProcessDelegate, TimeSpan? retryVisibilityDisplay = null)
	{
		m_poolProvider = provider;
		m_poisonPoolProvider = poisonProviders;
		m_maxRetrievalAttempts = maximumRetrievalAttempts;
		m_batchPreProcessDelegate = batchPreProcessDelegate;
		m_leaseInterval = leaseInterval;
		m_retryVisibilityDisplay = retryVisibilityDisplay ?? new TimeSpan?(TimeSpan.FromSeconds(60.0));
	}

	public DefaultAzureJobsProcessor(IEnumerable<IMessageProvider> providers, IEnumerable<IMessageProvider> poisonProviders, int maximumRetrievalAttempts, TimeSpan leaseInterval, BatchPreProcess batchPreProcessDelegate)
		: this(providers, poisonProviders, maximumRetrievalAttempts, leaseInterval, batchPreProcessDelegate, TimeSpan.FromSeconds(60.0))
	{
	}

	public async Task<BatchOperationResult> ProcessMessageAsync(AzureJobsRequestInfo requestInfo)
	{
		AbstractMessage message = null;
		SerializationException exception;
		try
		{
			message = await m_poolProvider.LeaseMessageAsync(requestInfo, m_leaseInterval);
			if (message == null)
			{
				return null;
			}
			if (message.RetrievalCount > m_maxRetrievalAttempts)
			{
				AzureJobsLog.LogWarning("[Inoperable Message Detected] Adding to poison provider pool. [TimesDequeued={0}] [MaximumAllowed={1}] {2}", message.RetrievalCount, m_maxRetrievalAttempts, requestInfo);
				message.AttributionId = requestInfo.RequestId.ToString();
				await m_poisonPoolProvider.AddMessageAsync(message, requestInfo, null);
				await m_poolProvider.DeleteMessageAsync(message, requestInfo);
				return new BatchOperationResult(string.Empty, 0, TimeSpan.Zero, 0, new RemoteFunctionResult[0], new RemoteFunction[0]);
			}
			BatchOperation batch = SerializationUtils.Serializer.DeserializeJSON<BatchOperation>(message.Content);
			if (m_batchPreProcessDelegate != null)
			{
				m_batchPreProcessDelegate(batch);
			}
			BatchOperationResult result = await batch.ExecuteBatchAsync(requestInfo);
			IEnumerable<RemoteFunction> failedFunctions = result.FailedFunctions;
			if (failedFunctions != null && failedFunctions.Any())
			{
				BatchOperation retryCandidates = new BatchOperation(batch.JobId, batch.BatchId, failedFunctions, batch.Configuration);
				string serializedRetryBatch = SerializationUtils.Serializer.SerializeToString(retryCandidates);
				AbstractMessage retryMessage = new DefaultMessage(serializedRetryBatch)
				{
					RetrievalCount = message.RetrievalCount
				};
				await m_poolProvider.AddMessageAsync(retryMessage, requestInfo, m_retryVisibilityDisplay);
			}
			await m_poolProvider.DeleteMessageAsync(message, requestInfo);
			return result;
		}
		catch (Exception ex)
		{
			exception = ex as SerializationException;
		}
		if (exception != null)
		{
			AzureJobsLog.LogWarning("[Poison Message Detected] Adding malformed entry to poison provider pool. [Message={0}] {1}", exception.Data["FailedContent"], requestInfo);
			AbstractMessage poisonMessage = new DefaultMessage(exception.Data["FailedContent"].ToString())
			{
				MessageId = ((message != null) ? message.MessageId : Guid.NewGuid().ToString()),
				AttributionId = requestInfo.RequestId.ToString()
			};
			await m_poisonPoolProvider.AddMessageAsync(poisonMessage, requestInfo, null).ConfigureAwait(continueOnCapturedContext: false);
			await m_poolProvider.DeleteMessageAsync(message, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
		}
		return null;
	}

	public async Task<bool> AddFunctionsAsync(string jobId, IEnumerable<RemoteFunction> functions, BatchConfiguration config, AzureJobsRequestInfo requestInfo)
	{
		IEnumerable<BatchOperation> batches = Utils.GetBatches(jobId, functions.ToList(), config);
		bool isSuccess = true;
		foreach (BatchOperation batch in batches)
		{
			try
			{
				AbstractMessage message = new DefaultMessage(SerializationUtils.Serializer.SerializeToString(batch))
				{
					MessageId = Guid.NewGuid().ToString(),
					AttributionId = requestInfo.RequestId.ToString(),
					RetrievalCount = 0
				};
				isSuccess = await m_poolProvider.AddMessageAsync(message, requestInfo, requestInfo.InitialVisibilityDelay);
			}
			catch (Exception)
			{
				isSuccess = false;
			}
		}
		return isSuccess;
	}
}
