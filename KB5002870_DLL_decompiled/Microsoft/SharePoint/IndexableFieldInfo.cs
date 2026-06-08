using System.Collections.Generic;

namespace Microsoft.SharePoint;

internal class IndexableFieldInfo
{
	internal HashSet<SPField> WhereFields { get; set; }

	internal SPField OrderByField { get; set; }

	internal IndexableFieldInfo(HashSet<SPField> whereFields, SPField orderByField)
	{
		WhereFields = whereFields;
		OrderByField = orderByField;
	}
}
