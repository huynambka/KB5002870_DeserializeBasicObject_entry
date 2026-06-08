using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

public class SPDarTaskInfoManager
{
	private Dictionary<string, SPTenantDarTaskInfo> darTaskInfoCache;

	private SPContentDatabase contentDatabase;

	private bool changeBasedTaskProcessing;

	private object lockObject = new object();

	public SPDarTaskInfoManager(SPContentDatabase contentDatabase)
		: this(contentDatabase, changeBasedTaskProcessing: false)
	{
	}

	internal SPDarTaskInfoManager(SPContentDatabase contentDatabase, bool changeBasedTaskProcessing)
	{
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		this.contentDatabase = contentDatabase;
		this.changeBasedTaskProcessing = changeBasedTaskProcessing;
	}

	public SPTenantDarTaskInfo Get(string tenantId, DarTaskCategory taskCategory)
	{
		EnsureCache(taskCategory);
		if (darTaskInfoCache.ContainsKey(tenantId))
		{
			return darTaskInfoCache[tenantId];
		}
		return null;
	}

	public List<SPTenantDarTaskInfo> GetAll(DarTaskCategory taskCategory)
	{
		EnsureCache(taskCategory);
		SortedDictionary<DateTime, SPTenantDarTaskInfo> sortedDictionary = new SortedDictionary<DateTime, SPTenantDarTaskInfo>();
		foreach (string key in darTaskInfoCache.Keys)
		{
			SPTenantDarTaskInfo sPTenantDarTaskInfo = darTaskInfoCache[key];
			if (sPTenantDarTaskInfo.TaskCountTotal == 0)
			{
				ULS.SendTraceTag(16819713u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "SPDarTaskInfoManager-GetAll(): Tenant {0} is skipped as it does not have any task under category {1}.", key, taskCategory);
				continue;
			}
			if (sPTenantDarTaskInfo.EarliestQueuedTime > DateTime.UtcNow.AddSeconds(10.0))
			{
				ULS.SendTraceTag(16819714u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, "SPDarTaskInfoManager-GetAll(): Tenant {0} is skipped as its EarliestQueuedTime = {1}. Total task count = {2}.", key, sPTenantDarTaskInfo.EarliestQueuedTime.ToString("UTC: MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture), sPTenantDarTaskInfo.TaskCountTotal);
				continue;
			}
			bool flag = true;
			try
			{
				int num = 500;
				while (sortedDictionary.ContainsKey(sPTenantDarTaskInfo.EarliestQueuedTime))
				{
					if (num-- == 0)
					{
						flag = false;
						ULS.SendTraceTag(16819715u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPDarTaskInfoManager-GetAll(): Temporarily skip tenant {0} as the queue cannot find a proper position for earliest queued time {1}.", key, sPTenantDarTaskInfo.EarliestQueuedTime.ToString("UTC: MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture));
						break;
					}
					sPTenantDarTaskInfo.EarliestQueuedTime = sPTenantDarTaskInfo.EarliestQueuedTime.AddTicks(500 - num);
				}
			}
			catch (ArgumentOutOfRangeException ex)
			{
				ULS.SendTraceTag(16819716u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "SPDarTaskInfoManager-GetAll(): Failed to add tenant {0} with earliest queued time {1} task info. Error: {2}", key, sPTenantDarTaskInfo.EarliestQueuedTime.ToString("UTC: MM/dd/yyyy HH:mm:ss.fff", CultureInfo.InvariantCulture), ex.ToString());
			}
			if (flag)
			{
				sortedDictionary.Add(sPTenantDarTaskInfo.EarliestQueuedTime, sPTenantDarTaskInfo);
			}
		}
		return sortedDictionary.Values.OrderBy((SPTenantDarTaskInfo c) => c.UsageIndex).ThenBy((SPTenantDarTaskInfo c1) => c1.EarliestQueuedTime).ToList();
	}

	public void UpdateCache(SPTenantDarTaskInfo taskInfo)
	{
		if (taskInfo == null)
		{
			throw new ArgumentNullException("taskInfo");
		}
		if (darTaskInfoCache == null)
		{
			darTaskInfoCache = new Dictionary<string, SPTenantDarTaskInfo>();
		}
		darTaskInfoCache[taskInfo.TenantId] = taskInfo;
	}

	private void EnsureCache(DarTaskCategory taskCategory)
	{
		if (darTaskInfoCache != null)
		{
			return;
		}
		lock (lockObject)
		{
			if (darTaskInfoCache == null)
			{
				LoadAll(taskCategory);
			}
		}
	}

	private void LoadAll(DarTaskCategory taskCategory)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Expected O, but got Unknown
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Expected O, but got Unknown
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e4: Expected O, but got Unknown
		darTaskInfoCache = new Dictionary<string, SPTenantDarTaskInfo>();
		SPMonitoredScope val = new SPMonitoredScope("SPDarTaskInfoManager-LoadAll");
		try
		{
			Dictionary<Guid, Guid> dictionary = null;
			SPMonitoredScope val2 = new SPMonitoredScope("SPDarTaskInfoManager-LoadAll-GetWorkItems");
			try
			{
				dictionary = GetWorkItems();
				ULS.SendTraceTag(9187392u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPDarTaskInfoManager-LoadAll(Initial load): Loaded {0} work items from SPContentDatabase [Id={1}, Name={2}].", dictionary.Count, ((SPPersistedObject)contentDatabase).Id, ((SPPersistedObject)contentDatabase).Name);
			}
			finally
			{
				((IDisposable)val2)?.Dispose();
			}
			SPWorkItemCollection val3 = new SPWorkItemCollection(contentDatabase, SPComplianceConstants.DarTaskInfoWorkItemType);
			foreach (Guid key in dictionary.Keys)
			{
				Guid guid = dictionary[key];
				try
				{
					SPMonitoredScope val4 = new SPMonitoredScope("SPDarTaskInfoManager-LoadAll-ProcessSite:" + guid);
					try
					{
						SPSite val5 = new SPSite(guid, SPUserToken.SystemAccount);
						try
						{
							SPWeb val6 = val5.OpenWeb();
							try
							{
								if (taskCategory == DarTaskCategory.High && changeBasedTaskProcessing)
								{
									using SPPolicyStore policyStore = new SPPolicyStore(val6);
									string text = ((val5.SiteSubscription == null) ? "<N/A>" : val5.SiteSubscription.Id.Id.ToString("D"));
									try
									{
										if (!SPComplianceUtility.NeedToRunHighPriorityDarTasksUnderExpressMode(policyStore))
										{
											ULS.SendTraceTag(18474898u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "No change found for tenant with site subscription {0}. Skip processing policy center site {1}.", text, guid.ToString("D"));
											continue;
										}
										ULS.SendTraceTag(18474899u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Found changes for tenant with site subscription {0}. Policy center site {1} needs to be processed.", text, guid.ToString("D"));
									}
									catch (Exception ex)
									{
										ULS.SendExceptionTag(18474900u, ULSCat.msoulscat_DLC_Policy, ex, "Failed to detect changes for tenant with subscription {0}. Assume the tenant has changes.", text);
									}
								}
								using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(val6);
								try
								{
									sPDarTaskStore.ResetUnfinishedTaskStatus();
									SPTenantDarTaskInfo tenantDarTaskInfo = sPDarTaskStore.GetTenantDarTaskInfo(taskCategory);
									if (tenantDarTaskInfo.TaskCountTotal == 0)
									{
										ULS.SendTraceTag(5834656u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Deleting WorkItem since Number of tasks is 0. WorkItem Id: {0}. PolicyCenter SiteId: {1}", key, val5.ID);
										val3.DeleteWorkItem(key);
									}
									UpdateCache(tenantDarTaskInfo);
									ULS.SendTraceTag(5834657u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Adding DarTaskInfo for PolicyCenter SiteId: {0}.", val5.ID);
								}
								catch (Exception ex2)
								{
									ULS.SendTraceTag(5834658u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Exception when trying to get Dar Task Info. PolicyCenter SiteId: {0} Exception: {1}.", val5.ID, ex2);
								}
							}
							finally
							{
								((IDisposable)val6)?.Dispose();
							}
						}
						finally
						{
							((IDisposable)val5)?.Dispose();
						}
					}
					finally
					{
						((IDisposable)val4)?.Dispose();
					}
				}
				catch (DirectoryNotFoundException ex3)
				{
					ULS.SendExceptionTag(18474901u, ULSCat.msoulscat_DLC_Policy, ex3, "Deleting WorkItem since Site cannot be instantiated. WorkItemId:{0}. PolicyCenter SiteId: {1}.", key, dictionary[key]);
					val3.DeleteWorkItem(key);
				}
				catch (FileNotFoundException ex4)
				{
					ULS.SendTraceTag(5834659u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Deleting WorkItem since Site cannot be instantiated. WorkItemId:{0}. PolicyCenter SiteId: {1}. Exception: {2} ", key, dictionary[key], ex4);
					val3.DeleteWorkItem(key);
				}
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private Dictionary<Guid, Guid> GetWorkItems()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Expected O, but got Unknown
		Dictionary<Guid, Guid> dictionary = new Dictionary<Guid, Guid>();
		SPWorkItemCollection val = new SPWorkItemCollection(contentDatabase, SPComplianceConstants.DarTaskInfoWorkItemType);
		val.GetAllWorkItems = true;
		uint num = default(uint);
		uint num2 = default(uint);
		object obj = default(object);
		contentDatabase.GetWorkItems(val, ref num, ref num2, ref obj);
		if (((SPBaseCollection)val).Count > 0)
		{
			foreach (SPWorkItem item in (SPBaseCollection)val)
			{
				SPWorkItem val2 = item;
				dictionary.Add(val2.Id, val2.SiteId);
			}
			val.RevertAllInProgressWorkItems(contentDatabase, SPComplianceConstants.DarTaskInfoWorkItemType);
			foreach (Guid key in dictionary.Keys)
			{
				val.UpdateWorkItem(key, DateTime.UtcNow, (byte[])null, (string)null);
			}
		}
		return dictionary;
	}
}
