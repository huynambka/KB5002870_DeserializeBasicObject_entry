using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Office.Project.Library;
using Microsoft.Office.Project.Server.BusinessLayer;
using Microsoft.Office.Project.Server.Library;
using Microsoft.Office.Project.Server.Schema;
using Microsoft.SharePoint.JSGrid;

namespace Microsoft.Office.Project.Server.Utility.JsGrid.ScheduleWebPartEditUtil;

internal static class JsGridChangeGenerator
{
	private static readonly IDictionary<string, string> ProjectUpdatesTableNameKeyMap = new Dictionary<string, string>
	{
		{ "Task", "TASK_UID" },
		{ "TaskCustomFields", "TASK_UID" },
		{ "Assignment", "ASSN_UID" },
		{ "AssignmentCustomFields", "ASSN_UID" },
		{ "Resource", "RES_UID" },
		{ "ResourceCustomFields", "RES_UID" },
		{ "Engagements", "EGMT_UID" }
	};

	private static readonly IDictionary<string, ProjectTableType> ProjectTableNameTableTypeMap = new Dictionary<string, ProjectTableType>
	{
		{
			"Task",
			ProjectTableType.Task
		},
		{
			"TaskCustomFields",
			ProjectTableType.Task
		},
		{
			"Assignment",
			ProjectTableType.Assignment
		},
		{
			"AssignmentCustomFields",
			ProjectTableType.Assignment
		},
		{
			"Resource",
			ProjectTableType.Resource
		},
		{
			"ResourceCustomFields",
			ProjectTableType.Resource
		},
		{
			"Engagements",
			ProjectTableType.Engagements
		}
	};

	private static HashSet<string> CustomFieldTableNames = new HashSet<string> { "AssignmentCustomFields", "TaskCustomFields", "ResourceCustomFields" };

	public static IList<Change> ProjectUpdatesDataSettoJsGridChanges(SortedDictionary<int, Microsoft.Office.Project.Server.BusinessLayer.Project.WebNCResult> changes, out IDictionary<Guid, ProjectTableType> tableChanges, bool ignoreUnassignedAssignments)
	{
		List<Change> list = new List<Change>(changes.Count);
		tableChanges = new Dictionary<Guid, ProjectTableType>();
		foreach (int key in changes.Keys)
		{
			if (changes[key].UpdatesResults != null && changes[key].UpdatesResults.UpdatesDataSet != null)
			{
				list.Add(GenerateChange(key, changes[key].ProjectEditState, changes[key].UpdatesResults.UpdatesDataSet, out var tableChanges2, ignoreUnassignedAssignments));
				tableChanges.AppendDictionary(tableChanges2);
			}
		}
		return list;
	}

	public static Change GenerateChange(int changeNumber, ProjectEditState state, ProjectUpdatesDataSet change, out IDictionary<Guid, ProjectTableType> tableChanges, bool ignoreUnassignedAssignments)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected O, but got Unknown
		//IL_014f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected O, but got Unknown
		//IL_02d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0208: Unknown result type (might be due to invalid IL or missing references)
		//IL_0212: Expected O, but got Unknown
		//IL_02da: Expected O, but got Unknown
		//IL_02ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_01bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c6: Expected O, but got Unknown
		Change r = new Change();
		r.ChangeNumber = changeNumber;
		tableChanges = new Dictionary<Guid, ProjectTableType>();
		if (state != null)
		{
			GetMappedAssignmentUpdatesFromEditState(state).Apply(delegate(Update propUpdate)
			{
				r.Updates.Add(propUpdate);
			});
		}
		foreach (string key in ProjectUpdatesTableNameKeyMap.Keys)
		{
			DataTable dataTable = change.Tables[key];
			if (dataTable == null)
			{
				continue;
			}
			foreach (DataRowView item in dataTable.DefaultView)
			{
				Guid guid = (Guid)item[ProjectUpdatesTableNameKeyMap[key]];
				if (item.Row.IsNull("UPDATE_COLUMN_NAMES"))
				{
					continue;
				}
				string[] array = ((string)item["UPDATE_COLUMN_NAMES"]).Split(new string[1] { "," }, StringSplitOptions.RemoveEmptyEntries);
				foreach (string text in array)
				{
					object obj = item.Row.Field<object>(text);
					if (obj as DateTime? == Microsoft.Office.Project.Library.Constants.BadDate)
					{
						obj = null;
					}
					Prop val = new Prop(true, false, obj, (string)null);
					if (state != null && ProjectTableNameTableTypeMap[key] == ProjectTableType.Task && AssignmentFieldMappingManager.ShouldCopyValueFromDataRow(text))
					{
						IEnumerable<Guid> assignmentForChangeAndTask = state.GetAssignmentForChangeAndTask((int)item["UPDATE_SEQUENCE_NUMBER"], guid);
						if (assignmentForChangeAndTask != null)
						{
							foreach (Guid item2 in assignmentForChangeAndTask)
							{
								r.Updates.Add((Update)new PropUpdate((object)item2, text, val));
							}
						}
					}
					tableChanges[guid] = ProjectTableNameTableTypeMap[key];
					r.Updates.Add((Update)new PropUpdate((object)guid, text, val));
				}
			}
			if (CustomFieldTableNames.Contains(key))
			{
				continue;
			}
			foreach (DataRow row in dataTable.Rows)
			{
				Update val2 = (Update)((row.RowState != DataRowState.Added) ? ((object)((row.RowState != DataRowState.Deleted) ? ((RemoveRecordUpdate)null) : new RemoveRecordUpdate((object)(Guid)row[ProjectUpdatesTableNameKeyMap[key], DataRowVersion.Original]))) : ((object)new InsertRecordUpdate((object)(Guid)row[ProjectUpdatesTableNameKeyMap[key]], (object)null, 0)));
				if (val2 != null)
				{
					bool flag = true;
					tableChanges[(Guid)val2.RecordKey] = ProjectTableNameTableTypeMap[key];
					if (tableChanges[(Guid)val2.RecordKey] == ProjectTableType.Assignment && row.RowState == DataRowState.Added && ignoreUnassignedAssignments && ProjectMain.UnassignedGuid.Equals(row["RES_UID"]))
					{
						flag = false;
					}
					if (flag)
					{
						r.Updates.Add(val2);
					}
				}
			}
		}
		return r;
	}

	private static IEnumerable<Update> GetMappedAssignmentUpdatesFromEditState(ProjectEditState editState)
	{
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Expected O, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Expected O, but got Unknown
		List<Update> list = new List<Update>();
		SortedDictionary<int, IDictionary<Guid, IDictionary<string, object>>> allMappedAssnUpdates = editState.GetAllMappedAssnUpdates();
		Dictionary<Guid, IDictionary<string, object>> dictionary = new Dictionary<Guid, IDictionary<string, object>>();
		foreach (KeyValuePair<int, IDictionary<Guid, IDictionary<string, object>>> item in allMappedAssnUpdates)
		{
			dictionary.AppendDictionary(item.Value);
		}
		foreach (KeyValuePair<Guid, IDictionary<string, object>> item2 in dictionary)
		{
			foreach (KeyValuePair<string, object> item3 in item2.Value)
			{
				list.Add((Update)new PropUpdate((object)item2.Key, item3.Key, new Prop(true, false, item3.Value, (string)null)));
			}
		}
		return list;
	}
}
