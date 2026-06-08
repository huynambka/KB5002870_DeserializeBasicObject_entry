using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using Microsoft.Office.CompliancePolicy.PolicySync;
using Microsoft.Office.Server.DLC.Security;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Internal;

[Guid("3D724780-FF4C-466F-BF29-91AC15C2F900")]
[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
internal sealed class PersistentWorkItemQueueProvider : IWorkItemQueueProvider
{
	private SPSite policyCenterSite;

	private readonly int maxQueueLength;

	private readonly SPWorkItemCollection workItems;

	private readonly TimeSpan workItemExecuteDelayTime;

	public static PersistentWorkItemQueueProvider CreateForTimerJob(SPWorkItemCollection workItems, int maxQueueLength)
	{
		return new PersistentWorkItemQueueProvider(workItems, maxQueueLength);
	}

	public static PersistentWorkItemQueueProvider CreateForNotificationEndpoint(SPSite site, int maxQueueLength, TimeSpan workItemExecuteDelayTime)
	{
		return new PersistentWorkItemQueueProvider(site, maxQueueLength, workItemExecuteDelayTime);
	}

	private PersistentWorkItemQueueProvider(SPWorkItemCollection workItems, int maxQueueLength)
	{
		if (workItems == null)
		{
			throw new ArgumentNullException("workItems");
		}
		if (maxQueueLength <= 0)
		{
			throw new ArgumentException("max queue length for persistent queue provider can not be zero");
		}
		this.workItems = workItems;
		this.maxQueueLength = maxQueueLength;
	}

	private PersistentWorkItemQueueProvider(SPSite site, int maxQueueLength, TimeSpan workItemExecuteDelayTime)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		if (maxQueueLength <= 0)
		{
			throw new ArgumentException("max queue length for persistent queue provider can not be zero");
		}
		if (workItemExecuteDelayTime < TimeSpan.Zero)
		{
			throw new ArgumentException("workItemExecuteDelayTime for persistent queue provider can not be negative");
		}
		policyCenterSite = site;
		this.maxQueueLength = maxQueueLength;
		this.workItemExecuteDelayTime = workItemExecuteDelayTime;
	}

	public void Enqueue(WorkItemBase item)
	{
		InternalEnqueue(item);
		if (GetWorkItemType(item) == UnifiedPolicySyncStatusUpdateTimerJob.WorkItemGuidType)
		{
			EnsureOrderForStatusUpdateWorkItem((SyncStatusUpdateWorkitem)item);
		}
	}

	private void InternalEnqueue(WorkItemBase item)
	{
		//IL_01c3: Expected O, but got Unknown
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		Guid workItemType = GetWorkItemType(item);
		int workItemCount = SPWorkItemCollection.GetWorkItemCount(policyCenterSite.ContentDatabase, workItemType);
		ULS.SendTraceTag(4859330u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "UnifiedPolicySyncInfo: {0} queue length in ContentDB {1} {2}: {3}", GetQueueName(item), ((SPPersistedObject)policyCenterSite.ContentDatabase).Name, ((SPPersistedObject)policyCenterSite.ContentDatabase).Id, workItemCount);
		if (workItemCount >= maxQueueLength)
		{
			SyncAgentTransientException ex = new SyncAgentTransientException("Queue is full", isPerObjectException: false, SyncAgentErrorCode.EnqueueErrorQueueFull);
			ULS.SendTraceTag(4788955u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0} queue en-queue notification {1} fails due to queue full in ContentDB {2} {3}: {4}: {5}", GetQueueName(item), item.ExternalIdentity, ((SPPersistedObject)policyCenterSite.ContentDatabase).Name, ((SPPersistedObject)policyCenterSite.ContentDatabase).Id, ex.Message, ex.StackTrace);
			throw ex;
		}
		try
		{
			if (item.ExecuteTimeUTC == default(DateTime))
			{
				item.ExecuteTimeUTC = DateTime.UtcNow + workItemExecuteDelayTime;
			}
			item.WorkItemId = policyCenterSite.AddWorkItem(Guid.Empty, item.ExecuteTimeUTC, workItemType, policyCenterSite.RootWeb.ID, policyCenterSite.ID, -1, false, Guid.Empty, Guid.Empty, ((SPMember)policyCenterSite.RootWeb.CurrentUser).ID, item.Serialize(), (string)null, Guid.Empty).ToString();
			item.HasPersistentBackUp = true;
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(4788956u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0} queue en-queue notification {1} fails: {2}: {3}", GetQueueName(item), item.ExternalIdentity, ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			throw new SyncAgentTransientException("The item insertion has failed", (Exception)(object)ex3, isPerObjectException: false, SyncAgentErrorCode.EnqueueErrorItemFailure);
		}
	}

	public void Update(WorkItemBase item)
	{
		//IL_00e7: Expected O, but got Unknown
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Expected O, but got Unknown
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (string.IsNullOrEmpty(item.WorkItemId))
		{
			throw new ArgumentNullException("item.WorkItemId");
		}
		workItems.UpdateWorkItem(new Guid(item.WorkItemId), item.ExecuteTimeUTC, item.Serialize(), (string)null);
		if (!(GetWorkItemType(item) == UnifiedPolicySyncStatusUpdateTimerJob.WorkItemGuidType))
		{
			return;
		}
		try
		{
			policyCenterSite = new SPSite(workItems[new Guid(item.WorkItemId)].SiteId);
			EnsureOrderForStatusUpdateWorkItem((SyncStatusUpdateWorkitem)item);
		}
		catch (FileNotFoundException ex)
		{
			ULS.SendTraceTag(6030977u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0} queue notification {1} update fails: {2}: {3}", GetQueueName(item), item.ExternalIdentity, ex.Message, ex.StackTrace);
			throw new SyncAgentTransientException(ex.Message, ex, isPerObjectException: true);
		}
		catch (SPException ex2)
		{
			SPException ex3 = ex2;
			ULS.SendTraceTag(6030978u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "UnifiedPolicySyncError: {0} queue notification {1} update fails: {2}: {3}", GetQueueName(item), item.ExternalIdentity, ((Exception)(object)ex3).Message, ((Exception)(object)ex3).StackTrace);
			throw new SyncAgentTransientException(((Exception)(object)ex3).Message, (Exception)(object)ex3);
		}
		finally
		{
			if (policyCenterSite != null)
			{
				policyCenterSite.Dispose();
				policyCenterSite = null;
			}
		}
	}

	public void Delete(WorkItemBase item)
	{
		if (item == null)
		{
			throw new ArgumentNullException("item");
		}
		if (string.IsNullOrEmpty(item.WorkItemId))
		{
			throw new ArgumentNullException("item.WorkItemId");
		}
		workItems.DeleteWorkItem(new Guid(item.WorkItemId));
	}

	private static Guid GetWorkItemType(WorkItemBase item)
	{
		if (item is SyncWorkItem)
		{
			return UnifiedPolicySyncTimerJob.WorkItemGuidType;
		}
		if (item is SyncStatusUpdateWorkitem)
		{
			return UnifiedPolicySyncStatusUpdateTimerJob.WorkItemGuidType;
		}
		throw new NotSupportedException(string.Concat("work item type ", item.GetType(), " is not supported by persistent Q provider."));
	}

	private static string GetQueueName(WorkItemBase item)
	{
		if (item is SyncWorkItem)
		{
			return "UnifiedPolicySyncJob";
		}
		if (item is SyncStatusUpdateWorkitem)
		{
			return "UnifiedPolicySyncStatusUpdateJob";
		}
		throw new NotSupportedException(string.Concat("work item type ", item.GetType(), " is not supported by persistent Q provider."));
	}

	private void EnsureOrderForStatusUpdateWorkItem(SyncStatusUpdateWorkitem item)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Expected O, but got Unknown
		SPWorkItemCollection val = new SPWorkItemCollection(policyCenterSite, UnifiedPolicySyncStatusUpdateTimerJob.WorkItemGuidType);
		val.MustGetAllWorkItems = true;
		uint num = default(uint);
		uint num2 = default(uint);
		object obj = default(object);
		policyCenterSite.GetWorkItems(val, ref num, ref num2, ref obj);
		Guid guid = new Guid(item.WorkItemId);
		if ((((SPBaseCollection)val).Count == 1 && val[0].Id == guid) || ((SPBaseCollection)val).Count == 0)
		{
			return;
		}
		SyncStatusUpdateWorkitem syncStatusUpdateWorkitem = new SyncStatusUpdateWorkitem(Guid.NewGuid().ToString(), item.ProcessNow, item.TenantContext, item.StatusUpdates.ToList(), item.StatusUpdateSvcUrl);
		syncStatusUpdateWorkitem.ExecuteTimeUTC = item.ExecuteTimeUTC;
		bool flag = false;
		foreach (SPWorkItem item2 in (SPBaseCollection)val)
		{
			SPWorkItem val2 = item2;
			if (val2.Id == guid || val2.BinaryPayload == null)
			{
				continue;
			}
			SyncStatusUpdateWorkitem syncStatusUpdateWorkitem2;
			try
			{
				syncStatusUpdateWorkitem2 = (SyncStatusUpdateWorkitem)WorkItemBase.Deserialize(val2.BinaryPayload);
				if (syncStatusUpdateWorkitem2 == null)
				{
					ULS.SendTraceTag(51701535u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Error while Deserialization of SyncStatusUpdateWorkitem");
					continue;
				}
			}
			catch (SafeSerialization.BlockedTypeException ex)
			{
				ULS.SendTraceTag(508870810u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Error while Deserialization of WorkItemBase : exception " + ex.Message + "Call Stack :" + ex.StackTrace);
				continue;
			}
			bool flag2 = false;
			foreach (UnifiedPolicyStatus statusUpdate in syncStatusUpdateWorkitem.StatusUpdates)
			{
				foreach (UnifiedPolicyStatus statusUpdate2 in syncStatusUpdateWorkitem2.StatusUpdates)
				{
					if (statusUpdate2.ObjectId == statusUpdate.ObjectId && statusUpdate2.Version != null && statusUpdate.Version != null)
					{
						bool flag3 = statusUpdate2.Version.CompareTo(statusUpdate.Version) > 0 && syncStatusUpdateWorkitem2.ExecuteTimeUTC < syncStatusUpdateWorkitem.ExecuteTimeUTC;
						bool flag4 = statusUpdate2.Version.CompareTo(statusUpdate.Version) < 0 && syncStatusUpdateWorkitem2.ExecuteTimeUTC > syncStatusUpdateWorkitem.ExecuteTimeUTC;
						if (flag3 || flag4)
						{
							flag = true;
							syncStatusUpdateWorkitem.Merge(syncStatusUpdateWorkitem2);
							flag2 = true;
							break;
						}
					}
				}
				if (flag2)
				{
					break;
				}
			}
		}
		if (flag)
		{
			syncStatusUpdateWorkitem.ExecuteTimeUTC += new TimeSpan(0, 0, 1);
			InternalEnqueue(syncStatusUpdateWorkitem);
		}
	}

	public IList<WorkItemBase> Dequeue(int maxCount)
	{
		throw new NotSupportedException("Dequeue is not supported by persistent Q provider");
	}

	public IList<WorkItemBase> GetAll()
	{
		throw new NotSupportedException("Dequeue is not supported by persistent Q provider");
	}

	public bool IsEmpty()
	{
		throw new NotSupportedException("IsEmpty is not supported by persistent Q provider");
	}

	public void OnWorkItemCompleted(WorkItemBase item)
	{
		throw new NotSupportedException("Dequeue is not supported by persistent Q provider");
	}

	public void OnAllWorkItemDispatched()
	{
		throw new NotSupportedException("Dequeue is not supported by persistent Q provider");
	}
}
