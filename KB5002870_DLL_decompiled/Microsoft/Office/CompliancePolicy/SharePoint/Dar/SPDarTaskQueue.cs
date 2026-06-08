using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

public class SPDarTaskQueue : DarTaskQueue
{
	private SPContentDatabase contentDatabase;

	private bool useChangeBasedTaskProcessing;

	private SPDarTaskInfoManager taskInfoManager;

	private SPDarTaskInfoManager TaskInfoManager
	{
		get
		{
			if (taskInfoManager == null)
			{
				taskInfoManager = new SPDarTaskInfoManager(contentDatabase, useChangeBasedTaskProcessing);
			}
			return taskInfoManager;
		}
	}

	public SPDarTaskQueue(SPContentDatabase contentDatabase)
		: this(contentDatabase, useChangeBasedTaskProcessing: false)
	{
	}

	internal SPDarTaskQueue(SPContentDatabase contentDatabase, bool useChangeBasedTaskProcessing)
	{
		if ((SPPersistedObject)(object)contentDatabase == (SPPersistedObject)null)
		{
			throw new ArgumentNullException("contentDatabase");
		}
		this.contentDatabase = contentDatabase;
		this.useChangeBasedTaskProcessing = useChangeBasedTaskProcessing;
	}

	public override IEnumerable<DarTask> Dequeue(int count, DarTaskCategory category, object availableResource = null)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Expected O, but got Unknown
		if (count <= 0)
		{
			throw new ArgumentException("Count should be more than 0", "count");
		}
		List<DarTask> list = new List<DarTask>();
		List<SPTenantDarTaskInfo> list2 = null;
		try
		{
			list2 = TaskInfoManager.GetAll(category);
			ULS.SendTraceTag(9187355u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPDarTaskQueue-Dequeue: Loaded {0} DAR task information items of category {1}.", list2.Count, category);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4781135u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Dar Task Dequeue failed when getting cached entries. Exception : {2} ", ex);
			return list;
		}
		if (list2 == null)
		{
			ULS.SendTraceTag(4781136u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Dar Task Dequeue failed when getting cached entries. Null returned");
			return list;
		}
		SPMonitoredScope val = new SPMonitoredScope("Dar Task Queue - Dequeue");
		try
		{
			int num = count;
			foreach (SPTenantDarTaskInfo item in list2)
			{
				int num2 = ((item.TaskCountsPerCategory[(int)category] > num) ? num : item.TaskCountsPerCategory[(int)category]);
				if (num2 <= 0)
				{
					continue;
				}
				int num3 = 0;
				try
				{
					using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(item.PolicyCenterUrl);
					IEnumerable<DarTask> enumerable = sPDarTaskStore.Dequeue(num2, category);
					num3 = enumerable.Count();
					foreach (DarTask item2 in enumerable)
					{
						item2.TaskState = DarTaskState.Ready;
						item2.TaskScheduledTime = DateTime.UtcNow;
						sPDarTaskStore.UpdateDarTask(item2);
						list.Add(item2);
					}
					SPTenantDarTaskInfo tenantDarTaskInfo = sPDarTaskStore.GetTenantDarTaskInfo(category);
					TaskInfoManager.UpdateCache(tenantDarTaskInfo);
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(4781137u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Dar Task Dequeue failed when dequeing tasks. Exception: {0}", ex2);
				}
				num -= num3;
				if (num == 0)
				{
					break;
				}
			}
			if (num > 0)
			{
				ULS.SendTraceTag(4781138u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Dar Task Dequeue could not dequeue requested number of tasks. Number of tasks requested: {0} Number of tasks not dequeued: {1}", count, num);
			}
			else
			{
				ULS.SendTraceTag(4781139u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Dar Task Dequeue dequeued {0} tasks.", count);
			}
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
		return list;
	}

	public override void Enqueue(DarTask darTask)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected O, but got Unknown
		if (darTask == null)
		{
			throw new ArgumentNullException("darTask");
		}
		SPMonitoredScope val = new SPMonitoredScope("Dar Task Queue - Enqueue");
		try
		{
			string policyCenterUrl = SPComplianceUtility.GetPolicyCenterUrl(darTask.TenantId, contentDatabase.WebApplication);
			using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(policyCenterUrl);
			sPDarTaskStore.CreateWorkItem();
			sPDarTaskStore.Enqueue(darTask);
			SPTenantDarTaskInfo tenantDarTaskInfo = sPDarTaskStore.GetTenantDarTaskInfo(darTask.Category);
			TaskInfoManager.UpdateCache(tenantDarTaskInfo);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public override void UpdateTask(DarTask darTask)
	{
		if (darTask == null)
		{
			throw new ArgumentNullException("darTask");
		}
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(SPComplianceUtility.GetPolicyCenterUrl(darTask.TenantId, contentDatabase.WebApplication));
		sPDarTaskStore.UpdateDarTask(darTask);
		if (darTask.TaskState == DarTaskState.Ready)
		{
			sPDarTaskStore.CreateWorkItem();
		}
		SPTenantDarTaskInfo tenantDarTaskInfo = sPDarTaskStore.GetTenantDarTaskInfo(darTask.Category);
		TaskInfoManager.UpdateCache(tenantDarTaskInfo);
	}

	public IEnumerable<DarTask> GetRunningTasks(DateTime minExecutionStartTime, DateTime maxExecutionStartTime, string taskType = null, string tenantId = null)
	{
		if (tenantId == null)
		{
			throw new ArgumentNullException("Tenant Id is required");
		}
		throw new NotImplementedException();
	}

	public void DeleteCompletedTask(DateTime maxCompletionTime, string taskType = null, string tenantId = null)
	{
		if (tenantId == null)
		{
			throw new ArgumentNullException("Tenant Id is required");
		}
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(SPComplianceUtility.GetPolicyCenterUrl(tenantId, contentDatabase.WebApplication));
		sPDarTaskStore.DeleteCompletedTasks(maxCompletionTime, taskType);
	}

	public IEnumerable<DarTask> GetCompletedTasks(DateTime minCompletionTime, string taskType = null, string tenantId = null)
	{
		if (tenantId == null)
		{
			throw new ArgumentNullException("Tenant Id is required");
		}
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(SPComplianceUtility.GetPolicyCenterUrl(tenantId, contentDatabase.WebApplication));
		return sPDarTaskStore.GetCompletedTasks(minCompletionTime, taskType);
	}

	public override IEnumerable<DarTask> GetLastScheduledTasks(string tenantId)
	{
		if (tenantId == null)
		{
			throw new ArgumentNullException("tenantId");
		}
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(SPComplianceUtility.GetPolicyCenterUrl(tenantId, contentDatabase.WebApplication));
		return sPDarTaskStore.GetLastScheduledTasks();
	}

	public override void DeleteTasks(DarFilter filter)
	{
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(SPComplianceUtility.GetPolicyCenterUrl(filter.TenantId, contentDatabase.WebApplication));
		sPDarTaskStore.DeleteDarTasks(filter);
	}

	public override IEnumerable<DarTask> GetTasks(DarFilter filter)
	{
		using SPDarTaskStore sPDarTaskStore = new SPDarTaskStore(SPComplianceUtility.GetPolicyCenterUrl(filter.TenantId, contentDatabase.WebApplication));
		return sPDarTaskStore.GetDarTasks(filter);
	}
}
