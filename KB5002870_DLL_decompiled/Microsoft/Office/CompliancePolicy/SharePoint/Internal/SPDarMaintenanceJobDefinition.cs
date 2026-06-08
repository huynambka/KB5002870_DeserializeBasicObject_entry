using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.SharePoint.Dar;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("906EE9BA-6B6F-4919-A126-568368F79538")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public class SPDarMaintenanceJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string JobName = "DarMaintenanceJob";

	private static Guid HandleBindingTaskRetention = new Guid("9101D5DF-CD4C-4F8D-BBDA-10E0DC7562AD");

	internal static readonly TimeSpan TaskCompletionTimeWarningInterval = TimeSpan.FromHours(16.0);

	internal static readonly TimeSpan MinTaskScheduleTimeWarningInterval = TimeSpan.FromHours(18.0);

	public override string DisplayName => Utility.GetResourceString(PolicyResourceManager.Ids.DarMaintenanceJobTitle);

	public override string Description => Utility.GetResourceString(PolicyResourceManager.Ids.DarMaintenanceJobDescription);

	private static bool ShouldHandleBindingTaskRetention()
	{
		return !SPKillSwitch.IsActivated(HandleBindingTaskRetention, "09/20/2017", "HandleBindingTaskRetention");
	}

	public SPDarMaintenanceJobDefinition()
	{
	}

	public SPDarMaintenanceJobDefinition(SPWebApplication webApp)
		: base("DarMaintenanceJob", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00af: Expected O, but got Unknown
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		ULS.SendTraceTag(9200712u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[DarMaintenanceJob] DarTask maintenance job starts.");
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(9200713u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[DarMaintenanceJob] SPContentDatabase [Id={0}, Name={1}, Status={2}, IsReadonly={3}] cannot be processed. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
			return;
		}
		SPMonitoredScope val = new SPMonitoredScope("DarTask maintenance job.");
		try
		{
			SPDarServiceProvider spDarServiceProvider = new SPDarServiceProvider(contentDatabase, jobState);
			DarTaskManager taskManager = new DarTaskManager(spDarServiceProvider);
			SPRunDarTasksUtil.VisitAllCompliancePolicyCenterWebs(contentDatabase, "Maintain Compliance Center", readOnly: false, continueOnError: true, delegate(SPWeb policyCenterWeb, Guid subscriptionId)
			{
				//IL_0055: Unknown result type (might be due to invalid IL or missing references)
				//IL_005b: Expected O, but got Unknown
				//IL_01f0: Unknown result type (might be due to invalid IL or missing references)
				//IL_01f7: Expected O, but got Unknown
				SPReliabilityMonitor val2 = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "DAR-Maintenance: {0}", new object[1] { ((SPPersistedObject)contentDatabase).Name }), TaggingUtilities.ReserveTag(9200714u), TaggingUtilities.ReserveTag(9200715u), TaggingUtilities.ReserveTag(9200716u), string.Empty, subscriptionId, (PCIDBase)null, (PCIDBase)null, (SPLogType)1, (Dictionary<string, object>)null);
				try
				{
					bool flag = false;
					try
					{
						try
						{
							SPComplianceUtility.NotifySavingClassificationContext(new SPPolicyStore(policyCenterWeb));
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(19718728u, ULSCat.msoulscat_DLC_Policy, ex, "DarTask maintenance job failed to notify saving classification context.");
							Dictionary<string, object> dictionary = new Dictionary<string, object>
							{
								["Database"] = ((SPPersistedObject)contentDatabase).Name,
								["SiteUrl"] = policyCenterWeb.Url
							};
							((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(19718729u), ex, dictionary);
							flag = true;
						}
						try
						{
							SPComplianceUtility.FixCompliancePolicyCenterOwner(policyCenterWeb.Site);
						}
						catch (Exception ex2)
						{
							ULS.SendExceptionTag(18471125u, ULSCat.msoulscat_DLC_Policy, ex2, "DarTask maintenance job failed to fix compliance center site owner.");
							Dictionary<string, object> dictionary2 = new Dictionary<string, object>
							{
								["Database"] = ((SPPersistedObject)contentDatabase).Name,
								["SiteUrl"] = policyCenterWeb.Url
							};
							((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(18471126u), ex2, dictionary2);
							flag = true;
						}
						try
						{
							SPSite site = policyCenterWeb.Site;
							if (site != null && site.NeedsUpgrade && site.CanUpgrade && site.ContentDatabase.SupportsRuntimeFeatureUpgrade && !site.QueuedForUpgrade && !site.DatabaseReadOnly && !site.MaintenanceMode && site.QueuedForUpgradeBuildVersion != site.BuildVersion && site.SchemaVersion.Major > 14)
							{
								ULS.SendTraceTag(19243806u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Runtime Queue site collection for upgrade. Site Url=[{0}]", site.Url);
								SPSiteUpgradeParameters val3 = new SPSiteUpgradeParameters();
								val3.UpgradeType = (SPSiteUpgradeType)0;
								val3.QueueOnly = true;
								val3.ConsoleOutput = false;
								val3.ThrowIfUpgradeNotNeeded = false;
								val3.SendEmail = false;
								val3.CheckConcurrentSiteUpgradeSession = true;
								val3.Priority = 127;
								val3.SkipPreChecks = true;
								site.StartUpgradeBypassAllowUpgradeCheck(val3);
							}
						}
						catch (Exception ex3)
						{
							ULS.SendExceptionTag(19243807u, ULSCat.msoulscat_DLC_Policy, ex3, "DarTask maintenance job failed to upgrade the  compliance center site.");
							Dictionary<string, object> dictionary3 = new Dictionary<string, object>
							{
								["Database"] = ((SPPersistedObject)contentDatabase).Name,
								["SiteUrl"] = policyCenterWeb.Url
							};
							((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(19243808u), ex3, dictionary3);
							flag = true;
						}
						DarTaskAggregate darTaskAggregate = spDarServiceProvider.DarTaskAggregateProvider.Find(subscriptionId.ToString(), "Common.Retention");
						if (darTaskAggregate != null)
						{
							bool flag2 = false;
							if (SPComplianceUtility.IsIPUnifiedRetentionFlightEnabled(policyCenterWeb.Site))
							{
								if (darTaskAggregate.RecurrenceType == RecurrenceType.Recurrent || darTaskAggregate.Enabled)
								{
									darTaskAggregate.RecurrenceType = RecurrenceType.None;
									darTaskAggregate.Enabled = false;
									flag2 = true;
								}
							}
							else
							{
								using SPPolicyStore sPPolicyStore = new SPPolicyStore(policyCenterWeb);
								if (sPPolicyStore.PolicyAssociationsList.ItemCount > 0 && darTaskAggregate.RecurrenceType == RecurrenceType.None)
								{
									darTaskAggregate.RecurrenceType = RecurrenceType.Recurrent;
									flag2 = true;
								}
							}
							if (flag2)
							{
								try
								{
									spDarServiceProvider.DarTaskAggregateProvider.Save(darTaskAggregate);
								}
								catch (Exception ex4)
								{
									ULS.SendExceptionTag(19175375u, ULSCat.msoulscat_DLC_Policy, ex4, "[DarMaintenanceJob] DarTask maintenance job failed to update retention task recurrence for policy center [{0}].", policyCenterWeb.Url);
									flag = true;
								}
							}
						}
						foreach (DarTaskAggregate item in spDarServiceProvider.DarTaskAggregateProvider.FindAll(subscriptionId.ToString()))
						{
							ULS.SendTraceTag(9200717u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[DarMaintenanceJob] Clean and fix up task aggregate [{0}].", item.TaskType);
							try
							{
								if (!ShouldHandleBindingTaskRetention())
								{
									taskManager.CleanAndFixUpTasks(item.TaskType, subscriptionId.ToString());
								}
								else if (item.TaskType != "Common.BindingApplication")
								{
									taskManager.CleanAndFixUpTasks(item.TaskType, subscriptionId.ToString());
								}
								else
								{
									taskManager.FixUpTasks(item.TaskType, subscriptionId.ToString());
									int expirationInDays = item.ExpirationInDays;
									DarFilter darTaskFilter = new DarFilter
									{
										TaskStates = new DarTaskState[1] { DarTaskState.Completed },
										TaskType = item.TaskType,
										TenantId = subscriptionId.ToString(),
										MaxCompletionTime = DateTime.UtcNow.AddDays(expirationInDays * -1)
									};
									taskManager.CleanUpTasks(item.TaskType, subscriptionId.ToString(), darTaskFilter);
									DarFilter darTaskFilter2 = new DarFilter
									{
										TaskStates = new DarTaskState[1] { DarTaskState.Failed },
										TaskType = item.TaskType,
										TenantId = subscriptionId.ToString(),
										MaxCompletionTime = DateTime.UtcNow.AddDays(-365.0)
									};
									taskManager.CleanUpTasks(item.TaskType, subscriptionId.ToString(), darTaskFilter2);
								}
							}
							catch (Exception ex5)
							{
								ULS.SendExceptionTag(9200718u, ULSCat.msoulscat_DLC_Policy, ex5, "DarTask maintenance job failed for task aggregate [{0}] of site subsription [{1}].", item.TaskType, item.ScopeId);
								Dictionary<string, object> dictionary4 = new Dictionary<string, object>
								{
									["Database"] = ((SPPersistedObject)contentDatabase).Name,
									["SiteUrl"] = policyCenterWeb.Url
								};
								((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(16848846u), ex5, dictionary4);
								flag = true;
							}
						}
						using (SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(policyCenterWeb, skipFeatureCheck: true))
						{
							try
							{
								SPComplianceUtility.UpdateDlpApplicationSchedule(sPDarTaskStore);
							}
							catch (Exception ex6)
							{
								ULS.SendExceptionTag(19256284u, ULSCat.msoulscat_DLC_Policy, ex6, "[DarMaintenanceJob] DarTask maintenance job failed to update DlpApplication recurrent schedule for task store: {0}.", policyCenterWeb.Url);
								flag = true;
							}
							ULS.SendTraceTag(9200719u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[DarMaintenanceJob] Run work item fixup if necessary.");
							List<Guid> workItemIds = sPDarTaskStore.GetWorkItemIds();
							bool flag3 = workItemIds.Count > 0;
							if (!flag3)
							{
								DarFilter filter = new DarFilter
								{
									TaskStates = new DarTaskState[1] { DarTaskState.Ready }
								};
								List<DarTask> darTasks = sPDarTaskStore.GetDarTasks(filter);
								if (darTasks.Count > 0)
								{
									ULS.SendTraceTag(9200720u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "[DarMaintenanceJob] Fix work item for policy center [{0}] in content database [{1}] as there are {2:n0} pending tasks in task store.", policyCenterWeb.Url, ((SPPersistedObject)contentDatabase).Name, darTasks.Count);
									ULSEvent.eventDlcDarTaskMaintenanceFixWorkItem_sss.Send(policyCenterWeb.Url, ((SPPersistedObject)contentDatabase).Name, darTasks.Count.ToString(CultureInfo.InvariantCulture));
									sPDarTaskStore.CreateWorkItem();
									flag3 = true;
								}
							}
							if (flag3)
							{
								CheckDlpApplicationTasksStatus(contentDatabase, policyCenterWeb, subscriptionId, spDarServiceProvider, sPDarTaskStore);
								ULS.SendTraceTag(18405515u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[DarMaintenanceJob] Compact DlpApplication tasks if necessary.");
								CompactDlpApplicationTasks(sPDarTaskStore);
							}
						}
						try
						{
							SPFileSyncUtility.RepairPolicyFileSyncWorkItems(policyCenterWeb);
						}
						catch (Exception ex7)
						{
							ULS.SendTraceTag(19732677u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "[DarMaintenanceJob] EnsurePolicyFileSyncWorkItems got exception when processing site {0}. [Exception:{1}]", policyCenterWeb.Site.ID, ex7);
							flag = true;
						}
						if (!flag)
						{
							((SPReliabilityMonitorBase)val2).Success((Dictionary<string, object>)null);
						}
					}
					catch (Exception ex8)
					{
						ULS.SendExceptionTag(9200721u, ULSCat.msoulscat_DLC_Policy, ex8, "[DarMaintenanceJob] DarTask maintenance job failed for policy center [{0}].", policyCenterWeb.Url);
						Dictionary<string, object> dictionary5 = new Dictionary<string, object>
						{
							["Database"] = ((SPPersistedObject)contentDatabase).Name,
							["SiteUrl"] = policyCenterWeb.Url
						};
						((SPReliabilityMonitorBase)val2).UnexpectedFailure(TaggingUtilities.ReserveTag(9208397u), ex8, dictionary5);
					}
				}
				finally
				{
					((IDisposable)val2)?.Dispose();
				}
				return jobState.ShouldStop;
			});
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		ULS.SendTraceTag(9200722u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[DarMaintenanceJob] DarTask maintenance job has completed.");
	}

	protected override void Validate()
	{
		SPComplianceUtility.ValidateComplianceTimerJob((SPJobDefinition)(object)this);
		((SPJobDefinition)this).Validate();
	}

	private bool CheckDlpApplicationTasksStatus(SPContentDatabase contentDatabase, SPWeb policyCenterWeb, Guid subscriptionId, SPDarServiceProvider spDarServiceProvider, SPDarTaskStore taskStore)
	{
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected O, but got Unknown
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		if (policyCenterWeb == null)
		{
			throw new ArgumentNullException("policyCenterWeb");
		}
		if (spDarServiceProvider == null)
		{
			throw new ArgumentNullException("spDarServiceProvider");
		}
		if (taskStore == null)
		{
			throw new ArgumentNullException("taskStore");
		}
		DarTaskAggregate darTaskAggregate = spDarServiceProvider.DarTaskAggregateProvider.Find(subscriptionId.ToString(), "Common.DLPApplication");
		if (darTaskAggregate == null || !darTaskAggregate.Enabled || darTaskAggregate.RecurrenceType != RecurrenceType.Recurrent)
		{
			ULS.SendTraceTag(18130376u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Skip checking DLPApplication tasks status because DarTaskAggregate is not enabled. Content Database: [{0}], Subscription: [{1}], Policy Center: [{2}].", ((SPPersistedObject)contentDatabase).Name, subscriptionId.ToString(), policyCenterWeb.Url);
			return true;
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "CheckDlpApplicationTasksStatus: Content Database: [{0}], Subscription: [{1}], Policy Center: [{2}].", new object[3]
		{
			((SPPersistedObject)contentDatabase).Name,
			subscriptionId.ToString(),
			policyCenterWeb.Url
		}), TaggingUtilities.ReserveTag(18130377u), TaggingUtilities.ReserveTag(18130378u), TaggingUtilities.ReserveTag(18130379u), string.Empty, subscriptionId, (PCIDBase)null, (PCIDBase)null, (SPLogType)1, (Dictionary<string, object>)null);
		try
		{
			Dictionary<string, object> dictionary = new Dictionary<string, object>();
			dictionary["Database"] = ((SPPersistedObject)contentDatabase).Name;
			dictionary["SiteUrl"] = policyCenterWeb.Url;
			dictionary["SubscriptionId"] = subscriptionId.ToString();
			try
			{
				DarFilter darFilter = new DarFilter();
				darFilter.TaskType = "Common.DLPApplication";
				darFilter.TaskStates = new DarTaskState[4]
				{
					DarTaskState.Cancelled,
					DarTaskState.Completed,
					DarTaskState.Failed,
					DarTaskState.Ready
				};
				DarFilter filter = darFilter;
				List<DarTask> darTasks = taskStore.GetDarTasks(filter);
				DarTask darTask = (from t in darTasks
					where t.TaskState == DarTaskState.Cancelled || t.TaskState == DarTaskState.Completed || t.TaskState == DarTaskState.Failed
					orderby t.TaskCompletionTime
					select t).LastOrDefault();
				DarTask darTask2 = (from t in darTasks
					where t.TaskState == DarTaskState.Ready
					orderby t.MinTaskScheduleTime
					select t).FirstOrDefault();
				if ((darTask != null && !(DateTime.UtcNow.Subtract(darTask.TaskCompletionTime) > TaskCompletionTimeWarningInterval)) || (darTask2 != null && !(DateTime.UtcNow.Subtract(darTask2.MinTaskScheduleTime) > MinTaskScheduleTimeWarningInterval)))
				{
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
					return true;
				}
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(18130380u), string.Format(CultureInfo.InvariantCulture, "DLPApplication tasks have not been executed for a period of time. LastTaskCompletionTime: [{0}], FirstMinTaskScheduleTime: [{1}], Content Database: [{2}], Subscription: [{3}], Policy Center: [{4}].", (darTask == null) ? string.Empty : darTask.TaskCompletionTime.ToString("O", CultureInfo.InvariantCulture), (darTask2 == null) ? string.Empty : darTask2.MinTaskScheduleTime.ToString("O", CultureInfo.InvariantCulture), ((SPPersistedObject)contentDatabase).Name, subscriptionId.ToString(), policyCenterWeb.Url), dictionary);
			}
			catch (Exception ex)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(18130381u), string.Format(CultureInfo.InvariantCulture, "Failed to check DLPApplication tasks status. Content Database: [{0}], Subscription: [{1}], Policy Center: [{2}]. Exception: {3}", ((SPPersistedObject)contentDatabase).Name, subscriptionId.ToString(), policyCenterWeb.Url, ex), dictionary);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return false;
	}

	private static void CompactDlpApplicationTasks(SPDarTaskStore taskStore)
	{
		DarFilter darFilter = new DarFilter();
		darFilter.TaskStates = new DarTaskState[1] { DarTaskState.Ready };
		darFilter.TaskType = "Common.DLPApplication";
		DarFilter filter = darFilter;
		List<DarTask> darTasks = taskStore.GetDarTasks(filter);
		List<DarTask> list = darTasks.Where((DarTask t) => t.MinTaskScheduleTime < DateTime.UtcNow).ToList();
		for (int num = 0; num < list.Count - 1; num++)
		{
			DarTask darTask = list[num];
			darTask.TaskState = DarTaskState.Completed;
			darTask.TaskScheduledTime = DateTime.UtcNow;
			darTask.TaskExecutionStartTime = darTask.TaskScheduledTime;
			darTask.TaskCompletionTime = darTask.TaskScheduledTime;
			darTask.SerializedTaskData = "Compacted";
			taskStore.UpdateDarTask(darTask);
		}
		if (list.Count > 1)
		{
			ULS.SendTraceTag(18405516u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[DarMaintenanceJob] Compacted {0} out of {1} DlpApplication tasks.", list.Count - 1, darTasks.Count);
		}
	}
}
