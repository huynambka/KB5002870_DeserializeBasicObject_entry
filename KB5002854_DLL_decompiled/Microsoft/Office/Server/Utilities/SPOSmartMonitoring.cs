using System;
using System.Collections.Generic;
using System.Reflection;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.Server.Utilities;

internal static class SPOSmartMonitoring
{
	private static object GMSvcClientInstance { get; set; }

	private static MethodInfo CreateAlertMethod { get; set; }

	private static object MonitorableClassInstance { get; set; }

	private static MethodInfo MonitorableTimerJobsProxy { get; set; }

	private static MethodInfo MonitorableLogFailureProxy { get; set; }

	private static ULSCat GetULSCat()
	{
		return ULSCat.msoulscat_DLC_Reporting;
	}

	private static string GetAssemblyVersion()
	{
		return ", Version=16.0.0.0, Culture=neutral, PublicKeyToken=71e9bce111e9429c";
	}

	static SPOSmartMonitoring()
	{
		try
		{
			AssemblyName assemblyRef = new AssemblyName("Microsoft.Online.SharePoint.SmartMonitor.SPO" + GetAssemblyVersion());
			Assembly assembly = Assembly.Load(assemblyRef);
			if (assembly != null)
			{
				Type type = assembly.GetType("Microsoft.Online.SharePoint.SmartMonitor.SPO.GridUtil.GMSvcClient", throwOnError: false, ignoreCase: true);
				if (type != null)
				{
					PropertyInfo property = type.GetProperty("Instance", BindingFlags.Static | BindingFlags.Public | BindingFlags.FlattenHierarchy);
					if (property != null)
					{
						GMSvcClientInstance = property.GetValue(null, null);
						if (GMSvcClientInstance != null)
						{
							CreateAlertMethod = type.GetMethod("CreateFarmAlert", BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.FlattenHierarchy);
						}
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8001697u, GetULSCat(), ULSTraceLevel.High, "Fail to initialize GmSvcClient {0}", ex.ToString());
		}
		try
		{
			string text = "Microsoft.Online.SharePoint.SmartMonitor.Monitors";
			string text2 = "Microsoft.Online.SharePoint.SmartMonitor.Monitors.Base.SPOMonitorableTimerJobs";
			AssemblyName assemblyRef2 = new AssemblyName(text + GetAssemblyVersion());
			Assembly assembly2 = Assembly.Load(assemblyRef2);
			if (assembly2 == null)
			{
				ULS.SendTraceTag(8001698u, GetULSCat(), ULSTraceLevel.High, "Unable to load {0}", text);
				return;
			}
			Type type2 = assembly2.GetType(text2);
			if (type2 == null)
			{
				ULS.SendTraceTag(8001699u, GetULSCat(), ULSTraceLevel.High, "Unable to find {0}", text2);
				return;
			}
			MonitorableClassInstance = Activator.CreateInstance(type2);
			if (MonitorableClassInstance == null)
			{
				ULS.SendTraceTag(8001728u, GetULSCat(), ULSTraceLevel.High, "Fail to instantiate {0}.", text2);
				return;
			}
			MethodInfo method = type2.GetMethod("Init");
			if (method == null)
			{
				ULS.SendTraceTag(8001729u, GetULSCat(), ULSTraceLevel.High, "Init method not found in {0}. Unable to initialize", text2);
			}
			else
			{
				method.Invoke(MonitorableClassInstance, null);
				MonitorableTimerJobsProxy = type2.GetMethod("ReportTimerJobFailure", BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
				MonitorableLogFailureProxy = type2.GetMethod("LogFailure", BindingFlags.Instance | BindingFlags.Public | BindingFlags.FlattenHierarchy);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8001730u, GetULSCat(), ULSTraceLevel.High, "Exception occured while loading monitorableJobs assembly: {0}", ex2.ToString());
		}
	}

	internal static void LogFailure(string componentName, Guid componentId, string errorDescription)
	{
		if (MonitorableLogFailureProxy == null || string.IsNullOrEmpty(componentName) || componentId == Guid.Empty)
		{
			ULS.SendTraceTag(8001731u, GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or ComponentName/Id is invalie. Skip logging.");
			return;
		}
		try
		{
			MonitorableLogFailureProxy.Invoke(MonitorableClassInstance, new object[3] { componentName, componentId, errorDescription });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8001732u, GetULSCat(), ULSTraceLevel.High, "Exception occured while trying to log '{0}' failure: {1}", componentName, ex.ToString());
		}
	}

	internal static long ReportTimerJobFailure(this SPJobDefinition job, string errorDescription)
	{
		if (MonitorableTimerJobsProxy == null || (SPPersistedObject)(object)job == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(8001733u, GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or Job is null. Skip alerting.");
			return -1L;
		}
		return ReportTimerJobFailure(job, null, errorDescription, timerJobExecutionFailed: false);
	}

	internal static long ReportTimerJobFailure(this SPJobDefinition job, SPContentDatabase db, string errorDescription)
	{
		if (MonitorableTimerJobsProxy == null || (SPPersistedObject)(object)job == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(8001734u, GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or Job is null. Skip alerting.");
			return -1L;
		}
		return ReportTimerJobFailure(job, db, errorDescription, timerJobExecutionFailed: false);
	}

	internal static long ReportTimerJobFailure(this SPJobDefinition job, Guid contentDatabaseId, string errorDescription, bool timerJobExecutionFailed)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Invalid comparison between Unknown and I4
		if (MonitorableTimerJobsProxy == null || (SPPersistedObject)(object)job == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(8001735u, GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or Job is null. Skip alerting.");
			return -1L;
		}
		try
		{
			SPContentDatabase db = null;
			if ((int)job.LockType == 1)
			{
				if (contentDatabaseId == Guid.Empty)
				{
					ULS.SendTraceTag(8001736u, GetULSCat(), ULSTraceLevel.High, "TargetInstanceId for ContentB job {0} cannot be empty", ((SPPersistedObject)job).Name);
					return -1L;
				}
				SPWebApplication webApplication = job.WebApplication;
				if ((SPPersistedObject)(object)webApplication != (SPPersistedObject)null)
				{
					db = webApplication.ContentDatabases[contentDatabaseId];
				}
			}
			return ReportTimerJobFailure(job, db, errorDescription, timerJobExecutionFailed);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8001737u, GetULSCat(), ULSTraceLevel.High, "Unexpected failure while trying to report a failure for '{0}': {1}", ((SPPersistedObject)job).Name, ex.ToString());
			return -1L;
		}
	}

	private static long ReportTimerJobFailure(SPJobDefinition job, SPContentDatabase db, string errorDescription, bool timerJobExecutionFailed)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		if (MonitorableTimerJobsProxy == null || (SPPersistedObject)(object)job == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(8001738u, GetULSCat(), ULSTraceLevel.Medium, "SMART API does not exist or Job is null. Skip alerting.");
			return -1L;
		}
		if ((int)job.LockType == 1 && (SPPersistedObject)(object)db == (SPPersistedObject)null)
		{
			ULS.SendTraceTag(8001739u, GetULSCat(), ULSTraceLevel.High, "ContenDb timer job '{0}' did not specify a contentDb object", ((SPPersistedObject)job).Name);
			return -1L;
		}
		try
		{
			return (long)MonitorableTimerJobsProxy.Invoke(MonitorableClassInstance, new object[4] { job, db, errorDescription, timerJobExecutionFailed });
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8001740u, GetULSCat(), ULSTraceLevel.High, "Exception occured while reporting timer job '{0}' failure: {1}", ((SPPersistedObject)job).Name, ex.ToString());
			return -1L;
		}
	}

	internal static long CreateAlert(string alertTypeId, string alertTitle, string description, string suppressionKey, Dictionary<string, string> alertProperties)
	{
		if (CreateAlertMethod != null && GMSvcClientInstance != null)
		{
			if (((Dictionary<string, string>)(object)SPFarm.Local.InitializationSettings).ContainsKey("DisableCreateAlert"))
			{
				ULS.SendTraceTag(8001741u, GetULSCat(), ULSTraceLevel.High, "CreateAlert is disabled in this farm. Remove the 'DisableCreateAlert' key from SPFarm.Local.InitializationSettings to resume alerting.");
			}
			else
			{
				try
				{
					return (long)CreateAlertMethod.Invoke(GMSvcClientInstance, new object[5] { alertTypeId, alertTitle, description, suppressionKey, alertProperties });
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(8001742u, GetULSCat(), ULSTraceLevel.High, "Fail to raise an escalation {0}", ex.ToString());
				}
			}
		}
		else
		{
			ULS.SendTraceTag(8001743u, GetULSCat(), ULSTraceLevel.Medium, "GMSvcClient does not exist. Skip alerting.");
		}
		return -1L;
	}
}
