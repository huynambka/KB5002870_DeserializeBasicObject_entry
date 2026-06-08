using System;
using System.Data.Common;

namespace Microsoft.Office.SecureStoreService.Server;

internal class DbHelper
{
	internal static T GetFieldValue<T>(DbDataReader reader, string fieldName)
	{
		object obj = reader[fieldName];
		if (obj != DBNull.Value)
		{
			return (T)obj;
		}
		return default(T);
	}
}
