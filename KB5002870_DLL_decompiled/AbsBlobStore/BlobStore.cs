using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using AbsBlobStore.AllMetrics;

namespace AbsBlobStore;

public abstract class BlobStore
{
	private class AsyncBlobTaskParams
	{
		public BlobContainerGroup ContainerGroup { get; set; }

		public AbsBlobInfo BlobInfo { get; set; }
	}

	public const string LocatorSeparator = ";";

	public const string AbsLocatorDefaultPrefix = "aa";

	internal const int DefaultMaxConcurrentHttpOperations = 150;

	internal const int DefaultMaxConcurrentBlobOperations = 100;

	internal const int MaxIdleTimeout = 50000;

	internal const int ConnectionLeaseTimeout = 60000;

	public static readonly Guid DeleteFailedBlobsKillSwitch;

	private string _locatorPrefix;

	private static readonly Guid c_tryValidatingBlobOnOverwriteFailureKillSwitch;

	private BlobStoreCapacityConfig _capacityConfig;

	private readonly SiteKeyStore _siteKeyStore;

	public SiteKeyStore SiteKeyStore => _siteKeyStore;

	public string LocatorPrefix
	{
		get
		{
			if (_locatorPrefix == null)
			{
				string locatorId = BlobContainerGroups[0].LocatorId;
				_locatorPrefix = locatorId.Substring(0, locatorId.LastIndexOf(";", StringComparison.OrdinalIgnoreCase));
			}
			return _locatorPrefix;
		}
	}

	internal abstract IList<BlobContainerGroup> BlobContainerGroups { get; }

	internal abstract ulong StorageAccountCapacity { get; }

	static BlobStore()
	{
		DeleteFailedBlobsKillSwitch = new Guid("fe867c33-4a97-45b3-95f9-7d9a1d8552d2");
		c_tryValidatingBlobOnOverwriteFailureKillSwitch = new Guid("2d30cd4f-0b9d-425f-a577-bb92350ca96f");
		using (new AesCryptoServiceProvider())
		{
		}
	}

	protected BlobStore()
	{
		_capacityConfig = new BlobStoreCapacityConfig();
		_siteKeyStore = new SiteKeyStore(this);
	}

	public ProbeResult Probe(bool getRuntimeConfig)
	{
		return Probe(Guid.NewGuid(), getRuntimeConfig);
	}

	public ProbeResult Probe(Guid requestId, bool getRuntimeConfig)
	{
		if (BlobContainerGroups == null || BlobContainerGroups.Count == 0)
		{
			throw new InvalidOperationException("No blob container groups available to probe");
		}
		IEnumerable<ContainerLatencyResult> result = ProbeContainerGroups(requestId).Result;
		AbsHostRuntimeReadOnlyConfig runtimeConfig = (getRuntimeConfig ? HostServices.Singleton.GetAbsRuntimeConfig(Guid.NewGuid(), forceRefresh: true) : null);
		return new ProbeResult(requestId, result.ToArray(), runtimeConfig);
	}

	private async Task<IEnumerable<ContainerLatencyResult>> ProbeContainerGroups(Guid requestId)
	{
		if (BlobContainerGroups == null || BlobContainerGroups.Count == 0)
		{
			throw new InvalidOperationException("No blob container groups available to probe");
		}
		IEnumerable<Task<IEnumerable<ContainerLatencyResult>>> probeTasks = BlobContainerGroups.Select((BlobContainerGroup cg) => ProbeAsync(cg, requestId));
		return (await Task.WhenAll(probeTasks).ConfigureAwait(continueOnCapturedContext: false)).SelectMany((IEnumerable<ContainerLatencyResult> r) => r);
	}

	private async Task<IEnumerable<ContainerLatencyResult>> ProbeAsync(BlobContainerGroup containerGroup, Guid requestId)
	{
		return new List<ContainerLatencyResult>
		{
			await containerGroup.NearContainer.Probe(requestId).ConfigureAwait(continueOnCapturedContext: false),
			await containerGroup.FarContainer.Probe(requestId).ConfigureAwait(continueOnCapturedContext: false)
		};
	}

	public void GetBlobs(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			GetBlobsAsync(partitionKey, blobInfos, requestInfo).GetAwaiter().GetResult();
		}
	}

	public async Task GetBlobsAsync(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			Dictionary<AbsInfo, byte[]> originalDecryptionInfos = ProcessAbsInfosForSiteKeyDecryption(partitionKey, blobInfos, requestInfo);
			if (originalDecryptionInfos != null)
			{
				using (requestInfo.HostRequestMetrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.GetBlobsFirstByteTime))
				{
					await GetBlobsInternalAsync(partitionKey, blobInfos, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
				}
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
				RestoreAbsInfos(partitionKey, blobInfos, originalDecryptionInfos);
			}
		}
	}

	private void RestoreAbsInfos(string partitionKey, IList<AbsBlobInfo> blobInfos, Dictionary<AbsInfo, byte[]> originalDecryptionInfos)
	{
		if (originalDecryptionInfos == null || originalDecryptionInfos.Count <= 0)
		{
			return;
		}
		foreach (AbsBlobInfo blobInfo in blobInfos)
		{
			byte[] value = null;
			if (originalDecryptionInfos.TryGetValue(blobInfo.AbsInfo, out value))
			{
				blobInfo.AbsInfo.DecryptionInfo.KEY = value;
			}
		}
	}

	private Dictionary<AbsInfo, byte[]> ProcessAbsInfosForSiteKeyDecryption(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			Dictionary<AbsInfo, byte[]> dictionary = new Dictionary<AbsInfo, byte[]>();
			RequestConditions requestConditions = requestInfo.RequestConditions;
			HashSet<char> hashSet = new HashSet<char>();
			foreach (AbsBlobInfo blobInfo in blobInfos)
			{
				AbsInfo absInfo = blobInfo.AbsInfo;
				absInfo.Partition = partitionKey;
				if (!string.IsNullOrWhiteSpace(absInfo.SiteKeyId) && !requestConditions.GetReadBlobInfoOnly)
				{
					blobInfo.Result.ErrorCode = ErrorCodes.SiteKeyDecryptionPending;
					hashSet.Add(SiteKeyData.GetSiteKeyId(absInfo.SiteKeyId));
				}
			}
			if (hashSet.Count > 0)
			{
				try
				{
					HostRequestMetrics hostRequestMetrics = requestInfo.HostRequestMetrics;
					using (hostRequestMetrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.SiteKeyConfigLoadForGetBlob, partitionKey))
					{
						SiteKeyStore.LoadSiteKeyConfigForGet(partitionKey, hashSet, requestInfo);
					}
				}
				catch (Exception ex)
				{
					foreach (AbsBlobInfo blobInfo2 in blobInfos)
					{
						blobInfo2.Result.Exception = ex;
						blobInfo2.Result.ErrorCode = ErrorCodes.SiteKeyConfigLoadFailed;
					}
					Log.WriteTag(21571074u, Log.Tag.SiteKeyStore, Log.Level.Error, "Could not load SiteKeyConfig for [Partition={0}] during GetBlobs. Exception {1}", partitionKey, ex);
					return null;
				}
				foreach (AbsBlobInfo blobInfo3 in blobInfos)
				{
					try
					{
						AbsInfo absInfo2 = blobInfo3.AbsInfo;
						if (!requestConditions.GetReadBlobInfoOnly && !DecryptionInfo.IsNullOrEmpty(absInfo2.DecryptionInfo) && !string.IsNullOrWhiteSpace(absInfo2.SiteKeyId))
						{
							dictionary.Add(absInfo2, absInfo2.DecryptionInfo.KEY);
							SiteKeyStore.ApplySiteKeyDataForGetBlob(absInfo2.Partition, absInfo2, requestInfo);
						}
						blobInfo3.Result.ErrorCode = ErrorCodes.OperationPending;
					}
					catch (Exception ex2)
					{
						blobInfo3.Result.Exception = ex2;
						blobInfo3.Result.ErrorCode = ErrorCodes.FailedToApplySiteKeyForGetBlob;
						Log.WriteTag(21571075u, Log.Tag.SiteKeyStore, Log.Level.Error, "Could not apply SiteKey for [Blob={0}] during GetBlobs. Exception {1}", blobInfo3.ExtendedInfoForLog, ex2);
						return null;
					}
				}
			}
			return dictionary;
		}
	}

	private async Task GetBlobsInternalAsync(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (blobInfos == null || blobInfos.Count == 0)
			{
				Log.WriteTag(9193377u, Log.Tag.BlobStore, Log.Level.Info, "Calling GetBlobs() with empty blob infos.");
				return;
			}
			HostRequestMetrics metrics = requestInfo.HostRequestMetrics;
			Interlocked.Add(ref metrics.GetBlobGroupsCount, blobInfos.Count);
			Log.WriteTag(19488834u, Log.Tag.BlobStore, Log.Level.Info, "Get {0} blobs from partition {1}", blobInfos.Count, partitionKey);
			RequestConditions conditions = requestInfo.RequestConditions;
			using (metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.GetBlobsElapsed, blobInfos.Count))
			{
				List<AsyncBlobTaskParams> asyncBlobGetTaskParams = new List<AsyncBlobTaskParams>();
				foreach (AbsBlobInfo blobInfo in blobInfos)
				{
					if (!conditions.GetReadBlobInfoOnly && blobInfo.Data == null)
					{
						throw new ArgumentException("GetBlobs: null Data in blob info.");
					}
					Utils.ResetStream(blobInfo.Data);
					AbsInfo absInfo = blobInfo.AbsInfo;
					absInfo.Partition = partitionKey;
					BlobContainerGroup blobContainerGroup = GetBlobContainerGroup(blobInfo, requestInfo);
					if (blobContainerGroup == null)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "[Blob={0}] [AbsLocatorId={1}] can't be fetched using current pool. [PoolSize={2}]", new object[3] { blobInfo.ExtendedInfoForLog, blobInfo.AbsLocatorId, BlobContainerGroups.Count });
						blobInfo.Result.ErrorCode = ErrorCodes.IncorrectHostContainerConfig;
						blobInfo.Result.Exception = new InvalidOperationException(message);
					}
					else
					{
						if (blobInfo.AbsInfo.ContainerIndex < BlobContainerGroups.Count)
						{
							blobInfo.AbsLocatorId = GetLocatorId(blobInfo.AbsInfo);
						}
						asyncBlobGetTaskParams.Add(new AsyncBlobTaskParams
						{
							BlobInfo = blobInfo,
							ContainerGroup = blobContainerGroup
						});
					}
				}
				int maxParallelBlobOperations = requestInfo.RequestConditions.MaxConcurrentBlobOperations;
				SemaphoreSlim readLimiter = new SemaphoreSlim(maxParallelBlobOperations);
				try
				{
					IEnumerable<Task> getBlobTasks = ((IEnumerable<AsyncBlobTaskParams>)asyncBlobGetTaskParams).Select((Func<AsyncBlobTaskParams, Task>)async delegate(AsyncBlobTaskParams info)
					{
						try
						{
							using (metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.GetBlobsAwaitTime))
							{
								await readLimiter.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
							}
							await info.ContainerGroup.GetBlobAsync(info.BlobInfo.AbsInfo, info.BlobInfo.Data, info.BlobInfo.Result, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
						}
						finally
						{
							Utils.NoThrowSemaphoreRelease(readLimiter, "ReadLimiter");
						}
					});
					await Task.WhenAll(getBlobTasks).ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					if (readLimiter != null)
					{
						((IDisposable)readLimiter).Dispose();
					}
				}
			}
			requestInfo.RequestSummary.Status = (blobInfos.Any((AbsBlobInfo blobInfo) => blobInfo.Result.ErrorCode != ErrorCodes.Nil) ? RequestSummary.StatusEnum.HaveFailures : RequestSummary.StatusEnum.Nil);
		}
	}

	internal IList<BlobContainer> CreateBlobContainers(IEnumerable<AbsContainer> hostContainers, ContainerGroupMemberType containerType)
	{
		SortedList<string, AbsContainer> sortedList = new SortedList<string, AbsContainer>();
		foreach (AbsContainer hostContainer in hostContainers)
		{
			sortedList.Add(hostContainer.StorageAccountName(), hostContainer);
		}
		int ii = 0;
		return sortedList.Select((KeyValuePair<string, AbsContainer> account) => CreateBlobContainer(checked(ii++), account.Value, containerType)).Cast<BlobContainer>().ToList();
	}

	internal abstract BlobContainer CreateBlobContainer(int index, AbsContainer container, ContainerGroupMemberType containerType);

	public void WriteBlobs(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			WriteBlobsAsync(partitionKey, blobInfos, requestInfo).GetAwaiter().GetResult();
		}
	}

	public async Task WriteBlobsAsync(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			using (requestInfo.HostRequestMetrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.WriteBlobsFirstByteTime))
			{
				await WriteBlobsInternalAsync(partitionKey, blobInfos, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
			}
			if (requestInfo.RequestConditions.UseSiteKeyData)
			{
				IList<AbsBlobInfo> successfulBlobWrites = blobInfos.Where((AbsBlobInfo b) => b.Result.ErrorCode == ErrorCodes.Nil).ToArray();
				if (successfulBlobWrites.Count != 0)
				{
					ProcessAbsInfosForSiteKeyEncryption(partitionKey, successfulBlobWrites, requestInfo);
				}
			}
		}
	}

	private void ProcessAbsInfosForSiteKeyEncryption(string partitionKey, IList<AbsBlobInfo> successfulBlobWrites, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			try
			{
				foreach (AbsBlobInfo successfulBlobWrite in successfulBlobWrites)
				{
					successfulBlobWrite.Result.ErrorCode = ErrorCodes.SiteKeyEncryptionPending;
				}
				HostRequestMetrics hostRequestMetrics = requestInfo.HostRequestMetrics;
				using (hostRequestMetrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.SiteKeyConfigLoadForWriteBlob, partitionKey))
				{
					SiteKeyStore.LoadSiteKeyConfigForWrite(partitionKey, requestInfo);
				}
			}
			catch (Exception ex)
			{
				foreach (AbsBlobInfo successfulBlobWrite2 in successfulBlobWrites)
				{
					successfulBlobWrite2.Result.Exception = ex;
					successfulBlobWrite2.Result.ErrorCode = ErrorCodes.SiteKeyConfigLoadFailed;
				}
				Log.WriteTag(21571076u, Log.Tag.SiteKeyStore, Log.Level.Error, "Could not load SiteKeyConfig for [Partition={0}] during WriteBlobs. Exception {1}", partitionKey, ex);
				return;
			}
			foreach (AbsBlobInfo successfulBlobWrite3 in successfulBlobWrites)
			{
				try
				{
					BlobOperationResult result = successfulBlobWrite3.Result;
					AbsInfo absInfo = successfulBlobWrite3.AbsInfo;
					if (!requestInfo.RequestConditions.GetReadBlobInfoOnly && !DecryptionInfo.IsNullOrEmpty(absInfo.DecryptionInfo))
					{
						SiteKeyStore.ApplySiteKeyDataForWriteBlob(absInfo.Partition, absInfo, requestInfo);
					}
					successfulBlobWrite3.AbsLocatorId = GetLocatorId(successfulBlobWrite3.AbsInfo);
					result.ErrorCode = ErrorCodes.Nil;
				}
				catch (Exception ex2)
				{
					successfulBlobWrite3.Result.Exception = ex2;
					Log.WriteTag(21571077u, Log.Tag.SiteKeyStore, Log.Level.Error, "Could not apply SiteKey for [Blob={0}] during WriteBlobs. Exception {1}", successfulBlobWrite3.ExtendedInfoForLog, ex2);
				}
			}
		}
	}

	private async Task WriteBlobsInternalAsync(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (blobInfos == null || blobInfos.Count == 0)
			{
				Log.WriteTag(9193379u, Log.Tag.BlobStore, Log.Level.Info, "Calling WriteBlobs() with empty blob infos.");
				return;
			}
			HostRequestMetrics metrics = requestInfo.HostRequestMetrics;
			Interlocked.Add(ref metrics.WriteBlobGroupsCount, blobInfos.Count);
			RequestConditions conditions = requestInfo.RequestConditions;
			Log.WriteTag(19488835u, Log.Tag.BlobStore, Log.Level.Info, "Write {0} blobs to partition {1}", blobInfos.Count, partitionKey);
			using (metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.WriteBlobsElapsed, blobInfos.Count))
			{
				CancellationTokenSource cts = new CancellationTokenSource(conditions.MaxDuration);
				try
				{
					conditions.MaxDurationToken = cts.Token;
					List<AsyncBlobTaskParams> asyncBlobWriteTaskParams = new List<AsyncBlobTaskParams>();
					foreach (AbsBlobInfo blobInfo in blobInfos)
					{
						if (blobInfo.Data == null)
						{
							throw new ArgumentException("WriteBlobs: Data is null.");
						}
						Utils.ResetStream(blobInfo.Data);
						int num = _capacityConfig.GetRandomStorageAccountGroupIndex();
						if (num == -1)
						{
							num = checked((int)Rand.RandUInt32((uint)BlobContainerGroups.Count));
						}
						_ = BlobContainerGroups[num];
						blobInfo.AbsInfo = new AbsInfo(partitionKey, num, Rand.RandomValue<Guid>(new object[0]).ToString("D"), new DecryptionInfo(), null, new CompressionInfo(requestInfo.RequestConditions.CompressionType, requestInfo.RequestConditions.CompressionLevel));
						if (blobInfo.TestContentMD5 != null)
						{
							blobInfo.AbsInfo.ContentMD5 = blobInfo.TestContentMD5;
						}
						asyncBlobWriteTaskParams.Add(new AsyncBlobTaskParams
						{
							BlobInfo = blobInfo,
							ContainerGroup = BlobContainerGroups[num]
						});
					}
					int maxParallelBlobOperations = requestInfo.RequestConditions.MaxConcurrentBlobOperations;
					SemaphoreSlim writeLimiter = new SemaphoreSlim(maxParallelBlobOperations);
					try
					{
						IEnumerable<Task> writeBlobTasks = ((IEnumerable<AsyncBlobTaskParams>)asyncBlobWriteTaskParams).Select((Func<AsyncBlobTaskParams, Task>)async delegate(AsyncBlobTaskParams info)
						{
							try
							{
								if (conditions.MaxDurationToken.IsCancellationRequested)
								{
									info.BlobInfo.Result.ErrorCode = ErrorCodes.OperationCancelled;
								}
								else
								{
									using (metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.WriteBlobsAwaitTime))
									{
										await writeLimiter.WaitAsync(cts.Token).ConfigureAwait(continueOnCapturedContext: false);
									}
									await info.ContainerGroup.WriteBlobAsync(info.BlobInfo.AbsInfo, info.BlobInfo.Data, info.BlobInfo.Result, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
									info.BlobInfo.AbsLocatorId = GetLocatorId(info.BlobInfo.AbsInfo);
								}
							}
							catch (TaskCanceledException exception)
							{
								info.BlobInfo.Result.Exception = exception;
								info.BlobInfo.Result.ErrorCode = ErrorCodes.OperationCancelled;
							}
							catch (OperationCanceledException exception2)
							{
								info.BlobInfo.Result.Exception = exception2;
								info.BlobInfo.Result.ErrorCode = ErrorCodes.OperationCancelled;
							}
							finally
							{
								Utils.NoThrowSemaphoreRelease(writeLimiter, "WriteLimiter");
							}
						});
						await Task.WhenAll(writeBlobTasks).ConfigureAwait(continueOnCapturedContext: false);
					}
					finally
					{
						if (writeLimiter != null)
						{
							((IDisposable)writeLimiter).Dispose();
						}
					}
				}
				finally
				{
					if (cts != null)
					{
						((IDisposable)cts).Dispose();
					}
				}
			}
			if (!conditions.DeleteUploadedBlobOnFailure || HostServices.Singleton.IsKillSwitchActivated(DeleteFailedBlobsKillSwitch, "12/12/2017", "Abs_DeleteFailedBlobWrites"))
			{
				requestInfo.RequestSummary.Status = (blobInfos.Any((AbsBlobInfo blobInfo) => blobInfo.Result.ErrorCode != ErrorCodes.Nil) ? RequestSummary.StatusEnum.HaveFailures : RequestSummary.StatusEnum.Nil);
				return;
			}
			requestInfo.RequestSummary.Status = RequestSummary.StatusEnum.Nil;
			List<AbsBlobInfo> list = new List<AbsBlobInfo>();
			foreach (AbsBlobInfo blobInfo2 in blobInfos)
			{
				if (blobInfo2.Result.ErrorCode == ErrorCodes.Nil)
				{
					continue;
				}
				if (string.IsNullOrEmpty(blobInfo2.AbsLocatorId))
				{
					try
					{
						blobInfo2.AbsLocatorId = GetLocatorId(blobInfo2.AbsInfo);
					}
					catch
					{
						continue;
					}
				}
				list.Add(blobInfo2);
			}
			if (list.Count == 0)
			{
				return;
			}
			requestInfo.RequestSummary.Status = RequestSummary.StatusEnum.HaveFailures;
			Log.WriteTag(34710690u, Log.Tag.BlobStore, Log.Level.Verbose, "Blob write failed; scheduling {0} blobs for deletion", list.Count);
			try
			{
				HostServices.Singleton.ScheduleBlobsForDeletion(list);
				Interlocked.Add(ref metrics.DeleteBlobScheduledCount, list.Count);
			}
			catch (Exception ex)
			{
				Log.WriteTag(34710691u, Log.Tag.BlobStore, Log.Level.Error, "Failed to remove blobs with error {0}", ex);
			}
		}
	}

	internal string GetLocatorId(AbsInfo absInfo)
	{
		string locatorId = BlobContainerGroups[absInfo.ContainerIndex].LocatorId;
		string text = "aa";
		text += (string.IsNullOrWhiteSpace(absInfo.SiteKeyId) ? "a" : absInfo.SiteKeyId);
		return string.Join(";", text, locatorId);
	}

	public void DeleteBlobs(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			DeleteBlobsAsync(partitionKey, blobInfos, requestInfo).GetAwaiter().GetResult();
		}
	}

	public async Task DeleteBlobsAsync(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (blobInfos == null || !blobInfos.Any())
			{
				Log.WriteTag(9193410u, Log.Tag.BlobStore, Log.Level.Info, "Calling DeleteBlobs() with empty blob infos.");
				return;
			}
			Log.WriteTag(19734856u, Log.Tag.BlobStore, Log.Level.Info, "Delete {0} blobs from partition {1}", blobInfos.Count, partitionKey);
			using (requestInfo.HostRequestMetrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.DeleteBlobsElapsed, blobInfos.Count))
			{
				foreach (AbsBlobInfo blobInfo in blobInfos)
				{
					AbsInfo absInfo = blobInfo.AbsInfo;
					absInfo.Partition = partitionKey;
					await GetCurrentBlobContainerGroup(absInfo).DeleteBlobAsync(absInfo, blobInfo.Result, requestInfo, blobInfo.TimeStamp);
				}
			}
			if (blobInfos.Any((AbsBlobInfo x) => x.Result.ErrorCode != ErrorCodes.Nil))
			{
				requestInfo.RequestSummary.Status = RequestSummary.StatusEnum.HaveFailures;
			}
		}
	}

	public void DeletePartition(string partitionKey, DeletePartitionResult result, RequestInfo requestInfo, DateTime timeStamp)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			DeletePartitionAsync(partitionKey, result, requestInfo, timeStamp).GetAwaiter().GetResult();
		}
	}

	public async Task DeletePartitionAsync(string partitionKey, DeletePartitionResult result, RequestInfo requestInfo, DateTime timeStamp)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (string.IsNullOrEmpty(partitionKey))
			{
				Log.WriteTag(9193411u, Log.Tag.BlobStore, Log.Level.Info, "Calling DeletePartition() with empty or null partitionKey.");
				return;
			}
			Log.WriteTag(19734857u, Log.Tag.BlobStore, Log.Level.Info, "Delete partition {0}", partitionKey);
			Task[] tasks = new Task[BlobContainerGroups.Count];
			DeletePartitionResult[] results = new DeletePartitionResult[BlobContainerGroups.Count];
			for (int i = 0; i < BlobContainerGroups.Count; i = checked(i + 1))
			{
				BlobContainerGroup blobContainerGroup = BlobContainerGroups[i];
				results[i] = new DeletePartitionResult();
				tasks[i] = blobContainerGroup.DeletePartitionAsync(partitionKey, results[i], requestInfo, timeStamp);
			}
			await Task.WhenAll(tasks).ConfigureAwait(continueOnCapturedContext: false);
			result.ErrorCode = ErrorCodes.Nil;
			DeletePartitionResult[] array = results;
			foreach (DeletePartitionResult deletePartitionResult in array)
			{
				if (deletePartitionResult.ErrorCode != ErrorCodes.Nil)
				{
					result.ErrorCode = deletePartitionResult.ErrorCode;
					result.AddComponentErrorsFrom(deletePartitionResult);
				}
			}
		}
	}

	public void RefreshConfig(Guid requestId)
	{
		try
		{
			AbsHostRuntimeReadOnlyConfig absRuntimeConfig = HostServices.Singleton.GetAbsRuntimeConfig(requestId, forceRefresh: true);
			if (absRuntimeConfig == null)
			{
				throw new InvalidOperationException("ReadonlyConfig is null");
			}
			_capacityConfig = GetCapacityConfig(absRuntimeConfig, StorageAccountCapacity);
			Log.WriteTag(21084128u, Log.Tag.Config, Log.Level.Info, "Blob store capacity config refresh complete");
		}
		catch (Exception ex)
		{
			Log.WriteTag(21084129u, Log.Tag.BlobStore, Log.Level.Error, "Exception when applying the capacity map from runtime config: {0}", ex);
		}
	}

	public bool IsLocatorInStore(string absLocatorId)
	{
		if (string.IsNullOrWhiteSpace(absLocatorId))
		{
			return false;
		}
		int num = absLocatorId.IndexOf(";", StringComparison.OrdinalIgnoreCase);
		if (num < 0)
		{
			return false;
		}
		string text = absLocatorId.Substring(checked(num + 1));
		return text.StartsWith(LocatorPrefix, StringComparison.OrdinalIgnoreCase);
	}

	public void GetBlobs(string partitionKey, AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			GetBlobs(partitionKey, new AbsBlobInfo[1] { blobInfo }, requestInfo);
		}
	}

	public void WriteBlobs(string partitionKey, AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			WriteBlobs(partitionKey, new AbsBlobInfo[1] { blobInfo }, requestInfo);
		}
	}

	public void DeleteBlobs(string partitionKey, AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			DeleteBlobs(partitionKey, new AbsBlobInfo[1] { blobInfo }, requestInfo);
		}
	}

	public void ValidateBlob(string partitionKey, AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		ValidateBlobs(partitionKey, new AbsBlobInfo[1] { blobInfo }, requestInfo);
	}

	public void ValidateBlobs(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		ValidateBlobsAsync(partitionKey, blobInfos, requestInfo).GetAwaiter().GetResult();
	}

	public async Task ValidateBlobsAsync(string partitionKey, IList<AbsBlobInfo> blobInfos, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			if (blobInfos == null || blobInfos.Count == 0)
			{
				Log.WriteTag(21537300u, Log.Tag.BlobStore, Log.Level.Info, "Calling ValidateBlobs() with empty blob infos.");
				return;
			}
			HostRequestMetrics metrics = requestInfo.HostRequestMetrics;
			Interlocked.Add(ref metrics.ValidateBlobGroupsCount, blobInfos.Count);
			Log.WriteTag(21537301u, Log.Tag.BlobStore, Log.Level.Info, "Validate {0} blobs from partition {1}", blobInfos.Count, partitionKey);
			RequestConditions conditions = requestInfo.RequestConditions;
			ValidateBlobsFixMode blobFixMode = conditions.NonLocalBlobAccessMode;
			using (metrics.GetTimeCounter(requestInfo.HostRequestId, MetricsType.ValidateBlobsElapsed, blobInfos.Count))
			{
				if (conditions.TryLoadingAltCredUsingAccountSas && blobFixMode == ValidateBlobsFixMode.TouchBlobsUsingAltCreds && string.IsNullOrWhiteSpace(requestInfo.RequestConditions.AltCredTouchSourceLocator))
				{
					conditions.TryLoadingAltCredUsingAccountSas = false;
				}
				conditions.GetReadBlobInfoOnly = true;
				List<AsyncBlobTaskParams> asyncBlobValidateTaskParams = new List<AsyncBlobTaskParams>();
				foreach (AbsBlobInfo blobInfo in blobInfos)
				{
					AbsInfo absInfo = blobInfo.AbsInfo;
					absInfo.Partition = partitionKey;
					BlobContainerGroup currentBlobContainerGroup = GetCurrentBlobContainerGroup(absInfo, raiseEscalation: true);
					if (currentBlobContainerGroup == null)
					{
						string message = string.Format(CultureInfo.InvariantCulture, "[Blob={0}] [AbsLocatorId={1}] will not fit in the current pool. [PoolSize={2}]", new object[3] { blobInfo.ExtendedInfoForLog, blobInfo.AbsLocatorId, BlobContainerGroups.Count });
						blobInfo.Result.ErrorCode = ErrorCodes.IncorrectHostContainerConfig;
						blobInfo.Result.Exception = new InvalidOperationException(message);
						continue;
					}
					if (blobInfo.AbsLocatorId == GetLocatorId(blobInfo.AbsInfo))
					{
						Log.WriteTag(21537302u, Log.Tag.BlobStore, Log.Level.Error, "AbsLocatorId on blob is already the same as current blob store: [AbsLocatorId: {0}]", blobInfo.AbsLocatorId);
					}
					asyncBlobValidateTaskParams.Add(new AsyncBlobTaskParams
					{
						BlobInfo = blobInfo,
						ContainerGroup = currentBlobContainerGroup
					});
				}
				int maxParallelBlobOperations = conditions.MaxConcurrentBlobOperations;
				SemaphoreSlim validateLimiter = new SemaphoreSlim(maxParallelBlobOperations);
				try
				{
					IEnumerable<Task> validateBlobTasks = ((IEnumerable<AsyncBlobTaskParams>)asyncBlobValidateTaskParams).Select((Func<AsyncBlobTaskParams, Task>)async delegate(AsyncBlobTaskParams info)
					{
						try
						{
							await validateLimiter.WaitAsync().ConfigureAwait(continueOnCapturedContext: false);
							HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
							await ValidateBlobInfoAsync(info, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
							HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
						}
						finally
						{
							Utils.NoThrowSemaphoreRelease(validateLimiter, "ValidateLimiter");
						}
					});
					await Task.WhenAll(validateBlobTasks).ConfigureAwait(continueOnCapturedContext: false);
				}
				finally
				{
					if (validateLimiter != null)
					{
						((IDisposable)validateLimiter).Dispose();
					}
				}
			}
			requestInfo.RequestSummary.Status = (blobInfos.Any((AbsBlobInfo blobInfo) => blobInfo.Result.ErrorCode != ErrorCodes.Nil) ? RequestSummary.StatusEnum.HaveFailures : RequestSummary.StatusEnum.Nil);
		}
	}

	private async Task ValidateBlobInfoAsync(AsyncBlobTaskParams info, RequestInfo requestInfo)
	{
		ValidateBlobsFixMode blobFixMode = requestInfo.RequestConditions.NonLocalBlobAccessMode;
		string curAbsLocatorId = info.BlobInfo.AbsLocatorId ?? string.Empty;
		bool isSpeculativeBlobNotFound = requestInfo.RequestConditions.UseSpeculativeBlobNotFoundForValidation && !IsLocatorInStore(curAbsLocatorId) && !curAbsLocatorId.EndsWith("F", StringComparison.OrdinalIgnoreCase) && !curAbsLocatorId.EndsWith("FailedToPopulate", StringComparison.OrdinalIgnoreCase);
		if (!isSpeculativeBlobNotFound)
		{
			await info.ContainerGroup.ValidateBlobAsync(info.BlobInfo.AbsInfo, info.BlobInfo.Result, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			info.BlobInfo.Result.ErrorCode = ErrorCodes.BlobNotFound;
			info.BlobInfo.Result.ChainedErrorCode = ErrorCodes.SpeculativeBlobNotFound;
			info.BlobInfo.Result.Exception = new ErrorException(ErrorCodes.SpeculativeBlobNotFound, "Speculative BlobNotFound for moved blob");
		}
		HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
		if (info.BlobInfo.Result.ErrorCode == ErrorCodes.Nil)
		{
			info.BlobInfo.AbsLocatorId = GetLocatorId(info.BlobInfo.AbsInfo);
			return;
		}
		if (curAbsLocatorId == string.Empty)
		{
			info.BlobInfo.AbsLocatorId = "F";
		}
		else if (isSpeculativeBlobNotFound)
		{
			info.BlobInfo.AbsLocatorId = string.Join(";", curAbsLocatorId, "F");
		}
		if (info.BlobInfo.Result.ErrorCode != ErrorCodes.BlobNotFound && info.BlobInfo.Result.ErrorCode != ErrorCodes.NearBlobNotFound && info.BlobInfo.Result.ErrorCode != ErrorCodes.FarBlobNotFound)
		{
			return;
		}
		if (blobFixMode == ValidateBlobsFixMode.None)
		{
			Log.WriteTag(22086167u, Log.Tag.BlobStore, Log.Level.Verbose, "Not fixing [Blob={0}]", info.BlobInfo.ExtendedInfoForLog);
			return;
		}
		if ((info.BlobInfo.Result.ErrorCode != ErrorCodes.NearBlobNotFound && info.BlobInfo.Result.ErrorCode != ErrorCodes.FarBlobNotFound) || (info.BlobInfo.Result.ChainedErrorCode != ErrorCodes.Nil && info.BlobInfo.Result.ChainedErrorCode != ErrorCodes.ReadIncrementallyDeletedBlob) || !info.BlobInfo.AbsInfo.LastModifiedTimeUtc.HasValue || !(info.BlobInfo.AbsInfo.LastModifiedTimeUtc <= DateTime.UtcNow.Add(requestInfo.RequestConditions.OneSideMissingBlobFixCutOffDuration)))
		{
			await FixMissingBlobAsync(info, blobFixMode, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
		}
		else
		{
			await FixOneSideMissingBlobAsync(info, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
		}
		if (!HostServices.Singleton.IsKillSwitchActivated(c_tryValidatingBlobOnOverwriteFailureKillSwitch, "05/04/2018", "SNAP_Abs_ValidateOnOverwriteFailure") && info.BlobInfo.Result.ErrorCode == ErrorCodes.AttemptToOverwriteExistingBlob)
		{
			info.BlobInfo.Result = new BlobOperationResult();
			await info.ContainerGroup.ValidateBlobAsync(info.BlobInfo.AbsInfo, info.BlobInfo.Result, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
			if (info.BlobInfo.Result.ErrorCode == ErrorCodes.Nil)
			{
				info.BlobInfo.AbsLocatorId = GetLocatorId(info.BlobInfo.AbsInfo);
			}
		}
	}

	private async Task FixOneSideMissingBlobAsync(AsyncBlobTaskParams info, RequestInfo requestInfo)
	{
		BlobContainer missingSideContainer;
		BlobContainer availableSideContainer;
		if (info.BlobInfo.Result.ErrorCode == ErrorCodes.NearBlobNotFound)
		{
			missingSideContainer = BlobContainerGroups[info.BlobInfo.AbsInfo.ContainerIndex].NearContainer;
			availableSideContainer = BlobContainerGroups[info.BlobInfo.AbsInfo.ContainerIndex].FarContainer;
		}
		else
		{
			missingSideContainer = BlobContainerGroups[info.BlobInfo.AbsInfo.ContainerIndex].FarContainer;
			availableSideContainer = BlobContainerGroups[info.BlobInfo.AbsInfo.ContainerIndex].NearContainer;
		}
		if (info.BlobInfo.Result.ChainedErrorCode == ErrorCodes.ReadIncrementallyDeletedBlob)
		{
			ErrorCodes errorCode = info.BlobInfo.Result.ErrorCode;
			await availableSideContainer.UnmarkIncrementallyDeletedAsync(info.BlobInfo, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
			info.BlobInfo.Result.ErrorCode = errorCode;
			Log.WriteTag(34373835u, Log.Tag.BlobStore, Log.Level.Info, "Successfully unmarked incrementally deleted [Blob={0}]", info.BlobInfo.ExtendedInfoForLog);
		}
		Log.WriteTag(23455877u, Log.Tag.BlobStore, Log.Level.Error, "Fixing one-sided missing [Blob={0}]. Copying from [Source={1}|{2}] to [Target={3}|{4}]", missingSideContainer.GetExtendedInfo(info.BlobInfo.AbsInfo), availableSideContainer.ContainerAccountName, availableSideContainer.ContainerName, missingSideContainer.ContainerAccountName, missingSideContainer.ContainerName);
		await DownloadAndUploadBlobsToSameContainerIndex(info.ContainerGroup, info.BlobInfo, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
	}

	private async Task TouchBlobFromAlternateCreds(BlobContainer altCredContainer, AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		BlobOperationResult result = new BlobOperationResult();
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			Log.WriteTag(21537307u, Log.Tag.BlobStore, Log.Level.Verbose, "Touching [Blob={0}] using [AltCredContainer={1}|{2}] for log-based copy", blobInfo.ExtendedInfoForLog, altCredContainer.ContainerAccountName, altCredContainer.ContainerName);
			using BlobValidateOperationContext context = new BlobValidateOperationContext(requestInfo, result);
			await altCredContainer.GetBlobAsync(blobInfo.AbsInfo, null, result, requestInfo, 0, context).ConfigureAwait(continueOnCapturedContext: false);
			HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
			if (result.ErrorCode != ErrorCodes.Nil)
			{
				blobInfo.Result = result;
			}
		}
	}

	public IList<AbsBlobInfo> CompressAndUpload(string partition, IList<AbsBlobInfo> readAbsBlobInfos, CompressionInfo.CompressionType compressionType, uint compressionLevel, Guid hostRequestId, bool verifyCompressedBlobs)
	{
		bool useSiteKeyData = !string.IsNullOrWhiteSpace(readAbsBlobInfos[0].AbsInfo.SiteKeyId);
		RequestInfo requestInfo = new RequestInfo(null, hostRequestId);
		requestInfo.RequestConditions.UseSiteKeyData = useSiteKeyData;
		GetBlobs(partition, readAbsBlobInfos, requestInfo);
		HostServices.Singleton.StartLoggingCorrelationId(hostRequestId);
		RequestInfo requestInfo2 = new RequestInfo(null, hostRequestId);
		requestInfo2.RequestConditions.MaxDurationToken = CancellationToken.None;
		requestInfo2.RequestConditions.CompressionType = compressionType;
		requestInfo2.RequestConditions.RecompressionJob = true;
		requestInfo2.RequestConditions.CompressionLevel = compressionLevel;
		requestInfo2.RequestConditions.UseSiteKeyData = useSiteKeyData;
		List<AbsBlobInfo> list = new List<AbsBlobInfo>();
		foreach (AbsBlobInfo readAbsBlobInfo in readAbsBlobInfos)
		{
			if (readAbsBlobInfo.Result.ErrorCode == ErrorCodes.Nil)
			{
				list.Add(AbsBlobInfo.ForWrite(readAbsBlobInfo.Data));
				continue;
			}
			Log.WriteTag(25523420u, Log.Tag.BlobStore, Log.Level.Error, "Could not download blob for compression. [Blob={0}] [ErrorCode={1}] Error: {2}", readAbsBlobInfo.ExtendedInfoForLog, readAbsBlobInfo.Result.ErrorCode, readAbsBlobInfo.Result.Exception);
			list.Add(null);
		}
		WriteBlobs(partition, list.Where((AbsBlobInfo x) => x != null).ToArray(), requestInfo2);
		if (verifyCompressedBlobs)
		{
			List<AbsBlobInfo> list2 = new List<AbsBlobInfo>();
			foreach (AbsBlobInfo item2 in list)
			{
				AbsBlobInfo item = ((item2 == null || item2.Result.ErrorCode != ErrorCodes.Nil) ? null : AbsBlobInfo.ForGet(item2.AbsId, item2.AbsInfoStream, new MemoryStream()));
				list2.Add(item);
			}
			GetBlobs(partition, list2.Where((AbsBlobInfo x) => x != null).ToArray(), requestInfo);
			for (int num = 0; num < list2.Count; num = checked(num + 1))
			{
				if (list2[num] != null)
				{
					string mD5Hash = AbsCrypto.GetMD5Hash(list2[num].Data);
					string mD5Hash2 = AbsCrypto.GetMD5Hash(readAbsBlobInfos[num].Data);
					if (mD5Hash2 != mD5Hash)
					{
						Log.WriteTag(25523421u, Log.Tag.BlobStore, Log.Level.Error, "Compressed blob did not match original blob MD5. Docstream will not be updated with compressed blob. Original MD5: {0} Compressed MD5: {1}", mD5Hash2, mD5Hash);
						list[num].Result.ErrorCode = ErrorCodes.BlobCompressionError;
					}
					list2[num].Data.Dispose();
				}
			}
		}
		return list;
	}

	private async Task DownloadAndUploadBlobsToSameContainerIndex(BlobContainerGroup altCredGroup, AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			BlobContainerGroup targetContainerGroup = GetCurrentBlobContainerGroup(blobInfo.AbsInfo, raiseEscalation: true);
			if (targetContainerGroup == null)
			{
				string message = string.Format(CultureInfo.InvariantCulture, "[Blob={0}] [AbsLocatorId={1}] will not fit in the current pool. [PoolSize={2}]", new object[3] { blobInfo.ExtendedInfoForLog, blobInfo.AbsLocatorId, BlobContainerGroups.Count });
				blobInfo.Result.ErrorCode = ErrorCodes.IncorrectHostContainerConfig;
				blobInfo.Result.Exception = new InvalidOperationException(message);
				return;
			}
			using Stream getBlobStm = HostServices.Singleton.AllocateTemporaryStream(0);
			AbsInfo getBlobAbsInfo = new AbsInfo(blobInfo.AbsInfo.Partition, blobInfo.AbsInfo.ContainerIndex, blobInfo.AbsInfo.AbsId, null, null);
			BlobOperationResult readResult = new BlobOperationResult();
			await altCredGroup.GetBlobAsync(getBlobAbsInfo, getBlobStm, readResult, new RequestInfo(null, requestInfo.HostRequestId)
			{
				RequestConditions = 
				{
					NearContainerReadDelayMilliseconds = 0,
					FarContainerReadDelayMilliseconds = 0
				}
			}).ConfigureAwait(continueOnCapturedContext: false);
			HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
			if (readResult.ErrorCode != ErrorCodes.Nil)
			{
				Log.WriteTag(22086169u, Log.Tag.BlobStore, Log.Level.Error, "Could not download [Blob={0}] using [AlternateCredsPrimary={1}] or [AlternateCredsDR={2}] during validation. [ErrorCode={3}] Error: {4}", blobInfo.ExtendedInfoForLog, blobInfo.AlternateCredUriForLog(ContainerGroupMemberType.NearContainer), blobInfo.AlternateCredUriForLog(ContainerGroupMemberType.FarContainer), readResult.ErrorCode, readResult.Exception);
				blobInfo.Result = readResult;
				return;
			}
			_ = readResult.ContentMD5;
			string calculatedMD5 = AbsCrypto.GetMD5Hash(getBlobStm);
			if (calculatedMD5 != readResult.ContentMD5)
			{
				string message2 = string.Format(CultureInfo.InvariantCulture, "Content MD5 mismatch during [Blob={0}] download. [ReadMD5={1}] [CalculatedMD5={2}]", new object[3] { blobInfo.ExtendedInfoForLog, readResult.ContentMD5, calculatedMD5 });
				Log.WriteTag(23455878u, Log.Tag.BlobStore, Log.Level.Error, message2);
				blobInfo.Result.ErrorCode = ErrorCodes.ContentMD5Mismatch;
				blobInfo.Result.Exception = new InvalidDataException(message2);
				return;
			}
			Utils.ResetStream(getBlobStm);
			BlobOperationResult writeResult = new BlobOperationResult();
			RequestInfo writeRequestInfo = new RequestInfo(null, requestInfo.HostRequestId)
			{
				RequestConditions = 
				{
					MaxDurationToken = CancellationToken.None,
					CompressionLevel = 0u,
					CompressionType = CompressionInfo.CompressionType.None,
					DeleteUploadedBlobOnFailure = false,
					UseSiteKeyData = false
				}
			};
			if (blobInfo.Result.ErrorCode == ErrorCodes.BlobNotFound)
			{
				await targetContainerGroup.WriteBlobAsync(getBlobAbsInfo, getBlobStm, writeResult, writeRequestInfo).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
			}
			else if (blobInfo.Result.ErrorCode == ErrorCodes.NearBlobNotFound || blobInfo.Result.ErrorCode == ErrorCodes.FarBlobNotFound)
			{
				BlobContainer failedContainer = ((blobInfo.Result.ErrorCode == ErrorCodes.NearBlobNotFound) ? targetContainerGroup.NearContainer : targetContainerGroup.FarContainer);
				using BlobWriteOperationContext writeContext = new BlobWriteOperationContext(writeRequestInfo, getBlobStm, writeResult);
				await failedContainer.WriteBlobAsync(getBlobAbsInfo, getBlobStm, writeResult, writeRequestInfo, 0, writeContext).ConfigureAwait(continueOnCapturedContext: false);
				HostServices.Singleton.StartLoggingCorrelationId(requestInfo.HostRequestId);
			}
			if (writeResult.ErrorCode != ErrorCodes.Nil)
			{
				Log.WriteTag(22086170u, Log.Tag.BlobStore, Log.Level.Error, "Could not upload [Blob={0}] into [TargetNearContainer={1}] [TargetFarContainer={2}] during validation. [ErrorCode={3}] Error: {4}", blobInfo.ExtendedInfoForLog, targetContainerGroup.NearContainer.Locator, targetContainerGroup.FarContainer.Locator, writeResult.ErrorCode, writeResult.Exception);
				blobInfo.Result = writeResult;
				return;
			}
			if (readResult.ContentMD5 != writeResult.ContentMD5)
			{
				string message3 = string.Format(CultureInfo.InvariantCulture, "Content MD5 mismatch during [Blob={0}] upload. [ReadMD5={1}] [WroteMD5={2}]", new object[3] { blobInfo.ExtendedInfoForLog, readResult.ContentMD5, writeResult.ContentMD5 });
				Log.WriteTag(22086171u, Log.Tag.BlobStore, Log.Level.Error, message3);
				blobInfo.Result.ErrorCode = ErrorCodes.FailedUploadConsistencyCheck;
				blobInfo.Result.Exception = new InvalidDataException(message3);
				return;
			}
			HostRequestMetrics metrics = requestInfo.HostRequestMetrics;
			Interlocked.Increment(ref metrics.ValidateBlobGroupsSuccessCount);
			bool updateResultAndLocator = false;
			if (blobInfo.Result.ErrorCode == ErrorCodes.BlobNotFound)
			{
				updateResultAndLocator = true;
			}
			else if ((blobInfo.Result.ErrorCode == ErrorCodes.NearBlobNotFound || blobInfo.Result.ErrorCode == ErrorCodes.FarBlobNotFound) && (blobInfo.Result.ChainedErrorCode == ErrorCodes.Nil || blobInfo.Result.ChainedErrorCode == ErrorCodes.ReadIncrementallyDeletedBlob))
			{
				updateResultAndLocator = true;
			}
			if (updateResultAndLocator)
			{
				blobInfo.Result = writeResult;
				blobInfo.AbsLocatorId = GetLocatorId(blobInfo.AbsInfo);
			}
		}
	}

	private async Task FixMissingBlobAsync(AsyncBlobTaskParams info, ValidateBlobsFixMode blobFixMode, RequestInfo requestInfo)
	{
		AbsBlobInfo blobInfo = info.BlobInfo;
		BlobContainerGroup currentStoreGroup = info.ContainerGroup;
		using (Log.LogContext.Create(requestInfo.HostRequestId))
		{
			Log.WriteTag(22086172u, Log.Tag.BlobStore, Log.Level.Verbose, "Using [ValidateBlobsFixMode={0}] for fixing [Blob={1}]", blobFixMode, blobInfo.ExtendedInfoForLog);
			BlobContainerGroup altCredGroup = GetBlobContainerGroup(blobInfo, requestInfo);
			if (altCredGroup == null || altCredGroup == currentStoreGroup)
			{
				blobInfo.Result.ErrorCode = ErrorCodes.AlternateCredentialsMissing;
				blobInfo.Result.Exception = new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Can not fix [Blob={0}] [AbsLocatorId={1}] using alternate creds. No alternate creds provided", new object[2] { blobInfo.ExtendedInfoForLog, blobInfo.AbsLocatorId }));
				return;
			}
			BlobContainer altCredPrimaryContainer = altCredGroup.NearContainer;
			BlobContainer altCredDRContainer = altCredGroup.FarContainer;
			if (!string.IsNullOrWhiteSpace(blobInfo.AbsLocatorId) && !blobInfo.AbsLocatorId.Equals("FailedToPopulate", StringComparison.OrdinalIgnoreCase) && !blobInfo.AbsLocatorId.Equals("F", StringComparison.OrdinalIgnoreCase) && !blobInfo.AbsLocatorId.Contains(altCredDRContainer.Locator) && !blobInfo.AbsLocatorId.Contains(altCredPrimaryContainer.Locator))
			{
				Log.WriteTag(21537306u, Log.Tag.BlobStore, Log.Level.Warning, "Might not be able to fix [Blob={0}] using alternate creds. None of the [AltCredPrimary={1}] or [AltCredDR={2}] match with [OriginalLocator={3}]", blobInfo.ExtendedInfoForLog, blobInfo.AlternateCredUriForLog(ContainerGroupMemberType.NearContainer), blobInfo.AlternateCredUriForLog(ContainerGroupMemberType.FarContainer), blobInfo.AbsLocatorId);
			}
			switch (blobFixMode)
			{
			case ValidateBlobsFixMode.TouchBlobsUsingAltCreds:
			{
				string locatorPrefixCheck = LocatorPrefix + ";";
				if (!locatorPrefixCheck.Contains(altCredPrimaryContainer.Locator + ";"))
				{
					await TouchBlobFromAlternateCreds(altCredPrimaryContainer, blobInfo, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
				}
				else
				{
					await TouchBlobFromAlternateCreds(altCredDRContainer, blobInfo, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
				}
				break;
			}
			case ValidateBlobsFixMode.DownloadAndUploadBlobsToSameContainerIndex:
				await DownloadAndUploadBlobsToSameContainerIndex(altCredGroup, blobInfo, requestInfo).ConfigureAwait(continueOnCapturedContext: false);
				break;
			}
		}
	}

	private BlobStoreCapacityConfig GetCapacityConfig(AbsHostRuntimeReadOnlyConfig hostRuntimeConfig, ulong maxAllowedFilledSize)
	{
		try
		{
			return new BlobStoreCapacityConfig(hostRuntimeConfig.CapacityMetrics, new HashSet<string>(hostRuntimeConfig.BlockedStorageAccounts), Utils.GetStorageAccountGroups(BlobContainerGroups), maxAllowedFilledSize);
		}
		catch (Exception ex)
		{
			Log.WriteTag(9193423u, Log.Tag.BlobStore, Log.Level.Error, "Initializeing blob store capacity config failed:{0}", ex);
		}
		return new BlobStoreCapacityConfig();
	}

	public virtual List<Uri> GenerateListOfPrimaryReadCredentials(ref DateTime ExpirationDate)
	{
		throw new NotImplementedException("This is not implemented in current blobstore");
	}

	public virtual List<Uri> GenerateListOfDRReadCredentials(ref DateTime ExpirationDate)
	{
		throw new NotImplementedException("This is not implemented in current blobstore");
	}

	private BlobContainerGroup GetCurrentBlobContainerGroup(AbsInfo absInfo)
	{
		return GetCurrentBlobContainerGroup(absInfo, raiseEscalation: false);
	}

	private BlobContainerGroup GetCurrentBlobContainerGroup(AbsInfo absInfo, bool raiseEscalation)
	{
		if (absInfo.ContainerIndex >= BlobContainerGroups.Count)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "AbsInfo ContainerIndex is not compatible with current account pool. [CurrentCredPoolSize={0}], Trying to access [Blob={1}]", new object[2] { BlobContainerGroups.Count, absInfo.ExtendedInfoForLog });
			Log.Level level = ((!raiseEscalation) ? Log.Level.Verbose : Log.Level.Critical);
			Log.WriteTag(24991494u, Log.Tag.BlobStore, level, text);
			if (raiseEscalation)
			{
				HostServices.Singleton.RaiseEscalation("AbsCredsInsufficient", "Insufficient Abs creds to fetch blob from given ContainerIndex", text, new Dictionary<string, string>
				{
					{ "BlobInfo", absInfo.ExtendedInfoForLog },
					{ "SiteId", absInfo.Partition }
				}, throwException: false);
			}
			return null;
		}
		return BlobContainerGroups[absInfo.ContainerIndex];
	}

	private static BlobContainerGroup GetAlternateCredGroupFromRuntimeConfig(AbsBlobInfo blobInfo, Guid requestId)
	{
		AbsHostRuntimeReadOnlyConfig absRuntimeConfig = HostServices.Singleton.GetAbsRuntimeConfig(requestId);
		if (absRuntimeConfig != null)
		{
			Tuple<Uri, Uri> accountReadSASs = absRuntimeConfig.GetAccountReadSASs(blobInfo.AbsLocatorId, blobInfo.AbsInfo.ContainerIndex, requestId);
			if (accountReadSASs != null && accountReadSASs.Item1 != null && accountReadSASs.Item2 != null)
			{
				BlobContainer nearContainer = Utils.CreateAltCredContainerUsingUri(blobInfo, ContainerGroupMemberType.NearContainer, accountReadSASs.Item1);
				BlobContainer farContainer = Utils.CreateAltCredContainerUsingUri(blobInfo, ContainerGroupMemberType.FarContainer, accountReadSASs.Item2);
				return new BlobContainerGroup(nearContainer, farContainer);
			}
		}
		return null;
	}

	internal static void ValidateAbsContainerPool(AbsContainerPool pool)
	{
		if (pool == null)
		{
			throw new ErrorException(ErrorCodes.IncorrectHostContainerConfig, "Container pool is null.");
		}
		if (pool.Containers == null || !pool.Containers.Any())
		{
			throw new ErrorException(ErrorCodes.IncorrectHostContainerConfig, "pool has no containers");
		}
		foreach (AbsContainer container in pool.Containers)
		{
			if (!string.IsNullOrWhiteSpace(container.DeleteCred) || !string.IsNullOrWhiteSpace(container.ListCred))
			{
				throw new ErrorException(ErrorCodes.IncorrectHostContainerConfig, string.Format(CultureInfo.InvariantCulture, "[Container={0}] should have ONLY read and write creds", new object[1] { container.Uri.ForLog() }));
			}
		}
	}

	private BlobContainerGroup GetBlobContainerGroup(AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		BlobContainerGroup currentBlobContainerGroup = GetCurrentBlobContainerGroup(blobInfo.AbsInfo);
		if (currentBlobContainerGroup != null && IsLocatorInStore(blobInfo.AbsLocatorId))
		{
			return currentBlobContainerGroup;
		}
		if (!string.IsNullOrWhiteSpace(blobInfo.AbsLocatorId) && requestInfo.RequestConditions.TryLoadingAltCredUsingAccountSas)
		{
			BlobContainerGroup accountSasAlternateCredGroup = GetAccountSasAlternateCredGroup(currentBlobContainerGroup, blobInfo, requestInfo);
			if (accountSasAlternateCredGroup != null)
			{
				return accountSasAlternateCredGroup;
			}
			HostServices.Singleton.RaiseEscalation("AbsAccountSASsNotAvailable", "Abs account SASs not available", "Abs account SASs not available for locator " + blobInfo.AbsLocatorId, new Dictionary<string, string>
			{
				{ "BlobInfo", blobInfo.ExtendedInfoForLog },
				{ "AbsLocatorId", blobInfo.AbsLocatorId },
				{ "SiteId", blobInfo.Partition }
			}, throwException: false);
		}
		BlobContainer alternateDRContainer = Utils.GetAlternateDRContainer(blobInfo);
		if (alternateDRContainer == null)
		{
			return currentBlobContainerGroup;
		}
		BlobContainerGroup blobContainerGroup = null;
		BlobContainer alternatePrimaryContainer = Utils.GetAlternatePrimaryContainer(blobInfo);
		if (alternatePrimaryContainer == null)
		{
			if (currentBlobContainerGroup == null)
			{
				return null;
			}
			blobContainerGroup = new BlobContainerGroup(currentBlobContainerGroup.NearContainer, alternateDRContainer);
		}
		else
		{
			blobContainerGroup = new BlobContainerGroup(alternatePrimaryContainer, alternateDRContainer);
			blobInfo.AbsInfo.UsingPrimaryAltCreds = true;
		}
		blobInfo.AbsInfo.UsingDRAltCreds = true;
		return blobContainerGroup;
	}

	private BlobContainerGroup GetAccountSasAlternateCredGroup(BlobContainerGroup currentContainerGroup, AbsBlobInfo blobInfo, RequestInfo requestInfo)
	{
		BlobContainerGroup alternateCredGroupFromRuntimeConfig = GetAlternateCredGroupFromRuntimeConfig(blobInfo, requestInfo.HostRequestId);
		if (alternateCredGroupFromRuntimeConfig == null)
		{
			return null;
		}
		if (currentContainerGroup != null && requestInfo.RequestConditions.NonLocalBlobAccessMode == ValidateBlobsFixMode.TouchBlobsUsingAltCreds && !string.IsNullOrWhiteSpace(requestInfo.RequestConditions.AltCredTouchSourceLocator))
		{
			BlobContainer blobContainer = null;
			if (alternateCredGroupFromRuntimeConfig.NearContainer.Locator == requestInfo.RequestConditions.AltCredTouchSourceLocator)
			{
				blobContainer = alternateCredGroupFromRuntimeConfig.NearContainer;
			}
			else if (alternateCredGroupFromRuntimeConfig.FarContainer.Locator == requestInfo.RequestConditions.AltCredTouchSourceLocator)
			{
				blobContainer = alternateCredGroupFromRuntimeConfig.FarContainer;
			}
			if (blobContainer != null)
			{
				blobInfo.AbsInfo.UsingPrimaryAltCreds = false;
				blobInfo.AbsInfo.UsingDRAltCreds = true;
				return blobInfo.AccountSASReadAltContainerGroup = new BlobContainerGroup(currentContainerGroup.NearContainer, blobContainer);
			}
		}
		blobInfo.AbsInfo.UsingPrimaryAltCreds = true;
		blobInfo.AbsInfo.UsingDRAltCreds = true;
		blobInfo.AccountSASReadAltContainerGroup = alternateCredGroupFromRuntimeConfig;
		return alternateCredGroupFromRuntimeConfig;
	}
}
