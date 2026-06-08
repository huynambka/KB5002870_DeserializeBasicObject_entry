using System;
using System.Threading;

namespace Microsoft.Office.Web.Common.Util;

public class ThreadPoolUtil
{
	private static volatile Timer _threadUsageLogTimer;

	public const int ThreadUsageTimerInterval = 300000;

	private static object _timerInitLock = new object();

	private static void ModifyThreadPoolLimitsIfRequired(int minWorkerThreadsPerProcessor, string featureName, LogCategory logCategory, bool init)
	{
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		ThreadPool.GetMinThreads(out var workerThreads, out var completionPortThreads);
		int num = checked(minWorkerThreadsPerProcessor * Environment.ProcessorCount);
		if (workerThreads != num)
		{
			if (!ThreadPool.SetMinThreads(num, completionPortThreads))
			{
				Log.TraceTag(6100678u, logCategory, Log.Level.Warning, "{0}: Unable to update MinWorkerThreads [Old:{1}] [AttemptedToSet:{2}] [Init:{3}]", featureName, workerThreads, num, init);
			}
			else
			{
				Log.TraceTag(5861784u, logCategory, init ? Log.Level.Info : Log.Level.Warning, "{0}: Updated MinWorkerThreads [Old:{1}] [New:{2}] [Init:{3}]", featureName, workerThreads, num, init);
			}
		}
	}

	private static void LogThreadPoolDetails(string featureName, LogCategory logCategory)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ThreadPool.GetMaxThreads(out var workerThreads, out var completionPortThreads);
		ThreadPool.GetMinThreads(out var workerThreads2, out var completionPortThreads2);
		ThreadPool.GetAvailableThreads(out var workerThreads3, out var completionPortThreads3);
		Log.TraceTag(5861785u, logCategory, Log.Level.Info, "{0}: [MaxWorkerThreads:{1}] [MinWorkerThreads:{2}] [AvailableWorkerThreads:{3}] [MaxCompletionThreads:{4}] [MinCompletionThreads:{5}] [AvailableCompletionThreads:{6}]", featureName, workerThreads, workerThreads2, workerThreads3, completionPortThreads, completionPortThreads2, completionPortThreads3);
	}

	private static void InitializeThreadUsageLogTimer(string featureName, LogCategory logCategory, ThreadUsageTimerTaskInput timerInput)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		try
		{
			if (_threadUsageLogTimer != null)
			{
				return;
			}
			lock (_timerInitLock)
			{
				if (_threadUsageLogTimer == null)
				{
					Log.TraceTag(6398868u, logCategory, Log.Level.Info, "{0}: Initializing ThreadUsageLogTimer", featureName);
					_threadUsageLogTimer = new Timer(UpdateMinWorkerThreadsLogThreadUsage, timerInput, 300000, 300000);
				}
				else
				{
					Log.TraceTag(6100679u, timerInput.LogCategory, Log.Level.Info, "ThreadPoolUtil.InitializeThreadUsageLogTimer has already been initialized");
				}
			}
		}
		catch (Exception ex)
		{
			Log.TraceTag(6398869u, (LogCategory)704, Log.Level.Warning, "InitThreadPoolLimitsAndCreateLoggingTimer threw [Exception: {0}]", ex);
		}
	}

	private static void UpdateMinWorkerThreadsLogThreadUsage(object state)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		ThreadUsageTimerTaskInput threadUsageTimerTaskInput = (ThreadUsageTimerTaskInput)state;
		if (threadUsageTimerTaskInput != null)
		{
			if (threadUsageTimerTaskInput.TryUpdateThreadPoolLimits)
			{
				ModifyThreadPoolLimitsIfRequired(threadUsageTimerTaskInput.MinWorkerThreadsPerProcessor, threadUsageTimerTaskInput.FeatureName, threadUsageTimerTaskInput.LogCategory, init: false);
			}
			LogThreadPoolDetails(threadUsageTimerTaskInput.FeatureName, threadUsageTimerTaskInput.LogCategory);
		}
	}

	public static void InitThreadPoolLimitsAndCreateLoggingTimer(int minWorkerThreadsPerProcessor, string featureName, LogCategory logCategory)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		ModifyThreadPoolLimitsIfRequired(minWorkerThreadsPerProcessor, featureName, logCategory, init: true);
		InitializeThreadUsageLogTimer(featureName, logCategory, new ThreadUsageTimerTaskInput(minWorkerThreadsPerProcessor, featureName, logCategory, tryUpdateThreadPoolLimits: true));
	}
}
