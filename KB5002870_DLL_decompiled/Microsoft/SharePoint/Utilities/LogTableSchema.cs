using System;

namespace Microsoft.SharePoint.Utilities;

public class LogTableSchema<T>
{
	public string ColumnName { get; private set; }

	public Func<T, string> Getter { get; private set; }

	public LogTableSchema(string columnName, Func<T, string> getter)
	{
		ColumnName = columnName;
		Getter = getter;
	}
}
