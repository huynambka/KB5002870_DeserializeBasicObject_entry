using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.MigrationBroker;

internal class MigrationBrokerService
{
	private sealed class AddInputQueueSync
	{
	}

	private const string SsaPropertyMigrationAclMappingDisabled = "MigrationAclMapper_Disabled";

	private const int QueueAddTimeoutMillis = 10000;

	private const int BackoffSeconds = 5;

	private bool migrationAclMappingDisabled;

	private readonly MigrationBrokerConfiguration configuration;

	private readonly IContentPushHelper contentPushHelper;

	private readonly ConcurrentDictionary<string, PerformanceCountedQueue<AzureFeedingItem>> inputQueues;

	private readonly PerformanceCountedQueue<AzureFeedingItem> outputQueue;

	private readonly AddInputQueueSync AddInputQueueSyncObject = new AddInputQueueSync();

	private readonly PerformanceCounter performanceCounter;

	private readonly string NodeName;

	private readonly CancellationTokenSource tokenSource;

	private readonly TaskScheduler taskScheduler;

	private bool MinimalLoadRunMode = true;

	internal int OutputQueueSize => outputQueue.Count;

	internal MigrationBrokerService(IThreadManager manager, MigrationBrokerConfiguration configuration, IContentPushHelper contentPushHelper, string nodeName = "")
	{
		NodeName = nodeName;
		outputQueue = new PerformanceCountedQueue<AzureFeedingItem>(4096, nodeName, PerformanceCountedQueue<AzureFeedingItem>.QueueDirection.Out);
		inputQueues = new ConcurrentDictionary<string, PerformanceCountedQueue<AzureFeedingItem>>();
		tokenSource = new CancellationTokenSource();
		performanceCounter = PerformanceCounter.CreateInstance(nodeName, (Category)7);
		taskScheduler = new TaskScheduler(manager, configuration.SystemIdentifier, tokenSource);
		this.contentPushHelper = contentPushHelper;
		this.configuration = configuration;
		migrationAclMappingDisabled = this.contentPushHelper.GetSearchConfigurationBoolProperty("MigrationAclMapper_Disabled", defaultValue: false);
		ULS.SendTraceTag(17182806u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker {0}: migrationAclMappingDisabled = {1}", new object[2] { configuration.SystemIdentifier, migrationAclMappingDisabled });
		CreateWorkerThreads(0, 1);
	}

	private void CreateWorkerThreads(int currentThreadCount, int numThreadsToCreate)
	{
		performanceCounter.Set((Counter)241, (long)(currentThreadCount + numThreadsToCreate));
		performanceCounter.Set((Counter)245, (long)(currentThreadCount + numThreadsToCreate));
		for (int i = 0; i < numThreadsToCreate; i++)
		{
			string name = "Fetcher#" + (currentThreadCount + i);
			string name2 = "SendUpdates#" + (currentThreadCount + i);
			taskScheduler.RunActionInLoop(GetWork, name);
			taskScheduler.RunActionInLoop(SendUpdates, name2);
		}
	}

	internal TaskScheduler GetTaskScheduler()
	{
		return taskScheduler;
	}

	internal List<AzureFeedingItem> SendDocuments(List<AzureFeedingItem> items)
	{
		List<AzureFeedingItem> list = new List<AzureFeedingItem>(10);
		List<AzureFeedingItem> list2;
		if (items.Any((AzureFeedingItem item) => item.IsThrottled && item.Status.RetryAfter > DateTime.UtcNow))
		{
			list2 = new List<AzureFeedingItem>(10);
			foreach (AzureFeedingItem item in items)
			{
				if (item.IsThrottled && item.Status.RetryAfter > DateTime.UtcNow)
				{
					list.Add(item);
				}
				else
				{
					list2.Add(item);
				}
			}
		}
		else
		{
			list2 = items;
		}
		if (list2.Count > 0)
		{
			List<AzureFeedingItem> list3 = new List<AzureFeedingItem>(list2.Count);
			foreach (AzureFeedingItem item2 in list2)
			{
				try
				{
					if (!migrationAclMappingDisabled && !item2.IsExternalContent() && !item2.AclMapped && !string.IsNullOrEmpty(item2.Content))
					{
						string contentAclMapped = contentPushHelper.TransformJsonDocumentForFeedingMigration(item2.TenantId, item2.Content);
						item2.SetContentAclMapped(contentAclMapped);
					}
					item2.Reencrypt();
					list3.Add(item2);
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(20460608u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Migration Broker {0} - Failed to reencrypt document with id {1}, will put it in output queue. Egress queue has {2} items before adding. Exception: {3}", new object[4] { configuration.SystemIdentifier, item2.DocumentId, outputQueue.Count, ex });
					item2.Status = AzureFeedingStatus.TransientError(item2.TargetContentFarm, item2.IndexSystem, "Failed to reencrypt document");
					if (!outputQueue.TryAdd(item2, 10000, tokenSource.Token))
					{
						ULS.SendTraceTag(20460609u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Migration Broker {0} - Could not put item back in Output queue, current count {1}", new object[2] { configuration.SystemIdentifier, outputQueue.Count });
					}
				}
			}
			if (!list3.Any())
			{
				return list;
			}
			int num = 0;
			int num2 = 5;
			int num3 = 2;
			Exception ex2 = null;
			while (++num <= num2)
			{
				try
				{
					configuration.IndexingApi.SendDocuments(configuration.SystemIdentifier, list3);
				}
				catch (TimeoutException ex3)
				{
					if (num < num2)
					{
						ULS.SendTraceTag(20460610u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Migration Broker {0} - Got a timeout while sending documents to SCS, will sleep for {2} minutes and retry {1} more times", new object[3]
						{
							configuration.SystemIdentifier,
							num2 - num,
							num3
						});
						Thread.Sleep(TimeSpan.FromMinutes(num3));
					}
					else
					{
						ex2 = ex3;
					}
					goto IL_02ce;
				}
				catch (Exception ex4)
				{
					ex2 = ex4;
					goto IL_02ce;
				}
				break;
				IL_02ce:
				if (ex2 == null)
				{
					continue;
				}
				ULS.SendTraceTag(20460611u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Migration Broker {0} - Failed to send {1} documents to SCS, will put them in output queue. Egress queue has {2} items before adding. Exception: {3}", new object[4] { configuration.SystemIdentifier, list2.Count, outputQueue.Count, ex2 });
				foreach (AzureFeedingItem item3 in list3)
				{
					item3.Status = AzureFeedingStatus.TransientError(item3.TargetContentFarm, item3.IndexSystem, "Failed to send document to SCS");
					if (!outputQueue.TryAdd(item3, 10000, tokenSource.Token))
					{
						ULS.SendTraceTag(20460612u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Migration Broker {0} - Could not put item back in Output queue, current count {1}", new object[2] { configuration.SystemIdentifier, outputQueue.Count });
					}
				}
				ULS.SendTraceTag(17319497u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker {0} - Done putting items back in queue after failing to send {1} documents to SCS. Egress queue now has {2} items.", new object[3] { configuration.SystemIdentifier, list2.Count, outputQueue.Count });
				return list;
			}
			foreach (AzureFeedingItem item4 in list2)
			{
				if (item4.IsThrottled)
				{
					list.Add(item4);
					continue;
				}
				while (!outputQueue.TryAdd(item4, 10000, tokenSource.Token))
				{
					ULS.SendTraceTag(7979216u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Migration Broker {0}: Could not add work to Output queue, current count {1}", new object[2] { configuration.SystemIdentifier, OutputQueueSize });
				}
			}
		}
		return list;
	}

	internal void ProcessInputQueue(object parameterObject)
	{
		string text = (string)parameterObject;
		PerformanceCountedQueue<AzureFeedingItem> performanceCountedQueue = inputQueues[text];
		if (performanceCountedQueue.IsAddingCompleted)
		{
			throw new OperationCanceledException("queue closed");
		}
		List<AzureFeedingItem> list = performanceCountedQueue.TryTake(configuration.IndexingBatchSize, TimeSpan.FromSeconds(5.0), taskScheduler.Token);
		DateTime dateTime = DateTime.UtcNow.AddMinutes(15.0);
		while (true)
		{
			list = SendDocuments(list);
			if (list.Count == 0)
			{
				return;
			}
			ULS.SendTraceTag(17319498u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker {0}: Total {1} items were throttled for target farm {2}", new object[3] { configuration.SystemIdentifier, list.Count, text });
			DateTime utcNow = DateTime.UtcNow;
			if (utcNow > dateTime)
			{
				break;
			}
			DateTime dateTime2 = list.Min((AzureFeedingItem c) => c.Status.RetryAfter);
			if (dateTime2 > utcNow)
			{
				ULS.SendTraceTag(17319500u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker {0}: Total {1} items were throttled for target farm {2}. Sleeping.", new object[3] { configuration.SystemIdentifier, list.Count, text });
				Thread.Sleep(dateTime2 - utcNow);
			}
		}
		ULS.SendTraceTag(17319499u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Migration Broker {0}: Gave up trying to send documents. {1} throttled documents will be dropped and retried later.", new object[2] { configuration.SystemIdentifier, list.Count });
	}

	internal void GetWork()
	{
		if (taskScheduler.Token.IsCancellationRequested)
		{
			throw new OperationCanceledException("queue closed");
		}
		Stopwatch stopwatch = Stopwatch.StartNew();
		List<AzureFeedingItem> work = configuration.BackendApi.GetWork(configuration.MaxWorkItemsToRead);
		stopwatch.Stop();
		int count = work.Count;
		int num = work.Count((AzureFeedingItem item) => item.Status != null && item.Status.Status == AzureFeedingStatus.StatusType.Failure);
		performanceCounter.Increment((Counter)238, (long)count);
		performanceCounter.Increment((Counter)239, (long)count);
		performanceCounter.Increment((Counter)240, stopwatch.ElapsedMilliseconds, 1L);
		performanceCounter.Increment((Counter)246, (long)num);
		performanceCounter.Increment((Counter)247, (long)num);
		if (!work.Any())
		{
			tokenSource.Token.WaitHandle.WaitOne(TimeSpan.FromSeconds(5.0));
		}
		else if (MinimalLoadRunMode)
		{
			MinimalLoadRunMode = false;
			ULS.SendTraceTag(17904216u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker {0}: Got work items. Switching to normal load mode. Will create {1} worker threads", new object[2]
			{
				configuration.SystemIdentifier,
				configuration.NumAzureReadingIoThreads - 1
			});
			if (configuration.NumAzureReadingIoThreads > 1)
			{
				CreateWorkerThreads(1, configuration.NumAzureReadingIoThreads - 1);
			}
		}
		foreach (var item in work.GroupBy((AzureFeedingItem c) => c.TargetContentFarm, (string key, IEnumerable<AzureFeedingItem> i) => new
		{
			Key = key,
			TotalCount = i.Count()
		}))
		{
			PerformanceCountedQueue<AzureFeedingItem> orAddInputQueue = GetOrAddInputQueue(item.Key);
			if (orAddInputQueue.IsAddingCompleted)
			{
				throw new OperationCanceledException("queue closed");
			}
			ULS.SendTraceTag(7979217u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker {0}: Adding {1} new items to queue for target content farm '{2}'. Ingress queue has {3} items.", new object[4] { configuration.SystemIdentifier, item.TotalCount, item.Key, orAddInputQueue.Count });
		}
		foreach (AzureFeedingItem item2 in work)
		{
			if (item2.Status != null && item2.Status.Status == AzureFeedingStatus.StatusType.Failure)
			{
				while (!outputQueue.TryAdd(item2, 10000, tokenSource.Token))
				{
					ULS.SendTraceTag(7979218u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Migration Broker {0}: Could not add work to Output queue, current count {1}", new object[2] { configuration.SystemIdentifier, outputQueue.Count });
				}
				continue;
			}
			PerformanceCountedQueue<AzureFeedingItem> performanceCountedQueue = inputQueues[item2.TargetContentFarm];
			while (!performanceCountedQueue.TryAdd(item2, 10000, tokenSource.Token))
			{
				ULS.SendTraceTag(8458500u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Migration Broker {0}: Could not add work to Ingress queue for target content farm '{1}', current count {2}", new object[3] { configuration.SystemIdentifier, item2.TargetContentFarm, performanceCountedQueue.Count });
			}
		}
	}

	internal void SendUpdates()
	{
		if (outputQueue.IsAddingCompleted)
		{
			throw new OperationCanceledException("queue closed");
		}
		List<AzureFeedingItem> list = outputQueue.TryTake(configuration.StatusUpdateMaxBatchSize, TimeSpan.FromSeconds(5.0), taskScheduler.Token);
		if (list.Count <= 0)
		{
			return;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(7979220u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Migration Broker {0}: Sending {1} updates to Azure. Egress queue now has {2} items.", new object[3] { configuration.SystemIdentifier, list.Count, outputQueue.Count });
		}
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			configuration.BackendApi.UpdateStatus(list);
			stopwatch.Stop();
			performanceCounter.Increment((Counter)242, (long)list.Count);
			performanceCounter.Increment((Counter)243, (long)list.Count);
			performanceCounter.Increment((Counter)244, stopwatch.ElapsedMilliseconds, 1L);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(7979221u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Migration Broker {0} - Failed to send {1} updates to Azure, will put items back in queue. Egress queue has {2} items before re-adding. Exception: {3} {4}", new object[5]
			{
				configuration.SystemIdentifier,
				list.Count,
				outputQueue.Count,
				ex.GetType(),
				ex.StackTrace
			});
			foreach (AzureFeedingItem item in list)
			{
				if (!outputQueue.TryAdd(item, 10000, tokenSource.Token))
				{
					ULS.SendTraceTag(7979222u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Migration Broker {0} - Could not put item back in Output queue, current count {1}", new object[2] { configuration.SystemIdentifier, outputQueue.Count });
				}
			}
			ULS.SendTraceTag(7979223u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker {0} - Done putting items back in queue after failing to se send {1} updates to Azure. Egress queue now has {2} items.", new object[3] { configuration.SystemIdentifier, list.Count, outputQueue.Count });
		}
	}

	private PerformanceCountedQueue<AzureFeedingItem> GetOrAddInputQueue(string contentFarm)
	{
		if (!inputQueues.TryGetValue(contentFarm, out var value))
		{
			lock (AddInputQueueSyncObject)
			{
				if (!inputQueues.TryGetValue(contentFarm, out value))
				{
					ULS.SendTraceTag(8255518u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Migration Broker {0} - Creating input queue and worker threads for target content farm '{1}'", new object[2] { configuration.SystemIdentifier, contentFarm });
					value = new PerformanceCountedQueue<AzureFeedingItem>(4096, NodeName, PerformanceCountedQueue<AzureFeedingItem>.QueueDirection.In);
					if (!inputQueues.TryAdd(contentFarm, value))
					{
						throw new InvalidOperationException("Can't add input queue");
					}
					for (int i = 0; i < configuration.NumAzureIndexingIoThreads; i++)
					{
						string name = "Indexing#" + contentFarm;
						taskScheduler.RunActionInLoop(ProcessInputQueue, name, contentFarm);
					}
				}
			}
		}
		return value;
	}

	public bool IsDone()
	{
		return taskScheduler.IsDone();
	}

	public void WaitIsDone()
	{
		taskScheduler.WaitAll(TimeSpan.FromMinutes(1.0));
		ULS.SendTraceTag(7979224u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Migration Broker: All tasks done.");
	}

	public void Stop()
	{
		ULS.SendTraceTag(7979225u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Migration Broker: Stopping service.");
		taskScheduler.Stop();
		foreach (string key in inputQueues.Keys)
		{
			inputQueues[key].CompleteAdding();
		}
		outputQueue.CompleteAdding();
	}
}
