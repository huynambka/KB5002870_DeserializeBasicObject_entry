using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectModeManaged
{
	public const string SyncEnablementKey = "SPProjectEnterpriseProjectTaskSync";

	public const string SyncEnabled = "Enabled";

	public const string SyncDisabled = "Disabled";

	private IPlatformContext _context;

	private Lazy<Dictionary<Guid, SPListItem>> _listItemsLoaded = new Lazy<Dictionary<Guid, SPListItem>>();

	private DataSet _taskDS;

	private int originalPos;

	internal ProjectModeManaged(IPlatformContext context)
	{
		_context = context;
	}

	internal void SynchronizeTaskListInManagedMode(Guid projectUid)
	{
		ULS.SendTraceTag(845411u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Synchronizing task list for project {0}", projectUid);
		Project.TryRunActionWithProjectWorkspaceWeb(_context, projectUid, delegate(SPWeb workspaceWeb)
		{
			if (workspaceWeb.Site.ReadOnly)
			{
				ULS.SendTraceTag(845440u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Site collection set in read only mode. Skipping operation.");
			}
			else
			{
				string text = ((StringDictionary)(object)workspaceWeb.Properties)["SPProjectEnterpriseProjectTaskSync"];
				if (!string.IsNullOrEmpty(text) && text.Equals("Disabled", StringComparison.OrdinalIgnoreCase))
				{
					ULS.SendTraceTag(4752139u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Synchronizing task list for project {0} has been disabled", projectUid);
				}
				else
				{
					ULS.SendTraceTag(19977951u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Fetching task list for project {0}", projectUid);
					SPList taskList = AdminProjectSiteAllocator.GetTaskList(workspaceWeb, ensureListIsOverwritable: true);
					if (taskList == null)
					{
						ULS.SendTraceTag(19977952u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "Not synchronizing task list for project {0}, because the task list is null.", projectUid);
					}
					else
					{
						ULS.SendTraceTag(19977953u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Reading tasks to synchronize to task list for project {0}", projectUid);
						_taskDS = _context.Dal.Operational.Project.ReadTasksForSyncronization(projectUid, retrieveTimelines: true);
						originalPos = 0;
						HashSet<Guid> hashSet = new HashSet<Guid>();
						_taskDS.Tables[0].DefaultView.Sort = "TASK_UID";
						_taskDS.Tables[1].DefaultView.Sort = "TASK_UID";
						_taskDS.Tables[2].DefaultView.Sort = "LINK_SUCC_UID";
						DataView secondaryView = new DataView(_taskDS.Tables[0])
						{
							Sort = "WSS_LISTITEM_UID"
						};
						Dictionary<Guid, Guid> taskMapping = new Dictionary<Guid, Guid>();
						Dictionary<Guid, SPListItem> redoEntries = new Dictionary<Guid, SPListItem>();
						if (_taskDS.Tables[0].Rows.Count > 1000)
						{
							ULS.SendTraceTag(4752140u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Synchronizing task list for project {0} that has more than 1000 tasks", projectUid);
						}
						ULS.SendTraceTag(19977954u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Synchronizing tasks for project {0}", projectUid);
						foreach (DataRow row in _taskDS.Tables[0].Rows)
						{
							if (row.Field<bool>("TASK_IS_ACTIVE"))
							{
								ULS.SendTraceTag(19977955u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Synchronizing project {0} task {1}", projectUid, row.Field<Guid>("TASK_UID"));
								SPListItem val = SynchronizeTask(taskList, _taskDS, taskMapping, row, secondaryView, redoEntries);
								hashSet.Add(val.UniqueId);
							}
						}
						ULS.SendTraceTag(19977984u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Reapplying dependent fields for project {0}", projectUid);
						ReapplyDependentFields(_taskDS, secondaryView, redoEntries);
						ULS.SendTraceTag(19977985u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Persisting updated tasks for project {0}", projectUid);
						PersistUpdatedTasks(projectUid, taskMapping);
						ULS.SendTraceTag(19977986u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Persisting last-changed token for project {0}", projectUid);
						PersistLastChangedToken(projectUid, taskList);
						ULS.SendTraceTag(19977987u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Deleting old list items for project {0}", projectUid);
						DeleteOldListItems(taskList, hashSet);
						ULS.SendTraceTag(19977988u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Synchronizing Timeline for project {0}", projectUid);
						TimelineConverter.ManagedModeSync(taskList, _taskDS);
					}
				}
			}
		});
		ULS.SendTraceTag(19977989u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "Finished synchronizing task list for project {0}", projectUid);
	}

	private static void DeleteOldListItems(SPList list, HashSet<Guid> seenListItems)
	{
		ULS.SendTraceTag(845442u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Deleting unnecessary list items");
		List<SPListItem> enumerable = (from item in ((IEnumerable)list.Items).OfType<SPListItem>()
			where !seenListItems.Contains(item.UniqueId)
			select item).ToList();
		enumerable.Apply(delegate(SPListItem item)
		{
			//IL_0009: Expected O, but got Unknown
			try
			{
				((SPItem)item).Delete();
			}
			catch (SPException ex)
			{
				SPException ex2 = ex;
				ULS.SendTraceTag(1127449u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Error encountered while deleting item {0}", ex2);
			}
		});
	}

	private void ReapplyDependentFields(DataSet taskDS, DataView secondaryView, Dictionary<Guid, SPListItem> redoEntries)
	{
		foreach (KeyValuePair<Guid, SPListItem> redoEntry in redoEntries)
		{
			bool flag = false;
			flag |= UpdatePredecessorField(redoEntry.Key, taskDS, redoEntry.Value, secondaryView, null);
			int num = taskDS.Tables[0].DefaultView.Find(redoEntry.Key);
			if (num != -1)
			{
				flag |= UpdateParentID(taskDS, taskDS.Tables[0].DefaultView[num].Row, redoEntry.Value, null);
			}
			if (flag)
			{
				((SPItem)redoEntry.Value).Update();
			}
		}
	}

	private void PersistUpdatedTasks(Guid projectUid, Dictionary<Guid, Guid> taskMapping)
	{
		List<TaskToWSSListItemMapping> list = new List<TaskToWSSListItemMapping>();
		foreach (KeyValuePair<Guid, Guid> item in taskMapping)
		{
			TaskToWSSListItemMapping taskToWSSListItemMapping = new TaskToWSSListItemMapping();
			taskToWSSListItemMapping.TASK_UID = item.Key;
			taskToWSSListItemMapping.WSS_LISTITEM_UID = item.Value;
			list.Add(taskToWSSListItemMapping);
		}
		ULS.SendTraceTag(845441u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Updating table for newly created list items");
		if (list.Count > 0)
		{
			_context.Dal.Operational.Project.UpdateWSSListItemForTasks(projectUid, list);
			_context.Dal.Working.Project.UpdateWSSListItemForTasks(projectUid, list);
		}
	}

	private void PersistLastChangedToken(Guid projectUid, SPList list)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected O, but got Unknown
		SPChangeToken val = new SPChangeToken((CollectionScope)3, list.ID, DateTime.UtcNow);
		_context.Dal.Working.Project.UpdateLastChangeTokenForProject(projectUid, ((object)val).ToString());
		_context.Dal.Operational.Project.UpdateLastChangeTokenForProject(projectUid, ((object)val).ToString());
	}

	private SPListItem SynchronizeTask(SPList list, DataSet taskDS, Dictionary<Guid, Guid> taskMapping, DataRow row, DataView secondaryView, Dictionary<Guid, SPListItem> redoEntries)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Expected O, but got Unknown
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Expected O, but got Unknown
		//IL_0216: Unknown result type (might be due to invalid IL or missing references)
		//IL_021d: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ProjectModeManaged.SynchronizeTask");
		try
		{
			Guid guid = row.Field<Guid>("TASK_UID");
			Guid? guid2 = row.Field<Guid?>("WSS_LISTITEM_UID");
			bool flag = false;
			SPListItem val2 = null;
			ULS.SendTraceTag(7419278u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Synchronizing task. [taskUid={0}]", guid);
			if (guid2.HasValue)
			{
				try
				{
					val2 = GetCachedListItemByUniqueId(list, guid2.Value);
				}
				catch (ArgumentException)
				{
					ULS.SendTraceTag(1054293u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "List item with ID {0} no longer exists. It will be recreated.", guid2.Value);
				}
			}
			if (val2 == null)
			{
				SPMonitoredScope val3 = new SPMonitoredScope("Adding list item");
				try
				{
					val2 = list.AddItem();
					flag = true;
				}
				finally
				{
					((IDisposable)val3)?.Dispose();
				}
			}
			bool flag2 = false;
			flag2 |= UpdateField<string>(row, "TASK_NAME", val2, "Title");
			flag2 |= UpdateFieldDate(row, "TASK_START_DATE", val2, "StartDate");
			flag2 |= UpdateFieldDate(row, "TASK_FINISH_DATE", val2, "DueDate");
			flag2 |= UpdatePercentComplete(row, val2);
			flag2 |= UpdateAssignedToField(list.ParentWeb, taskDS, guid, val2);
			flag2 |= UpdatePredecessorField(guid, taskDS, val2, secondaryView, redoEntries);
			flag2 |= UpdateParentID(taskDS, row, val2, redoEntries);
			string text = row.Field<string>("TASK_OUTLINE_NUM");
			if (!string.IsNullOrEmpty(text))
			{
				int num = text.LastIndexOf('.');
				if (double.TryParse(text.Substring(num + 1), NumberStyles.Float, CultureInfo.InvariantCulture, out var result) && result != (double?)((SPItem)val2)["Order"])
				{
					((SPItem)val2)["Order"] = result;
					flag2 = true;
					ULS.SendTraceTag(845444u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Setting Order to {0}", ((SPItem)val2)["Order"]);
				}
			}
			if (flag || flag2)
			{
				SPMonitoredScope val4 = new SPMonitoredScope("Persisting list changes");
				try
				{
					((SPItem)val2).Update();
				}
				finally
				{
					((IDisposable)val4)?.Dispose();
				}
			}
			if (flag)
			{
				taskMapping[guid] = val2.UniqueId;
				_listItemsLoaded.Value[val2.UniqueId] = val2;
				row.SetField("WSS_LISTITEM_UID", val2.UniqueId);
			}
			return val2;
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private SPListItem GetCachedListItemByUniqueId(SPList list, Guid listItemUID)
	{
		if (!_listItemsLoaded.Value.TryGetValue(listItemUID, out var value))
		{
			RetrieveBatchedDataForListItem(list, listItemUID, null);
			_listItemsLoaded.Value.TryGetValue(listItemUID, out value);
		}
		return value;
	}

	private void RetrieveBatchedDataForListItem(SPList list, Guid? listItemUID, int? listItemID)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Expected O, but got Unknown
		//IL_01d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		int num = 0;
		for (int i = originalPos; i < originalPos + 50; i++)
		{
			if (i < _taskDS.Tables[0].Rows.Count)
			{
				Guid? guid = _taskDS.Tables[0].Rows[i].Field<Guid?>("WSS_LISTITEM_UID");
				if (guid.HasValue)
				{
					stringBuilder.AppendFormat("<Or><Eq><FieldRef Name=\"UniqueId\" /><Value Type=\"Text\">{0}</Value></Eq>", guid.Value.ToString("D", CultureInfo.InvariantCulture));
					num++;
				}
			}
		}
		originalPos += num;
		if (listItemUID.HasValue)
		{
			stringBuilder.AppendFormat("<Eq><FieldRef Name=\"UniqueId\" /><Value Type=\"Text\">{0}</Value></Eq>", listItemUID.Value.ToString("D", CultureInfo.InvariantCulture));
		}
		else if (listItemID.HasValue)
		{
			stringBuilder.AppendFormat("<Eq><FieldRef Name=\"ID\" /><Value Type=\"Integer\">{0}</Value></Eq>", listItemID.Value.ToString(null, CultureInfo.InvariantCulture));
		}
		for (int j = 0; j < num; j++)
		{
			stringBuilder.Append("</Or>");
		}
		stringBuilder.Append("</Where>");
		val.Query = stringBuilder.ToString();
		val.ViewFields = "<FieldRef Name='Title' />" + "<FieldRef Name='AssignedTo' />" + "<FieldRef Name='StartDate' />" + "<FieldRef Name='DueDate' />" + "<FieldRef Name='Order' />" + "<FieldRef Name='ParentID' />" + "<FieldRef Name='Predecessors' />" + "<FieldRef Name='PercentComplete' />";
		SPMonitoredScope val2 = new SPMonitoredScope("Loading data from database");
		try
		{
			SPListItemCollection items = list.GetItems(val);
			foreach (SPListItem item in (SPBaseCollection)items)
			{
				SPListItem val3 = item;
				_listItemsLoaded.Value[val3.UniqueId] = val3;
			}
		}
		finally
		{
			((IDisposable)val2)?.Dispose();
		}
	}

	private SPListItem GetCachedListItemById(SPList list, int listItemID)
	{
		SPListItem listItemFromCachedDataById = GetListItemFromCachedDataById(listItemID);
		if (listItemFromCachedDataById == null)
		{
			RetrieveBatchedDataForListItem(list, null, listItemID);
			listItemFromCachedDataById = GetListItemFromCachedDataById(listItemID);
		}
		return listItemFromCachedDataById;
	}

	private SPListItem GetListItemFromCachedDataById(int listItemID)
	{
		foreach (KeyValuePair<Guid, SPListItem> item in _listItemsLoaded.Value)
		{
			if (((SPItem)item.Value).ID == listItemID)
			{
				return item.Value;
			}
		}
		return null;
	}

	private static bool UpdatePercentComplete(DataRow row, SPListItem listItem)
	{
		int num = 0;
		if (((SPItem)listItem)["PercentComplete"] != null)
		{
			num = System.Convert.ToInt32((double)((SPItem)listItem)["PercentComplete"] * 100.0);
		}
		int? num2 = row.Field<short?>("TASK_PCT_COMP");
		if (!num2.HasValue)
		{
			num2 = 0;
		}
		if (num != num2)
		{
			((SPItem)listItem)["PercentComplete"] = (double?)num2 / 100.0;
			ULS.SendTraceTag(7419279u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "PercentComplete modified. [PercentComplete={0}]", ((SPItem)listItem)["PercentComplete"]);
			return true;
		}
		return false;
	}

	private bool UpdateParentID(DataSet taskDS, DataRow row, SPListItem listItem, Dictionary<Guid, SPListItem> redoEntries)
	{
		bool result = false;
		int num = taskDS.Tables[0].DefaultView.Find(row.Field<Guid>("TASK_PARENT_UID"));
		if (num >= 0)
		{
			Guid? guid = taskDS.Tables[0].DefaultView[num].Row.Field<Guid?>("WSS_LISTITEM_UID");
			int num2 = -1;
			if (((SPItem)listItem).Fields.ContainsField("ParentID"))
			{
				if (guid.HasValue)
				{
					try
					{
						num2 = ((SPItem)GetCachedListItemByUniqueId(listItem.ParentList, guid.Value)).ID;
					}
					catch (ArgumentException)
					{
						if (redoEntries != null && !redoEntries.ContainsKey(row.Field<Guid>("TASK_UID")))
						{
							redoEntries.Add(row.Field<Guid>("TASK_UID"), listItem);
						}
					}
				}
				if (num2 != -1 && ((SPItem)listItem)["ParentID"] != (object)num2)
				{
					((SPItem)listItem)["ParentID"] = num2;
					ULS.SendTraceTag(845443u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Setting ParentID to {0}", ((SPItem)listItem)["ParentID"]);
					result = true;
				}
			}
		}
		else if (((SPItem)listItem)["ParentID"] != null)
		{
			((SPItem)listItem)["ParentID"] = null;
			ULS.SendTraceTag(2495056u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Resetting ParentID to null");
			result = true;
		}
		return result;
	}

	private bool UpdatePredecessorField(Guid taskUID, DataSet taskDS, SPListItem listItem, DataView secondaryView, Dictionary<Guid, SPListItem> redoEntries)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Expected O, but got Unknown
		bool isModified = false;
		SPFieldLookupValueCollection preds = default(SPFieldLookupValueCollection);
		ref SPFieldLookupValueCollection reference = ref preds;
		object obj = ((SPItem)listItem)["Predecessors"];
		reference = (SPFieldLookupValueCollection)((obj is SPFieldLookupValueCollection) ? obj : null);
		if (preds == null)
		{
			preds = new SPFieldLookupValueCollection();
		}
		((List<SPFieldLookupValue>)(object)preds).RemoveAll((Predicate<SPFieldLookupValue>)delegate(SPFieldLookupValue item)
		{
			SPListItem cachedListItemById = GetCachedListItemById(listItem.ParentList, item.LookupId);
			if (cachedListItemById != null)
			{
				int num = secondaryView.Find(cachedListItemById.UniqueId);
				if (num != -1)
				{
					Guid guid = secondaryView[num].Row.Field<Guid>("TASK_UID");
					if (taskDS.Tables[2].DefaultView.Find(guid) != -1)
					{
						isModified = true;
						return true;
					}
				}
			}
			return false;
		});
		DataRowView[] enumerable = taskDS.Tables[2].DefaultView.FindRows(taskUID);
		enumerable.Apply(delegate(DataRowView item)
		{
			//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
			//IL_00ed: Expected O, but got Unknown
			int num = taskDS.Tables[0].DefaultView.Find(item["LINK_PRED_UID"]);
			bool flag = true;
			if (num >= 0)
			{
				Guid? guid = taskDS.Tables[0].DefaultView[num].Row.Field<Guid?>("WSS_LISTITEM_UID");
				if (guid.HasValue)
				{
					SPListItem predecessorListItem = GetCachedListItemByUniqueId(listItem.ParentList, guid.Value);
					if (predecessorListItem != null)
					{
						if (!((IEnumerable<SPFieldLookupValue>)preds).Any((SPFieldLookupValue listitem) => listitem.LookupId == ((SPItem)predecessorListItem).ID))
						{
							((List<SPFieldLookupValue>)(object)preds).Add(new SPFieldLookupValue(((SPItem)predecessorListItem).ID, predecessorListItem.Title));
							isModified = true;
						}
						flag = false;
					}
				}
				if (flag && redoEntries != null && !redoEntries.ContainsKey(taskUID))
				{
					redoEntries.Add(taskUID, listItem);
				}
			}
		});
		if (isModified)
		{
			((SPItem)listItem)["Predecessors"] = preds;
			ULS.SendTraceTag(7419280u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Predecessors modified");
		}
		return isModified;
	}

	private static bool UpdateField<T>(DataRow row, string rowColumnName, SPListItem listItem, string listColumnName) where T : IEquatable<T>
	{
		T val = (T)((SPItem)listItem)[listColumnName];
		T val2 = row.Field<T>(rowColumnName);
		if ((val == null && val2 != null) || (val != null && !val.Equals(val2)))
		{
			((SPItem)listItem)[listColumnName] = val2;
			ULS.SendTraceTag(7419281u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Field modified. [rowColumnName={0}][listColumnName={1}]", rowColumnName, listColumnName);
			return true;
		}
		return false;
	}

	private static bool UpdateFieldDate(DataRow row, string rowColumnName, SPListItem listItem, string listColumnName)
	{
		DateTime? dateTime = (DateTime?)((SPItem)listItem)[listColumnName];
		DateTime? dateTime2 = row.Field<DateTime?>(rowColumnName);
		if ((!dateTime.HasValue && dateTime2.HasValue) || (dateTime.HasValue && !dateTime.Equals(dateTime2)))
		{
			((SPItem)listItem)[listColumnName] = dateTime2;
			ULS.SendTraceTag(7419282u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "FieldDate modified. [rowColumnName={0}][listColumnName={1}]", rowColumnName, listColumnName);
			return true;
		}
		return false;
	}

	private static bool UpdateAssignedToField(SPWeb workspaceWeb, DataSet taskDS, Guid taskUID, SPListItem listItem)
	{
		if (workspaceWeb == null)
		{
			throw new ArgumentNullException("workspaceWeb");
		}
		if (taskDS == null)
		{
			throw new ArgumentNullException("taskDS");
		}
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		if (taskDS.Tables.Count < 1)
		{
			ULS.SendTraceTag(18432858u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "Unable to extract task row view from task dataset. AssignedTo field not updated.");
			return false;
		}
		bool isModified = false;
		SPFieldUserValueCollection assignedTo = default(SPFieldUserValueCollection);
		ref SPFieldUserValueCollection reference = ref assignedTo;
		object obj = ((SPItem)listItem)["AssignedTo"];
		reference = (SPFieldUserValueCollection)((obj is SPFieldUserValueCollection) ? obj : null);
		DataRowView[] array = taskDS.Tables[1].DefaultView.FindRows(taskUID);
		if (assignedTo != null)
		{
			int i;
			for (i = ((List<SPFieldUserValue>)(object)assignedTo).Count - 1; i >= 0; i--)
			{
				if (((List<SPFieldUserValue>)(object)assignedTo)[i] == null || ((List<SPFieldUserValue>)(object)assignedTo)[i].User == null || !array.Any((DataRowView resourceRow) => string.Compare(ClaimsHelper.ConvertAccountFormat(((SPPrincipal)((List<SPFieldUserValue>)(object)assignedTo)[i].User).LoginName), resourceRow.Row.Field<string>("WRES_CLAIMS_ACCOUNT"), StringComparison.OrdinalIgnoreCase) == 0))
				{
					((List<SPFieldUserValue>)(object)assignedTo).RemoveAt(i);
					isModified = true;
				}
			}
		}
		array.Apply(delegate(DataRowView item)
		{
			//IL_001d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0027: Expected O, but got Unknown
			//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b6: Expected O, but got Unknown
			if (assignedTo == null)
			{
				assignedTo = new SPFieldUserValueCollection();
			}
			if (!((IEnumerable<SPFieldUserValue>)assignedTo).Any((SPFieldUserValue fieldUserValue) => string.Compare(ClaimsHelper.ConvertAccountFormat((fieldUserValue.User == null) ? ((SPFieldLookupValue)fieldUserValue).LookupValue : ((SPPrincipal)fieldUserValue.User).LoginName), item.Row.Field<string>("WRES_CLAIMS_ACCOUNT"), StringComparison.OrdinalIgnoreCase) == 0) && !item.Row.IsNull("WRES_CLAIMS_ACCOUNT"))
			{
				string text = item.Row.Field<string>("WRES_CLAIMS_ACCOUNT");
				try
				{
					if (!workspaceWeb.Site.WebApplication.UseClaimsAuthentication)
					{
						text = ClaimsHelper.ConvertAccountToNonClaims(text);
					}
					workspaceWeb.EnsureUser(text);
					((List<SPFieldUserValue>)(object)assignedTo).Add(new SPFieldUserValue(workspaceWeb, -1, text));
					isModified = true;
				}
				catch (SPException)
				{
					ULS.SendTraceTag(6928001u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.High, "The user name {0} is not valid", PIIUtility.FormatForPIIScrub(text));
				}
			}
		});
		if (isModified)
		{
			((SPItem)listItem)["AssignedTo"] = assignedTo;
			ULS.SendTraceTag(7419283u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "AssignedTo Field modified.");
		}
		return isModified;
	}
}
