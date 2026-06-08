using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("642d1316-415c-4587-940a-95187eae738f")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
public sealed class UnifiedPolicyFileSyncJobDefinition : SPContentDatabaseJobDefinition
{
	internal const string JobName = "UnifiedPolicyFileSyncJobDefinition";

	internal const int ScheduleIntervalInMinutes = 5;

	internal static readonly string ScheduleIntervalString = string.Format(CultureInfo.InvariantCulture, "every {0} minutes", new object[1] { 5 });

	private DateTime executionStartTime = DateTime.MinValue;

	public override string DisplayName => Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.UnifiedPolicyFileSyncTimerJobTitle);

	public override string Description => Microsoft.Office.RecordsManagement.Internal.Utility.GetResourceString(PolicyResourceManager.Ids.UnifiedFileSyncTimerJobDescription);

	private HostStateProvider HostStateProvider { get; set; }

	public UnifiedPolicyFileSyncJobDefinition()
	{
	}

	public UnifiedPolicyFileSyncJobDefinition(SPWebApplication webApp)
		: base("UnifiedPolicyFileSyncJobDefinition", webApp)
	{
	}

	public override void Execute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		if (jobState == null)
		{
			throw new ArgumentNullException("jobState");
		}
		if (!CanExecute(contentDatabase, jobState))
		{
			return;
		}
		SPReliabilityMonitor val = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "UnifiedPolicyFileSyncJobDefinition.Execute - ContentDatabase {0}:{1}", new object[2]
		{
			((SPPersistedObject)contentDatabase).Id,
			((SPPersistedObject)contentDatabase).Name
		}), TaggingUtilities.ReserveTag(19206144u), TaggingUtilities.ReserveTag(19206145u), TaggingUtilities.ReserveTag(19206146u), (SPLogType)1, (Dictionary<string, object>)null);
		try
		{
			executionStartTime = DateTime.UtcNow;
			HostStateProvider = new SPHostStateProvider(jobState);
			DateTime dateTime = ((SPJobDefinition)this).Schedule.NextOccurrence(DateTime.UtcNow);
			ProcessNormalWorkItems(contentDatabase, jobState);
			bool flag = SPFileSyncUtility.IsBestEffortModeEnabled();
			TimeSpan timeSpan = dateTime - DateTime.UtcNow;
			if (flag && timeSpan >= SPComplianceConfigurationSettings.Instance.PolicyFileSyncBestEffortTimeSpan)
			{
				DateTime stopTime = dateTime.AddSeconds(-1.0);
				ULS.SendTraceTag(19244820u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyFileSyncJobDefinition.Execute :: Expired Normal work items were completed within {0} seconds, and there are {1} seconds left to run best effort work items, which will stop at {2}.", (DateTime.UtcNow - executionStartTime).TotalSeconds, timeSpan.TotalSeconds, stopTime.ToString("O"));
				ProcessBestEffortWorkItems(contentDatabase, jobState, stopTime);
			}
			else
			{
				ULS.SendTraceTag(19732639u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyFileSyncJobDefinition.Execute :: Expired Normal work items were completed within {0} seconds, and there are {1} seconds left, but decided not to run best effort work items, give up. [FlightEnabled: {2}]", (DateTime.UtcNow - executionStartTime).TotalSeconds, timeSpan.TotalSeconds, flag);
			}
			((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
		}
		catch (Win32Exception ex)
		{
			((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19763588u), (Exception)ex, (Dictionary<string, object>)null);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	protected override void Validate()
	{
		SPComplianceUtility.ValidateComplianceTimerJob((SPJobDefinition)(object)this);
		((SPJobDefinition)this).Validate();
	}

	private void ProcessNormalWorkItems(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		IEnumerable<SPWorkItem> normalWorkItems = SPFileSyncUtility.GetNormalWorkItems(contentDatabase);
		int num = normalWorkItems.Count();
		ULS.SendTraceTag(19732641u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyFileSyncJobDefinition.ProcessNormalWorkItems :: found {0} work items.", num);
		if (num > 0)
		{
			SortAndProcessWorkItems(normalWorkItems, (SPWorkItem w) => w.DeliveryDate <= executionStartTime, () => jobState.ShouldStop, HostStateProvider, "UnifiedPolicyFileSyncJobDefinition.ProcessNormalWorkItems ::");
		}
	}

	private void ProcessBestEffortWorkItems(SPContentDatabase contentDatabase, SPJobState jobState, DateTime stopTime)
	{
		IEnumerable<SPWorkItem> normalWorkItems = SPFileSyncUtility.GetNormalWorkItems(contentDatabase);
		int num = normalWorkItems.Count();
		ULS.SendTraceTag(19732642u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyFileSyncJobDefinition.ProcessBestEffortWorkItems :: found {0} work items.", num);
		if (num > 0)
		{
			SortAndProcessWorkItems(normalWorkItems, (SPWorkItem w) => w.DeliveryDate - DateTime.UtcNow < SPComplianceConfigurationSettings.Instance.PolicyFileSyncSlaTimeSpan - SPFileSyncUtility.BestEffortInterval, () => jobState.ShouldStop || DateTime.UtcNow >= stopTime, HostStateProvider, "UnifiedPolicyFileSyncJobDefinition.ProcessBestEffortWorkItems ::");
		}
	}

	internal static void SortAndProcessWorkItems(IEnumerable<SPWorkItem> workItems, Func<SPWorkItem, bool> shouldProcessWorkItem, Func<bool> shouldStopProcessing, HostStateProvider hostStateProvider, string logPrefix)
	{
		if (workItems == null)
		{
			throw new ArgumentNullException("workItems");
		}
		if (shouldProcessWorkItem == null)
		{
			throw new ArgumentNullException("shouldProcessWorkItem");
		}
		if (hostStateProvider == null)
		{
			throw new ArgumentNullException("hostStateProvider");
		}
		int num = 0;
		int num2 = 0;
		List<SPWorkItem> list = new List<SPWorkItem>();
		foreach (SPWorkItem workItem in workItems)
		{
			if (shouldProcessWorkItem(workItem))
			{
				list.Add(workItem);
				num2++;
			}
			num++;
		}
		ULS.SendTraceTag(19732643u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} about to process {1} out of all {2} work items.", logPrefix, num2, num);
		if (num2 <= 0)
		{
			return;
		}
		IEnumerable<IGrouping<Guid, SPWorkItem>> enumerable = from w in list
			orderby w.DeliveryDate
			group w by w.SiteId;
		int num3 = enumerable.Count();
		int num4 = 0;
		foreach (IGrouping<Guid, SPWorkItem> item in enumerable)
		{
			Guid key = item.Key;
			IList<SPWorkItem> workItemsForSite = item.ToList();
			if (shouldStopProcessing != null && shouldStopProcessing())
			{
				ULS.SendTraceTag(19732672u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "{0} stopped due to caller ask after processing {1} out of {2} CPC sites", logPrefix, num4, num3);
				break;
			}
			ExecutePerSiteWorkItems(key, workItemsForSite, null, hostStateProvider, shouldStopProcessing);
			num4++;
		}
		ULS.SendTraceTag(19732674u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} processed {1} out of {2} work items and {3} out of {4} sites.", logPrefix, num2, num, num4, num3);
	}

	internal static bool CanExecute(SPContentDatabase contentDatabase, SPJobState jobState)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		//IL_0100: Unknown result type (might be due to invalid IL or missing references)
		if (!SPFileSyncUtility.IsUnifiedFileSyncEnabled())
		{
			ULS.SendTraceTag(19206147u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyFileSyncJobDefinition.CanExecute :: SPContentDatabase [Id={0}, Name={1}, Status={2}] feature is disabled. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status);
			return false;
		}
		if (!Microsoft.Office.RecordsManagement.Internal.Utility.IsSPOOrDlpEnableHybrid())
		{
			ULS.SendTraceTag(19206148u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyFileSyncJobDefinition.CanExecute: the environment is neither SPO nor Hybrid. Unified File Sync should not run. Give up.");
			return false;
		}
		if (!SPContentDatabaseJobDefinition.CanProcessContentDatabase(contentDatabase))
		{
			ULS.SendTraceTag(19206149u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyFileSyncJobDefinition.CanExecute :: SPContentDatabase [Id={0}, Name={1}, Status={2}, IsReadonly={3}] cannot be processed. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status, ((SPDatabase)contentDatabase).IsReadOnly);
			return false;
		}
		if (jobState.ShouldStop)
		{
			ULS.SendTraceTag(19206150u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicyFileSyncJobDefinition.CanExecute :: SPContentDatabase [Id={0}, Name={1}, Status={2}] job state says should stop. Skip.", ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name, ((SPPersistedObject)contentDatabase).Status);
			return false;
		}
		return true;
	}

	internal static void ExecutePerSiteWorkItems(Guid siteId, IList<SPWorkItem> workItemsForSite, SyncAgentConfiguration syncAgentConfiguration, HostStateProvider hostStateProvider, Func<bool> shouldBreakTimerJobProcessing)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Expected O, but got Unknown
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected O, but got Unknown
		SPReliabilityMonitor val = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "ExecutePerSiteWorkItems - SiteId {0}", new object[1] { siteId }), TaggingUtilities.ReserveTag(19206152u), TaggingUtilities.ReserveTag(19206153u), TaggingUtilities.ReserveTag(19206154u), (SPLogType)1, (Dictionary<string, object>)null);
		try
		{
			SPSite val2 = null;
			try
			{
				val2 = new SPSite(siteId, SPUserToken.SystemAccount);
				SPWeb rootWeb = val2.RootWeb;
				SPWebApplication webApplication = val2.WebApplication;
				if (!SPFileSyncUtility.IsUnifiedFileSyncEnabled(rootWeb))
				{
					((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(20459989u), string.Format(CultureInfo.InvariantCulture, "Policy File Sync for Site {0} was disabled", new object[1] { val2.ID }), (Dictionary<string, object>)null);
					return;
				}
				Guid? msoTenantId = SPComplianceUtility.GetMsoTenantId(val2, throwForInvalidId: false);
				if (!msoTenantId.HasValue)
				{
					string text = string.Format(CultureInfo.InvariantCulture, "ExecutePerSiteWorkItems: failed to get tenant Id for site {0}:{1}. Give up.", new object[2]
					{
						rootWeb.Site.ID,
						rootWeb.Site.Url
					});
					((SPReliabilityMonitorBase)val).UnexpectedFailure(TaggingUtilities.ReserveTag(19244823u), text, (Dictionary<string, object>)null);
					return;
				}
				TenantContext tenantContext = SPFileSyncUtility.GetTenantContext(msoTenantId.Value, rootWeb);
				FileSyncAgentContext fileSyncAgentContext = SPFileSyncUtility.GetFileSyncAgentContext(webApplication, hostStateProvider, tenantContext, syncAgentConfiguration);
				Exception ex = null;
				foreach (SPWorkItem item in workItemsForSite)
				{
					bool flag = hostStateProvider.IsShuttingDown();
					bool flag2 = shouldBreakTimerJobProcessing?.Invoke() ?? false;
					if (flag || flag2)
					{
						if (ex != null)
						{
							((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
						}
						else
						{
							((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19206159u), flag ? "Service is shuttingdown." : "Should break timer job processing.", (Dictionary<string, object>)null);
						}
						return;
					}
					try
					{
						ExecuteOneWorkItem(item, msoTenantId.Value, rootWeb, fileSyncAgentContext);
					}
					catch (Exception ex2)
					{
						ex = ex2;
						ULS.SendTraceTag(19206156u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "ExecutePerSiteWorkItems: [WorkItemType:{0}] got Exception {1}", item.Type, ex2);
					}
				}
				if (ex != null)
				{
					if (ex is SyncAgentAuthenticationFailureException)
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19923609u), ex, (Dictionary<string, object>)null);
					}
					else if (ex is SyncAgentNetworkFailureException)
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19923610u), ex, (Dictionary<string, object>)null);
					}
					else if (ex is SyncAgentTransientException)
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19923611u), ex, (Dictionary<string, object>)null);
					}
					else if (ex is InvalidOperationException)
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(20301726u), ex, (Dictionary<string, object>)null);
					}
					else if (IsOrphanSharePointSiteError(ex as SyncAgentPermanentException, val2))
					{
						((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19985671u), ex, (Dictionary<string, object>)null);
					}
					else
					{
						((SPReliabilityMonitorBase)val).UnexpectedFailure(ex, (Dictionary<string, object>)null);
					}
				}
				else
				{
					((SPReliabilityMonitorBase)val).Success((Dictionary<string, object>)null);
				}
			}
			catch (InvalidOperationException ex3)
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19763590u), (Exception)ex3, (Dictionary<string, object>)null);
			}
			catch (FileNotFoundException ex4)
			{
				((SPReliabilityMonitorBase)val).ExpectedFailure(TaggingUtilities.ReserveTag(19732675u), (Exception)ex4, (Dictionary<string, object>)null);
			}
			catch (Exception ex5)
			{
				((SPReliabilityMonitorBase)val).UnexpectedFailure(ex5, (Dictionary<string, object>)null);
			}
			finally
			{
				if (val2 != null)
				{
					val2.Dispose();
					val2 = null;
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static void ExecuteOneWorkItem(SPWorkItem spWorkItem, Guid tenantId, SPWeb cpcWeb, FileSyncAgentContext syncAgentContext)
	{
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(cpcWeb);
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			throw new InvalidOperationException(string.Format(CultureInfo.InvariantCulture, "Could not find policy center site url for SPWeb {0}, SPSite {1}", new object[2]
			{
				cpcWeb.ID,
				cpcWeb.Site.ID
			}));
		}
		FileSyncWorkItem fileSyncWorkItem;
		if (spWorkItem.BinaryPayload == null)
		{
			fileSyncWorkItem = SPFileSyncUtility.CreateFileSyncWorkItem(tenantId, policyCenterUrl, spWorkItem.Type);
		}
		else
		{
			fileSyncWorkItem = WorkItemBase.Deserialize(spWorkItem.BinaryPayload) as FileSyncWorkItem;
			SPFileSyncUtility.UpdateSyncWorkItemForNewExecution(fileSyncWorkItem, policyCenterUrl, spWorkItem.Type);
		}
		string text = null;
		bool flag = false;
		Exception ex = null;
		try
		{
			SPFileSyncUtility.ExecuteWorkItem(fileSyncWorkItem, syncAgentContext);
			flag = true;
		}
		catch (SyncAgentTransientException ex2)
		{
			ex = ex2;
			if (fileSyncWorkItem.TryCount >= 5)
			{
				flag = true;
			}
		}
		catch (Exception ex3)
		{
			ex = ex3;
			flag = true;
		}
		string text2 = string.Format(CultureInfo.InvariantCulture, "[SyncType:{0}, SyncId:{1}, Workload:{2}, SyncSvcUrl:{3}, Scheduled:{4}, FirstExecution:{5}, LastExecution:{6}, ExecuteStatus:{7}, TryCount:{8}] [Exception:{9}]", fileSyncWorkItem.SyncType, fileSyncWorkItem.SyncId, fileSyncWorkItem.Workload, fileSyncWorkItem.SyncSvcUrl, fileSyncWorkItem.ExecuteTimeUTC, fileSyncWorkItem.FirstExecutionTimeUTC, fileSyncWorkItem.LastExecutionTimeUTC, fileSyncWorkItem.Status, fileSyncWorkItem.TryCount, ex);
		if (fileSyncWorkItem.Status != WorkItemStatus.Success)
		{
			text = string.Format(CultureInfo.InvariantCulture, "Execution of FileSync work item is not successful. {0}", new object[1] { text2 });
		}
		if (!flag)
		{
			ULS.SendTraceTag(19244825u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Execution of FileSync work item failed transiently and will retry. {0}", text2);
			try
			{
				SPFileSyncUtility.UpdateSpWorkItem(spWorkItem, fileSyncWorkItem, cpcWeb.Site);
			}
			catch (InvalidDataException ex4)
			{
				flag = true;
				text = string.Format(CultureInfo.InvariantCulture, "{0} [Exception:{1}]", new object[2] { text, ex4 });
				if (ex == null)
				{
					ex = ex4;
				}
				else
				{
					ULS.SendTraceTag(19732676u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "Found retry sync work item became too large while attempting to update it, delete it and give up on retry. Exception: {0}", ex4);
				}
				flag = true;
			}
		}
		if (flag)
		{
			ULS.SendTraceTag(19244824u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} [{1}].", (fileSyncWorkItem.Status == WorkItemStatus.Success) ? "Execution of FileSync work item succeeded" : "Execution of FileSync work item failed permanently", text2);
			try
			{
				SPFileSyncUtility.RegenerateSpWorkItem(cpcWeb, spWorkItem);
			}
			catch (Exception ex5)
			{
				if (ex == null)
				{
					ex = ex5;
				}
				else
				{
					ULS.SendTraceTag(19763591u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "RegenerateSpWorkItem throw exception: {0}", ex5);
				}
			}
		}
		if (ex == null)
		{
			return;
		}
		if (flag && ex is SyncAgentExceptionBase)
		{
			if (ex is SyncAgentPermanentException)
			{
				throw ex;
			}
			throw new SyncAgentPermanentException("Syncing operation failed permanently.", ex);
		}
		throw ex;
	}

	private static bool IsOrphanSharePointSiteError(SyncAgentPermanentException exception, SPSite cpcSite)
	{
		if (exception == null || cpcSite == null)
		{
			return false;
		}
		if (!exception.Message.Contains("ResponseType:TenantNotFound"))
		{
			return false;
		}
		try
		{
			Uri uri = new Uri(cpcSite.Url);
			try
			{
				ULS.SendTraceTag(19985672u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "IsOrphanSharePointSiteError: attempt to resolve CPC site ({0}) host {1}", cpcSite.ID, uri.Host);
				Dns.GetHostEntry(uri.Host);
			}
			catch (SocketException ex)
			{
				ULS.SendTraceTag(19985673u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "IsOrphanSharePointSiteError: resolve CPC site ({0}) dns name {1} throw SocketException {2}, return True.", cpcSite.ID, uri.Host, ex);
				return true;
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(19985674u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "IsOrphanSharePointSiteError: resolve CPC site {0} dns name throw unknown exception {1}. Give up and return false.", cpcSite.ID, ex2);
		}
		return false;
	}
}
