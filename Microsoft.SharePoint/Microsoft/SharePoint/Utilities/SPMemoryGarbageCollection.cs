using System;
using System.Diagnostics;
using System.Globalization;
using System.Runtime;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x02002074 RID: 8308
	internal static class SPMemoryGarbageCollection
	{
		// Token: 0x060146F1 RID: 83697 RVA: 0x007E9878 File Offset: 0x007E7A78
		internal static void Initialize()
		{
			if (!SPMemoryGarbageCollection.s_OneTimeInit)
			{
				bool flag = false;
				lock (SPMemoryGarbageCollection.s_GCInitializedSyncObject)
				{
					if (!SPMemoryGarbageCollection.s_OneTimeInit && !SPMemoryGarbageCollection.s_IsIniting)
					{
						flag = true;
						SPMemoryGarbageCollection.s_IsIniting = true;
					}
				}
				if (flag)
				{
					try
					{
						if (SPMemoryGarbageCollection.MemoryGCMonitorEnabled && SPGlobal.IsSPO && SPSecurity.CurrentProcessIsWebServer())
						{
							SPMemoryGarbageCollection.s_Timer = new Timer(new TimerCallback(SPMemoryGarbageCollection.MemoryGarbageCollectionMonitor), null, 0, -1);
						}
						SPMemoryGarbageCollection.s_OneTimeInit = true;
					}
					finally
					{
						SPMemoryGarbageCollection.s_IsIniting = false;
					}
				}
			}
		}

		// Token: 0x060146F2 RID: 83698 RVA: 0x007E991C File Offset: 0x007E7B1C
		private static void MemoryGarbageCollectionMonitor(object state)
		{
			try
			{
				string applicationPoolName = SPUtility.GetApplicationPoolName();
				if (string.IsNullOrEmpty(applicationPoolName))
				{
					SPMemoryGarbageCollection.s_Timer.Change(60000, -1);
				}
				else if (!string.Equals(applicationPoolName, "SharePoint Content Services", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(8210573U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "Memory GC Monitor ignoring AppPool [{0}]...", new object[] { applicationPoolName });
				}
				else
				{
					int id = Process.GetCurrentProcess().Id;
					try
					{
						for (;;)
						{
							IL_0067:
							using (new SPTaskUsageMonitoredScope(null, "Memory GC Monitor Scope"))
							{
								string memoryGCMonitorLatencyMode = SPMemoryGarbageCollection.MemoryGCMonitorLatencyMode;
								GCLatencyMode gclatencyMode;
								if (!string.IsNullOrEmpty(memoryGCMonitorLatencyMode) && Enum.TryParse<GCLatencyMode>(memoryGCMonitorLatencyMode, out gclatencyMode) && gclatencyMode != GCSettings.LatencyMode)
								{
									ULS.SendTraceTag(8210574U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "Memory GC Monitor updating GC LatencyMode to [{0}] (from [{1}])", new object[]
									{
										gclatencyMode,
										GCSettings.LatencyMode
									});
									GCSettings.LatencyMode = gclatencyMode;
								}
								if (!SPMemoryGarbageCollection.MemoryGCMonitorActive)
								{
									if (SPMemoryGarbageCollection.s_IsFullGCNotificationEnabled)
									{
										GC.CancelFullGCNotification();
										SPMemoryGarbageCollection.s_IsFullGCNotificationEnabled = false;
									}
									SPMemoryGarbageCollection.s_Timer.Change(60000, -1);
									break;
								}
								if (!SPMemoryGarbageCollection.s_IsFullGCNotificationEnabled || SPMemoryGarbageCollection.s_ActiveSOHFreePercentageNotificationThreshold != SPMemoryGarbageCollection.MemoryGCMonitorSOHFreePercentageNotificationThreshold || SPMemoryGarbageCollection.s_ActiveLOHFreePercentageNotificationThreshold != SPMemoryGarbageCollection.MemoryGCMonitorLOHFreePercentageNotificationThreshold)
								{
									if (SPMemoryGarbageCollection.s_IsFullGCNotificationEnabled)
									{
										GC.CancelFullGCNotification();
										SPMemoryGarbageCollection.s_IsFullGCNotificationEnabled = false;
									}
									SPMemoryGarbageCollection.s_ActiveSOHFreePercentageNotificationThreshold = SPMemoryGarbageCollection.MemoryGCMonitorSOHFreePercentageNotificationThreshold;
									SPMemoryGarbageCollection.s_ActiveLOHFreePercentageNotificationThreshold = SPMemoryGarbageCollection.MemoryGCMonitorLOHFreePercentageNotificationThreshold;
									GC.RegisterForFullGCNotification(SPMemoryGarbageCollection.s_ActiveSOHFreePercentageNotificationThreshold, SPMemoryGarbageCollection.s_ActiveLOHFreePercentageNotificationThreshold);
									SPMemoryGarbageCollection.s_IsFullGCNotificationEnabled = true;
								}
								int memoryGCMonitorWaitForGCDurationMS = SPMemoryGarbageCollection.MemoryGCMonitorWaitForGCDurationMS;
								int memoryGCMonitorDrainDurationMS = SPMemoryGarbageCollection.MemoryGCMonitorDrainDurationMS;
								int memoryGCMonitorSimulateWaitForOutOfRotationMS = SPMemoryGarbageCollection.MemoryGCMonitorSimulateWaitForOutOfRotationMS;
								int memoryGCMonitorSimulateWaitForInRotationMS = SPMemoryGarbageCollection.MemoryGCMonitorSimulateWaitForInRotationMS;
								string text = string.Format(CultureInfo.InvariantCulture, "SOHThreshold: [{0}] LOHThreshold: [{1}] WaitForGCMS: [{2}] DrainMS: [{3}] WaitForOutOfRotationMS: [{4}] WaitForInRotationMS: [{5}]", new object[]
								{
									SPMemoryGarbageCollection.s_ActiveSOHFreePercentageNotificationThreshold,
									SPMemoryGarbageCollection.s_ActiveLOHFreePercentageNotificationThreshold,
									memoryGCMonitorWaitForGCDurationMS,
									memoryGCMonitorDrainDurationMS,
									memoryGCMonitorSimulateWaitForOutOfRotationMS,
									memoryGCMonitorSimulateWaitForInRotationMS
								});
								GCNotificationStatus gcnotificationStatus = GC.WaitForFullGCApproach();
								if (gcnotificationStatus == GCNotificationStatus.Succeeded)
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
										if (SPMemoryGarbageCollection.MemoryGCMonitorInduceGC)
										{
											ULSEvent.eventGCFullStarting.Send(applicationPoolName, id, DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture), text);
											SPGCHelper.GCCollect(TaggingUtilities.ReserveTag(24381530U), ULSCat.msoulscat_WSS_General, GC.MaxGeneration, GCCollectionMode.Forced, true);
										}
										gcnotificationStatus = GC.WaitForFullGCComplete(memoryGCMonitorWaitForGCDurationMS);
										stopwatch.Stop();
										ULSEvent.eventGCFullCompleted.Send(applicationPoolName, id, stopwatch.Elapsed.TotalMilliseconds.ToString("f3", CultureInfo.InvariantCulture), gcnotificationStatus.ToString(CultureInfo.InvariantCulture), DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture), text);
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
									ULS.SendTraceTag(8210575U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Memory GC Monitor WaitForFullGCApproach failed: {0}. {1}", new object[] { gcnotificationStatus, text });
								}
							}
						}
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(8210576U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Memory GC Monitor encountered error: {0}", new object[] { ex });
						goto IL_0067;
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8210577U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Memory GC Monitor encountered error: {0}", new object[] { ex2 });
			}
		}

		// Token: 0x170061F7 RID: 25079
		// (get) Token: 0x060146F3 RID: 83699 RVA: 0x007E9DA0 File Offset: 0x007E7FA0
		private static bool MemoryGCMonitorEnabled
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<bool>("MemoryGCMonitorEnabled", false);
			}
		}

		// Token: 0x170061F8 RID: 25080
		// (get) Token: 0x060146F4 RID: 83700 RVA: 0x007E9DAD File Offset: 0x007E7FAD
		private static bool MemoryGCMonitorActive
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<bool>("MemoryGCMonitorActive", false);
			}
		}

		// Token: 0x170061F9 RID: 25081
		// (get) Token: 0x060146F5 RID: 83701 RVA: 0x007E9DBA File Offset: 0x007E7FBA
		private static bool MemoryGCMonitorInduceGC
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<bool>("MemoryGCMonitorInduceGC", false);
			}
		}

		// Token: 0x170061FA RID: 25082
		// (get) Token: 0x060146F6 RID: 83702 RVA: 0x007E9DC7 File Offset: 0x007E7FC7
		private static int MemoryGCMonitorWaitForGCDurationMS
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<int>("MemoryGCMonitorWaitForGCDurationMS", 10000);
			}
		}

		// Token: 0x170061FB RID: 25083
		// (get) Token: 0x060146F7 RID: 83703 RVA: 0x007E9DD8 File Offset: 0x007E7FD8
		private static int MemoryGCMonitorDrainDurationMS
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<int>("MemoryGCMonitorDrainDurationMS", 0);
			}
		}

		// Token: 0x170061FC RID: 25084
		// (get) Token: 0x060146F8 RID: 83704 RVA: 0x007E9DE5 File Offset: 0x007E7FE5
		private static int MemoryGCMonitorSimulateWaitForOutOfRotationMS
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<int>("MemoryGCMonitorSimulateWaitForOutOfRotationMS", 0);
			}
		}

		// Token: 0x170061FD RID: 25085
		// (get) Token: 0x060146F9 RID: 83705 RVA: 0x007E9DF2 File Offset: 0x007E7FF2
		private static int MemoryGCMonitorSimulateWaitForInRotationMS
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<int>("MemoryGCMonitorSimulateWaitForInRotationMS", 0);
			}
		}

		// Token: 0x170061FE RID: 25086
		// (get) Token: 0x060146FA RID: 83706 RVA: 0x007E9DFF File Offset: 0x007E7FFF
		private static int MemoryGCMonitorSOHFreePercentageNotificationThreshold
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<int>("MemoryGCMonitorSOHFreePercentageNotificationThreshold", 30);
			}
		}

		// Token: 0x170061FF RID: 25087
		// (get) Token: 0x060146FB RID: 83707 RVA: 0x007E9E0D File Offset: 0x007E800D
		private static int MemoryGCMonitorLOHFreePercentageNotificationThreshold
		{
			get
			{
				return SPMemoryInspector.GetServerProperty<int>("MemoryGCMonitorLOHFreePercentageNotificationThreshold", 30);
			}
		}

		// Token: 0x17006200 RID: 25088
		// (get) Token: 0x060146FC RID: 83708 RVA: 0x007E9E1B File Offset: 0x007E801B
		private static string MemoryGCMonitorLatencyMode
		{
			get
			{
				return SPMemoryInspector.GetServerProperty("MemoryGCMonitorLatencyMode", string.Empty);
			}
		}

		// Token: 0x0400D5B1 RID: 54705
		private static Timer s_Timer;

		// Token: 0x0400D5B2 RID: 54706
		private static object s_GCInitializedSyncObject = new object();

		// Token: 0x0400D5B3 RID: 54707
		private static bool s_OneTimeInit = false;

		// Token: 0x0400D5B4 RID: 54708
		private static bool s_IsIniting = false;

		// Token: 0x0400D5B5 RID: 54709
		private static bool s_IsFullGCNotificationEnabled = false;

		// Token: 0x0400D5B6 RID: 54710
		private static int s_ActiveSOHFreePercentageNotificationThreshold = 0;

		// Token: 0x0400D5B7 RID: 54711
		private static int s_ActiveLOHFreePercentageNotificationThreshold = 0;
	}
}
