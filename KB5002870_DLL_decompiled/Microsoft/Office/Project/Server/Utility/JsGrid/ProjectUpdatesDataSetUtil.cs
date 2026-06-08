using System.Collections.Generic;
using Microsoft.Office.Project.Server.Schema;

namespace Microsoft.Office.Project.Server.Utility.JsGrid;

internal static class ProjectUpdatesDataSetUtil
{
	private static readonly IDictionary<string, string> TableNameKeyMap = new Dictionary<string, string>
	{
		{ "Task", "TASK_UID" },
		{ "TaskCustomFields", "TASK_UID" },
		{ "Assignment", "ASSN_UID" },
		{ "AssignmentCustomFields", "ASSN_UID" },
		{ "Resource", "RES_UID" },
		{ "ResourceCustomFields", "RES_UID" },
		{ "Engagements", "EGMT_UID" }
	};

	private static readonly IDictionary<string, ProjectTableType> TableNameTableTypeMap = new Dictionary<string, ProjectTableType>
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

	public static bool IsCustomFieldTableName(this ProjectUpdatesDataSet ds, string name)
	{
		return CustomFieldTableNames.Contains(name);
	}

	public static string GetTableKey(this ProjectTableType type)
	{
		return GetTableKey(type.ToString());
	}

	public static ProjectTableType? GetTableType(string tableName)
	{
		if (!TableNameTableTypeMap.TryGetValue(tableName, out var value))
		{
			return null;
		}
		return value;
	}

	public static string GetTableKey(string tableName)
	{
		if (!TableNameKeyMap.TryGetValue(tableName, out var value))
		{
			return null;
		}
		return value;
	}
}
