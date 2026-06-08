using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Library;

internal static class FilterTemplateForWorkflowInstances
{
	public static Filter CreateFilter(IEnumerable<string> instanceFields, IEnumerable<string> statusFields)
	{
		Filter filter = new Filter();
		string text = "WorkflowStatus";
		string tableName = "WorkflowInstance";
		filter.FilterTableName = text;
		filter.DefaultOrderField = new Filter.Field(text, "PROJ_UID", Filter.SortOrderTypeEnum.Asc);
		if (instanceFields != null)
		{
			foreach (string instanceField in instanceFields)
			{
				Filter.Field item = new Filter.Field(tableName, instanceField, Filter.SortOrderTypeEnum.None);
				filter.Fields.Add(item);
			}
		}
		if (statusFields != null)
		{
			foreach (string statusField in statusFields)
			{
				Filter.Field item2 = new Filter.Field(text, statusField, Filter.SortOrderTypeEnum.None);
				filter.Fields.Add(item2);
			}
		}
		return filter;
	}
}
