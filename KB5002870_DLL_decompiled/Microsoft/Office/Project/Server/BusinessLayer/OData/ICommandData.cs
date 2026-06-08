using System.Collections.Generic;

namespace Microsoft.Office.Project.Server.BusinessLayer.OData;

internal interface ICommandData
{
	string FromTableName { get; }

	IEnumerable<KeyValuePair<string, SqlColumnReferenceBase>> SelectedColumns { get; }

	IEnumerable<SqlJoinReference> JoinExpressions { get; }

	IEnumerable<SqlConditionPart> WhereConditions { get; }

	IEnumerable<KeyValuePair<string, SqlColumnReferenceBase>> OrderByColumns { get; }

	bool HasMultiValueProperty { get; }

	bool IsPropertySelected(string propertyName);
}
