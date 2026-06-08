using System;
using System.Data;

namespace Microsoft.Office.Server.Search.Query.Pipeline.Utilities;

public static class ResultTableExtensions
{
	public static T ReadGeneric<T>(this DataRow reader, string columnName)
	{
		object obj = null;
		if (reader.Table.Columns.Contains(columnName))
		{
			obj = reader[columnName];
			if (obj == DBNull.Value)
			{
				return default(T);
			}
			Type type = null;
			Type typeFromHandle = typeof(T);
			Type underlyingType = Nullable.GetUnderlyingType(typeFromHandle);
			type = ((!(underlyingType != null)) ? typeFromHandle : underlyingType);
			if (type != typeof(Guid) && obj is Guid)
			{
				obj = obj.ToString();
			}
			return (T)Convert.ChangeType(obj, type);
		}
		return default(T);
	}
}
