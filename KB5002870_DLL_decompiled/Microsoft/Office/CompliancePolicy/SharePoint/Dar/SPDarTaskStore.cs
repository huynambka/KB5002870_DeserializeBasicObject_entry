using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.CompliancePolicy.ComplianceTask;
using Microsoft.Office.CompliancePolicy.Dar;
using Microsoft.Office.CompliancePolicy.PolicyConfiguration;
using Microsoft.Office.DocumentManagement.Internal;
using Microsoft.Office.RecordsManagement.Internal;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.CompliancePolicy.SharePoint.Dar;

public class SPDarTaskStore : IDisposable
{
	private SPSite darTaskStoreSite;

	private SPWeb darTaskStoreWeb;

	private bool shouldDisposeSite;

	private SPDarTaskFactory spDarTaskFactory;

	private Dictionary<string, DarTaskAggregate> darTaskAggregates;

	private List<string> validKeys;

	private SPTenantPropertyManager tenantPropertyManager;

	private object lockObject = new object();

	private string textEQTemplate = "\r\n   <Eq>\r\n    <FieldRef ID=\"{0}\"/>\r\n    <Value Type=\"Text\">{1}</Value>\r\n   </Eq>";

	private string dateLETemplate = "\r\n   <Leq>\r\n    <FieldRef ID=\"{0}\"/>\r\n    <Value Type=\"DateTime\" InclueTimeValue=\"TRUE\">{1}</Value>\r\n   </Leq>";

	private string dateGETemplate = "\r\n   <Geq>\r\n    <FieldRef ID=\"{0}\"/>\r\n    <Value Type=\"DateTime\" InclueTimeValue=\"TRUE\">{1}</Value>\r\n   </Geq>";

	private Dictionary<string, DarTaskAggregate> DarTaskAggregates
	{
		get
		{
			if (darTaskAggregates == null)
			{
				darTaskAggregates = new Dictionary<string, DarTaskAggregate>();
				Dictionary<string, string> dictionary = TenantPropertyManager.Get(TenantPropertyGroup.DarTaskAggregate);
				foreach (string item in dictionary.Keys.Where((string k) => ValidKeys.Contains(k, StringComparer.OrdinalIgnoreCase)))
				{
					DarTaskAggregate darTaskAggregate = SPComplianceUtility.DeserializeDarTaskAggregate(dictionary[item]);
					if (!darTaskAggregates.ContainsKey(darTaskAggregate.TaskType))
					{
						darTaskAggregates.Add(darTaskAggregate.TaskType, darTaskAggregate);
					}
				}
			}
			return darTaskAggregates;
		}
	}

	private List<string> ValidKeys
	{
		get
		{
			if (validKeys == null)
			{
				validKeys = SPComplianceUtility.GetValidAggregateKeys();
			}
			return validKeys;
		}
	}

	private SPDarTaskFactory SPDarTaskFactory
	{
		get
		{
			if (spDarTaskFactory == null)
			{
				spDarTaskFactory = new SPDarTaskFactory(darTaskStoreWeb.Site.ContentDatabase);
			}
			return spDarTaskFactory;
		}
	}

	private SPTenantPropertyManager TenantPropertyManager
	{
		get
		{
			if (tenantPropertyManager == null)
			{
				tenantPropertyManager = new SPTenantPropertyManager(darTaskStoreWeb.Site.Url);
			}
			return tenantPropertyManager;
		}
	}

	private SPList DarTasksList => EcmCommonUrls.GetList(darTaskStoreWeb, EcmCommonUrls.Id.DarTaskList);

	public SPDarTaskStore(SPWeb web)
		: this(web, skipFeatureCheck: false)
	{
	}

	public SPDarTaskStore(SPWeb web, bool skipFeatureCheck)
	{
		if (web == null)
		{
			throw new ArgumentNullException("web");
		}
		if (!skipFeatureCheck)
		{
			SPComplianceUtility.CheckSiteLevelPolicyFeatureEnabled(web.Site);
		}
		darTaskStoreWeb = web;
		darTaskStoreSite = web.Site;
	}

	internal SPDarTaskStore(string policyCenterUrl)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Expected O, but got Unknown
		if (string.IsNullOrEmpty(policyCenterUrl))
		{
			throw new ArgumentNullException("policyStoreUrl");
		}
		darTaskStoreSite = new SPSite(policyCenterUrl);
		shouldDisposeSite = true;
		SPComplianceUtility.CheckSiteLevelPolicyFeatureEnabled(darTaskStoreSite);
		darTaskStoreWeb = darTaskStoreSite.RootWeb;
	}

	public void Dispose()
	{
		if (shouldDisposeSite)
		{
			darTaskStoreSite.Dispose();
		}
		if (tenantPropertyManager != null)
		{
			tenantPropertyManager.Dispose();
		}
		GC.SuppressFinalize(this);
	}

	public void UpdateDarTask(DarTask darTask)
	{
		UpdateDarTask(darTask, IsNew(darTask));
	}

	private void UpdateDarTask(DarTask darTask, bool isNew)
	{
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		if (darTask == null)
		{
			throw new ArgumentNullException("darTask");
		}
		Validate(darTask);
		try
		{
			SPListItem val = null;
			val = ((!isNew) ? GetDarTaskListItem(darTask.Id, ThrowIfNull: true) : DarTasksList.AddItem());
			FillListItem(val, darTask);
			((SPItem)val).Update();
			ULS.SendTraceTag(5284506u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Verbose, "Updated Dar Task with Id: {0}", darTask.Id);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4781140u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Error updating Dar Task: {0}", ex.ToString());
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.Dar_ErrorUpdateDarTask, darTask.Id), ex);
		}
	}

	public DarTask GetDarTask(string darTaskId, bool throwIfNull = true)
	{
		return GetDarTask(GetDarTaskListItem(darTaskId, throwIfNull));
	}

	public void DeleteDarTasks(DarFilter filter)
	{
		//IL_02a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b0: Expected O, but got Unknown
		//IL_02ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_02f6: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(filter.TaskType))
		{
			AppendQueryAndCondition(stringBuilder, true, textEQTemplate, IPFieldIds.Dar_TaskType.ToString(), filter.TaskType);
		}
		if (!string.IsNullOrEmpty(filter.TaskId))
		{
			AppendQueryAndCondition(stringBuilder, true, textEQTemplate, IPFieldIds.Dar_TaskId.ToString(), filter.TaskId);
		}
		if (filter.TaskStates != null && filter.TaskStates.Count() > 0)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			DarTaskState[] taskStates = filter.TaskStates;
			foreach (DarTaskState darTaskState in taskStates)
			{
				AppendQueryOrCondition(stringBuilder2, true, textEQTemplate, IPFieldIds.Dar_TaskState.ToString(), darTaskState.ToString());
			}
			AppendQueryAndCondition(stringBuilder, true, stringBuilder2.ToString());
		}
		if (filter.MinQueuedTime != default(DateTime))
		{
			AppendQueryAndCondition(stringBuilder, true, dateGETemplate, IPFieldIds.Dar_MinTaskScheduleTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(filter.MinQueuedTime));
		}
		if (filter.MaxQueuedTime != default(DateTime))
		{
			AppendQueryAndCondition(stringBuilder, true, dateLETemplate, IPFieldIds.Dar_MinTaskScheduleTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(filter.MaxQueuedTime));
		}
		if (filter.MinCompletionTime != default(DateTime))
		{
			AppendQueryAndCondition(stringBuilder, true, dateGETemplate, IPFieldIds.Dar_TaskCompletionTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(filter.MinCompletionTime));
		}
		if (filter.MaxCompletionTime != default(DateTime))
		{
			AppendQueryAndCondition(stringBuilder, true, dateLETemplate, IPFieldIds.Dar_TaskCompletionTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(filter.MaxCompletionTime));
		}
		SPList darTasksList = DarTasksList;
		SPListItemCollection items;
		if (stringBuilder.Length == 0)
		{
			items = darTasksList.Items;
		}
		else
		{
			stringBuilder.Insert(0, "<Where>");
			stringBuilder.Append("</Where>");
			SPQuery val = new SPQuery();
			val.Query = stringBuilder.ToString();
			val.ViewFields = "<FieldRef Name=\"ID\"/>";
			items = darTasksList.GetItems(val);
		}
		int num = 0;
		StringBuilder stringBuilder3 = new StringBuilder();
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val2 = item;
			stringBuilder3.AppendFormat(CultureInfo.InvariantCulture, "<Method><SetList Scope=\"Request\">{0}</SetList>", new object[1] { darTasksList.ID });
			stringBuilder3.AppendFormat(CultureInfo.InvariantCulture, "<SetVar Name=\"ID\">{0}</SetVar>", new object[1] { ((SPItem)val2).ID });
			stringBuilder3.Append("<SetVar Name=\"Cmd\">Delete</SetVar></Method>");
			num++;
		}
		if (num > 0)
		{
			string text = string.Format(CultureInfo.InvariantCulture, "<?xml version=\"1.0\" encoding=\"UTF-8\"?><Batch>{0}</Batch>", new object[1] { stringBuilder3.ToString() });
			darTaskStoreWeb.ProcessBatchData(text);
			ULS.SendTraceTag(19261149u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "DeleteDarTasks: Deleted {0} tasks.", num);
		}
		else
		{
			ULS.SendTraceTag(19261150u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "DeleteDarTasks: No task to delete by the given filter.");
		}
	}

	public void Enqueue(DarTask darTask)
	{
		if (darTask == null)
		{
			throw new ArgumentNullException("darTask");
		}
		CheckIfEnabled(darTask.TaskType, throwException: true);
		if (darTask.TaskQueuedTime == DateTime.MinValue)
		{
			darTask.TaskQueuedTime = DateTime.UtcNow;
		}
		ULS.SendTraceTag(6371278u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Enqueuing Task. Id:{0} TaskType:{1}.TenantId: {2}", darTask.Id, darTask.TaskType, string.IsNullOrEmpty(darTask.TenantId) ? string.Empty : darTask.TenantId);
		UpdateDarTask(darTask, isNew: true);
	}

	public IEnumerable<DarTask> Dequeue(int count, DarTaskCategory category, object availableResource = null)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Expected O, but got Unknown
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Expected O, but got Unknown
		if (count <= 0)
		{
			throw new ArgumentException("Count should be more than 0", "count");
		}
		if (DarTaskAggregates.Count == 0)
		{
			ULS.SendTraceTag(4806431u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping Dequeue as no DarTaskAggregate is found.");
			return null;
		}
		SPMonitoredScope val = new SPMonitoredScope("Dar Task Store - Dequeue");
		try
		{
			List<DarTask> list = new List<DarTask>();
			int num = 3;
			SPListItemCollection tasksForDequeue = GetTasksForDequeue(category, count * num);
			Dictionary<string, DateTime> dictionary = null;
			foreach (SPListItem item in (SPBaseCollection)tasksForDequeue)
			{
				SPListItem listItem = item;
				DarTask darTask = GetDarTask(listItem);
				if (!CheckIfEnabled(darTask.TaskType, throwException: false))
				{
					continue;
				}
				if (darTask.TaskSynchronizationOption == TaskSynchronizationOption.None)
				{
					LogDequeue(darTask);
					list.Add(darTask);
					if (list.Count == count)
					{
						return list;
					}
					continue;
				}
				if (dictionary == null)
				{
					dictionary = GetSequencedTasks();
				}
				string text = darTask.TaskSynchronizationKey ?? "";
				if (!dictionary.ContainsKey(text))
				{
					ULS.SendTraceTag(5853572u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Sequenced Items dictionary does not contain entry for Sync Key: {0} when processing Task Id: {1}", text, darTask.Id);
				}
				else if (darTask.TaskQueuedTime == dictionary[text])
				{
					LogDequeue(darTask);
					list.Add(darTask);
					if (list.Count == count)
					{
						return list;
					}
				}
				else
				{
					ULS.SendTraceTag(5853573u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping Dequeue of Dar Task {0} as there are pending tasks of same TaskSynchronizationKey", darTask.Id);
				}
			}
			if (list.Count < count)
			{
				ULS.SendTraceTag(5853574u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Number of tasks retrieved for Dequeue {0} less than requested {1}", list.Count, count);
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public SPTenantDarTaskInfo GetTenantDarTaskInfo(DarTaskCategory taskCategory)
	{
		//IL_02c8: Expected O, but got Unknown
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Expected O, but got Unknown
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_010f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0116: Expected O, but got Unknown
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(string.Format(CultureInfo.InvariantCulture, "GetTenantDarTaskInfo:{0}", new object[1] { taskCategory.ToString() }), TaggingUtilities.ReserveTag(9185432u), TaggingUtilities.ReserveTag(9185433u), TaggingUtilities.ReserveTag(9185434u), (SPLogType)1);
		SPMonitoredScope val = new SPMonitoredScope("GetTenantDarTaskInfo");
		try
		{
			if (darTaskStoreSite == null)
			{
				string text = $"No dar task store site for taskCategory:{taskCategory}";
				ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042262u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, text);
				throw new SPException(text);
			}
			SPTenantDarTaskInfo sPTenantDarTaskInfo = new SPTenantDarTaskInfo();
			SPListItemCollection tenantTaskInfoListItems = GetTenantTaskInfoListItems();
			sPTenantDarTaskInfo.PolicyCenterUrl = darTaskStoreSite.Url;
			Guid? tenantId = SPComplianceUtility.GetTenantId(darTaskStoreSite);
			if (tenantId.HasValue)
			{
				sPReliabilityMonitor.SiteSubscriptionId = tenantId.Value;
			}
			sPTenantDarTaskInfo.TenantId = tenantId.ToString();
			sPTenantDarTaskInfo.TaskCountTotal = ((SPBaseCollection)tenantTaskInfoListItems).Count;
			sPTenantDarTaskInfo.EarliestQueuedTime = DateTime.MaxValue;
			foreach (SPListItem item in (SPBaseCollection)tenantTaskInfoListItems)
			{
				SPListItem listItem = item;
				DarTask darTask = GetDarTask(listItem);
				sPTenantDarTaskInfo.TaskCountsPerCategory[(int)darTask.Category]++;
				if (darTask.TaskQueuedTime < sPTenantDarTaskInfo.EarliestQueuedTime && darTask.Category == taskCategory)
				{
					sPTenantDarTaskInfo.EarliestQueuedTime = darTask.TaskQueuedTime;
				}
			}
			if (sPTenantDarTaskInfo.TaskCountTotal == 0)
			{
				DeleteWorkItem();
			}
			double num = 0.0;
			List<string> darTaskTypes = DarTaskManager.GetDarTaskTypes(taskCategory);
			foreach (string item2 in darTaskTypes)
			{
				DarTaskAggregate darTaskAggregate = FindDarTaskAggregate(item2);
				if (darTaskAggregate == null)
				{
					string output = $"Failed to FindDarTaskAggregate of Tenant {sPTenantDarTaskInfo.TenantId} for Task Type {item2} with given taskCategory:{taskCategory}";
					ULS.SendTraceTag(TaggingUtilities.ReserveTag(37042263u), ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Monitorable, output);
					continue;
				}
				if (darTaskAggregate.MaxRunningTasks != 0)
				{
					num += 2.0 * (double)darTaskAggregate.RunningTaskBalance / (double)darTaskAggregate.MaxRunningTasks;
				}
				if (darTaskAggregate.MaxRunningTime.Ticks != 0)
				{
					num += 3.0 * (double)darTaskAggregate.RunningTimeBalance.Ticks / (double)darTaskAggregate.MaxRunningTime.Ticks;
				}
			}
			if (darTaskTypes.Count > 0)
			{
				int num2 = 5 * darTaskTypes.Count;
				sPTenantDarTaskInfo.UsageIndex = 1.0 - num / (double)num2;
			}
			sPReliabilityMonitor.Success();
			return sPTenantDarTaskInfo;
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9185439u), (Exception)(object)ex2);
			throw;
		}
		catch (Exception ex3)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(9185440u), ex3);
			throw;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public List<DarTask> GetDarTasks(DarFilter filter)
	{
		//IL_02a6: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ad: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(filter.TaskType))
		{
			AppendQueryAndCondition(stringBuilder, true, textEQTemplate, IPFieldIds.Dar_TaskType.ToString(), filter.TaskType);
		}
		if (!string.IsNullOrEmpty(filter.TaskId))
		{
			AppendQueryAndCondition(stringBuilder, true, textEQTemplate, IPFieldIds.Dar_TaskId.ToString(), filter.TaskId);
		}
		if (filter.TaskStates != null && filter.TaskStates.Count() > 0)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			DarTaskState[] taskStates = filter.TaskStates;
			foreach (DarTaskState darTaskState in taskStates)
			{
				AppendQueryOrCondition(stringBuilder2, true, textEQTemplate, IPFieldIds.Dar_TaskState.ToString(), darTaskState.ToString());
			}
			AppendQueryAndCondition(stringBuilder, true, stringBuilder2.ToString());
		}
		if (filter.MinQueuedTime != default(DateTime))
		{
			AppendQueryAndCondition(stringBuilder, true, dateGETemplate, IPFieldIds.Dar_MinTaskScheduleTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(filter.MinQueuedTime));
		}
		if (filter.MaxQueuedTime != default(DateTime))
		{
			AppendQueryAndCondition(stringBuilder, true, dateLETemplate, IPFieldIds.Dar_MinTaskScheduleTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(filter.MaxQueuedTime));
		}
		if (filter.MinCompletionTime != default(DateTime))
		{
			AppendQueryAndCondition(stringBuilder, true, dateGETemplate, IPFieldIds.Dar_TaskCompletionTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(filter.MinCompletionTime));
		}
		if (filter.MaxCompletionTime != default(DateTime))
		{
			AppendQueryAndCondition(stringBuilder, true, dateLETemplate, IPFieldIds.Dar_TaskCompletionTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(filter.MaxCompletionTime));
		}
		SPListItemCollection items;
		if (stringBuilder.Length == 0)
		{
			items = DarTasksList.Items;
		}
		else
		{
			stringBuilder.Insert(0, "<Where>");
			stringBuilder.Append("</Where>");
			SPQuery val = new SPQuery();
			val.Query = stringBuilder.ToString();
			items = DarTasksList.GetItems(val);
		}
		return GetDarTasks(items);
	}

	public void CreateDarTask(string taskId, string taskType, DarTaskCategory category = DarTaskCategory.High, int priority = 1, string serializedData = "", Guid[] policiesScope = null)
	{
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		DarTask darTask = SPDarTaskFactory.CreateTask(taskType);
		darTask.Id = taskId;
		darTask.Category = category;
		darTask.Priority = priority;
		darTask.SerializedTaskData = serializedData;
		darTask.TenantId = (SPComplianceUtility.GetTenantId(darTaskStoreSite) ?? Guid.Empty).ToString();
		if (policiesScope != null && policiesScope.Length > 0)
		{
			if (!(darTask is DlpPeriodicPolicyTask dlpPeriodicPolicyTask))
			{
				throw new SPException(string.Format(CultureInfo.InvariantCulture, "Policies Scope is not support for {0}", new object[1] { taskType ?? string.Empty }));
			}
			if (SPComplianceUtility.IsIPDlpOnSubstrateFlightEnabled(darTaskStoreWeb.Site))
			{
				ULS.SendTraceTag(36726346u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Tenant {0} is migrated to Substrate. Skipping Dar task generation.", SPComplianceUtility.GetTenantId(darTaskStoreSite).ToString());
				return;
			}
			SPDarServiceProvider darServiceProvider = new SPDarServiceProvider(darTaskStoreWeb.Site.ContentDatabase, null);
			DarTaskManager darTaskManager = new DarTaskManager(darServiceProvider);
			if (!string.IsNullOrEmpty(darTask.SerializedTaskData))
			{
				darTask.RestoreStateFromSerializedData(darTaskManager);
			}
			foreach (Guid item in policiesScope)
			{
				dlpPeriodicPolicyTask.PoliciesScope.Add(item);
			}
			darTask.SaveStateToSerializedData(darTaskManager);
		}
		Enqueue(darTask);
	}

	public void ResetUnfinishedTaskStatus()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("Reset Unfinished Tasks");
		try
		{
			SPListItemCollection listItemsForStatusReset = GetListItemsForStatusReset();
			if (listItemsForStatusReset == null || ((SPBaseCollection)listItemsForStatusReset).Count == 0)
			{
				return;
			}
			foreach (SPListItem item in (SPBaseCollection)listItemsForStatusReset)
			{
				SPListItem listItem = item;
				DarTask darTask = GetDarTask(listItem);
				ULS.SendTraceTag(4842241u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Reset status for Task id {0} from {1} to Queued.", darTask.Id, darTask.TaskState);
				darTask.TaskState = DarTaskState.Ready;
				UpdateDarTask(darTask);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(4842242u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Exception when resetting task status for tenant {0}. Exception : {0}", SPComplianceUtility.GetTenantId(darTaskStoreSite).ToString(), ex);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	public void DeleteCompletedTasks(DateTime maxCompletionTime, string taskType = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		try
		{
			SPQuery val = new SPQuery();
			val.Query = GetCompletedTasksCaml(maxCompletionTime, taskType);
			val.ViewFields = ContentIterator.ItemCoreViewFields;
			val.ViewFieldsOnly = true;
			SPListItemCollection items = DarTasksList.GetItems(val);
			for (int i = 0; i < ((SPBaseCollection)items).Count; i++)
			{
				items.Delete(i);
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6428736u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Exception when Deleting Completed Tasks : {0}", ex);
			throw;
		}
	}

	public List<DarTask> GetCompletedTasks(DateTime maxCompletionTime, string taskType = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		try
		{
			SPQuery val = new SPQuery();
			val.Query = GetCompletedTasksCaml(maxCompletionTime, taskType);
			SPListItemCollection items = DarTasksList.GetItems(val);
			return GetDarTasks(items);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(6428737u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Unexpected, "Exception when Getting Completed Tasks : {0}", ex);
			throw;
		}
	}

	public DarTaskAggregate FindDarTaskAggregate(string taskType)
	{
		if (string.IsNullOrEmpty(taskType))
		{
			throw new ArgumentNullException("taskType");
		}
		if (DarTaskAggregates.ContainsKey(taskType))
		{
			return DarTaskAggregates[taskType];
		}
		return null;
	}

	public IEnumerable<DarTaskAggregate> FindAllDarTaskAggregates()
	{
		return DarTaskAggregates.Values;
	}

	public void SaveDarTaskAggregate(DarTaskAggregate darTaskAggregate)
	{
		if (darTaskAggregate == null)
		{
			throw new ArgumentNullException("darTaskAggregate");
		}
		TenantPropertyManager.Save(TenantPropertyGroup.DarTaskAggregate, darTaskAggregate.TaskType, SPComplianceUtility.SerializeDarTaskAggregate(darTaskAggregate));
		darTaskAggregates = null;
	}

	public void DeleteDarTaskAggregate(string id)
	{
		if (string.IsNullOrEmpty(id))
		{
			throw new ArgumentNullException("id");
		}
		TenantPropertyManager.Delete(TenantPropertyGroup.DarTaskAggregate, id);
		darTaskAggregates = null;
	}

	public void InitializeDarTaskAggregate()
	{
		DarTaskAggregate darTaskAggregate = new DarTaskAggregate();
		darTaskAggregate.Id = Guid.NewGuid().ToString();
		darTaskAggregate.ScopeId = SPComplianceUtility.GetTenantId(darTaskStoreWeb.Site).GetValueOrDefault().ToString();
		darTaskAggregate.TaskType = "Common.BindingApplication";
		darTaskAggregate.RecurrenceType = RecurrenceType.None;
		darTaskAggregate.Enabled = true;
		darTaskAggregate.MaxRunningTasks = 30;
		darTaskAggregate.MaxRunningTime = new TimeSpan(0, 0, 8, 0);
		darTaskAggregate.RetentionPeriod = 0;
		darTaskAggregate.ExpirationInDays = 3;
		SaveDarTaskAggregate(darTaskAggregate);
		DarTaskAggregate darTaskAggregate2 = new DarTaskAggregate();
		darTaskAggregate2.Id = Guid.NewGuid().ToString();
		darTaskAggregate2.ScopeId = darTaskAggregate.ScopeId;
		darTaskAggregate2.TaskType = "Common.TaskGenerator";
		darTaskAggregate2.RecurrenceType = RecurrenceType.None;
		darTaskAggregate2.RecurrenceFrequency = RecurrenceFrequency.Minute;
		darTaskAggregate2.RecurrenceInterval = 60;
		darTaskAggregate2.Enabled = true;
		darTaskAggregate2.MaxRunningTasks = 10;
		darTaskAggregate2.MaxRunningTime = new TimeSpan(0, 0, 5, 0);
		darTaskAggregate2.RetentionPeriod = 0;
		darTaskAggregate2.ExpirationInDays = 3;
		SaveDarTaskAggregate(darTaskAggregate2);
		DarTaskAggregate darTaskAggregate3 = new DarTaskAggregate();
		darTaskAggregate3.Id = Guid.NewGuid().ToString();
		darTaskAggregate3.ScopeId = darTaskAggregate.ScopeId;
		darTaskAggregate3.TaskType = "Common.Retention";
		darTaskAggregate3.RecurrenceType = RecurrenceType.None;
		darTaskAggregate3.RecurrenceFrequency = RecurrenceFrequency.Day;
		darTaskAggregate3.RecurrenceInterval = 1;
		darTaskAggregate3.Enabled = true;
		darTaskAggregate3.MaxRunningTasks = 20;
		darTaskAggregate3.MaxRunningTime = new TimeSpan(0, 3, 0, 0);
		darTaskAggregate3.RetentionPeriod = 7;
		darTaskAggregate3.ExpirationInDays = 3;
		SaveDarTaskAggregate(darTaskAggregate3);
		DarTaskAggregate darTaskAggregate4 = new DarTaskAggregate();
		darTaskAggregate4.Id = Guid.NewGuid().ToString();
		darTaskAggregate4.ScopeId = darTaskAggregate.ScopeId;
		darTaskAggregate4.TaskType = "Common.DLPApplication";
		darTaskAggregate4.RecurrenceType = RecurrenceType.None;
		darTaskAggregate4.RecurrenceFrequency = RecurrenceFrequency.Minute;
		darTaskAggregate4.RecurrenceInterval = 30;
		darTaskAggregate4.Enabled = true;
		darTaskAggregate4.MaxRunningTasks = 10000;
		darTaskAggregate4.MaxRunningTime = new TimeSpan(0, 0, 12, 0);
		darTaskAggregate4.RetentionPeriod = 0;
		darTaskAggregate4.ExpirationInDays = 3;
		SaveDarTaskAggregate(darTaskAggregate4);
		DarTaskAggregate darTaskAggregate5 = new DarTaskAggregate();
		darTaskAggregate5.Id = Guid.NewGuid().ToString();
		darTaskAggregate5.ScopeId = darTaskAggregate.ScopeId;
		darTaskAggregate5.TaskType = "Common.NoOp";
		darTaskAggregate5.RecurrenceType = RecurrenceType.None;
		darTaskAggregate5.RecurrenceFrequency = RecurrenceFrequency.Minute;
		darTaskAggregate5.RecurrenceInterval = 60;
		darTaskAggregate5.Enabled = true;
		darTaskAggregate5.MaxRunningTasks = 100;
		darTaskAggregate5.MaxRunningTime = new TimeSpan(0, 0, 5, 0);
		darTaskAggregate5.RetentionPeriod = 0;
		darTaskAggregate5.ExpirationInDays = 3;
		SaveDarTaskAggregate(darTaskAggregate5);
		DarTaskAggregate darTaskAggregate6 = new DarTaskAggregate();
		darTaskAggregate6.Id = Guid.NewGuid().ToString();
		darTaskAggregate6.ScopeId = darTaskAggregate.ScopeId;
		darTaskAggregate6.TaskType = "Common.Iteration";
		darTaskAggregate6.RecurrenceType = RecurrenceType.None;
		darTaskAggregate6.RecurrenceFrequency = RecurrenceFrequency.Day;
		darTaskAggregate6.RecurrenceInterval = 3;
		darTaskAggregate6.Enabled = true;
		darTaskAggregate6.MaxRunningTasks = 100;
		darTaskAggregate6.MaxRunningTime = new TimeSpan(0, 0, 10, 0);
		darTaskAggregate6.RetentionPeriod = 0;
		darTaskAggregate6.ExpirationInDays = 3;
		SaveDarTaskAggregate(darTaskAggregate6);
	}

	public IEnumerable<DarTask> GetLastScheduledTasks()
	{
		//IL_01ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d1: Expected O, but got Unknown
		string appendFormat = "\r\n   <Eq>\r\n    <FieldRef ID=\"{0}\"/>\r\n    <Value Type=\"Text\">{1}</Value>\r\n   </Eq>";
		string appendFormat2 = "\r\n   <Geq>\r\n    <FieldRef ID=\"{0}\"/>\r\n    <Value Type=\"DateTime\" InclueTimeValue=\"TRUE\">{1}</Value>\r\n   </Geq>";
		DateTime utcNow = DateTime.UtcNow;
		Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
		foreach (DarTaskAggregate value2 in DarTaskAggregates.Values)
		{
			if (value2.RecurrenceType == RecurrenceType.Recurrent)
			{
				DateTime value = TaskGenerator.CalculatePreviousScheduledTime(utcNow, value2.RecurrenceFrequency, value2.RecurrenceInterval + 1);
				dictionary.Add(value2.TaskType, value);
			}
		}
		if (dictionary.Count == 0)
		{
			ULS.SendTraceTag(6345743u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetLastScheduledTasks: No recurrent task aggregates found for getting Last Scheduled Tasks");
			return null;
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (string key in dictionary.Keys)
		{
			StringBuilder stringBuilder2 = new StringBuilder();
			AppendQueryAndCondition(stringBuilder2, false, appendFormat, IPFieldIds.Dar_TaskType.ToString(), key);
			AppendQueryAndCondition(stringBuilder2, false, appendFormat2, IPFieldIds.Dar_MinTaskScheduleTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(dictionary[key]));
			AppendQueryAndCondition(stringBuilder2, true, string.Empty);
			AppendQueryOrCondition(stringBuilder, true, stringBuilder2.ToString());
		}
		stringBuilder.Insert(0, "<Where>");
		stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "</Where>");
		ULS.SendTraceTag(6345744u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "GetLastScheduledTasks: CAML Query: {0}", stringBuilder.ToString());
		SPQuery val = new SPQuery();
		val.Query = stringBuilder.ToString();
		SPListItemCollection items = DarTasksList.GetItems(val);
		List<DarTask> darTasks = GetDarTasks(items);
		if (darTasks == null || darTasks.Count <= 1)
		{
			return darTasks;
		}
		Dictionary<string, DarTask> dictionary2 = new Dictionary<string, DarTask>();
		foreach (DarTask item in darTasks)
		{
			if (!dictionary2.ContainsKey(item.TaskType) || dictionary2[item.TaskType].MinTaskScheduleTime < item.MinTaskScheduleTime)
			{
				dictionary2[item.TaskType] = item;
			}
		}
		return dictionary2.Values;
	}

	private bool CheckIfEnabled(string taskType, bool throwException)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (DarTaskAggregates.ContainsKey(taskType))
		{
			DarTaskAggregate darTaskAggregate = DarTaskAggregates[taskType];
			if (darTaskAggregate.Enabled)
			{
				return true;
			}
		}
		ULS.SendTraceTag(4806432u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Skipping Operation. Dar TaskType {0} is not enabled.", taskType);
		if (throwException)
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.Dar_TaskTypeNotEnabled, taskType));
		}
		return false;
	}

	private Dictionary<string, DateTime> GetSequencedTasks()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n <Where>\r\n  <And>\r\n   <Eq>\r\n    <FieldRef ID=\"{0}\"/>\r\n    <Value Type=\"Text\">{1}</Value>\r\n   </Eq>\r\n   <In>\r\n    <FieldRef ID=\"{2}\"/>\r\n    <Values>\r\n      <Value Type=\"Text\">{3}</Value>\r\n      <Value Type=\"Text\">{4}</Value>\r\n    </Values>\r\n   </In>\r\n  </And>\r\n </Where>\r\n", IPFieldIds.Dar_TaskSynchronizationOption, TaskSynchronizationOption.Serialize, IPFieldIds.Dar_TaskState, DarTaskState.Ready, DarTaskState.Running);
		val.ViewFields = string.Format(CultureInfo.InvariantCulture, "<FieldRef ID=\"{0}\"/> <FieldRef ID=\"{1}\" />", new object[2]
		{
			IPFieldIds.Dar_TaskSynchronizationKey,
			IPFieldIds.Dar_TaskQueuedTime
		});
		val.ViewFieldsOnly = true;
		SPListItemCollection items = DarTasksList.GetItems(val);
		return GetSequencedTasks(items);
	}

	private static Dictionary<string, DateTime> GetSequencedTasks(SPListItemCollection sequencedItems)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Expected O, but got Unknown
		Dictionary<string, DateTime> dictionary = new Dictionary<string, DateTime>();
		if (sequencedItems != null && ((SPBaseCollection)sequencedItems).Count > 0)
		{
			foreach (SPListItem item in (SPBaseCollection)sequencedItems)
			{
				SPListItem val = item;
				string text = val[IPFieldIds.Dar_TaskSynchronizationKey] as string;
				if (text == null)
				{
					text = "";
				}
				DateTime valueFromListItem = SPComplianceUtility.GetValueFromListItem<DateTime>(val[IPFieldIds.Dar_TaskQueuedTime]);
				if (!dictionary.ContainsKey(text))
				{
					dictionary.Add(text, valueFromListItem);
				}
				else if (dictionary[text] > valueFromListItem)
				{
					dictionary[text] = valueFromListItem;
				}
			}
		}
		return dictionary;
	}

	private static void AppendQueryAndCondition(StringBuilder existingQuery, bool nest, string appendFormat, params string[] args)
	{
		AppendQueryCondition(existingQuery, "And", nest, appendFormat, args);
	}

	private static void AppendQueryOrCondition(StringBuilder existingQuery, bool nest, string appendFormat, params string[] args)
	{
		AppendQueryCondition(existingQuery, "Or", nest, appendFormat, args);
	}

	private static void AppendQueryCondition(StringBuilder existingQuery, string operation, bool nest, string appendFormat, params string[] args)
	{
		if (existingQuery.Length == 0 || !nest)
		{
			existingQuery.AppendFormat(CultureInfo.InvariantCulture, appendFormat, args);
			return;
		}
		existingQuery.Insert(0, string.Format(CultureInfo.InvariantCulture, "<{0}>", new object[1] { operation }));
		if (!string.IsNullOrEmpty(appendFormat))
		{
			existingQuery.AppendFormat(CultureInfo.InvariantCulture, appendFormat, args);
		}
		existingQuery.AppendFormat("</{0}>", operation);
	}

	private static void FillListItem(SPListItem listItem, DarTask darTask)
	{
		if (listItem == null)
		{
			throw new ArgumentException("listItem");
		}
		if (darTask == null)
		{
			throw new ArgumentException("darTask");
		}
		if (IsNew(darTask))
		{
			if (string.IsNullOrEmpty(darTask.Id))
			{
				darTask.Id = Guid.NewGuid().ToString();
			}
			if (darTask.TaskState == DarTaskState.None)
			{
				darTask.TaskState = DarTaskState.Ready;
			}
		}
		if (darTask.MinTaskScheduleTime == default(DateTime))
		{
			darTask.MinTaskScheduleTime = DateTime.UtcNow;
		}
		listItem[IPFieldIds.Dar_TaskId] = darTask.Id.ToString();
		listItem[IPFieldIds.Dar_TaskName] = darTask.Id.ToString();
		listItem[IPFieldIds.Dar_TaskType] = darTask.TaskType;
		listItem[IPFieldIds.Dar_TenantId] = darTask.TenantId;
		listItem[IPFieldIds.Dar_Category] = ((int)darTask.Category).ToString(CultureInfo.InvariantCulture);
		listItem[IPFieldIds.Dar_Priority] = darTask.Priority;
		listItem[IPFieldIds.Dar_TaskState] = darTask.TaskState;
		listItem[IPFieldIds.Dar_TaskQueuedTime] = SPComplianceUtility.GetDateTimeValueForListItem(darTask.TaskQueuedTime);
		listItem[IPFieldIds.Dar_MinTaskScheduleTime] = SPComplianceUtility.GetDateTimeValueForListItem(darTask.MinTaskScheduleTime);
		listItem[IPFieldIds.Dar_TaskScheduledTime] = SPComplianceUtility.GetDateTimeValueForListItem(darTask.TaskScheduledTime);
		listItem[IPFieldIds.Dar_TaskExecutionStartTime] = SPComplianceUtility.GetDateTimeValueForListItem(darTask.TaskExecutionStartTime);
		listItem[IPFieldIds.Dar_TaskCompletionTime] = SPComplianceUtility.GetDateTimeValueForListItem(darTask.TaskCompletionTime);
		listItem[IPFieldIds.Dar_TaskActualExecutionTime] = darTask.TaskActualExecutionTime.ToString();
		listItem[IPFieldIds.Dar_TaskRetryTotalCount] = darTask.TaskRetryTotalCount;
		listItem[IPFieldIds.Dar_TaskRetryInterval] = darTask.TaskRetryInterval.ToString();
		listItem[IPFieldIds.Dar_TaskRetryCurrentCount] = darTask.TaskRetryCurrentCount;
		listItem[IPFieldIds.Dar_SerializedTaskData] = darTask.SerializedTaskData;
		listItem[IPFieldIds.Dar_TaskSynchronizationOption] = darTask.TaskSynchronizationOption;
		listItem[IPFieldIds.Dar_TaskSynchronizationKey] = darTask.TaskSynchronizationKey;
	}

	private static void FillFromListItem(SPListItem listItem, DarTask darTask)
	{
		if (listItem == null)
		{
			throw new ArgumentException("listItem");
		}
		if (darTask == null)
		{
			throw new ArgumentException("darTask");
		}
		darTask.Id = listItem[IPFieldIds.Dar_TaskId] as string;
		darTask.TenantId = listItem[IPFieldIds.Dar_TenantId] as string;
		darTask.Category = SPComplianceUtility.GetEnumValueFromListItem<DarTaskCategory>(listItem[IPFieldIds.Dar_Category]);
		darTask.Priority = SPComplianceUtility.GetValueFromListItem<int>(listItem[IPFieldIds.Dar_Priority]);
		darTask.TaskState = SPComplianceUtility.GetEnumValueFromListItem<DarTaskState>(listItem[IPFieldIds.Dar_TaskState]);
		darTask.TaskQueuedTime = SPComplianceUtility.GetValueFromListItem<DateTime>(listItem[IPFieldIds.Dar_TaskQueuedTime]);
		darTask.MinTaskScheduleTime = SPComplianceUtility.GetValueFromListItem<DateTime>(listItem[IPFieldIds.Dar_MinTaskScheduleTime]);
		darTask.TaskScheduledTime = SPComplianceUtility.GetValueFromListItem<DateTime>(listItem[IPFieldIds.Dar_TaskScheduledTime]);
		darTask.TaskExecutionStartTime = SPComplianceUtility.GetValueFromListItem<DateTime>(listItem[IPFieldIds.Dar_TaskExecutionStartTime]);
		darTask.TaskCompletionTime = SPComplianceUtility.GetValueFromListItem<DateTime>(listItem[IPFieldIds.Dar_TaskCompletionTime]);
		darTask.TaskActualExecutionTime = SPComplianceUtility.GetTimeSpanValueFromListItem(listItem[IPFieldIds.Dar_TaskActualExecutionTime]);
		darTask.TaskRetryTotalCount = SPComplianceUtility.GetValueFromListItem<int>(listItem[IPFieldIds.Dar_TaskRetryTotalCount]);
		if (SPComplianceUtility.GetTimeSpanValueFromListItem(listItem[IPFieldIds.Dar_TaskRetryInterval]) > default(TimeSpan))
		{
			darTask.TaskRetryInterval = SPComplianceUtility.GetTimeSpanValueFromListItem(listItem[IPFieldIds.Dar_TaskRetryInterval]);
		}
		darTask.TaskRetryCurrentCount = SPComplianceUtility.GetValueFromListItem<int>(listItem[IPFieldIds.Dar_TaskRetryCurrentCount]);
		darTask.SerializedTaskData = listItem[IPFieldIds.Dar_SerializedTaskData] as string;
		darTask.TaskSynchronizationOption = SPComplianceUtility.GetEnumValueFromListItem<TaskSynchronizationOption>(listItem[IPFieldIds.Dar_TaskSynchronizationOption]);
		darTask.TaskSynchronizationKey = listItem[IPFieldIds.Dar_TaskSynchronizationKey] as string;
	}

	private static void Validate(DarTask darTask)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		if (darTask.TenantId == null)
		{
			throw new SPException("Tenant Id is null");
		}
	}

	private SPListItem GetDarTaskListItem(string id, bool ThrowIfNull = false)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		SPListItem listItem = SPComplianceUtility.GetListItem(DarTasksList, IPFieldIds.Dar_TaskId, id);
		if (ThrowIfNull && listItem == null)
		{
			throw new SPException(Utility.GetResourceString(PolicyResourceManager.Ids.Dar_DarTaskNotFound, id));
		}
		return listItem;
	}

	private DarTask GetDarTask(SPListItem listItem)
	{
		string taskType = listItem[IPFieldIds.Dar_TaskType] as string;
		DarTask darTask = SPDarTaskFactory.CreateTask(taskType);
		FillFromListItem(listItem, darTask);
		return darTask;
	}

	private List<DarTask> GetDarTasks(SPListItemCollection listItems)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Expected O, but got Unknown
		List<DarTask> list = new List<DarTask>();
		if (listItems != null && ((SPBaseCollection)listItems).Count != 0)
		{
			foreach (SPListItem item in (SPBaseCollection)listItems)
			{
				SPListItem listItem = item;
				DarTask darTask = GetDarTask(listItem);
				list.Add(darTask);
			}
		}
		return list;
	}

	private SPListItemCollection GetTenantTaskInfoListItems()
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n <GroupBy>\r\n   <FieldRef ID=\"{0}\" Ascending=\"FALSE\"></FieldRef>\r\n </GroupBy>\r\n\r\n <OrderBy>\r\n   <FieldRef ID=\"{1}\" Ascending=\"TRUE\"></FieldRef>\r\n </OrderBy>\r\n <Where>\r\n  <In>\r\n      <FieldRef ID=\"{2}\"/>\r\n      <Values>\r\n       <Value Type=\"Text\">{3}</Value>\r\n      </Values>\r\n  </In>\r\n </Where>", IPFieldIds.Dar_Category, IPFieldIds.Dar_TaskQueuedTime, IPFieldIds.Dar_TaskState, DarTaskState.Ready);
		return DarTasksList.GetItems(val);
	}

	private SPListItemCollection GetListItemsForStatusReset()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Expected O, but got Unknown
		TimeSpan timeSpan = TimeSpan.FromHours(1.0);
		DateTime dateTime = DateTime.UtcNow - timeSpan;
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n <Where>\r\n  <And>\r\n   <Eq>\r\n    <FieldRef ID=\"{0}\"/>\r\n    <Value Type=\"Text\">{1}</Value>\r\n   </Eq>\r\n   <Leq>\r\n    <FieldRef ID=\"{2}\"/>\r\n    <Value Type=\"DateTime\" IncludeTimeValue=\"TRUE\">{3}</Value>\r\n   </Leq>\r\n  </And>\r\n </Where>", IPFieldIds.Dar_TaskState, DarTaskState.Running, IPFieldIds.Dar_TaskExecutionStartTime, dateTime.ToString("s", CultureInfo.InvariantCulture));
		return DarTasksList.GetItems(val);
	}

	private SPListItemCollection GetTasksForDequeue(DarTaskCategory category, int numberofTasks)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		DateTime utcNow = DateTime.UtcNow;
		SPQuery val = new SPQuery();
		val.Query = string.Format(CultureInfo.InvariantCulture, "\r\n <OrderBy>\r\n   <FieldRef ID=\"{0}\" Ascending=\"TRUE\"></FieldRef>\r\n </OrderBy>\r\n <Where>\r\n  <And>\r\n   <And>\r\n    <Eq>\r\n     <FieldRef ID=\"{1}\"/>\r\n     <Value Type=\"Text\">{2}</Value>\r\n    </Eq>\r\n    <Eq>\r\n     <FieldRef ID=\"{3}\"/>\r\n     <Value Type=\"Text\">{4}</Value>\r\n    </Eq>\r\n   </And>\r\n   <Leq>\r\n    <FieldRef ID=\"{5}\"/>\r\n    <Value Type=\"DateTime\" IncludeTimeValue=\"TRUE\">{6}</Value>\r\n   </Leq>\r\n  </And>\r\n </Where>\r\n", IPFieldIds.Dar_TaskQueuedTime, IPFieldIds.Dar_Category, (int)category, IPFieldIds.Dar_TaskState, DarTaskState.Ready, IPFieldIds.Dar_MinTaskScheduleTime, utcNow.ToString("s", CultureInfo.InvariantCulture));
		ULS.SendTraceTag(6345745u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "SPDarTaskStore: Dequeue CAML Query: {0}", val.Query);
		val.RowLimit = (uint)numberofTasks;
		return DarTasksList.GetItems(val);
	}

	private static bool IsNew(DarTask darTask)
	{
		return darTask.TaskState == DarTaskState.None;
	}

	internal void CreateWorkItem()
	{
		lock (lockObject)
		{
			List<Guid> workItemIds = GetWorkItemIds();
			if (workItemIds.Count == 0)
			{
				ULS.SendTraceTag(5834652u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Creating Dar Task Info WorkItem for Policy Center Site Id:{0} Site Url:{1}", darTaskStoreSite.ID, darTaskStoreSite.Url);
				darTaskStoreSite.AddWorkItem(Guid.Empty, DateTime.UtcNow, SPComplianceConstants.DarTaskInfoWorkItemType, darTaskStoreSite.RootWeb.ID, darTaskStoreSite.ID, -1, false, Guid.Empty, Guid.Empty, ((SPMember)darTaskStoreSite.RootWeb.CurrentUser).ID, (byte[])null, (string)null, Guid.Empty);
			}
			else
			{
				ULS.SendTraceTag(5834653u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Not Creating Dar Task Info WorkItem as it already exists for Policy Center Site Id:{0} Site Url:{1}", darTaskStoreSite.ID, darTaskStoreSite.Url);
			}
		}
	}

	internal void DeleteWorkItem()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected O, but got Unknown
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected O, but got Unknown
		lock (lockObject)
		{
			SPMonitoredScope val = new SPMonitoredScope("SPDarTaskStore-DeleteWorkItem");
			try
			{
				List<Guid> workItemIds = GetWorkItemIds();
				if (workItemIds.Count < 0)
				{
					return;
				}
				SPWorkItemCollection val2 = new SPWorkItemCollection(darTaskStoreSite, SPComplianceConstants.DarTaskInfoWorkItemType);
				foreach (Guid item in workItemIds)
				{
					ULS.SendTraceTag(5834654u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Deleting Dar Task Info WorkItem for Policy Center Site Id:{0} Site Url:{1} WorkItemId:{2}", darTaskStoreSite.ID, darTaskStoreSite.Url, item);
					try
					{
						val2.DeleteWorkItem(item);
					}
					catch (Exception ex)
					{
						ULS.SendTraceTag(5834655u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.High, "Error when deleting work item. Id:(0} Exception:{1}", item, ex);
					}
				}
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
	}

	internal List<Guid> GetWorkItemIds()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected O, but got Unknown
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Expected O, but got Unknown
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Expected O, but got Unknown
		List<Guid> list = new List<Guid>();
		SPMonitoredScope val = new SPMonitoredScope("SPDarTaskStore-GetWorkItems");
		try
		{
			SPWorkItemCollection val2 = new SPWorkItemCollection(darTaskStoreSite, SPComplianceConstants.DarTaskInfoWorkItemType);
			val2.GetAllWorkItems = true;
			uint num = default(uint);
			uint num2 = default(uint);
			object obj = default(object);
			darTaskStoreSite.GetWorkItems(val2, ref num, ref num2, ref obj);
			if (((SPBaseCollection)val2).Count > 0)
			{
				foreach (SPWorkItem item in (SPBaseCollection)val2)
				{
					SPWorkItem val3 = item;
					list.Add(val3.Id);
				}
				val2.RevertAllInProgressWorkItems(darTaskStoreSite.ContentDatabase, SPComplianceConstants.DarTaskInfoWorkItemType);
				foreach (Guid item2 in list)
				{
					val2.UpdateWorkItem(item2, DateTime.UtcNow, (byte[])null, (string)null);
				}
			}
			return list;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private string GetCompletedTasksCaml(DateTime maxCompletionTime, string taskType = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (!string.IsNullOrEmpty(taskType))
		{
			AppendQueryAndCondition(stringBuilder, true, textEQTemplate, IPFieldIds.Dar_TaskType.ToString(), taskType);
		}
		AppendQueryAndCondition(stringBuilder, true, textEQTemplate, IPFieldIds.Dar_TaskState.ToString(), DarTaskState.Completed.ToString());
		AppendQueryAndCondition(stringBuilder, true, textEQTemplate, IPFieldIds.Dar_TaskState.ToString(), DarTaskState.Failed.ToString());
		AppendQueryAndCondition(stringBuilder, true, textEQTemplate, IPFieldIds.Dar_TaskState.ToString(), DarTaskState.Cancelled.ToString());
		AppendQueryAndCondition(stringBuilder, true, dateLETemplate, IPFieldIds.Dar_TaskCompletionTime.ToString(), SPUtility.CreateISO8601DateTimeFromSystemDateTime(maxCompletionTime));
		stringBuilder.Insert(0, "<Where>");
		stringBuilder.Append("</Where>");
		return stringBuilder.ToString();
	}

	private void LogDequeue(DarTask task)
	{
		ULS.SendTraceTag(6371279u, ULSCat.msoulscat_DLC_Policy, ULSTraceLevel.Medium, "Dequeuing Task. Id:{0} TaskType:{1}", task.Id, task.TaskType);
	}
}
