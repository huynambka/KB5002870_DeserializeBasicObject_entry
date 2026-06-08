using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using Microsoft.Office.Project.Server.Base;
using Microsoft.Office.Project.Server.Diagnostics;
using Microsoft.Office.Project.Server.Library;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Project.Server.BusinessLayer;

internal class ProjectOlpDataTransform
{
	[DataContract]
	public class SerializedItem
	{
		[DataMember]
		public Guid? WebId { get; set; }

		[DataMember]
		public Guid? ListId { get; set; }

		[DataMember]
		public int ItemId { get; set; }
	}

	private class WssTask
	{
		private Guid _taskUid;

		private int _taskId;

		public Guid TaskUid => _taskUid;

		public int TaskId
		{
			get
			{
				return _taskId;
			}
			set
			{
				_taskId = value;
			}
		}

		public WssTask(Guid uid, int id)
		{
			_taskUid = uid;
			_taskId = id;
		}
	}

	private IPlatformContext _context;

	private static int MaxLinksPerItem = 32;

	private static HashSet<int> objType = new HashSet<int> { 2, 4, 5, 3 };

	internal ProjectOlpDataTransform(IPlatformContext context)
	{
		_context = context;
	}

	internal void FixupOlpData(Guid projUid)
	{
		DataTable dtOLPDataTable = GetOlpDataToTransfer(projUid);
		if (dtOLPDataTable.Rows.Count == 0)
		{
			_context.Error.SendTraceTag(918925u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "No OLP data found for project : {0}", projUid);
			return;
		}
		Project.TryRunActionWithProjectWorkspaceWeb(_context, projUid, delegate(SPWeb web)
		{
			if (web.Site.ReadOnly)
			{
				ULS.SendTraceTag(918926u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "Site collection set in read only mode. Skipping operation.");
			}
			else if (web.Site.CompatibilityLevel >= 15)
			{
				_context.Error.SendTraceTag(918927u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Start moving OLP data for project  : {0}: Found {1} links.", projUid, dtOLPDataTable.Rows.Count);
				DataColumn itemId = dtOLPDataTable.Columns["TpId"];
				DataColumn listId = dtOLPDataTable.Columns["WSSListUid"];
				DataColumn linkedListId = dtOLPDataTable.Columns["WssListLinkedUid"];
				SPList val = null;
				Guid taskListUid = Guid.Empty;
				try
				{
					val = AdminProjectSiteAllocator.GetTaskList(web);
					taskListUid = val.ID;
					(from row in dtOLPDataTable.Rows.OfType<DataRow>()
						where row.Field<Guid>(listId) == Guid.Empty
						select row).Apply(delegate(DataRow row)
					{
						row[listId] = taskListUid;
					});
				}
				catch (IndexOutOfRangeException)
				{
					_context.Error.SendTraceTag(918928u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "No task list found.");
				}
				IDictionary<Guid, IGrouping<Guid, DataRow>> dictionary = dtOLPDataTable.BuildChainedIndex((DataRow dr) => (Guid)dr[listId]);
				if (dictionary.Count() != 0)
				{
					Dictionary<Guid, WssTask> taskToWssTask = new Dictionary<Guid, WssTask>();
					if (val != null && dictionary.TryGetValue(taskListUid, out var value))
					{
						_context.Error.SendTraceTag(918929u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Start processing data for task list.");
						taskToWssTask = HandleTasksOlpData(web, val, projUid, value);
						_context.Error.SendTraceTag(918930u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "End processing data for task list.");
					}
					(from row in dtOLPDataTable.Rows.OfType<DataRow>()
						where row.Field<Guid>(linkedListId) == Guid.Empty
						select row).Apply(delegate(DataRow row)
					{
						row[linkedListId] = taskListUid;
					});
					dtOLPDataTable.AcceptChanges();
					foreach (KeyValuePair<Guid, IGrouping<Guid, DataRow>> elem in dictionary)
					{
						IEnumerable<SPList> source = ((IEnumerable)web.Lists).OfType<SPList>();
						Func<SPList, bool> predicate = delegate(SPList currentList)
						{
							Guid iD = currentList.ID;
							KeyValuePair<Guid, IGrouping<Guid, DataRow>> keyValuePair3 = elem;
							return iD == keyValuePair3.Key;
						};
						SPList val2 = source.FirstOrDefault(predicate);
						if (val2 == null)
						{
							IPSError error = _context.Error;
							ULSCat msoulscat_PS_ProjectOperations = ULSCat.msoulscat_PS_ProjectOperations;
							object[] array = new object[1];
							KeyValuePair<Guid, IGrouping<Guid, DataRow>> keyValuePair = elem;
							array[0] = keyValuePair.Key;
							error.SendTraceTag(918931u, msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "No list with ID: {0} found.", array);
						}
						if (!(val2.ID == taskListUid) && val2.Fields.Contains(SPBuiltInFieldId.RelatedItems))
						{
							KeyValuePair<Guid, IGrouping<Guid, DataRow>> keyValuePair2 = elem;
							Dictionary<object, IGrouping<object, DataRow>> linksRowsByItem = (from dr in keyValuePair2.Value
								group dr by dr.Field<object>(itemId)).ToDictionary((IGrouping<object, DataRow> group) => group.Key);
							_context.Error.SendTraceTag(918932u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Start processing data for list: {0}-{1}.", val2.ID, val2.Title);
							Dictionary<object, string> dictionary2 = SerializeLinksToJson(web, linksRowsByItem, taskToWssTask);
							if (dictionary2 != null)
							{
								UpdateWssRelatedLinksField(val2, dictionary2);
								_context.Error.SendTraceTag(918933u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "End processing data for list: {0}-{1}.", val2.ID, val2.Title);
							}
						}
					}
				}
			}
		});
		RemoveProjectIssuesRisksDocsWebObjects(projUid);
	}

	private DataTable GetOlpDataToTransfer(Guid projUid)
	{
		DataSet dataSet = _context.Dal.Operational.ObjectLinkProvider.ReadAllProjectLinkedWebObjectsDenormalized(projUid, objType);
		return dataSet.Tables[0];
	}

	private void RemoveProjectIssuesRisksDocsWebObjects(Guid projUid)
	{
		_context.Dal.Operational.ObjectLinkProvider.RemoveProjectIssuesRisksDocsWebObjects(projUid, objType);
	}

	private void UpdateWssRelatedLinksField(SPList list, Dictionary<object, string> linksByItemDict)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected O, but got Unknown
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Expected O, but got Unknown
		SPQuery val = new SPQuery();
		int num = linksByItemDict.Count();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		for (int i = 1; i < num; i++)
		{
			stringBuilder.Append("<Or>");
		}
		string format = "<Eq><FieldRef Name='ID' /><Value Type='Counter'>{0}</Value></Eq>";
		for (int j = 0; j < linksByItemDict.Count(); j++)
		{
			stringBuilder.Append(string.Format(format, linksByItemDict.ElementAt(j).Key));
			if (j > 0)
			{
				stringBuilder.Append("</Or>");
			}
		}
		stringBuilder.Append("</Where>");
		val.Query = stringBuilder.ToString();
		val.ViewFields = "<FieldRef Name='RelatedLinks' />";
		SPListItemCollection items = list.GetItems(val);
		foreach (SPListItem item in (SPBaseCollection)items)
		{
			SPListItem val2 = item;
			_context.Error.SendTraceTag(918934u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Update relatedlinks values for item: {0}", ((SPItem)val2).ID);
			if (linksByItemDict.TryGetValue(((SPItem)val2).ID, out var value))
			{
				val2[SPBuiltInFieldId.RelatedItems] = value;
				((SPItem)val2).Update();
			}
		}
	}

	private Dictionary<Guid, WssTask> HandleTasksOlpData(SPWeb web, SPList taskList, Guid projUid, IGrouping<Guid, DataRow> taskRows)
	{
		DataSet dataSet = _context.Dal.Operational.Project.ReadTasksForSyncronization(projUid, retrieveTimelines: false);
		Dictionary<object, IGrouping<object, DataRow>> linksRowsByItem = (from dr in taskRows
			group dr by dr.Field<object>("TaskUid")).ToDictionary((IGrouping<object, DataRow> group) => group.Key);
		Dictionary<Guid, WssTask> dictionary = (from row in dataSet.Tables[0].Rows.OfType<DataRow>()
			where linksRowsByItem.ContainsKey(row.Field<Guid>("TASK_UID"))
			select row).ToDictionary((DataRow dr) => dr.Field<Guid>("TASK_UID"), (DataRow v) => new WssTask(v.Field<Guid>("WSS_LISTITEM_UID"), -1));
		Dictionary<object, string> linksByItemDict = SerializeLinksToJson(web, linksRowsByItem, dictionary);
		UpdateTaskListRelatedLinksField(taskList, linksByItemDict, dictionary);
		return dictionary;
	}

	private Dictionary<object, string> SerializeLinksToJson(SPWeb web, Dictionary<object, IGrouping<object, DataRow>> linksRowsByItem, Dictionary<Guid, WssTask> taskToWssTask)
	{
		if (web == null)
		{
			return null;
		}
		Dictionary<object, string> dictionary = new Dictionary<object, string>();
		foreach (KeyValuePair<object, IGrouping<object, DataRow>> item in linksRowsByItem)
		{
			int num = item.Value.Count();
			List<SerializedItem> list = new List<SerializedItem>((num > MaxLinksPerItem) ? MaxLinksPerItem : num);
			int num2 = 0;
			foreach (DataRow r in item.Value)
			{
				SerializedItem serializedItem = new SerializedItem();
				IEnumerable<SPList> source = ((IEnumerable)web.Lists).OfType<SPList>();
				Func<SPList, bool> predicate = (SPList currentList) => currentList.ID == r.Field<Guid>("WssListLinkedUid");
				SPList val = source.FirstOrDefault(predicate);
				if (val == null)
				{
					_context.Error.SendTraceTag(918935u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "The link between itemID{0} and items from List {1} will be lost. Reason: list not found.", item.Key, r.Field<Guid>("WssListLinkedUid"));
					continue;
				}
				int num3 = r.Field<int>("TpIdLinked");
				if (num3 == -1)
				{
					Guid key = r.Field<Guid>("LinkedTaskUid");
					if (!taskToWssTask.TryGetValue(key, out var value))
					{
						continue;
					}
					num3 = value.TaskId;
				}
				serializedItem.ItemId = num3;
				serializedItem.ListId = val.ID;
				if (num2 > MaxLinksPerItem)
				{
					_context.Error.SendTraceTag(918936u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "The link between itemID{0} and List {1}:ItemID {2} will be lost because it exceeds max links allowed by item", item.Key, serializedItem.ListId, serializedItem.ItemId);
				}
				else
				{
					list.Add(serializedItem);
				}
				num2++;
			}
			_context.Error.SendTraceTag(918937u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Found {0} links for item {1}", list.Count, item.Key);
			string value2 = PSUtility.SerializeObjectToJson(list.ToArray(), null);
			dictionary.Add(item.Key, value2);
		}
		return dictionary;
	}

	private void UpdateTaskListRelatedLinksField(SPList tasklist, Dictionary<object, string> linksByItemDict, Dictionary<Guid, WssTask> taskToWssTask)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Expected O, but got Unknown
		bool flag = tasklist.Fields.Contains(SPBuiltInFieldId.RelatedItems);
		SPQuery val = new SPQuery();
		int num = linksByItemDict.Count();
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where>");
		for (int i = 1; i < num; i++)
		{
			stringBuilder.Append("<Or>");
		}
		string format = "<Eq><FieldRef Name='UniqueId' /><Value Type='Lookup'>{0}</Value></Eq>";
		for (int j = 0; j < num; j++)
		{
			Guid key = (Guid)linksByItemDict.ElementAt(j).Key;
			if (!taskToWssTask.TryGetValue(key, out var value))
			{
				value = new WssTask(Guid.Empty, -1);
			}
			stringBuilder.Append(string.Format(format, value.TaskUid));
			if (j > 0)
			{
				stringBuilder.Append("</Or>");
			}
		}
		stringBuilder.Append("</Where>");
		val.ViewFields = "<FieldRef Name='RelatedLinks' />";
		val.Query = stringBuilder.ToString();
		SPListItemCollection items = tasklist.GetItems(val);
		foreach (KeyValuePair<Guid, WssTask> entry in taskToWssTask)
		{
			IEnumerable<SPListItem> source = ((IEnumerable)items).OfType<SPListItem>();
			Func<SPListItem, bool> predicate = delegate(SPListItem currentItem)
			{
				Guid uniqueId = currentItem.UniqueId;
				KeyValuePair<Guid, WssTask> keyValuePair4 = entry;
				return uniqueId == keyValuePair4.Value.TaskUid;
			};
			SPListItem val2 = source.FirstOrDefault(predicate);
			if (val2 == null)
			{
				IPSError error = _context.Error;
				ULSCat msoulscat_PS_ProjectOperations = ULSCat.msoulscat_PS_ProjectOperations;
				object[] array = new object[1];
				KeyValuePair<Guid, WssTask> keyValuePair = entry;
				array[0] = keyValuePair.Value.TaskUid;
				error.SendTraceTag(918938u, msoulscat_PS_ProjectOperations, ULSTraceLevel.Medium, "Task: {0} not found", array);
				continue;
			}
			KeyValuePair<Guid, WssTask> keyValuePair2 = entry;
			keyValuePair2.Value.TaskId = ((SPItem)val2).ID;
			if (flag)
			{
				KeyValuePair<Guid, WssTask> keyValuePair3 = entry;
				if (linksByItemDict.TryGetValue(keyValuePair3.Key, out var value2))
				{
					_context.Error.SendTraceTag(918939u, ULSCat.msoulscat_PS_ProjectOperations, ULSTraceLevel.Verbose, "Update relatedlinks values for item: {0}", ((SPItem)val2).ID);
					val2[SPBuiltInFieldId.RelatedItems] = value2;
					((SPItem)val2).Update();
				}
			}
		}
	}

	public string GetTaskItemLink(Guid projectUid, Guid taskUid)
	{
		string ret = null;
		if (projectUid == Guid.Empty || taskUid == Guid.Empty)
		{
			return ret;
		}
		if (!_context.Security.AccessCheckGlobalAnyOf(new Guid[1] { PSSecurityGlobalPermission.LogOn }))
		{
			_context.Error.AddGeneralErrorTag(2205004u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "User does not have permission to read Wss data", PSErrorID.GeneralSecurityAccessDenied);
			return ret;
		}
		if (!_context.Security.GetProjectPermissions(projectUid)[PSSecurityCategoryPermission.CreateObjectLinks])
		{
			_context.Error.AddGeneralErrorTag(2205005u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, "User does not have permission to create Items Links", PSErrorID.GeneralSecurityAccessDenied);
			return ret;
		}
		DataSet dataSet = _context.Dal.Operational.Project.ReadTasksForSyncronization(projectUid, retrieveTimelines: false);
		DataRow row = dataSet.Tables[0].Rows.OfType<DataRow>().FirstOrDefault((DataRow dr) => dr.Field<Guid>("TASK_UID").Equals(taskUid));
		if (row == null)
		{
			ULS.SendTraceTag(2205006u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "No sharepoint task associated with task: {0}", taskUid);
			return ret;
		}
		Project.TryRunActionWithProjectWorkspaceWeb(_context, projectUid, delegate(SPWeb web)
		{
			SPList taskList = AdminProjectSiteAllocator.GetTaskList(web);
			if (taskList == null)
			{
				ULS.SendTraceTag(2205007u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Verbose, "No sharepoint task list found in project site associated with project {0}", projectUid);
			}
			else if (row["WSS_LISTITEM_UID"] != DBNull.Value)
			{
				Guid taskItemUid = row.Field<Guid>("WSS_LISTITEM_UID");
				ret = GetListItemLink(taskList, taskItemUid);
			}
		});
		return ret;
	}

	private string GetListItemLink(SPList tasklist, Guid taskItemUid)
	{
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bb: Unknown result type (might be due to invalid IL or missing references)
		SPListItem itemByUniqueId = tasklist.GetItemByUniqueId(taskItemUid);
		if (itemByUniqueId == null)
		{
			ULS.SendTraceTag(2205008u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Medium, "No list item with id {0} found in task list", taskItemUid);
			return null;
		}
		string text = SPUtility.ConcatUrls(SPUtility.GetWebLayoutsFolder(tasklist.ParentWeb), "listform.aspx");
		UriBuilder uriBuilder = null;
		try
		{
			uriBuilder = new UriBuilder(text);
			string text2 = string.Format(CultureInfo.InvariantCulture, "PageType={0}&ListId={1}&ID={2}", new object[3]
			{
				4,
				tasklist.ID,
				((SPItem)itemByUniqueId).ID
			});
			_ = itemByUniqueId.ContentTypeId;
			text2 += string.Format(CultureInfo.InvariantCulture, "&ContentTypeID={0}", new object[1] { ((object)itemByUniqueId.ContentTypeId/*cast due to .constrained prefix*/).ToString() });
			uriBuilder.Query = text2;
		}
		catch (UriFormatException ex)
		{
			ULS.SendTraceTag(2205009u, ULSCat.msoulscat_PS_ProjectSharepointIntegration, ULSTraceLevel.Monitorable, "Encountered exception trying to build a URI. Url: {0}. Exception: {1}", text, ex);
		}
		return uriBuilder?.Uri.AbsoluteUri;
	}
}
