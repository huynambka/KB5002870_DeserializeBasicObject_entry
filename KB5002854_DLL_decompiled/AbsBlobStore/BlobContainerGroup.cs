using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore.AllMetrics;
using Cobalt;

namespace AbsBlobStore;

internal class BlobContainerGroup
{
	private string _locatorId;

	private IList<BlobContainer> _containers;

	private static readonly Guid SelectiveConsistencyCheckSwitch = new Guid("6d44579d-22d3-49d5-8559-d6ca1ad2e71f");

	internal int ContainerIndex => NearContainer.ContainerIndex;

	public string LocatorId
	{
		get
		{
			if (_locatorId == null)
			{
				List<string> list = new List<string>();
				list.Add(NearContainer.Locator);
				list.Add(FarContainer.Locator);
				list.Sort(StringComparer.OrdinalIgnoreCase);
				list.Add(AbsInfo.GetAccountIndexLocator(ContainerIndex));
				_locatorId = string.Join(";", list);
			}
			return _locatorId;
		}
	}

	internal IList<BlobContainer> Containers => _containers ?? (_containers = new List<BlobContainer> { NearContainer, FarContainer });

	public BlobContainer NearContainer { get; private set; }

	public BlobContainer FarContainer { get; private set; }

	internal IBlobConsistencyCheck WriteConsistencyChecker { get; set; }

	public BlobContainerGroup(BlobContainer nearContainer, BlobContainer farContainer)
	{
		if (nearContainer.ContainerIndex != farContainer.ContainerIndex)
		{
			throw new ErrorException(ErrorCodes.MismatchContainerIndexInGroup);
		}
		NearContainer = nearContainer;
		FarContainer = farContainer;
		WriteConsistencyChecker = new BlobConsistencyCheck();
	}

	internal bool WriteToBlobCache(AbsInfo absInfo, long contentLength, RequestInfo requestInfo)
	{
		using (AbsBlobsCacheTimer absBlobsCacheTimer = requestInfo.HostRequestMetrics.GetTimeCounterForBlobCache(requestInfo.HostRequestId, MetricsType.BlobsCacheMetrics))
		{
			absBlobsCacheTimer.AbsId = absInfo.AbsId;
			absBlobsCacheTimer.SizeInBytes = contentLength;
			absBlobsCacheTimer.CacheHit = false;
			if (requestInfo.RequestConditions.UseBlobCache)
			{
				return HostServices.Singleton.TryPutAbsBlobCache(absInfo.AbsId, contentLength);
			}
		}
		return false;
	}

	public async Task ValidateBlobAsync(AbsInfo absInfo, BlobOperationResult result, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			using BlobValidateOperationContext context = new BlobValidateOperationContext(requestInfo, result);
			BlobOperationResult nearResult = new BlobOperationResult();
			Task<Stream> nearTask = NearContainer.GetBlobAsync(absInfo, null, nearResult, requestInfo, 0, context);
			BlobOperationResult farResult = new BlobOperationResult();
			Task<Stream> farTask = FarContainer.GetBlobAsync(absInfo, null, farResult, requestInfo, 0, context);
			await Task.WhenAll<Stream>(nearTask, farTask).ConfigureAwait(continueOnCapturedContext: false);
			HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
			if (nearResult.ErrorCode == ErrorCodes.Nil && farResult.ErrorCode == ErrorCodes.Nil)
			{
				if (nearResult.ContentMD5 == farResult.ContentMD5)
				{
					result.ErrorCode = ErrorCodes.Nil;
					if (!nearResult.ContentLength.HasValue || nearResult.ContentLength.Value == 0)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "Zero length [Blob={0}] found [NearContainer={1}] [FarContainer={2}]", new object[3]
						{
							absInfo.ExtendedInfoForLog,
							NearContainer.GetReadSasUri().ForLog(),
							FarContainer.GetReadSasUri().ForLog()
						});
						Log.WriteTag(25179148u, Log.Tag.ContainerGroup, Log.Level.Error, message);
						result.ErrorCode = ErrorCodes.ZeroLengthBlob;
						result.Exception = new InvalidDataException(message);
					}
				}
				else
				{
					string message2 = string.Format(CultureInfo.InvariantCulture, "MD5s do not match [Near={0}] [Far={1}] for [Blob={2}] [NearContainer={3}|{4}] [FarContainer={5}|{6}]", nearResult.ContentMD5, farResult.ContentMD5, absInfo.ExtendedInfoForLog, NearContainer.ContainerAccountName, NearContainer.ContainerName, FarContainer.ContainerAccountName, FarContainer.ContainerName);
					Log.WriteTag(19714700u, Log.Tag.ContainerGroup, Log.Level.Error, message2);
					result.ErrorCode = ErrorCodes.FailedUploadConsistencyCheck;
					result.Exception = new InvalidDataException(message2);
				}
				return;
			}
			if (nearResult.ErrorCode != ErrorCodes.Nil)
			{
				Log.WriteTag(19714698u, Log.Tag.ContainerGroup, Log.Level.Error, "Near [Blob={0}] read from [Account={1}] [Container={2}] failed: [ErrorCode={3}] Exception: {4}", absInfo.ExtendedInfoForLog, NearContainer.ContainerAccountName, NearContainer.ContainerName, nearResult.ErrorCode, nearResult.Exception);
			}
			if (farResult.ErrorCode != ErrorCodes.Nil)
			{
				Log.WriteTag(19714699u, Log.Tag.ContainerGroup, Log.Level.Error, "Far [Blob={0}] read from [Account={1}] [Container={2}] failed: [ErrorCode={3}] Exception: {4}", absInfo.ExtendedInfoForLog, FarContainer.ContainerAccountName, FarContainer.ContainerName, farResult.ErrorCode, farResult.Exception);
			}
			if (farResult.ErrorCode == ErrorCodes.FarBlobNotFound && nearResult.ErrorCode != ErrorCodes.NearBlobNotFound)
			{
				result.ShallowCopyFrom(farResult);
				result.ChainedErrorCode = nearResult.ErrorCode;
				if (nearResult.ErrorCode == ErrorCodes.Nil && nearResult.ChainedErrorCode == ErrorCodes.ReadIncrementallyDeletedBlob)
				{
					result.ChainedErrorCode = nearResult.ChainedErrorCode;
				}
			}
			else if (nearResult.ErrorCode == ErrorCodes.NearBlobNotFound && farResult.ErrorCode != ErrorCodes.FarBlobNotFound)
			{
				result.ShallowCopyFrom(nearResult);
				result.ChainedErrorCode = farResult.ErrorCode;
				if (farResult.ErrorCode == ErrorCodes.Nil && farResult.ChainedErrorCode == ErrorCodes.ReadIncrementallyDeletedBlob)
				{
					result.ChainedErrorCode = farResult.ChainedErrorCode;
				}
			}
			else if (nearResult.ErrorCode == ErrorCodes.NearBlobNotFound && farResult.ErrorCode == ErrorCodes.FarBlobNotFound)
			{
				result.ErrorCode = ErrorCodes.BlobNotFound;
				result.ChainedErrorCode = ErrorCodes.BlobNotFound;
			}
			result.Exception = new Exception(string.Format(CultureInfo.InvariantCulture, "[NearException={0}:{1}] [FarException={2}:{3}]", nearResult.ErrorCode, (nearResult.Exception == null) ? string.Empty : nearResult.Exception.Message, farResult.ErrorCode, (farResult.Exception == null) ? string.Empty : farResult.Exception.Message));
		}
	}

	public async Task GetBlobAsync(AbsInfo absInfo, Stream data, BlobOperationResult result, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			Stream encryptedData = null;
			Stream decryptedData = null;
			bool dataIsClear = true;
			bool dataIsCompressed = false;
			BlobOperationResult cacheResult = new BlobOperationResult();
			try
			{
				if (!requestInfo.RequestConditions.GetReadBlobInfoOnly)
				{
					int num;
					if (!CompressionInfo.IsNullOrEmpty(absInfo.CompressionInfo))
					{
						CompressionInfo.CompressionType? type = absInfo.CompressionInfo.Type;
						num = ((type.GetValueOrDefault() != CompressionInfo.CompressionType.None || !type.HasValue) ? 1 : 0);
					}
					else
					{
						num = 0;
					}
					dataIsCompressed = (byte)num != 0;
					decryptedData = (dataIsCompressed ? HostServices.Singleton.AllocateTemporaryStream(0) : data);
					dataIsClear = DecryptionInfo.IsNullOrEmpty(absInfo.DecryptionInfo);
					encryptedData = (dataIsClear ? decryptedData : HostServices.Singleton.AllocateTemporaryStream(0));
				}
				await GetBlobContentAsync(absInfo, encryptedData, result, requestInfo, cacheResult).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				if (requestInfo.RequestConditions.GetReadBlobInfoOnly || result.ErrorCode != ErrorCodes.Nil)
				{
					return;
				}
				HostRequestMetrics metrics = requestInfo.HostRequestMetrics;
				string metricCounterId = absInfo.ExtendedInfoForLog;
				int num2 = default(int);
				if (!dataIsClear)
				{
					if (HostServices.Singleton.IsAbsBlobCacheEnabled && cacheResult.ErrorCode == ErrorCodes.BlobNotFound)
					{
						WriteToBlobCache(absInfo, encryptedData.Length, requestInfo);
					}
					using (metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.Decryption, metricCounterId))
					{
						_ = num2;
						_ = 1;
						try
						{
							await AbsCrypto.DecryptAsync(encryptedData, absInfo.DecryptionInfo, decryptedData).ConfigureAwait(continueOnCapturedContext: false);
						}
						catch (Exception exception)
						{
							result.Exception = exception;
							result.ErrorCode = ErrorCodes.BlobDecryptionError;
							throw;
						}
					}
				}
				if (!dataIsCompressed)
				{
					return;
				}
				using (metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.Decompression, metricCounterId))
				{
					_ = num2;
					_ = 2;
					try
					{
						await AbsCompression.DecompressAsync(decryptedData, data, absInfo.CompressionInfo, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
					}
					catch (Exception ex)
					{
						Exception ex2 = (result.Exception = ex);
						result.ErrorCode = ErrorCodes.BlobDecompressionError;
						if (!(ex2 is OutOfMemoryException))
						{
							Dictionary<string, string> dictionary = new Dictionary<string, string>();
							dictionary.Add("HostRequestId", requestInfo.HostRequestId.ToString("D"));
							dictionary.Add("Exception", ex2.ToString());
							dictionary.Add("AbsExtendedInfo", absInfo.ExtendedInfoForLog);
							dictionary.Add("Partition", absInfo.Partition);
							dictionary.Add("CompressorVersion", absInfo.CompressionInfo.CompressorVersion);
							dictionary.Add("SourceStreamSize", decryptedData.Length.ToString(CultureInfo.InvariantCulture));
							dictionary.Add("SourceStreamPosition", decryptedData.Position.ToString(CultureInfo.InvariantCulture));
							dictionary.Add("DestinationStreamSize", data.Length.ToString(CultureInfo.InvariantCulture));
							dictionary.Add("DestinationStreamPosition", data.Position.ToString(CultureInfo.InvariantCulture));
							Dictionary<string, string> alertProperties = dictionary;
							HostServices.Singleton.RaiseEscalation("AbsDecompressionFailedCompletely", "Compressed blob could not be decompressed", "Compressed blob could not be decompressed", alertProperties, throwException: false);
						}
					}
				}
			}
			finally
			{
				if (!dataIsClear)
				{
					encryptedData.Dispose();
				}
				if (dataIsCompressed)
				{
					decryptedData.Dispose();
				}
			}
		}
	}

	private async Task GetBlobFromCacheAsync(AbsInfo absInfo, CancellationToken cancellationToken, BlobOperationResult cacheResult, RequestInfo requestInfo)
	{
		AbsBlobsCacheTimer timer = null;
		try
		{
			int num = default(int);
			_ = num;
			_ = 0;
			try
			{
				timer = requestInfo.HostRequestMetrics.GetTimeCounterForBlobCache(requestInfo.HostRequestId, MetricsType.BlobsCacheMetrics);
				SPAbsBlobCacheData cacheData = null;
				if (requestInfo.RequestConditions.UseBlobCache)
				{
					Task<SPAbsBlobCacheData> cacheTask = Task.Run(() => HostServices.Singleton.GetAbsBlobCacheObject(absInfo.AbsId));
					cacheData = await cacheTask.WithCancellation(cancellationToken).ConfigureAwait(continueOnCapturedContext: false);
				}
				if (cacheData != null)
				{
					timer.AbsId = absInfo.AbsId;
					timer.SizeInBytes = cacheData.DataSize;
					timer.CacheHit = true;
					timer.CacheGetRequestCancelled = false;
					cacheResult.ErrorCode = ErrorCodes.Nil;
				}
				else if (!cancellationToken.IsCancellationRequested)
				{
					cacheResult.ErrorCode = ErrorCodes.BlobNotFound;
				}
			}
			catch (Exception ex)
			{
				Exception ex2 = (cacheResult.Exception = ex);
				if ((ex2 is TaskCanceledException || ex2 is OperationCanceledException) && timer != null)
				{
					timer.CacheGetRequestCancelled = true;
					timer.AbsId = absInfo.AbsId;
					timer.SizeInBytes = 0L;
					timer.CacheHit = false;
					cacheResult.ErrorCode = ErrorCodes.DidnotComplete;
				}
			}
		}
		finally
		{
			timer?.Dispose();
		}
	}

	private async Task GetBlobContentAsync(AbsInfo absInfo, Stream data, BlobOperationResult result, RequestInfo requestInfo, BlobOperationResult cacheResult)
	{
		RequestConditions conditions = requestInfo.RequestConditions;
		Stream farData = null;
		try
		{
			using BlobReadOperationContext context = new BlobReadOperationContext(requestInfo, result);
			Task<Stream> nearTask = NearContainer.GetBlobAsync(absInfo, data, result, requestInfo, conditions.NearContainerReadDelayMilliseconds, context);
			BlobOperationResult farResult = new BlobOperationResult
			{
				ReadFromFarContainer = true
			};
			int farDelay = ((!conditions.GetReadBlobInfoOnly) ? conditions.FarContainerReadDelayMilliseconds : 0);
			Task<Stream> farTask = FarContainer.GetBlobAsync(absInfo, null, farResult, requestInfo, farDelay, context);
			if (HostServices.Singleton.IsAbsBlobCacheEnabled && !requestInfo.RequestConditions.GetReadBlobInfoOnly)
			{
				await GetBlobFromCacheAsync(absInfo, context.CancellationToken, cacheResult, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
			}
			await Task.WhenAll<Stream>(nearTask, farTask).ConfigureAwait(continueOnCapturedContext: false);
			farData = await farTask.ConfigureAwait(continueOnCapturedContext: false);
			HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
			if (absInfo.UsingPrimaryAltCreds)
			{
				Utils.ValidateAlternateCredContainer(absInfo, NearContainer, throwException: false);
			}
			if (absInfo.UsingDRAltCreds)
			{
				Utils.ValidateAlternateCredContainer(absInfo, FarContainer, throwException: false);
			}
			if (result.ErrorCode == ErrorCodes.Nil)
			{
				return;
			}
			if (result.ErrorCode == ErrorCodes.OperationCancelled)
			{
				Interlocked.Increment(ref requestInfo.HostRequestMetrics.CancelledNearReadCount);
			}
			else
			{
				Log.WriteTag(9193431u, Log.Tag.ContainerGroup, Log.Level.Error, "near blob read failed: {0} {1}", result.ErrorCode, result.Exception);
			}
			if (farResult.ErrorCode != ErrorCodes.Nil)
			{
				Log.WriteTag(9193432u, Log.Tag.ContainerGroup, Log.Level.Error, "far blob read failed: {0} {1}", farResult.ErrorCode, farResult.Exception);
				if (farResult.ErrorCode == ErrorCodes.FarBlobNotFound)
				{
					result.ErrorCode = ErrorCodes.BlobNotFound;
				}
			}
			else
			{
				if (farData != null)
				{
					Utils.ResetStream(data);
					await farData.CopyToAsync(data).ConfigureAwait(continueOnCapturedContext: false);
				}
				result.ShallowCopyFrom(farResult);
			}
		}
		finally
		{
			farData?.Dispose();
		}
	}

	public async Task WriteBlobAsync(AbsInfo absInfo, Stream data, BlobOperationResult result, RequestInfo requestInfo)
	{
		Stream compressedStream = null;
		bool totalCompressionFailure = false;
		string metricCounterId = absInfo.ExtendedInfoForLog;
		int num;
		if (!CompressionInfo.IsNullOrEmpty(absInfo.CompressionInfo))
		{
			CompressionInfo.CompressionType? type = absInfo.CompressionInfo.Type;
			num = ((type.GetValueOrDefault() != CompressionInfo.CompressionType.None || !type.HasValue) ? 1 : 0);
		}
		else
		{
			num = 0;
		}
		bool dataIsCompressed = (byte)num != 0;
		checked
		{
			try
			{
				if (dataIsCompressed)
				{
					compressedStream = HostServices.Singleton.AllocateTemporaryStream(0);
					using (requestInfo.HostRequestMetrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.Compression, metricCounterId))
					{
						int num2 = default(int);
						_ = num2;
						_ = 0;
						try
						{
							await AbsCompression.CompressAsync(data, compressedStream, absInfo.CompressionInfo, CancellationToken.None).ConfigureAwait(continueOnCapturedContext: false);
						}
						catch (Exception ex)
						{
							totalCompressionFailure = true;
							Dictionary<string, string> dictionary = new Dictionary<string, string>();
							dictionary.Add("HostRequestId", requestInfo.HostRequestId.ToString("D"));
							dictionary.Add("Exception", ex.ToString());
							dictionary.Add("AbsExtendedInfo", absInfo.ExtendedInfoForLog);
							dictionary.Add("Partition", absInfo.Partition);
							Dictionary<string, string> alertProperties = dictionary;
							HostServices.Singleton.RaiseEscalation("AbsCompressionFailedCompletely", "Blob could not be compressed", "Blob could not be compressed", alertProperties, throwException: false);
						}
					}
					if (!totalCompressionFailure && compressedStream.Length < data.Length)
					{
						Interlocked.Add(ref requestInfo.HostRequestMetrics.GetBytesSavedByCompression, data.Length - compressedStream.Length);
						MetricCollector.NumericAdd("AbsBlobStore.GetBytesSavedByCompression", data.Length - compressedStream.Length);
						absInfo.CompressionInfo.CompressedSize = (int)compressedStream.Length;
					}
					else
					{
						compressedStream.Dispose();
						absInfo.CompressionInfo = null;
						requestInfo.RequestConditions.CompressionType = CompressionInfo.CompressionType.None;
						dataIsCompressed = false;
						compressedStream = data;
						if (requestInfo.RequestConditions.RecompressionJob)
						{
							if (totalCompressionFailure)
							{
								result.ErrorCode = ErrorCodes.BlobCompressionError;
							}
							else
							{
								result.ErrorCode = ErrorCodes.BlobNotCompressibleError;
							}
							return;
						}
					}
				}
				else
				{
					compressedStream = data;
				}
				using (Log.LogContext.Create(requestInfo.HostRequestId))
				{
					using BlobWriteOperationContext context = new BlobWriteOperationContext(requestInfo, compressedStream, result);
					if (!absInfo.CreationTime.HasValue)
					{
						absInfo.CreationTime = DateTime.UtcNow;
					}
					Stream farEncryptedStream = await context.GetEncryptedStreamAsync(absInfo.DecryptionInfo, metricCounterId).ConfigureAwait(continueOnCapturedContext: false);
					BlobOperationResult nearResult = new BlobOperationResult();
					using (Stream nearEncryptedStream = HostServices.Singleton.AllocateTemporaryStream((int)farEncryptedStream.Length))
					{
						await farEncryptedStream.CopyToAsync(nearEncryptedStream, 64320, requestInfo.RequestConditions.MaxDurationToken).ConfigureAwait(continueOnCapturedContext: false);
						HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
						await Task.WhenAll(FarContainer.WriteBlobAsync(absInfo, farEncryptedStream, result, requestInfo, 0, context), NearContainer.WriteBlobAsync(absInfo, nearEncryptedStream, nearResult, requestInfo, 0, context)).ConfigureAwait(continueOnCapturedContext: false);
					}
					if (result.ErrorCode != ErrorCodes.Nil)
					{
						return;
					}
					if (nearResult.ErrorCode != ErrorCodes.Nil)
					{
						result.ShallowCopyFrom(nearResult);
					}
					else
					{
						if (!requestInfo.RequestConditions.EnableWriteVerification)
						{
							return;
						}
						if (nearResult.ContentMD5 != result.ContentMD5)
						{
							result.ErrorCode = ErrorCodes.ContentMD5Mismatch;
						}
						else if (!HostServices.Singleton.IsKillSwitchActivated(SelectiveConsistencyCheckSwitch, "10/03/2017", "Abs_WriteBlobSelectiveConsistencyCheck"))
						{
							if (BlobConsistencyCheckResult.Fail == await WriteConsistencyChecker.Check(result.ContentMD5, absInfo.ContentMD5, absInfo.DecryptionInfo, absInfo.ExtendedInfoForLog, context.EncryptedStream, context.Data, context.RequestInfo, context.CancellationToken, absInfo.AbsId, result).ConfigureAwait(continueOnCapturedContext: false))
							{
								Log.WriteTag(25236567u, Log.Tag.WriteBlobConsistencyCheck, Log.Level.Error, "Upload [blob={0}] failed with [errcode={1}] : {2}.", NearContainer.GetExtendedInfo(absInfo), result.ErrorCode, result.Exception);
							}
						}
						else if (!(await context.ConsistencyCheck(result.ContentMD5, absInfo.ContentMD5, absInfo.DecryptionInfo, absInfo.ExtendedInfoForLog).ConfigureAwait(continueOnCapturedContext: false)))
						{
							result.ErrorCode = ErrorCodes.FailedUploadConsistencyCheck;
						}
					}
				}
			}
			catch (Exception ex2)
			{
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				Log.WriteTag(9193433u, Log.Tag.ContainerGroup, Log.Level.Error, "Write blob to Azure failed. {0}", ex2);
				if (result.ErrorCode == ErrorCodes.Nil)
				{
					result.Exception = ex2;
					result.ErrorCode = ((ex2 is TaskCanceledException || ex2 is OperationCanceledException) ? ErrorCodes.OperationCancelled : ErrorCodes.GenericBlobUploadError);
				}
			}
			finally
			{
				if (dataIsCompressed)
				{
					compressedStream.Dispose();
				}
			}
		}
	}

	public async Task DeleteBlobAsync(AbsInfo absInfo, BlobOperationResult result, RequestInfo requestInfo, DateTime timeStamp)
	{
		Task[] tasks = new Task[2];
		BlobOperationResult nearResult = new BlobOperationResult();
		tasks[0] = NearContainer.DeleteBlobAsync(absInfo, nearResult, requestInfo, timeStamp);
		BlobOperationResult farResult = new BlobOperationResult();
		tasks[1] = FarContainer.DeleteBlobAsync(absInfo, farResult, requestInfo, timeStamp);
		await Task.WhenAll(tasks).ConfigureAwait(continueOnCapturedContext: false);
		if (nearResult.ErrorCode != ErrorCodes.Nil)
		{
			result.ShallowCopyFrom(nearResult);
		}
		else
		{
			result.ShallowCopyFrom(farResult);
		}
	}

	public async Task DeletePartitionAsync(string partitionKey, DeletePartitionResult result, RequestInfo requestInfo, DateTime timeStamp)
	{
		Task[] tasks = new Task[2];
		DeletePartitionResult nearResult = new DeletePartitionResult();
		tasks[0] = NearContainer.DeletePartitionAsync(partitionKey, nearResult, requestInfo, timeStamp);
		DeletePartitionResult farResult = new DeletePartitionResult();
		tasks[1] = FarContainer.DeletePartitionAsync(partitionKey, farResult, requestInfo, timeStamp);
		await Task.WhenAll(tasks).ConfigureAwait(continueOnCapturedContext: false);
		if (nearResult.ErrorCode != ErrorCodes.Nil)
		{
			result.CopyFrom(nearResult);
			result.AddComponentErrorsFrom(farResult);
		}
		else
		{
			result.CopyFrom(farResult);
		}
	}
}
