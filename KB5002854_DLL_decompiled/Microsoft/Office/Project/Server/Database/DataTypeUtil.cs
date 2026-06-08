using System;
using System.Collections.Generic;
using Microsoft.Office.Project.Server.Library;

namespace Microsoft.Office.Project.Server.Database;

internal static class DataTypeUtil
{
	public static DataType DataTypeFromText(string dataTypeText)
	{
		DataType dataType = null;
		if (dataTypeText.StartsWith("TYPESCHEMA.", StringComparison.OrdinalIgnoreCase))
		{
			dataTypeText = DataStoreEnum.TypeStore.GetSchemaName(DatabaseType.Content) + dataTypeText.Substring(10);
			return new UserDataType(dataTypeText, null);
		}
		PSDatabaseUtility.ParseSqlType(dataTypeText, out var typeName, out var num, out var num2);
		List<string> list = new List<string>();
		if (num != null)
		{
			list.Add(num);
			if (num2 != null)
			{
				list.Add(num2);
			}
		}
		return new SqlDataType(typeName, (list.Count > 0) ? list : null, typeName);
	}
}
