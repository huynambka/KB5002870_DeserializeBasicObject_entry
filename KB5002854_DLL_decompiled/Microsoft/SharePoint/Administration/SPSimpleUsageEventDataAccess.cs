using System;
using System.Data;

namespace Microsoft.SharePoint.Administration;

public static class SPSimpleUsageEventDataAccess
{
	public static Type GetPropertyType(SqlDbType propertyType)
	{
		return propertyType switch
		{
			SqlDbType.Int => typeof(int), 
			SqlDbType.Float => typeof(double), 
			SqlDbType.VarChar => typeof(string), 
			SqlDbType.DateTime => typeof(DateTime), 
			SqlDbType.UniqueIdentifier => typeof(Guid), 
			SqlDbType.Bit => typeof(bool), 
			SqlDbType.BigInt => typeof(long), 
			_ => typeof(string), 
		};
	}
}
