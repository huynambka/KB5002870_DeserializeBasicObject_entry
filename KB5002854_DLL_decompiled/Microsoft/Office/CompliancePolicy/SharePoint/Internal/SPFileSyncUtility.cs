using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

public static class SPFileSyncUtility
{
	internal const int SyncWorkItemMaxTryCount = 5;

	private const int NearLohSize = 84000;

	private const string PolicyFileSyncSlaPropertyName = "dlc_PolicyFileSyncSLA";

	internal static readonly TimeSpan BestEffortInterval = TimeSpan.FromMinutes(5.0);

	internal static Workload TheWorkLoad = (Microsoft.Office.RecordsManagement.Internal.Utility.GetSPGlobalIsSPO() ? Workload.SharePoint : Workload.SharePointOnPremises);

	private static readonly Lazy<ITenantInfoProviderFactory> TenantInfoProviderFactoryLazy = new Lazy<ITenantInfoProviderFactory>(() => new TenantInfoProviderFactory());

	private static readonly List<Guid> UrgentWorkItemTypes = new List<Guid> { SPSensitiveTypeSyncUtility.CustomSensitiveTypeSyncUrgentWorkItemType };

	private static readonly List<Guid> NormalWorkitemTypes = new List<Guid> { SPSensitiveTypeSyncUtility.CustomSensitiveTypeSyncNormalWorkItemType };

	private static ITenantInfoProviderFactory TenantInfoProviderFactory => TenantInfoProviderFactoryLazy.Value;

	public static bool IsUnifiedFileSyncEnabled()
	{
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPUnifiedFileSync);
		ULS.SendTraceTag(19204323u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "IsUnifiedFileSyncEnabled: {0}", flag);
		return flag;
	}

	public static bool IsUnifiedFileSyncEnabled(SPWeb cpcWeb)
	{
		if (cpcWeb.AllProperties.ContainsKey("dlc_PolicyFileSyncSLA"))
		{
			int num = (int)cpcWeb.GetProperty((object)"dlc_PolicyFileSyncSLA");
			if (num == -1)
			{
				return false;
			}
		}
		return IsUnifiedFileSyncEnabled();
	}

	public static bool IsBestEffortModeEnabled()
	{
		if (!IsUnifiedFileSyncEnabled())
		{
			return false;
		}
		return VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPUnifiedFileSyncBestEffort);
	}

	public static bool IsFileSyncJobHistoryEnabled()
	{
		bool flag = VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.IPDLPFileSyncJobHistory);
		ULS.SendTraceTag(34674017u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "IsFileSyncJobHistoryEnabled: {0}", flag);
		return flag;
	}

	public static FileSyncAgentContext GetFileSyncAgentContext(SPWebApplication spWebApplication, HostStateProvider hostStateProvider, TenantContext tenantContext)
	{
		return GetFileSyncAgentContext(spWebApplication, hostStateProvider, tenantContext, null);
	}

	internal static FileSyncAgentContext GetFileSyncAgentContext(SPWebApplication spWebApplication, HostStateProvider hostStateProvider, TenantContext tenantContext, SyncAgentConfiguration syncAgentConfiguration)
	{
		if ((SPPersistedObject)(object)spWebApplication == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("spWebApplication");
		}
		if (hostStateProvider == null)
		{
			throw new ArgumentNullException("hostStateProvider");
		}
		if (tenantContext == null)
		{
			throw new ArgumentNullException("tenantContext");
		}
		Workload theWorkLoad = TheWorkLoad;
		FileSyncAgentContext fileSyncAgentContext = new FileSyncAgentContext(new SPCredentialsFactory(), new TenantInfoProviderFactory(), hostStateProvider, new SPExecutionLog(), MonitoringEventPublisher.Instance, new SPPerfCounterProvider(((SPPersistedObject)spWebApplication).Name, ((SPPersistedObject)spWebApplication).Id), new SPPolicyFileSyncStore(TenantInfoProviderFactory.CreateTenantInfoProviderForCustomClassificationFileSync(tenantContext, theWorkLoad)), theWorkLoad, spWebApplication);
		if (syncAgentConfiguration != null)
		{
			fileSyncAgentContext.SyncAgentConfig = syncAgentConfiguration;
		}
		return fileSyncAgentContext;
	}

	internal static FileSyncWorkItem CreateFileSyncWorkItem(Guid tenantId, string policyCenterUrl, Guid workItemType)
	{
		if (workItemType == SPSensitiveTypeSyncUtility.CustomSensitiveTypeSyncNormalWorkItemType || workItemType == SPSensitiveTypeSyncUtility.CustomSensitiveTypeSyncUrgentWorkItemType)
		{
			return SPSensitiveTypeSyncUtility.CreateSyncWorkItem(tenantId, policyCenterUrl, workItemType);
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Work item type {0} is not supported.", new object[1] { workItemType }));
	}

	internal static void RegenerateSpWorkItem(SPWeb cpcWeb, SPWorkItem spWorkItem)
	{
		if (cpcWeb == null)
		{
			throw new ArgumentNullException("cpcWeb");
		}
		if (spWorkItem == null)
		{
			throw new ArgumentNullException("spWorkItem");
		}
		SPSite cpcSite = cpcWeb.Site;
		Guid spWorkItemId = spWorkItem.Id;
		Guid workItemType = spWorkItem.Type;
		RunWithRetryOnConcurrencyError(delegate
		{
			spWorkItem.Delete();
		}, delegate
		{
			spWorkItem = GetWorkItemFromSite(cpcSite, workItemType, spWorkItemId);
		}, "[RegenerateSpWorkItem.Delete]", 5);
		RunWithRetryOnConcurrencyError(delegate
		{
			CreateSpWorkItem(cpcWeb, workItemType, DateTime.MinValue);
		}, null, "[RegenerateSpWorkItem.Create]", 5);
	}

	internal static void UpdateSpWorkItem(SPWorkItem spWorkItem, FileSyncWorkItem syncWorkItem, SPSite cpcSite)
	{
		Guid spWorkItemId = spWorkItem.Id;
		Guid workItemType = spWorkItem.Type;
		byte[] syncWorkItemBytes = syncWorkItem.Serialize();
		if (syncWorkItemBytes.Length > 84000)
		{
			throw new InvalidDataException(string.Format(CultureInfo.InvariantCulture, "Size ({1}) of policy file sync work item is larger than {0} bytes and will be discarded", new object[2] { 84000, syncWorkItemBytes.Length }));
		}
		ULS.SendTraceTag(19763587u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[UpdateSpWorkItem] Update SPWorkItem [Id:{0}, Type:{1}, DeliverTime:{2}].", spWorkItem.Id, spWorkItem.Type, syncWorkItem.ExecuteTimeUTC);
		RunWithRetryOnConcurrencyError(delegate
		{
			spWorkItem.DeliveryDate = syncWorkItem.ExecuteTimeUTC;
			spWorkItem.BinaryPayload = syncWorkItemBytes;
			spWorkItem.Update();
		}, delegate
		{
			spWorkItem = GetWorkItemFromSite(cpcSite, workItemType, spWorkItemId);
		}, "[UpdateSpWorkItem]", 5);
	}

	internal static void ExecuteWorkItem(FileSyncWorkItem syncWorkItem, FileSyncAgentContext syncAgentContext)
	{
		if (syncWorkItem == null)
		{
			throw new SyncAgentTransientException("Work item is null");
		}
		if (!(syncAgentContext.JobFactory.CreateJob(new List<FileSyncWorkItem> { syncWorkItem }, OnJobCompleted, syncAgentContext) is FileSyncJob fileSyncJob))
		{
			throw new SyncAgentPermanentException("Failed to create FileSyncJob");
		}
		if (IsFileSyncJobHistoryEnabled())
		{
			ITenantInfoProvider tenantInfoProvider = syncAgentContext.FileSyncStore.TenantInfoProvider;
			TenantInfo tenantInfo = tenantInfoProvider.Load();
			tenantInfo.RecordWorkloadInformation();
			tenantInfo.LastStartedSyncUTC = DateTime.UtcNow;
			tenantInfoProvider.Save(tenantInfo);
		}
		fileSyncJob.Begin(null);
	}

	internal static IEnumerable<SPWorkItem> GetUrgentWorkItems(SPContentDatabase contentDatabase)
	{
		return GetAllContentDatabaseWorkItems(contentDatabase, UrgentWorkItemTypes);
	}

	internal static IEnumerable<SPWorkItem> GetNormalWorkItems(SPContentDatabase contentDatabase)
	{
		return GetAllContentDatabaseWorkItems(contentDatabase, NormalWorkitemTypes);
	}

	internal static void UpdateSyncWorkItemForNewExecution(FileSyncWorkItem syncWorkItem, string policyCenterUrl, Guid workItemType)
	{
		if (workItemType == SPSensitiveTypeSyncUtility.CustomSensitiveTypeSyncNormalWorkItemType || workItemType == SPSensitiveTypeSyncUtility.CustomSensitiveTypeSyncUrgentWorkItemType)
		{
			SPSensitiveTypeSyncUtility.UpdateWorkItemForNewExecution(syncWorkItem, policyCenterUrl, workItemType);
			return;
		}
		throw new NotSupportedException(string.Format(CultureInfo.InvariantCulture, "Work item type {0} is not supported.", new object[1] { workItemType }));
	}

	internal static SPWorkItemCollection GetAllSiteWorkItems(SPSite cpcSite, Guid workItemType)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Expected O, but got Unknown
		SPWorkItemCollection val = new SPWorkItemCollection(cpcSite, workItemType);
		val.GetAllWorkItems = true;
		uint num = default(uint);
		uint num2 = default(uint);
		object obj = default(object);
		cpcSite.GetWorkItems(val, ref num, ref num2, ref obj);
		return val;
	}

	internal static IEnumerable<SPWorkItem> GetAllContentDatabaseWorkItems(SPContentDatabase contentDatabase, IEnumerable<Guid> workItemTypes)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Expected O, but got Unknown
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Expected O, but got Unknown
		List<SPWorkItem> list = new List<SPWorkItem>();
		uint num = default(uint);
		uint num2 = default(uint);
		object obj = default(object);
		foreach (Guid workItemType in workItemTypes)
		{
			SPWorkItemCollection val = new SPWorkItemCollection(contentDatabase, workItemType);
			val.GetAllWorkItems = true;
			contentDatabase.GetWorkItems(val, ref num, ref num2, ref obj);
			foreach (SPWorkItem item2 in (SPBaseCollection)val)
			{
				SPWorkItem item = item2;
				list.Add(item);
			}
		}
		return list;
	}

	internal static void CreateSpWorkItem(SPWeb cpcWeb, Guid workItemType, DateTime timeToDeliver)
	{
		if (!IsUnifiedFileSyncEnabled(cpcWeb))
		{
			ULS.SendTraceTag(20459986u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[CreateSpWorkItem] policy file sync was disabled for Site {0}, skip creating SPWorkItem.", cpcWeb.Site.ID);
			return;
		}
		DateTime dateTime = timeToDeliver;
		if (timeToDeliver == DateTime.MinValue)
		{
			DateTime dateTime2 = DateTime.UtcNow;
			ITenantInfoProvider tenantInfoProvider = new SPPolicyFileSyncTenantInfoProvider(cpcWeb.Url);
			TenantInfo tenantInfo = tenantInfoProvider.Load();
			if (tenantInfo != null && tenantInfo.LastAttemptedSyncUTC.HasValue)
			{
				dateTime2 = tenantInfo.LastSuccessfulSyncUTC.Value;
			}
			dateTime = dateTime2 + GetPolicyFileSyncSla(cpcWeb);
		}
		SPSite site = cpcWeb.Site;
		Guid guid = Guid.NewGuid();
		DateTime dateTime3 = dateTime;
		Guid iD = cpcWeb.ID;
		Guid iD2 = cpcWeb.Site.ID;
		int iD3 = ((SPMember)cpcWeb.CurrentUser).ID;
		byte[] array = null;
		Guid empty = Guid.Empty;
		Guid guid2 = site.AddWorkItem(guid, dateTime3, workItemType, iD, iD2, -1, false, empty, Guid.Empty, iD3, array, (string)null, Guid.Empty);
		ULS.SendTraceTag(19732630u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "[CreateSpWorkItem] Created SPWorkItem [Id:{0}, Type:{1}, DeliverTime:{2}].", guid2, workItemType, dateTime);
	}

	internal static void RepairPolicyFileSyncWorkItems(SPWeb cpcWeb)
	{
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_015a: Expected O, but got Unknown
		foreach (Guid normalWorkitemType in NormalWorkitemTypes)
		{
			SPWorkItemCollection allSiteWorkItems = GetAllSiteWorkItems(cpcWeb.Site, normalWorkitemType);
			int count = ((SPBaseCollection)allSiteWorkItems).Count;
			switch (count)
			{
			case 0:
				ULS.SendTraceTag(19732631u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[RepairPolicyFileSyncWorkItems] Found that CPC site {0} does not have file sync job for type {1} scheduled, fix it.", cpcWeb.Site.ID, normalWorkitemType);
				if (normalWorkitemType == SPSensitiveTypeSyncUtility.CustomSensitiveTypeSyncNormalWorkItemType)
				{
					CreateSpWorkItem(cpcWeb, normalWorkitemType, DateTime.MinValue);
					continue;
				}
				throw new NotSupportedException("[EnsurePolicyFileSyncWorkItems] work item type " + normalWorkitemType.ToString("D") + " not supported yet");
			case 1:
				ULS.SendTraceTag(19732632u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[RepairPolicyFileSyncWorkItems] Found exactly one work item for work item type {1} in CPC site {0}. No need to fix.", cpcWeb.Site.ID, normalWorkitemType);
				continue;
			}
			ULS.SendTraceTag(19732633u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[RepairPolicyFileSyncWorkItems] Found {2} work items for work item type {1} in CPC site {0}, fix them.", cpcWeb.Site.ID, normalWorkitemType, count);
			List<SPWorkItem> list = new List<SPWorkItem>();
			foreach (SPWorkItem item in (SPBaseCollection)allSiteWorkItems)
			{
				SPWorkItem val = item;
				if (!WorkItemIsUnderProcessing(val))
				{
					list.Add(val);
				}
			}
			if (list.Count == count)
			{
				list.RemoveAt(0);
			}
			foreach (SPWorkItem item2 in list)
			{
				try
				{
					item2.Delete();
				}
				catch (SPConcurrencyException)
				{
					ULS.SendTraceTag(19732634u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "[RepairPolicyFileSyncWorkItems] Got concurrency exception while deleting work item {0} from site {1}.", item2.Id, cpcWeb.Site.ID);
				}
			}
		}
	}

	internal static TenantContext GetTenantContext(Guid tenantId, SPWeb cpcWeb)
	{
		string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(cpcWeb);
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			throw new InvalidOperationException("Failed to get compliance policy center url for tenant " + tenantId.ToString("D"));
		}
		return GetTenantContext(tenantId, policyCenterUrl);
	}

	internal static TenantContext GetTenantContext(Guid tenantId, string policyCenterUrl)
	{
		return new TenantContext(tenantId, policyCenterUrl);
	}

	internal static string GetPolicyFileSyncSvcUrl(string policyCenterUrl, Guid workItemType)
	{
		bool noCache = false;
		if (UrgentWorkItemTypes.Contains(workItemType))
		{
			noCache = true;
		}
		return SPComplianceUtility.GetUnifiedPolicyFileSyncSvcUrl(policyCenterUrl, noCache);
	}

	internal static void RunWithRetryOnConcurrencyError(Action updateAction, Action actionBeforeRetry, string logPrefix, int maxAttempts)
	{
		if (updateAction == null)
		{
			throw new ArgumentNullException("updateAction");
		}
		int num = 0;
		while (num < maxAttempts)
		{
			num++;
			if (num > 1 && actionBeforeRetry != null)
			{
				ULS.SendTraceTag(19732635u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "{0} Run actions before retry.", logPrefix);
				actionBeforeRetry();
			}
			try
			{
				updateAction();
				return;
			}
			catch (SPConcurrencyException)
			{
				if (num < maxAttempts)
				{
					ULS.SendTraceTag(19732636u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "{0} {1} out of {2} attempts ran into Concurrency exception, but will retry.", logPrefix, num, maxAttempts);
					continue;
				}
				ULS.SendTraceTag(19732637u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "{0} maximum attempts {1} upon Concurrency exception reached, give up.", logPrefix, maxAttempts);
				throw;
			}
		}
		throw new InvalidOperationException("RunWithRetryOnConcurrencyError :: Should not reach.");
	}

	private static void OnJobCompleted(JobBase job)
	{
		ULS.SendTraceTag(19244763u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "File Sync Job completed.");
		if (!(job is FileSyncJob fileSyncJob))
		{
			throw new SyncAgentPermanentException("SPFileSyncUtility.OnJobCompleted :: the job is not in type of FileSyncJob.");
		}
		OnWorkItemsComplete(fileSyncJob.End(), fileSyncJob.SyncAgentContext);
	}

	private static void OnWorkItemsComplete(IEnumerable<WorkItemBase> workItems, SyncAgentContextBase syncAgentContextBase)
	{
		if (!(syncAgentContextBase is FileSyncAgentContext syncAgentContext))
		{
			throw new SyncAgentPermanentException("SPFileSyncUtility.OnWorkItemsComplete :: syncAgentContextBase is not in type of FileSyncAgentContext");
		}
		Exception ex = null;
		foreach (WorkItemBase workItem in workItems)
		{
			try
			{
				OnWorkItemCompleted(workItem, syncAgentContext);
			}
			catch (Exception ex2)
			{
				ex = ex2;
				ULS.SendTraceTag(19244764u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "SPFileSyncUtility.OnWorkItemsComplete :: completing work item {0} failed. Tenant: {1}", workItem.WorkItemId, workItem.TenantContext.TenantId);
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private static void OnWorkItemCompleted(WorkItemBase workItem, FileSyncAgentContext syncAgentContext)
	{
		if (workItem == null)
		{
			throw new SyncAgentPermanentException("SPFileSyncUtility.OnWorkItemCompleted: workItem is null");
		}
		if (!(workItem is FileSyncWorkItem { Status: var status } fileSyncWorkItem))
		{
			throw new SyncAgentPermanentException(string.Format(CultureInfo.InvariantCulture, "SPFileSyncUtility.OnWorkItemCompleted: the work item has unexpected type {0}", new object[1] { workItem.GetType().FullName }));
		}
		SyncAgentExceptionBase syncAgentExceptionBase = ((fileSyncWorkItem.Errors != null && fileSyncWorkItem.Errors.Any()) ? fileSyncWorkItem.Errors.Last() : null);
		ULS.SendTraceTag(19244765u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPFileSyncUtility.OnWorkItemCompleted :: [TenantId={0}, WorkItemId={1}, WorkItemStatus={2}, LaseException={3}]", fileSyncWorkItem.TenantContext.TenantId, fileSyncWorkItem.WorkItemId, fileSyncWorkItem.Status, syncAgentExceptionBase);
		if (status == WorkItemStatus.Success)
		{
			return;
		}
		bool flag = true;
		if ((syncAgentExceptionBase != null && syncAgentExceptionBase is SyncAgentPermanentException) || !syncAgentContext.SyncAgentConfig.RetryStrategy.CanRetry(fileSyncWorkItem.TryCount))
		{
			flag = false;
		}
		if (flag)
		{
			fileSyncWorkItem.ExecuteTimeUTC = GetRetrySchedule(fileSyncWorkItem, syncAgentContext.SyncAgentConfig);
			if (syncAgentExceptionBase != null && syncAgentExceptionBase is SyncAgentTransientException)
			{
				throw syncAgentExceptionBase;
			}
			throw new SyncAgentTransientException("File Sync Work Item failed and will retry.", syncAgentExceptionBase);
		}
		if (syncAgentExceptionBase != null && syncAgentExceptionBase is SyncAgentPermanentException)
		{
			throw syncAgentExceptionBase;
		}
		throw new SyncAgentPermanentException("File Sync Work Item failed and give up.", syncAgentExceptionBase);
	}

	private static DateTime GetRetrySchedule(FileSyncWorkItem workItem, SyncAgentConfiguration syncAgentConfig)
	{
		TimeSpan retryInterval = syncAgentConfig.RetryStrategy.GetRetryInterval(workItem.TryCount);
		ULS.SendTraceTag(19244766u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPFileSyncUtility.GetRetrySchedule :: WorkItem {0} will be retried {1} seconds later.", workItem.SyncId, retryInterval.Seconds);
		return DateTime.UtcNow + retryInterval;
	}

	private static SPWorkItem GetWorkItemFromSite(SPSite cpcSite, Guid workItemType, Guid spWorkItemId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Expected O, but got Unknown
		SPWorkItemCollection allSiteWorkItems = GetAllSiteWorkItems(cpcSite, workItemType);
		foreach (SPWorkItem item in (SPBaseCollection)allSiteWorkItems)
		{
			SPWorkItem val = item;
			if (val.Id == spWorkItemId)
			{
				return val;
			}
		}
		return null;
	}

	private static bool WorkItemIsUnderProcessing(SPWorkItem workItem)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		return (workItem.InternalState & 1) == 1;
	}

	private static TimeSpan GetPolicyFileSyncSla(SPWeb cpcWeb)
	{
		if (cpcWeb.AllProperties.ContainsKey("dlc_PolicyFileSyncSLA"))
		{
			int num = (int)cpcWeb.GetProperty((object)"dlc_PolicyFileSyncSLA");
			if (num > 0)
			{
				return TimeSpan.FromSeconds(num);
			}
			switch (num)
			{
			case -1:
				ULS.SendTraceTag(20459987u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "[GetPolicyFileSyncSla] :: policy file sync was disabled for Site {0}, should not attempt to use its SLA.", cpcWeb.Site.ID);
				break;
			default:
				ULS.SendTraceTag(20459988u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "[GetPolicyFileSyncSla] :: policy file sync has invalid SLA {1} for Site {0}, this should never happen.", cpcWeb.Site.ID, num);
				break;
			case 0:
				break;
			}
		}
		return SPComplianceConfigurationSettings.Instance.PolicyFileSyncSlaTimeSpan;
	}
}
