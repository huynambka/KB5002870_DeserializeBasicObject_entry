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

namespace Microsoft.SharePoint.Lifecycle
{
	// Token: 0x020006E4 RID: 1764
	internal sealed class MonitoredTaskExecution
	{
		// Token: 0x060044D7 RID: 17623 RVA: 0x0021EF0F File Offset: 0x0021D10F
		public MonitoredTaskExecution(SPAppTask t, SqlSession session, SPContentDatabase database)
		{
			this.task = t;
			this.session = session;
			this.database = database;
		}

		// Token: 0x060044D8 RID: 17624 RVA: 0x0021EF38 File Offset: 0x0021D138
		public TaskSuccess Run()
		{
			Thread thread = new Thread(new ThreadStart(this.DoTask));
			thread.Start();
			bool flag = thread.Join(this.task.Task.GetEstimatedDurationMinutes() * 60 * 1000);
			if (flag)
			{
				return this.taskSuccess;
			}
			ULS.SendTraceTag(140624U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Aborting thread {0} of task {1} of type {2} because it exceeded its timeout of {3} minutes", new object[]
			{
				thread.ManagedThreadId,
				this.task.TaskId,
				this.task.Task.GetType().FullName,
				this.task.Task.GetEstimatedDurationMinutes()
			});
			this.aborted = true;
			thread.Abort();
			TaskSuccess taskSuccess = new BooleanTaskSuccess(false);
			if (this.task.Operation == SPAppTaskOperation.Deploy && !this.task.IsRollback && this.eventExecutionScopeData != null)
			{
				ReadOnlyCollection<Exception> executionExceptions = this.eventExecutionScopeData.ExecutionExceptions;
				if (executionExceptions.Count != 0)
				{
					ULS.SendTraceTag(2479307U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "A task was aborted for timing out, and had Event Receiver exceptions: {0}", new object[] { this.eventExecutionScopeData.GetCompoundExceptionString() });
					SPAppInstanceErrorDetails spappInstanceErrorDetails = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Transient, this.task.GetType(), "AppLifecycleError_Timeout_EventReceiverErrors");
					spappInstanceErrorDetails.SetException(executionExceptions.First<Exception>());
					taskSuccess.FailureReason = spappInstanceErrorDetails;
					return taskSuccess;
				}
			}
			taskSuccess.FailureReason = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Transient, this.task.GetType(), "AppLifecycleError_Timeout");
			return taskSuccess;
		}

		// Token: 0x060044D9 RID: 17625 RVA: 0x0021F0C8 File Offset: 0x0021D2C8
		private void DoTask()
		{
			if (this.task.Task.User != null && this.task.Task.User.UserToken != null && this.task.Task.User.UserToken.IsSystemAccount)
			{
				using (new SPSecurity.SPAppAllowRunAsSystemAccountScope())
				{
					this.DoTaskCore();
					return;
				}
			}
			this.DoTaskCore();
		}

		// Token: 0x060044DA RID: 17626 RVA: 0x0021F148 File Offset: 0x0021D348
		private void DoTaskCore()
		{
			using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("AppLifecycleEvent", TaggingUtilities.ReserveTag(18903902U), TaggingUtilities.ReserveTag(18903903U), TaggingUtilities.ReserveTag(18903904U), SPLogType.Diagnostic, null))
			{
				try
				{
					using (new SPAsyncThreadDiagnosticsContext(this.task.Task.JobId, ULSTraceLevel.Unexpected))
					{
						Guid siteSubscriptionId = this.task.Task.SiteSubscriptionId;
						SPSiteSubscriptionIdentifier spsiteSubscriptionIdentifier = new SPSiteSubscriptionIdentifier(siteSubscriptionId);
						SPServiceApplicationProxyGroup serviceApplicationProxyGroup = this.database.WebApplication.ServiceApplicationProxyGroup;
						SPServiceContext context = SPServiceContext.GetContext(serviceApplicationProxyGroup, spsiteSubscriptionIdentifier);
						using (new TaskContext(this.task.Task, this.database))
						{
							using (new SPServiceContextScope(context))
							{
								string text = this.task.Operation.ToString();
								SPUserEngagement.WriteLog("AppLifeCycleOperationStart", new Dictionary<string, object>
								{
									{ "Operation", text },
									{
										"JobId",
										this.task.Task.JobId
									},
									{
										"Retries",
										this.task.Task.Retries
									},
									{
										"TaskId",
										this.task.TaskId
									},
									{
										"Type",
										this.task.Task.GetType().FullName
									},
									{
										"IsRollback",
										this.task.IsRollback
									}
								});
								ULS.CorrelationAdd("AccSrv UserName", (this.task.Task.User == null) ? "null" : this.task.Task.User.Email);
								ULS.SendTraceTag(791625U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Starting operation {3} task {0} of type {2} retry {1} IsRollback {4} sitesubscription {5}", new object[]
								{
									this.task.TaskId,
									this.task.Task.Retries,
									this.task.Task.GetType().FullName,
									text,
									this.task.IsRollback,
									siteSubscriptionId
								});
								using (new SPMonitoredScope(string.Format(CultureInfo.InvariantCulture, "MonitoredTaskExecution - ExecuteTaskOperation - {0} - {1}", new object[]
								{
									this.task.Task.GetType().FullName,
									this.task.Operation
								}), TraceSeverity.Medium, null))
								{
									using (SPEventExecutionScope.CreateEventExecutionExceptionTrackingScope(true))
									{
										this.eventExecutionScopeData = SPEventExecutionScopeData.Current;
										this.taskSuccess = this.task.ExecuteOperation();
									}
								}
								BooleanTaskSuccess booleanTaskSuccess = this.taskSuccess as BooleanTaskSuccess;
								if (booleanTaskSuccess != null)
								{
									if (booleanTaskSuccess.GetSuccess().Value)
									{
										ULS.SendTraceTag(1836136054U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "operation {4} task {0} of type {3} in job {2} was successful on retry {1}", new object[]
										{
											this.task.TaskId,
											this.task.Task.Retries,
											this.task.Task.JobId,
											this.task.Task.GetType().FullName,
											text
										});
										try
										{
											using (SPSite spsite = new SPSite(this.task.Task.SiteId))
											{
												SPAppInstance spappInstance;
												if (SPAppCatalog.TryGetAppInstance(spsite, this.task.Task.AppInstanceId, out spappInstance))
												{
													MonitoredTaskExecution.LogAppUsage(text, spappInstance, null);
													spreliabilityMonitor.Success(new Dictionary<string, object>
													{
														{ "Operation", text },
														{
															"JobId",
															this.task.Task.JobId
														},
														{
															"Retries",
															this.task.Task.Retries
														},
														{
															"TaskId",
															this.task.TaskId
														},
														{
															"Type",
															this.task.Task.GetType().FullName
														},
														{
															"IsRollback",
															this.task.IsRollback
														}
													});
												}
											}
											goto IL_0823;
										}
										catch (FileNotFoundException ex)
										{
											ULS.SendTraceTag(4313615U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Exception while logging app usage. Suppressing to keep from raising to timer service. This exception is possible if site is deleted as new SPSite() will throw. Details: {0}", new object[] { ex.ToString() });
											spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903905U), ex, new Dictionary<string, object>
											{
												{ "Operation", text },
												{
													"JobId",
													this.task.Task.JobId
												},
												{
													"Retries",
													this.task.Task.Retries
												},
												{
													"TaskId",
													this.task.TaskId
												},
												{
													"Type",
													this.task.Task.GetType().FullName
												},
												{
													"IsRollback",
													this.task.IsRollback
												}
											});
											goto IL_0823;
										}
									}
									ULS.SendTraceTag(1836136055U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "operation {4} task {0} of type {3} in job {2} was not successful on retry {1}", new object[]
									{
										this.task.TaskId,
										this.task.Task.Retries,
										this.task.Task.JobId,
										this.task.Task.GetType().FullName,
										text
									});
									spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903906U), "Failed Operation", new Dictionary<string, object>
									{
										{ "Operation", text },
										{
											"JobId",
											this.task.Task.JobId
										},
										{
											"Retries",
											this.task.Task.Retries
										},
										{
											"TaskId",
											this.task.TaskId
										},
										{
											"Type",
											this.task.Task.GetType().FullName
										},
										{
											"IsRollback",
											this.task.IsRollback
										}
									});
									if (this.task.Task.IsLastRetry)
									{
										this.LogFailureNoThrow();
									}
								}
								else
								{
									ULS.SendTraceTag(791626U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "operation {4} task {0} of type {3} in job {2} returned an async handle on retry {1}", new object[]
									{
										this.task.TaskId,
										this.task.Task.Retries,
										this.task.Task.JobId,
										this.task.Task.GetType().FullName,
										text
									});
									spreliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(18903907U), "Async handle on retry", new Dictionary<string, object>
									{
										{ "Operation", text },
										{
											"JobId",
											this.task.Task.JobId
										},
										{
											"Retries",
											this.task.Task.Retries
										},
										{
											"TaskId",
											this.task.TaskId
										},
										{
											"Type",
											this.task.Task.GetType().FullName
										},
										{
											"IsRollback",
											this.task.IsRollback
										}
									});
								}
								IL_0823:;
							}
						}
					}
				}
				catch (Exception ex2)
				{
					try
					{
						using (new SPAsyncThreadDiagnosticsContext(this.task.Task.JobId, ULSTraceLevel.Unexpected))
						{
							SPUserEngagement.WriteLog("AppLifeCycleTaskExecutionException", null);
							ULS.CorrelationAdd("AccSrv UserName", (this.task.Task.User == null) ? "null" : this.task.Task.User.Email);
							ULS.SendTraceTag(1836136240U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while executing task {0} of type {3} in job {2} for instance {4} sitesubscription {6}, rollback = {5}: {1}", new object[]
							{
								this.task.TaskId,
								ex2.ToString(),
								this.task.Task.JobId,
								this.task.Task.GetType().FullName,
								this.task.Task.AppInstanceId,
								this.task.IsRollback,
								this.task.Task.SiteSubscriptionId
							});
							string text2 = this.task.Operation.ToString();
							spreliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903936U), ex2, new Dictionary<string, object>
							{
								{ "OperationType", text2 },
								{
									"JobId",
									this.task.Task.JobId
								},
								{
									"Retries",
									this.task.Task.Retries
								},
								{
									"TaskId",
									this.task.TaskId
								},
								{
									"Type",
									this.task.Task.GetType().FullName
								},
								{
									"IsRollback",
									this.task.IsRollback
								}
							});
							this.taskSuccess = new BooleanTaskSuccess(false);
							this.ReportFailure(ex2);
							if (this.task.Task.IsLastRetry)
							{
								this.LogFailureNoThrow();
							}
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(864901U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Exception while logging a failure. Suppressing to keep from raising to timer service. {0}", new object[] { ex3.ToString() });
						spreliabilityMonitor.UnexpectedFailure(ex3, null);
					}
				}
			}
		}

		// Token: 0x060044DB RID: 17627 RVA: 0x0021FD24 File Offset: 0x0021DF24
		private void ReportFailure(Exception e)
		{
			try
			{
				SPAppInstanceErrorDetails spappInstanceErrorDetails;
				if (!this.aborted || !(e.GetType() == typeof(ThreadAbortException)))
				{
					spappInstanceErrorDetails = SPAppInstanceErrorTracker.GetCurrentError(e);
				}
				else
				{
					spappInstanceErrorDetails = SPAppInstanceErrorDetails.Create(SPAppInstanceErrorType.Transient, this.task.GetType(), "AppLifecycleError_Timeout");
				}
				SprocWrappers.AddAppInstanceErrorById(this.session, spappInstanceErrorDetails.ToXml(), this.task.Task.SiteId, this.task.Task.AppInstanceId);
			}
			catch
			{
				ULS.SendTraceTag(2376222U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Exception while logging a failure. Suppressing. {0}", new object[] { e.ToString() });
			}
		}

		// Token: 0x060044DC RID: 17628 RVA: 0x0021FE00 File Offset: 0x0021E000
		private void LogFailureNoThrow()
		{
			try
			{
				SPAppInstance byId = SPAppInstance.GetById(this.task.Task.SiteId, this.task.Task.WebId, this.task.Task.AppInstanceId);
				IList<SPAppJob> jobs = byId.GetJobs();
				SPAppJob spappJob = jobs.SingleOrDefault<SPAppJob>((SPAppJob j) => j.Id == this.task.Task.JobId);
				AppUsageEventId appUsageEventId;
				string text;
				switch (spappJob.Operation)
				{
				case SPAppJobOperation.Install:
					appUsageEventId = AppUsageEventId.InstallError;
					text = SPAppUsageUtility.SelectMostSevereError(byId);
					text = text ?? SPResource.GetString(CultureInfo.CurrentUICulture, "AppInstallFailure", new object[0]);
					break;
				case SPAppJobOperation.Uninstall:
					appUsageEventId = AppUsageEventId.InstallError;
					text = SPAppUsageUtility.SelectMostSevereError(byId);
					text = text ?? SPResource.GetString(CultureInfo.CurrentUICulture, "AppUnInstallFailure", new object[0]);
					break;
				case SPAppJobOperation.Upgrade:
					appUsageEventId = AppUsageEventId.UpgradeError;
					text = SPAppUsageUtility.SelectMostSevereError(byId);
					text = text ?? SPResource.GetString(CultureInfo.CurrentUICulture, "AppUpgradeFailure", new object[0]);
					break;
				default:
					return;
				}
				string url;
				using (SPSite spsite = new SPSite(this.task.Task.SiteId))
				{
					using (SPWeb spweb = spsite.OpenWeb(this.task.Task.WebId))
					{
						url = spweb.Url;
					}
				}
				SPAppUsageUtility.LogEvent(new SPAppUsageEntry(this.task.Task.SiteId, this.task.Task.WebId, (int)appUsageEventId, text, byId.App.ProductId, this.task.Task.AppInstanceId, url)
				{
					SiteSubscriptionId = this.task.Task.SiteSubscriptionId
				});
				MonitoredTaskExecution.LogAppUsage(spappJob.Operation.ToString(), byId, text);
			}
			catch (FileNotFoundException ex)
			{
				ULS.SendTraceTag(1353695U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Exception while logging a failure. Suppressing to keep from raising to timer service. This exception is possible if site is deleted and uninstall of apps in it throw. Details: {0}", new object[] { ex.ToString() });
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(854111U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Exception while logging a failure. Suppressing to keep from raising to timer service. {0}", new object[] { ex2.ToString() });
			}
		}

		// Token: 0x060044DD RID: 17629 RVA: 0x002200A0 File Offset: 0x0021E2A0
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

		// Token: 0x04002BA5 RID: 11173
		private SPAppTask task;

		// Token: 0x04002BA6 RID: 11174
		private TaskSuccess taskSuccess = new BooleanTaskSuccess(false);

		// Token: 0x04002BA7 RID: 11175
		private SqlSession session;

		// Token: 0x04002BA8 RID: 11176
		private SPContentDatabase database;

		// Token: 0x04002BA9 RID: 11177
		private bool aborted;

		// Token: 0x04002BAA RID: 11178
		private SPEventExecutionScopeData eventExecutionScopeData;

		// Token: 0x020006E5 RID: 1765
		internal static class SPAppDeploymentPropertyNames
		{
			// Token: 0x04002BAB RID: 11179
			public const string ProviderName = "SPAppDeployment";

			// Token: 0x04002BAC RID: 11180
			public const string Operation = "Operation";

			// Token: 0x04002BAD RID: 11181
			public const string ErrorMessage = "ErrorMessage";

			// Token: 0x04002BAE RID: 11182
			public const string SPAppInstanceAppTitle = "SPAppInstanceAppTitle";

			// Token: 0x04002BAF RID: 11183
			public const string SPAppInstanceInstallationLocaleSettings = "SPAppInstanceInstallationLocaleSettings";

			// Token: 0x04002BB0 RID: 11184
			public const string SPAppInstanceSiteId = "SPAppInstanceSiteId";

			// Token: 0x04002BB1 RID: 11185
			public const string SPAppInstanceWebId = "SPAppInstanceWebId";

			// Token: 0x04002BB2 RID: 11186
			public const string SPAppAssetId = "SPAppAssetId";

			// Token: 0x04002BB3 RID: 11187
			public const string SPAppProductId = "SPAppProductId";

			// Token: 0x04002BB4 RID: 11188
			public const string SPAppSource = "SPAppSource";

			// Token: 0x04002BB5 RID: 11189
			public const string SPAppVersionString = "SPAppVersionString";
		}
	}
}
