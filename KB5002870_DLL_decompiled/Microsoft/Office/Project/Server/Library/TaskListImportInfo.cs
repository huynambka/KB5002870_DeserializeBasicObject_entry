using System;
using System.Globalization;

namespace Microsoft.Office.Project.Server.Library;

[Serializable]
public struct TaskListImportInfo : IEquatable<TaskListImportInfo>
{
	public Guid WebUniqueId { get; set; }

	public Guid ListUniqueId { get; set; }

	public Guid ProjectUniqueId { get; set; }

	public string ProjectName { get; set; }

	public override bool Equals(object obj)
	{
		TaskListImportInfo? taskListImportInfo = obj as TaskListImportInfo?;
		if (taskListImportInfo.HasValue)
		{
			return Equals(taskListImportInfo.Value);
		}
		return false;
	}

	public bool Equals(TaskListImportInfo other)
	{
		if (WebUniqueId == other.WebUniqueId && ListUniqueId == other.ListUniqueId && ProjectUniqueId == other.ProjectUniqueId)
		{
			return ProjectName == other.ProjectName;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return WebUniqueId.GetHashCode() ^ ListUniqueId.GetHashCode() ^ ProjectUniqueId.GetHashCode() ^ ((ProjectName != null) ? ProjectName.GetHashCode() : 0);
	}

	public override string ToString()
	{
		return string.Format(CultureInfo.InvariantCulture, "TaskListImportInfo [Web: {0}, List: {1}, Project: {2}, Project Name: \"{3}\"]", WebUniqueId, ListUniqueId, ProjectUniqueId, ProjectName);
	}

	public static bool operator ==(TaskListImportInfo lhs, TaskListImportInfo rhs)
	{
		return lhs.Equals(rhs);
	}

	public static bool operator !=(TaskListImportInfo lhs, TaskListImportInfo rhs)
	{
		return !lhs.Equals(rhs);
	}
}
