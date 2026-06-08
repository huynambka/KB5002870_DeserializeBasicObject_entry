using System;
using System.Collections.Generic;
using System.Linq;

namespace Microsoft.Office.Project.Server.Library;

internal static class FilterTemplateForProjectSummaryFields
{
	public static Filter GetFilter(Project.ProjectType[] projectTypes, List<string> projectSummaryFields)
	{
		if (projectTypes == null)
		{
			throw new ArgumentNullException("projectTypes");
		}
		if (projectSummaryFields == null)
		{
			throw new ArgumentNullException("projectSummaryFields");
		}
		Filter filter = new Filter();
		string tableName = (filter.FilterTableName = "Project");
		foreach (string projectSummaryField in projectSummaryFields)
		{
			Filter.Field item = new Filter.Field(projectSummaryField);
			filter.Fields.Add(item);
		}
		filter.DefaultOrderField = new Filter.Field(tableName, "PROJ_UID", Filter.SortOrderTypeEnum.Asc);
		Filter.IOperator criteria = new Filter.LogicalOperator(Filter.LogicalOperationType.Or, projectTypes.Select((Project.ProjectType i) => new Filter.FieldOperator(Filter.FieldOperationType.Equal, "PROJ_TYPE", i)).Cast<Filter.IOperator>().ToArray());
		filter.Criteria = criteria;
		return filter;
	}
}
