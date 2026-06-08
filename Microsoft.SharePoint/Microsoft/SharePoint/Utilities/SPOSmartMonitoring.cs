using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.Utilities
{
	// Token: 0x020020B7 RID: 8375
	internal static class SPOSmartMonitoring
	{
		// Token: 0x06014903 RID: 84227 RVA: 0x007F52F8 File Offset: 0x007F34F8
		private static ULSCat GetULSCat()
		{
			return ULSCat.msoulscat_WSS_General;
		}

		// Token: 0x06014904 RID: 84228 RVA: 0x007F52FF File Offset: 0x007F34FF
		private static string GetAssemblyVersion()
		{
			return ", Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
		}

		// Token: 0x17006275 RID: 25205
		// (get) Token: 0x06014905 RID: 84229 RVA: 0x007F5306 File Offset: 0x007F3506
		// (set) Token: 0x06014906 RID: 84230 RVA: 0x007F530D File Offset: 0x007F350D
		private static object GMSvcClientInstance { get; set; }

		// Token: 0x17006276 RID: 25206
		// (get) Token: 0x06014907 RID: 84231 RVA: 0x007F5315 File Offset: 0x007F3515
		// (set) Token: 0x06014908 RID: 84232 RVA: 0x007F531C File Offset: 0x007F351C
		private static MethodInfo CreateAlertMethod { get; set; }

		// Token: 0x17006277 RID: 25207
		// (get) Token: 0x06014909 RID: 84233 RVA: 0x007F5324 File Offset: 0x007F3524
		// (set) Token: 0x0601490A RID: 84234 RVA: 0x007F532B File Offset: 0x007F352B
		private static object MonitorableClassInstance { get; set; }

		// Token: 0x17006278 RID: 25208
		// (get) Token: 0x0601490B RID: 84235 RVA: 0x007F5333 File Offset: 0x007F3533
		// (set) Token: 0x0601490C RID: 84236 RVA: 0x007F533A File Offset: 0x007F353A
		private static MethodInfo MonitorableTimerJobsProxy { get; set; }

		// Token: 0x17006279 RID: 25209
		// (get) Token: 0x0601490D RID: 84237 RVA: 0x007F5342 File Offset: 0x007F3542
		// (set) Token: 0x0601490E RID: 84238 RVA: 0x007F5349 File Offset: 0x007F3549
		private static MethodInfo MonitorableLogFailureProxy { get; set; }

		// Token: 0x0601490F RID: 84239 RVA: 0x007F5354 File Offset: 0x007F3554
		static SPOSmartMonitoring()
		{
			try
			{
				AssemblyName assemblyName = new AssemblyName("Microsoft.Online.SharePoint.SmartMonitor.SPO" + SPOSmartMonitoring.GetAssemblyVersion());
				Assembly assembly = Assembly.Load(assemblyName);
				if (assembly != null)
				{
					Type type = assembly.GetType("Microsoft.Online.SharePoint.SmartMonitor.SPO.GridUtil.GMSvcClient", false, true);
					if (type != null)
					{
						PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
						if (property != null)
						{
							SPOSmartMonitoring.GMSvcClientInstance = property.GetValue(null, null);
							if (SPOSmartMonitoring.GMSvcClientInstance != null)
							{
								SPOSmartMonitoring.CreateAlertMethod = type.GetMethod("CreateFarmAlert", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
							}
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8001697U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Fail to initialize GmSvcClient {0}", new object[] { ex.ToString() });
			}
			try
			{
				string text = "Microsoft.Online.SharePoint.SmartMonitor.Monitors";
				string text2 = "Microsoft.Online.SharePoint.SmartMonitor.Monitors.Base.SPOMonitorableTimerJobs";
				AssemblyName assemblyName2 = new AssemblyName(text + SPOSmartMonitoring.GetAssemblyVersion());
				Assembly assembly2 = Assembly.Load(assemblyName2);
				if (assembly2 == null)
				{
					ULS.SendTraceTag(8001698U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Unable to load {0}", new object[] { text });
				}
				else
				{
					Type type2 = assembly2.GetType(text2);
					if (type2 == null)
					{
						ULS.SendTraceTag(8001699U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Unable to find {0}", new object[] { text2 });
					}
					else
					{
						SPOSmartMonitoring.MonitorableClassInstance = Activator.CreateInstance(type2);
						if (SPOSmartMonitoring.MonitorableClassInstance == null)
						{
							ULS.SendTraceTag(8001728U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Fail to instantiate {0}.", new object[] { text2 });
						}
						else
						{
							MethodInfo method = type2.GetMethod("Init");
							if (method == null)
							{
								ULS.SendTraceTag(8001729U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Init method not found in {0}. Unable to initialize", new object[] { text2 });
							}
							else
							{
								method.Invoke(SPOSmartMonitoring.MonitorableClassInstance, null);
								SPOSmartMonitoring.MonitorableTimerJobsProxy = type2.GetMethod("ReportTimerJobFailure", BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
								SPOSmartMonitoring.MonitorableLogFailureProxy = type2.GetMethod("LogFailure", BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
							}
						}
					}
				}
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(8001730U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Exception occured while loading monitorableJobs assembly: {0}", new object[] { ex2.ToString() });
			}
		}

		// Token: 0x06014910 RID: 84240 RVA: 0x007F55C4 File Offset: 0x007F37C4
		internal static void LogFailure(string componentName, Guid componentId, string errorDescription)
		{
			if (SPOSmartMonitoring.MonitorableLogFailureProxy == null || string.IsNullOrEmpty(componentName) || componentId == Guid.Empty)
			{
				ULS.SendTraceTag(8001731U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or ComponentName/Id is invalie. Skip logging.");
				return;
			}
			try
			{
				SPOSmartMonitoring.MonitorableLogFailureProxy.Invoke(SPOSmartMonitoring.MonitorableClassInstance, new object[] { componentName, componentId, errorDescription });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8001732U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Exception occured while trying to log '{0}' failure: {1}", new object[]
				{
					componentName,
					ex.ToString()
				});
			}
		}

		// Token: 0x06014911 RID: 84241 RVA: 0x007F5674 File Offset: 0x007F3874
		internal static long ReportTimerJobFailure(this SPJobDefinition job, string errorDescription)
		{
			if (SPOSmartMonitoring.MonitorableTimerJobsProxy == null || job == null)
			{
				ULS.SendTraceTag(8001733U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or Job is null. Skip alerting.");
				return -1L;
			}
			return SPOSmartMonitoring.ReportTimerJobFailure(job, null, errorDescription, false);
		}

		// Token: 0x06014912 RID: 84242 RVA: 0x007F56AE File Offset: 0x007F38AE
		internal static long ReportTimerJobFailure(this SPJobDefinition job, SPContentDatabase db, string errorDescription)
		{
			if (SPOSmartMonitoring.MonitorableTimerJobsProxy == null || job == null)
			{
				ULS.SendTraceTag(8001734U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or Job is null. Skip alerting.");
				return -1L;
			}
			return SPOSmartMonitoring.ReportTimerJobFailure(job, db, errorDescription, false);
		}

		// Token: 0x06014913 RID: 84243 RVA: 0x007F56E8 File Offset: 0x007F38E8
		internal static long ReportTimerJobFailure(this SPJobDefinition job, Guid contentDatabaseId, string errorDescription, bool timerJobExecutionFailed)
		{
			if (SPOSmartMonitoring.MonitorableTimerJobsProxy == null || job == null)
			{
				ULS.SendTraceTag(8001735U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or Job is null. Skip alerting.");
				return -1L;
			}
			long num;
			try
			{
				SPContentDatabase spcontentDatabase = null;
				if (job.LockType == SPJobLockType.ContentDatabase)
				{
					if (contentDatabaseId == Guid.Empty)
					{
						ULS.SendTraceTag(8001736U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "TargetInstanceId for ContentB job {0} cannot be empty", new object[] { job.Name });
						return -1L;
					}
					SPWebApplication webApplication = job.WebApplication;
					if (webApplication != null)
					{
						spcontentDatabase = webApplication.ContentDatabases[contentDatabaseId];
					}
				}
				num = SPOSmartMonitoring.ReportTimerJobFailure(job, spcontentDatabase, errorDescription, timerJobExecutionFailed);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8001737U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Unexpected failure while trying to report a failure for '{0}': {1}", new object[]
				{
					job.Name,
					ex.ToString()
				});
				num = -1L;
			}
			return num;
		}

		// Token: 0x06014914 RID: 84244 RVA: 0x007F57E0 File Offset: 0x007F39E0
		private static long ReportTimerJobFailure(SPJobDefinition job, SPContentDatabase db, string errorDescription, bool timerJobExecutionFailed)
		{
			if (SPOSmartMonitoring.MonitorableTimerJobsProxy == null || job == null)
			{
				ULS.SendTraceTag(8001738U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or Job is null. Skip alerting.");
				return -1L;
			}
			if (job.LockType == SPJobLockType.ContentDatabase && db == null)
			{
				ULS.SendTraceTag(8001739U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "ContenDb timer job '{0}' did not specify a contentDb object", new object[] { job.Name });
				return -1L;
			}
			long num;
			try
			{
				num = (long)SPOSmartMonitoring.MonitorableTimerJobsProxy.Invoke(SPOSmartMonitoring.MonitorableClassInstance, new object[] { job, db, errorDescription, timerJobExecutionFailed });
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(8001740U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Exception occured while reporting timer job '{0}' failure: {1}", new object[]
				{
					job.Name,
					ex.ToString()
				});
				num = -1L;
			}
			return num;
		}

		// Token: 0x06014915 RID: 84245 RVA: 0x007F58D8 File Offset: 0x007F3AD8
		internal static long CreateAlert(string alertTypeId, string alertTitle, string description, string suppressionKey, Dictionary<string, string> alertProperties)
		{
			if (SPOSmartMonitoring.CreateAlertMethod != null && SPOSmartMonitoring.GMSvcClientInstance != null)
			{
				if (SPFarm.Local.InitializationSettings.ContainsKey("DisableCreateAlert"))
				{
					ULS.SendTraceTag(8001741U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "CreateAlert is disabled in this farm. Remove the 'DisableCreateAlert' key from SPFarm.Local.InitializationSettings to resume alerting.");
					goto IL_00BC;
				}
				try
				{
					return (long)SPOSmartMonitoring.CreateAlertMethod.Invoke(SPOSmartMonitoring.GMSvcClientInstance, new object[] { alertTypeId, alertTitle, description, suppressionKey, alertProperties });
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8001742U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.High, "Fail to raise an escalation {0}", new object[] { ex.ToString() });
					goto IL_00BC;
				}
			}
			ULS.SendTraceTag(8001743U, SPOSmartMonitoring.GetULSCat(), ULSTraceLevel.Medium, "GMSvcClient does not exist. Skip alerting.");
			IL_00BC:
			return -1L;
		}
	}
}
