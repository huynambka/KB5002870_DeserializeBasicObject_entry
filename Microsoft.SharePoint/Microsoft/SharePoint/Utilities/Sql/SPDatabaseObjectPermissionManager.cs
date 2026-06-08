using System;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CE9 RID: 11497
	public abstract class SPDatabaseObjectPermissionManager
	{
		// Token: 0x0601BD52 RID: 114002
		public abstract string GetGrantPermissionScript(string name, DatabaseObjectType objType, string schemaName);
	}
}
