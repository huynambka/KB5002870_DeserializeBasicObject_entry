using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using Microsoft.Ceres.Common.Concurrent;
using Microsoft.Ceres.Common.Utils;
using Microsoft.Ceres.Common.Utils.Collections;
using Microsoft.Ceres.Common.Utils.Concurrent;
using Microsoft.Ceres.Common.Utils.Diagnostics;
using Microsoft.Ceres.Diagnostics;

namespace Microsoft.Ceres.ContentEngine.ContentPush.AzureBroker;

internal class AzureBrokerService
{
	private const int QueueAddTimeoutMillis = 10000;

	private readonly AzureBrokerConfiguration configuration;

	internal readonly FlowManager FlowManager;

	private readonly PerformanceCountedQueue<AzureFeedingItem> inputQueue;

	private readonly PerformanceCountedQueue<AzureFeedingItem> outputQueue;

	private readonly PerformanceCounter performanceCounter;

	private readonly CancellationTokenSource tokenSource;

	private readonly TaskScheduler taskScheduler;

	private readonly int backoffSeconds = 30;

	private readonly string farmAndConstellation;

	private static readonly Guid EnumerateThreadsKillSwitch = new Guid("83a72356-ff4b-43e2-90c1-6c563094b0b6");

	internal int InputQueueSize => inputQueue.Count;

	internal int OutputQueueSize => outputQueue.Count;

	internal AzureBrokerService(IThreadManager manager, AzureBrokerConfiguration configuration, string nodeName = "", int backoffSeconds = 30)
	{
		inputQueue = new PerformanceCountedQueue<AzureFeedingItem>(4096, nodeName, PerformanceCountedQueue<AzureFeedingItem>.QueueDirection.In);
		outputQueue = new PerformanceCountedQueue<AzureFeedingItem>(4096, nodeName, PerformanceCountedQueue<AzureFeedingItem>.QueueDirection.Out);
		tokenSource = new CancellationTokenSource();
		performanceCounter = PerformanceCounter.CreateInstance(nodeName, (Category)7);
		this.configuration = configuration;
		taskScheduler = new TaskScheduler(manager, configuration.SystemIdentifier, tokenSource);
		farmAndConstellation = configuration.SystemIdentifier + " " + configuration.ConstellationIdentifier;
		FlowManager = new FlowManager(configuration.FlowInstances, configuration.FlowName, configuration.LocalEngine, configuration.EvaluationConfig, inputQueue, outputQueue, taskScheduler, configuration.StartTimer);
		performanceCounter.Set((Counter)241, (long)configuration.NumGetWorkThreads);
		performanceCounter.Set((Counter)245, (long)configuration.NumSendUpdateThreads);
		if (configuration.StartTimer)
		{
			EnumerableHelper.ForEach<int>(Enumerable.Range(0, configuration.NumGetWorkThreads), (Action<int>)delegate(int i)
			{
				taskScheduler.RunActionInLoop(GetWork, "Fetcher#" + i);
			});
			EnumerableHelper.ForEach<int>(Enumerable.Range(0, configuration.NumSendUpdateThreads), (Action<int>)delegate(int i)
			{
				taskScheduler.RunActionInLoop(SendUpdates, "SendUpdates#" + i);
			});
		}
		this.backoffSeconds = backoffSeconds;
	}

	internal TaskScheduler GetTaskScheduler()
	{
		return taskScheduler;
	}

	private void CheckForThreadsStarvationIssue()
	{
		int count = Process.GetCurrentProcess().Threads.Count;
		if (count >= 900)
		{
			ULS.SendTraceTag(8970773u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Broker {0}: Detected {1} threads. Killing the process", new object[2] { farmAndConstellation, count });
			Process.GetCurrentProcess().Kill();
		}
	}

	internal void GetWork()
	{
		if (inputQueue.IsAddingCompleted)
		{
			throw new OperationCanceledException("queue closed");
		}
		if (KillSwitch.IsActivated(EnumerateThreadsKillSwitch, "2017-09-07", "DisableABThreadEnumeration"))
		{
			CheckForThreadsStarvationIssue();
		}
		try
		{
			int num = (int)((double)inputQueue.Capacity * 0.9);
			bool flag = true;
			if (inputQueue.Count < num)
			{
				Stopwatch stopwatch = Stopwatch.StartNew();
				List<AzureFeedingItem> work = configuration.BackendApi.GetWork(configuration.MaxWorkItemsToRead);
				stopwatch.Stop();
				int count = work.Count;
				int num2 = work.Count((AzureFeedingItem item) => item.Status != null && item.Status.Status == AzureFeedingStatus.StatusType.Failure);
				performanceCounter.Increment((Counter)238, (long)count);
				performanceCounter.Increment((Counter)239, (long)count);
				performanceCounter.Increment((Counter)240, stopwatch.ElapsedMilliseconds, 1L);
				performanceCounter.Increment((Counter)246, (long)num2);
				performanceCounter.Increment((Counter)247, (long)num2);
				ULS.SendTraceTag(7174275u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker {0}: Got {1} work items from Azure in {2} ms. Ingress queue has {3} items. First 50 items: {4}", new object[5]
				{
					farmAndConstellation,
					work.Count,
					stopwatch.ElapsedMilliseconds,
					inputQueue.Count,
					string.Join(",", from x in work.Take(50)
						select $"{x.DocumentId}v{x.Version}")
				});
				foreach (AzureFeedingItem item in work)
				{
					if (item.Status != null && item.Status.Status == AzureFeedingStatus.StatusType.Failure)
					{
						while (!outputQueue.TryAdd(item, 10000, tokenSource.Token))
						{
							ULS.SendTraceTag(7174276u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker {0}: Could not add document {1} version {2} to Output queue, current count {3}", new object[4] { farmAndConstellation, item.DocumentId, item.Version, outputQueue.Count });
						}
					}
					else
					{
						while (!inputQueue.TryAdd(item, 10000, tokenSource.Token))
						{
							ULS.SendTraceTag(7174277u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)15, "Azure Broker {0}: Could not add document {1} version {2} to Ingress queue, current count {3}", new object[4] { item.DocumentId, item.Version, farmAndConstellation, inputQueue.Count });
						}
					}
				}
				flag = work.Count == 0;
			}
			else
			{
				ULS.SendTraceTag(36512156u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)50, "Azure Broker {0}: Ingress queue has {1} items. Not asking for more work until we go below {2} items", new object[3] { farmAndConstellation, inputQueue.Count, num });
			}
			if (flag)
			{
				tokenSource.Token.WaitHandle.WaitOne(TimeSpan.FromSeconds(backoffSeconds));
			}
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(8943235u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Broker {0} - Failed to get work: {1}", new object[2] { farmAndConstellation, ex3 });
			throw;
		}
	}

	internal void SendUpdates()
	{
		if (outputQueue.IsAddingCompleted)
		{
			throw new OperationCanceledException("queue closed");
		}
		if (KillSwitch.IsActivated(EnumerateThreadsKillSwitch, "2017-09-07", "DisableABThreadEnumeration"))
		{
			CheckForThreadsStarvationIssue();
		}
		List<AzureFeedingItem> toSend = outputQueue.TryTake(configuration.StatusUpdateMaxBatchSize, TimeSpan.FromSeconds(5.0), taskScheduler.Token, delegate(AzureFeedingItem item)
		{
			if (item.Callback != null)
			{
				item.SetStatusFromCallback(configuration.SystemIdentifier);
			}
		});
		SendUpdates(toSend);
	}

	private void SendUpdates(List<AzureFeedingItem> toSend)
	{
		if (toSend.Count <= 0)
		{
			return;
		}
		if (ULS.ShouldTrace((ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100))
		{
			ULS.SendTraceTag(7174278u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Broker {0}: Sending {1} updates to Azure. Egress queue now has {2} items.", new object[3] { farmAndConstellation, toSend.Count, outputQueue.Count });
		}
		try
		{
			Stopwatch stopwatch = Stopwatch.StartNew();
			configuration.BackendApi.UpdateStatus(toSend);
			stopwatch.Stop();
			performanceCounter.Increment((Counter)242, (long)toSend.Count);
			performanceCounter.Increment((Counter)243, (long)toSend.Count);
			performanceCounter.Increment((Counter)244, stopwatch.ElapsedMilliseconds, 1L);
		}
		catch (ThreadAbortException)
		{
		}
		catch (OutOfMemoryException)
		{
			throw;
		}
		catch (ThreadInterruptedException)
		{
			throw;
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(7886420u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Broker {0} - Failed to send {1} updates to Azure. Egress queue length: {2}, Error: {3}", new object[4] { farmAndConstellation, toSend.Count, outputQueue.Count, ex4 });
			if (toSend.Count > 1)
			{
				int num = toSend.Count / 2;
				List<AzureFeedingItem> range = toSend.GetRange(0, num);
				WorkerMonitor.Sleep(TimeSpan.FromSeconds(backoffSeconds));
				SendUpdates(range);
				List<AzureFeedingItem> range2 = toSend.GetRange(num, toSend.Count - num);
				WorkerMonitor.Sleep(TimeSpan.FromSeconds(backoffSeconds));
				SendUpdates(range2);
				return;
			}
			AzureFeedingItem azureFeedingItem = toSend[0];
			try
			{
				ULS.CorrelationStart(azureFeedingItem.CorrelationId);
				if (!outputQueue.TryAdd(azureFeedingItem, 1, taskScheduler.Token))
				{
					ULS.SendTraceTag(17573596u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)20, "Azure Broker {0} - Not retrying single item with id {1}", new object[2] { farmAndConstellation, azureFeedingItem.DocumentId });
				}
			}
			finally
			{
				ULS.CorrelationEnd();
			}
		}
	}

	public bool IsDone()
	{
		return taskScheduler.IsDone();
	}

	public void WaitIsDone()
	{
		taskScheduler.WaitAll(TimeSpan.FromMinutes(1.0));
		ULS.SendTraceTag(7174279u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Broker: All tasks done.");
	}

	public void Stop()
	{
		ULS.SendTraceTag(7174280u, (ULSCatBase)(object)ULSCat.msoulscat_SEARCH_ContentProcessing, (ULSTraceLevel)100, "Azure Broker: Stopping service.");
		taskScheduler.Stop();
		inputQueue.CompleteAdding();
		outputQueue.CompleteAdding();
	}
}
