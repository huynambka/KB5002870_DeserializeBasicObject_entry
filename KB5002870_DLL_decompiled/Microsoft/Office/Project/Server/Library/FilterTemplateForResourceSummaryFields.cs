using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.Library;

internal static class FilterTemplateForResourceSummaryFields
{
	public static Filter CreateFilter(List<string> resourceFields)
	{
		Filter filter = new Filter();
		string tableName = (filter.FilterTableName = "Resources");
		filter.DefaultOrderField = new Filter.Field(tableName, "RES_UID", Filter.SortOrderTypeEnum.Asc);
		foreach (string resourceField in resourceFields)
		{
			Filter.Field item = new Filter.Field(tableName, resourceField, Filter.SortOrderTypeEnum.None);
			filter.Fields.Add(item);
		}
		return filter;
	}
}
