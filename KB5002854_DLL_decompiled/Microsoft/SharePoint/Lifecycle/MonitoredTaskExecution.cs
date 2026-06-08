using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Lifecycle;

internal sealed class MonitoredTaskExecution
{
	internal static class SPAppDeploymentPropertyNames
	{
		public const string ProviderName = "SPAppDeployment";

		public const string Operation = "Operation";

		public const string ErrorMessage = "ErrorMessage";

		public const string SPAppInstanceAppTitle = "SPAppInstanceAppTitle";

		public const string SPAppInstanceInstallationLocaleSettings = "SPAppInstanceInstallationLocaleSettings";

		public const string SPAppInstanceSiteId = "SPAppInstanceSiteId";

		public const string SPAppInstanceWebId = "SPAppInstanceWebId";

		public const string SPAppAssetId = "SPAppAssetId";

		public const string SPAppProductId = "SPAppProductId";

		public const string SPAppSource = "SPAppSource";

		public const string SPAppVersionString = "SPAppVersionString";
	}

	private SPAppTask task;

	private TaskSuccess taskSuccess = new BooleanTaskSuccess(s: false);

	private SqlSession session;

	private SPContentDatabase database;

	private bool aborted;

	private SPEventExecutionScopeData eventExecutionScopeData;

	public MonitoredTaskExecution(SPAppTask t, SqlSession session, SPContentDatabase database)
	{
		task = t;
		this.session = session;
		this.database = database;
	}

	public TaskSuccess Run()
	{
		Thread thread = new Thread(DoTask);
		thread.Start();
		if (thread.Join(task.Task.GetEstimatedDurationMinutes() * 60 * 1000))
		{
			return this.taskSuccess;
		}
		ULS.SendTraceTag(140624u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Aborting thread {0} of task {1} of type {2} because it exceeded its timeout of {3} minutes", thread.ManagedThreadId, task.TaskId, task.Task.GetType().FullName, task.Task.GetEstimatedDurationMinutes());
		aborted = true;
		thread.Abort();
		TaskSuccess taskSuccess = new BooleanTaskSuccess(s: false);
		if (task.Operation == SPAppTaskOperation.Deploy && !task.IsRollback && eventExecutionScopeData != null)
		{
			ReadOnlyCollection<Exception> executionExceptions = eventExecutionScopeData.ExecutionExceptions;
			if (executionExceptions.Count != 0)
			{
				ULS.SendTraceTag(2479307u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "A task was aborted for timing out, and had Event Receiver exceptions: {0}", eventExecutionScopeData.GetCompoundExceptionString());
				SPAppInstanceErrorDetails sPAppInstanceErrorDetails = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Transient, task.GetType(), "AppLifecycleError_Timeout_EventReceiverErrors");
				sPAppInstanceErrorDetails.SetException(executionExceptions.First());
				taskSuccess.FailureReason = sPAppInstanceErrorDetails;
				return taskSuccess;
			}
		}
		taskSuccess.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Transient, task.GetType(), "AppLifecycleError_Timeout");
		return taskSuccess;
	}

	private void DoTask()
	{
		if (task.Task.User != null && task.Task.User.UserToken != null && task.Task.User.UserToken.IsSystemAccount)
		{
			using (new SPSecurity.SPAppAllowRunAsSystemAccountScope())
			{
				DoTaskCore();
				return;
			}
		}
		DoTaskCore();
	}

	private void DoTaskCore()
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AppLifecycleEvent", TaggingUtilities.ReserveTag(18903902u), TaggingUtilities.ReserveTag(18903903u), TaggingUtilities.ReserveTag(18903904u), SPLogType.Diagnostic);
		try
		{
			using (new SPAsyncThreadDiagnosticsContext(task.Task.JobId, ULSTraceLevel.Unexpected))
			{
				Guid siteSubscriptionId = task.Task.SiteSubscriptionId;
				SPSiteSubscriptionIdentifier siteSubscriptionId2 = new SPSiteSubscriptionIdentifier(siteSubscriptionId);
				SPServiceApplicationProxyGroup serviceApplicationProxyGroup = database.WebApplication.ServiceApplicationProxyGroup;
				SPServiceContext context = SPServiceContext.GetContext(serviceApplicationProxyGroup, siteSubscriptionId2);
				using (new TaskContext(task.Task, database))
				{
					using (new SPServiceContextScope(context))
					{
						string text = task.Operation.ToString();
						SPUserEngagement.WriteLog("AppLifeCycleOperationStart", new Dictionary<string, object>
						{
							{ "Operation", text },
							{
								"JobId",
								task.Task.JobId
							},
							{
								"Retries",
								task.Task.Retries
							},
							{ "TaskId", task.TaskId },
							{
								"Type",
								task.Task.GetType().FullName
							},
							{ "IsRollback", task.IsRollback }
						});
						ULS.CorrelationAdd("AccSrv UserName", (task.Task.User == null) ? "null" : task.Task.User.Email);
						ULS.SendTraceTag(791625u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Starting operation {3} task {0} of type {2} retry {1} IsRollback {4} sitesubscription {5}", task.TaskId, task.Task.Retries, task.Task.GetType().FullName, text, task.IsRollback, siteSubscriptionId);
						using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "MonitoredTaskExecution - ExecuteTaskOperation - {0} - {1}", new object[2]
						{
							task.Task.GetType().FullName,
							task.Operation
						}), TraceSeverity.Medium, (ISPScopedPerformanceMonitor[])null))
						{
							using (SPEventExecutionScope.CreateEventExecutionExceptionTrackingScope(eventExceptionTrackingEnabled: true))
							{
								eventExecutionScopeData = SPEventExecutionScopeData.Current;
								taskSuccess = task.ExecuteOperation();
							}
						}
						if (taskSuccess is BooleanTaskSuccess booleanTaskSuccess)
						{
							if (booleanTaskSuccess.GetSuccess().Value)
							{
								ULS.SendTraceTag(1836136054u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "operation {4} task {0} of type {3} in job {2} was successful on retry {1}", task.TaskId, task.Task.Retries, task.Task.JobId, task.Task.GetType().FullName, text);
								try
								{
									using SPSite site = new SPSite(task.Task.SiteId);
									if (SPAppCatalog.TryGetAppInstance(site, task.Task.AppInstanceId, out var instance))
									{
										LogAppUsage(text, instance);
										sPReliabilityMonitor.Success(new Dictionary<string, object>
										{
											{ "Operation", text },
											{
												"JobId",
												task.Task.JobId
											},
											{
												"Retries",
												task.Task.Retries
											},
											{ "TaskId", task.TaskId },
											{
												"Type",
												task.Task.GetType().FullName
											},
											{ "IsRollback", task.IsRollback }
										});
									}
									return;
								}
								catch (FileNotFoundException ex)
								{
									ULS.SendTraceTag(4313615u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Exception while logging app usage. Suppressing to keep from raising to timer service. This exception is possible if site is deleted as new SPSite() will throw. Details: {0}", ex.ToString());
									sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903905u), ex, new Dictionary<string, object>
									{
										{ "Operation", text },
										{
											"JobId",
											task.Task.JobId
										},
										{
											"Retries",
											task.Task.Retries
										},
										{ "TaskId", task.TaskId },
										{
											"Type",
											task.Task.GetType().FullName
										},
										{ "IsRollback", task.IsRollback }
									});
									return;
								}
							}
							ULS.SendTraceTag(1836136055u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "operation {4} task {0} of type {3} in job {2} was not successful on retry {1}", task.TaskId, task.Task.Retries, task.Task.JobId, task.Task.GetType().FullName, text);
							sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903906u), "Failed Operation", new Dictionary<string, object>
							{
								{ "Operation", text },
								{
									"JobId",
									task.Task.JobId
								},
								{
									"Retries",
									task.Task.Retries
								},
								{ "TaskId", task.TaskId },
								{
									"Type",
									task.Task.GetType().FullName
								},
								{ "IsRollback", task.IsRollback }
							});
							if (task.Task.IsLastRetry)
							{
								LogFailureNoThrow();
							}
						}
						else
						{
							ULS.SendTraceTag(791626u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "operation {4} task {0} of type {3} in job {2} returned an async handle on retry {1}", task.TaskId, task.Task.Retries, task.Task.JobId, task.Task.GetType().FullName, text);
							sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18903907u), "Async handle on retry", new Dictionary<string, object>
							{
								{ "Operation", text },
								{
									"JobId",
									task.Task.JobId
								},
								{
									"Retries",
									task.Task.Retries
								},
								{ "TaskId", task.TaskId },
								{
									"Type",
									task.Task.GetType().FullName
								},
								{ "IsRollback", task.IsRollback }
							});
						}
					}
				}
			}
		}
		catch (Exception ex2)
		{
			try
			{
				using (new SPAsyncThreadDiagnosticsContext(task.Task.JobId, ULSTraceLevel.Unexpected))
				{
					SPUserEngagement.WriteLog("AppLifeCycleTaskExecutionException");
					ULS.CorrelationAdd("AccSrv UserName", (task.Task.User == null) ? "null" : task.Task.User.Email);
					ULS.SendTraceTag(1836136240u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while executing task {0} of type {3} in job {2} for instance {4} sitesubscription {6}, rollback = {5}: {1}", task.TaskId, ex2.ToString(), task.Task.JobId, task.Task.GetType().FullName, task.Task.AppInstanceId, task.IsRollback, task.Task.SiteSubscriptionId);
					string value = task.Operation.ToString();
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903936u), ex2, new Dictionary<string, object>
					{
						{ "OperationType", value },
						{
							"JobId",
							task.Task.JobId
						},
						{
							"Retries",
							task.Task.Retries
						},
						{ "TaskId", task.TaskId },
						{
							"Type",
							task.Task.GetType().FullName
						},
						{ "IsRollback", task.IsRollback }
					});
					taskSuccess = new BooleanTaskSuccess(s: false);
					ReportFailure(ex2);
					if (task.Task.IsLastRetry)
					{
						LogFailureNoThrow();
					}
				}
			}
			catch (Exception ex3)
			{
				ULS.SendTraceTag(864901u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Exception while logging a failure. Suppressing to keep from raising to timer service. {0}", ex3.ToString());
				sPReliabilityMonitor.UnexpectedFailure(ex3);
			}
		}
	}

	private void ReportFailure(Exception e)
	{
		try
		{
			SprocWrappers.AddAppInstanceErrorById(error: ((aborted && e.GetType() == typeof(ThreadAbortException)) ? SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Transient, task.GetType(), "AppLifecycleError_Timeout") : SPAppInstanceErrorTracker.GetCurrentError(e)).ToXml(), dbSessionWrapper: session, siteId: task.Task.SiteId, appInstanceId: task.Task.AppInstanceId);
		}
		catch
		{
			ULS.SendTraceTag(2376222u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while logging a failure. Suppressing. {0}", e.ToString());
		}
	}

	private void LogFailureNoThrow()
	{
		try
		{
			SPAppInstance byId = SPAppInstance.GetById(task.Task.SiteId, task.Task.WebId, task.Task.AppInstanceId);
			IList<SPAppJob> jobs = byId.GetJobs();
			SPAppJob sPAppJob = jobs.SingleOrDefault((SPAppJob j) => j.Id == task.Task.JobId);
			AppUsageEventId eventId;
			string text;
			switch (sPAppJob.Operation)
			{
			default:
				return;
			case SPAppJobOperation.Install:
				eventId = AppUsageEventId.InstallError;
				text = SPAppUsageUtility.SelectMostSevereError(byId);
				text = text ?? SPResource.GetString(CultureInfo.CurrentUICulture, "AppInstallFailure");
				break;
			case SPAppJobOperation.Uninstall:
				eventId = AppUsageEventId.InstallError;
				text = SPAppUsageUtility.SelectMostSevereError(byId);
				text = text ?? SPResource.GetString(CultureInfo.CurrentUICulture, "AppUnInstallFailure");
				break;
			case SPAppJobOperation.Upgrade:
				eventId = AppUsageEventId.UpgradeError;
				text = SPAppUsageUtility.SelectMostSevereError(byId);
				text = text ?? SPResource.GetString(CultureInfo.CurrentUICulture, "AppUpgradeFailure");
				break;
			}
			string url;
			using (SPSite sPSite = new SPSite(task.Task.SiteId))
			{
				using SPWeb sPWeb = sPSite.OpenWeb(task.Task.WebId);
				url = sPWeb.Url;
			}
			SPAppUsageEntry sPAppUsageEntry = new SPAppUsageEntry(task.Task.SiteId, task.Task.WebId, (int)eventId, text, byId.App.ProductId, task.Task.AppInstanceId, url);
			sPAppUsageEntry.SiteSubscriptionId = task.Task.SiteSubscriptionId;
			SPAppUsageUtility.LogEvent(sPAppUsageEntry);
			LogAppUsage(sPAppJob.Operation.ToString(), byId, text);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(1353695u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Exception while logging a failure. Suppressing to keep from raising to timer service. This exception is possible if site is deleted and uninstall of apps in it throw. Details: {0}", ex.ToString());
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(854111u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Exception while logging a failure. Suppressing to keep from raising to timer service. {0}", ex2.ToString());
		}
	}

	private static void LogAppUsage(string eventName, SPAppInstance instance, string errorMessage = null)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		dictionary["Operation"] = eventName;
		dictionary["ErrorMessage"] = errorMessage;
		dictionary["SPAppInstanceAppTitle"] = null;
		dictionary["SPAppInstanceInstallationLocaleSettings"] = null;
		dictionary["SPAppInstanceSiteId"] = Guid.Empty;
		dictionary["SPAppInstanceWebId"] = Guid.Empty;
		dictionary["SPAppAssetId"] = null;
		dictionary["SPAppProductId"] = Guid.Empty;
		dictionary["SPAppSource"] = null;
		dictionary["SPAppVersionString"] = null;
		if (instance != null)
		{
			dictionary["SPAppInstanceAppTitle"] = instance.Title;
			dictionary["SPAppInstanceInstallationLocaleSettings"] = instance.InstallationLocaleSettings.ToString();
			dictionary["SPAppInstanceSiteId"] = instance.SiteId;
			dictionary["SPAppInstanceWebId"] = instance.WebId;
			if (instance.App != null)
			{
				dictionary["SPAppAssetId"] = instance.App.AssetId;
				dictionary["SPAppProductId"] = instance.App.ProductId;
				dictionary["SPAppSource"] = instance.App.Source.ToString();
				dictionary["SPAppVersionString"] = instance.App.VersionString;
			}
		}
		SPSimpleUsageEventLog.WriteLog("SPAppDeployment", dictionary);
	}
}
