using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore.AllMetrics;
using Cobalt;

namespace AbsBlobStore;

internal abstract class BlobContainer
{
	internal const string SoftDeleteKey = "SoftDeleted";

	internal const string PartitionInfoBlob = "7aec5821-07bc-4c81-9409-1d2710981c9d";

	internal const string DateTimeFormat = "yyyy-MM-ddTHH:mm:ssZ";

	internal const string IncrementalDeletedDateKey = "IncrementalDeletedDate";

	internal const string IncrementalDeletedRequestIdKey = "IncrementalDeletedRequestId";

	internal const string SPODeletedBlobConsumedAlertId = "SPODeletedBlobConsumed";

	public readonly int ContainerIndex;

	protected readonly ContainerGroupMemberType _containerType;

	internal abstract string ContainerAccountName { get; }

	internal abstract string ContainerName { get; }

	internal string Locator => Utils.GetLocatorString(ContainerAccountName, ContainerName);

	internal BlobContainer(int containerIndex, ContainerGroupMemberType containerType)
	{
		ContainerIndex = containerIndex;
		_containerType = containerType;
	}

	internal async Task<Stream> GetBlobAsync(AbsInfo absInfo, Stream data, BlobOperationResult result, RequestInfo requestInfo, int millisecondsDelay, BlobOperationContext context)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			await context.OnPreExecute(millisecondsDelay, result).ConfigureAwait(continueOnCapturedContext: false);
			HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
			if (result.PreExecuteErrorCode != ErrorCodes.Nil)
			{
				result.ErrorCode = result.PreExecuteErrorCode;
				return data;
			}
			HostRequestMetrics metrics = requestInfo.HostRequestMetrics;
			Interlocked.Increment(ref metrics.GetBlobsCount);
			using (HostRequestMetricsExtensions.GetTimeCounter(extendedInfo: GetExtendedInfo(absInfo), hostRequestMetrics: metrics, requestId: requestInfo.HostRequestId, type: MetricsType.GetBlobsExecution))
			{
				if (data == null && !requestInfo.RequestConditions.GetReadBlobInfoOnly)
				{
					data = HostServices.Singleton.AllocateTemporaryStream(0);
				}
				AbsExecutionTimeCounter.GetReportOnceTimer(requestInfo.HostRequestId, MetricsType.GetBlobsFirstByteTime)?.ReportTimerOnce();
				await GetBlobImplAsync(absInfo, data, result, requestInfo, context.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				if (result.ErrorCode == ErrorCodes.OperationCancelled)
				{
					Interlocked.Increment(ref metrics.TotalCancelledReadCount);
				}
				if (result.ChainedErrorCode == ErrorCodes.ReadAlreadyDeletedBlob)
				{
					Interlocked.Increment(ref metrics.GetDeletedBlobsCount);
				}
				if (result.ChainedErrorCode == ErrorCodes.ReadIncrementallyDeletedBlob)
				{
					Interlocked.Increment(ref metrics.IncrementalDeletedBlobsReadCount);
				}
				context.OnPostExecute(result);
				if (result.ErrorCode != ErrorCodes.Nil)
				{
					return data;
				}
				Interlocked.Increment(ref metrics.GetBlobsSuccessCount);
				if (requestInfo.RequestConditions.GetReadBlobInfoOnly)
				{
					return null;
				}
				Interlocked.Add(ref metrics.GetBlobsBytesSuccess, data.Length);
				MetricCollector.NumericAdd("AbsBlobStore.GetBlobsBytesSuccess", data.Length);
				Utils.ResetStream(data);
			}
		}
		return data;
	}

	internal abstract Task<ContainerLatencyResult> Probe(Guid requestId);

	internal async Task WriteBlobAsync(AbsInfo absInfo, Stream encryptedData, BlobOperationResult result, RequestInfo requestInfo, int millisecondsDelay, BlobWriteOperationContext context)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (result.ErrorCode != ErrorCodes.Nil && result.ErrorCode != ErrorCodes.OperationPending)
			{
				return;
			}
			await context.OnPreExecute(0, result).ConfigureAwait(continueOnCapturedContext: false);
			if (result.PreExecuteErrorCode != ErrorCodes.Nil)
			{
				result.ErrorCode = result.PreExecuteErrorCode;
				return;
			}
			HostRequestMetrics metrics = requestInfo.HostRequestMetrics;
			Interlocked.Increment(ref metrics.WriteBlobsCount);
			string metricCounterId = GetExtendedInfo(absInfo);
			using (metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.WriteBlobsExecution, metricCounterId))
			{
				AbsExecutionTimeCounter farWriteExecutionCounter = null;
				if (_containerType == ContainerGroupMemberType.FarContainer)
				{
					farWriteExecutionCounter = metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.WriteFarBlobsExecutionTime, metricCounterId);
				}
				try
				{
					if (absInfo.ContentMD5 == null)
					{
						absInfo.ContentMD5 = AbsCrypto.GetMD5Hash(encryptedData);
					}
					Utils.ResetStream(encryptedData);
					AbsExecutionTimeCounter.GetReportOnceTimer(requestInfo.HostRequestId, MetricsType.WriteBlobsFirstByteTime)?.ReportTimerOnce();
					await WriteBlobImplAsync(absInfo, encryptedData, result, requestInfo, context.CancellationToken).ConfigureAwait(continueOnCapturedContext: false);
					context.OnPostExecute(result);
					if (result.ErrorCode == ErrorCodes.Nil)
					{
						Interlocked.Increment(ref metrics.WriteBlobsSuccessCount);
						Interlocked.Add(ref metrics.WriteBlobsBytesSuccess, encryptedData.Length);
						MetricCollector.NumericAdd("AbsBlobStore.WriteBlobsBytesSuccess", encryptedData.Length);
					}
				}
				finally
				{
					farWriteExecutionCounter?.Dispose();
				}
			}
		}
	}

	internal async Task DeleteBlobAsync(AbsInfo absInfo, BlobOperationResult result, RequestInfo requestInfo, DateTime timeStamp)
	{
		HostRequestMetrics metrics = requestInfo.HostRequestMetrics;
		Interlocked.Increment(ref metrics.DeleteBlobsCount);
		await DeleteBlobImplAsync(absInfo, result, requestInfo, timeStamp).ConfigureAwait(continueOnCapturedContext: false);
		if (result.ErrorCode == ErrorCodes.Nil)
		{
			Interlocked.Increment(ref metrics.DeleteBlobsSuccessCount);
		}
	}

	internal async Task DeletePartitionAsync(string partitionKey, DeletePartitionResult result, RequestInfo requestInfo, DateTime timeStamp)
	{
		await DeletePartitionImplAsync(partitionKey, result, requestInfo, timeStamp).ConfigureAwait(continueOnCapturedContext: false);
	}

	protected abstract Task GetBlobImplAsync(AbsInfo absInfo, Stream data, BlobOperationResult result, RequestInfo requestInfo, CancellationToken cancellationToken);

	protected abstract Task WriteBlobImplAsync(AbsInfo absInfo, Stream data, BlobOperationResult result, RequestInfo requestInfo, CancellationToken cancellationToken);

	protected abstract Task DeleteBlobImplAsync(AbsInfo absInfo, BlobOperationResult result, RequestInfo requestInfo, DateTime timeStamp);

	protected abstract Task DeletePartitionImplAsync(string partitionKey, DeletePartitionResult result, RequestInfo requestInfo, DateTime timeStamp);

	public static string CreateDeleteInfo(Guid hostRequestId, DateTime timeStamp, DeleteVerificationLevel verificationLevel)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0},{1},{2}", new object[3]
		{
			hostRequestId,
			timeStamp.ToString("yyyy-MM-ddTHH:mm:ssZ"),
			verificationLevel
		});
	}

	public string GetExtendedInfo(AbsInfo absInfo)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0},{1}", new object[2] { absInfo.ExtendedInfoForLog, _containerType });
	}

	public Uri GetReadSasUri()
	{
		DateTime ExpirationDate = DateTime.MaxValue;
		return GetReadSasUri(ref ExpirationDate);
	}

	public virtual Uri GetReadSasUri(ref DateTime ExpirationDate)
	{
		throw new NotImplementedException("GetReadSasUri is not implemented in this blob container");
	}

	public virtual Uri GetWriteSasUri()
	{
		throw new NotImplementedException("GetWriteSasUri is not implemented in this blob container");
	}

	internal abstract Task UnmarkIncrementallyDeletedAsync(AbsBlobInfo blobInfo, RequestInfo requestInfo);

	internal abstract Task MarkIncrementallyDeletedAsync(AbsBlobInfo blobInfo, RequestInfo requestInfo);
}
