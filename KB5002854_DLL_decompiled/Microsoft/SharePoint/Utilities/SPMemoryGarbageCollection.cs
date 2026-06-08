using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities;

internal static class SPMemoryGarbageCollection
{
	private static Timer s_Timer;

	private static object s_GCInitializedSyncObject = new object();

	private static bool s_OneTimeInit = false;

	private static bool s_IsIniting = false;

	private static bool s_IsFullGCNotificationEnabled = false;

	private static int s_ActiveSOHFreePercentageNotificationThreshold = 0;

	private static int s_ActiveLOHFreePercentageNotificationThreshold = 0;

	private static bool MemoryGCMonitorEnabled => SPMemoryInspector.GetServerProperty("MemoryGCMonitorEnabled", defaultValue: false);

	private static bool MemoryGCMonitorActive => SPMemoryInspector.GetServerProperty("MemoryGCMonitorActive", defaultValue: false);

	private static bool MemoryGCMonitorInduceGC => SPMemoryInspector.GetServerProperty("MemoryGCMonitorInduceGC", defaultValue: false);

	private static int MemoryGCMonitorWaitForGCDurationMS => SPMemoryInspector.GetServerProperty("MemoryGCMonitorWaitForGCDurationMS", 10000);

	private static int MemoryGCMonitorDrainDurationMS => SPMemoryInspector.GetServerProperty("MemoryGCMonitorDrainDurationMS", 0);

	private static int MemoryGCMonitorSimulateWaitForOutOfRotationMS => SPMemoryInspector.GetServerProperty("MemoryGCMonitorSimulateWaitForOutOfRotationMS", 0);

	private static int MemoryGCMonitorSimulateWaitForInRotationMS => SPMemoryInspector.GetServerProperty("MemoryGCMonitorSimulateWaitForInRotationMS", 0);

	private static int MemoryGCMonitorSOHFreePercentageNotificationThreshold => SPMemoryInspector.GetServerProperty("MemoryGCMonitorSOHFreePercentageNotificationThreshold", 30);

	private static int MemoryGCMonitorLOHFreePercentageNotificationThreshold => SPMemoryInspector.GetServerProperty("MemoryGCMonitorLOHFreePercentageNotificationThreshold", 30);

	private static string MemoryGCMonitorLatencyMode => SPMemoryInspector.GetServerProperty("MemoryGCMonitorLatencyMode", string.Empty);

	internal static void Initialize()
	{
		if (s_OneTimeInit)
		{
			return;
		}
		bool flag = false;
		lock (s_GCInitializedSyncObject)
		{
			if (!s_OneTimeInit && !s_IsIniting)
			{
				flag = true;
				s_IsIniting = true;
			}
		}
		if (!flag)
		{
			return;
		}
		try
		{
			if (MemoryGCMonitorEnabled && SPGlobal.IsSPO && SPSecurity.CurrentProcessIsWebServer())
			{
				s_Timer = new Timer(MemoryGarbageCollectionMonitor, null, 0, -1);
			}
			s_OneTimeInit = true;
		}
		finally
		{
			s_IsIniting = false;
		}
	}

	private static void MemoryGarbageCollectionMonitor(object state)
	{
		try
		{
			string applicationPoolName = SPUtility.GetApplicationPoolName();
			if (string.IsNullOrEmpty(applicationPoolName))
			{
				s_Timer.Change(60000, -1);
				return;
			}
			if (!string.Equals(applicationPoolName, "SharePoint Content Services", StringComparison.OrdinalIgnoreCase))
			{
				ULS.SendTraceTag(8210573u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Memory GC Monitor ignoring AppPool [{0}]...", applicationPoolName);
				return;
			}
			int id = Process.GetCurrentProcess().Id;
			while (true)
			{
				try
				{
					while (true)
					{
						using (new SPTaskUsageMonitoredScope(null, "Memory GC Monitor Scope"))
						{
							string memoryGCMonitorLatencyMode = MemoryGCMonitorLatencyMode;
							if (!string.IsNullOrEmpty(memoryGCMonitorLatencyMode) && Enum.TryParse<GCLatencyMode>(memoryGCMonitorLatencyMode, out var result) && result != GCSettings.LatencyMode)
							{
								ULS.SendTraceTag(8210574u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Memory GC Monitor updating GC LatencyMode to [{0}] (from [{1}])", result, GCSettings.LatencyMode);
								GCSettings.LatencyMode = result;
							}
							if (MemoryGCMonitorActive)
							{
								if (!s_IsFullGCNotificationEnabled || s_ActiveSOHFreePercentageNotificationThreshold != MemoryGCMonitorSOHFreePercentageNotificationThreshold || s_ActiveLOHFreePercentageNotificationThreshold != MemoryGCMonitorLOHFreePercentageNotificationThreshold)
								{
									if (s_IsFullGCNotificationEnabled)
									{
										GC.CancelFullGCNotification();
										s_IsFullGCNotificationEnabled = false;
									}
									s_ActiveSOHFreePercentageNotificationThreshold = MemoryGCMonitorSOHFreePercentageNotificationThreshold;
									s_ActiveLOHFreePercentageNotificationThreshold = MemoryGCMonitorLOHFreePercentageNotificationThreshold;
									GC.RegisterForFullGCNotification(s_ActiveSOHFreePercentageNotificationThreshold, s_ActiveLOHFreePercentageNotificationThreshold);
									s_IsFullGCNotificationEnabled = true;
								}
								int memoryGCMonitorWaitForGCDurationMS = MemoryGCMonitorWaitForGCDurationMS;
								int memoryGCMonitorDrainDurationMS = MemoryGCMonitorDrainDurationMS;
								int memoryGCMonitorSimulateWaitForOutOfRotationMS = MemoryGCMonitorSimulateWaitForOutOfRotationMS;
								int memoryGCMonitorSimulateWaitForInRotationMS = MemoryGCMonitorSimulateWaitForInRotationMS;
								string text = string.Format(CultureInfo.InvariantCulture, "SOHThreshold: [{0}] LOHThreshold: [{1}] WaitForGCMS: [{2}] DrainMS: [{3}] WaitForOutOfRotationMS: [{4}] WaitForInRotationMS: [{5}]", s_ActiveSOHFreePercentageNotificationThreshold, s_ActiveLOHFreePercentageNotificationThreshold, memoryGCMonitorWaitForGCDurationMS, memoryGCMonitorDrainDurationMS, memoryGCMonitorSimulateWaitForOutOfRotationMS, memoryGCMonitorSimulateWaitForInRotationMS);
								GCNotificationStatus gCNotificationStatus = GC.WaitForFullGCApproach();
								if (gCNotificationStatus == GCNotificationStatus.Succeeded)
								{
									Stopwatch stopwatch = Stopwatch.StartNew();
									ULSEvent.eventGCFullApproaching.Send(applicationPoolName, id, DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture), text);
									int num = GC.CollectionCount(GC.MaxGeneration);
									if (memoryGCMonitorSimulateWaitForOutOfRotationMS > 0)
									{
										Thread.Sleep(memoryGCMonitorSimulateWaitForOutOfRotationMS);
									}
									if (memoryGCMonitorDrainDurationMS > 0)
									{
										Thread.Sleep(memoryGCMonitorDrainDurationMS);
									}
									stopwatch.Stop();
									ULSEvent.eventGCFullPrepCompleted.Send(applicationPoolName, id, stopwatch.Elapsed.TotalMilliseconds.ToString("f3", CultureInfo.InvariantCulture), DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture), text);
									int num2 = GC.CollectionCount(GC.MaxGeneration);
									if (num == num2)
									{
										stopwatch.Restart();
										if (MemoryGCMonitorInduceGC)
										{
											ULSEvent.eventGCFullStarting.Send(applicationPoolName, id, DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture), text);
											SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381530u), ULSCat.msoulscat_WSS_General, GC.MaxGeneration, GCCollectionMode.Forced, blocking: true);
										}
										gCNotificationStatus = GC.WaitForFullGCComplete(memoryGCMonitorWaitForGCDurationMS);
										stopwatch.Stop();
										ULSEvent.eventGCFullCompleted.Send(applicationPoolName, id, stopwatch.Elapsed.TotalMilliseconds.ToString("f3", CultureInfo.InvariantCulture), gCNotificationStatus.ToString(CultureInfo.InvariantCulture), DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture), text);
									}
									else
									{
										ULSEvent.eventGCFullTriggeredPrematurely.Send(applicationPoolName, id, DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture), text);
									}
									if (memoryGCMonitorSimulateWaitForInRotationMS > 0)
									{
										Thread.Sleep(memoryGCMonitorSimulateWaitForInRotationMS);
									}
								}
								else
								{
									ULS.SendTraceTag(8210575u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Memory GC Monitor WaitForFullGCApproach failed: {0}. {1}", gCNotificationStatus, text);
								}
								continue;
							}
							if (s_IsFullGCNotificationEnabled)
							{
								GC.CancelFullGCNotification();
								s_IsFullGCNotificationEnabled = false;
							}
							s_Timer.Change(60000, -1);
							break;
						}
					}
					break;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8210576u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Memory GC Monitor encountered error: {0}", ex);
				}
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8210577u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Memory GC Monitor encountered error: {0}", ex2);
		}
	}
}
