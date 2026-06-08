using System;
using System.Data;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000B9F RID: 2975
	public static class SPSimpleUsageEventDataAccess
	{
		// Token: 0x06007E44 RID: 32324 RVA: 0x00398988 File Offset: 0x00396B88
		public static Type GetPropertyType(SqlDbType propertyType)
		{
			switch (propertyType)
			{
			case SqlDbType.BigInt:
				return typeof(long);
			case SqlDbType.Binary:
			case SqlDbType.Char:
			case SqlDbType.Decimal:
			case SqlDbType.Image:
				break;
			case SqlDbType.Bit:
				return typeof(bool);
			case SqlDbType.DateTime:
				return typeof(DateTime);
			case SqlDbType.Float:
				return typeof(double);
			case SqlDbType.Int:
				return typeof(int);
			default:
				if (propertyType == SqlDbType.UniqueIdentifier)
				{
					return typeof(Guid);
				}
				if (propertyType == SqlDbType.VarChar)
				{
					return typeof(string);
				}
				break;
			}
			return typeof(string);
		}
	}
}
