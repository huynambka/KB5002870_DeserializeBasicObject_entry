using System;
using System.Globalization;
using Microsoft.Office.Access.Services.Design.Tables;

namespace Microsoft.Office.Access.Services.Design;

public static class TableHelper
{
	public static string GetRequiredConstraintNameForColumn(string tableName, string columnName)
	{
		return string.Format(CultureInfo.InvariantCulture, "CK_REQUIREDFIELD_{0}_{1}", new object[2] { tableName, columnName });
	}

	public static bool IsRequiredColumnEnforcedThroughConstraintOnTable(Table table, string columnName)
	{
		bool result = false;
		string requiredConstraintNameForColumn = GetRequiredConstraintNameForColumn(table.Name, columnName);
		foreach (AccessConstraint value in table.Constraints.Values)
		{
			if (value is CheckConstraint)
			{
				CheckConstraint checkConstraint = value as CheckConstraint;
				if (string.Equals(checkConstraint.Name, requiredConstraintNameForColumn, StringComparison.Ordinal))
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}
}
