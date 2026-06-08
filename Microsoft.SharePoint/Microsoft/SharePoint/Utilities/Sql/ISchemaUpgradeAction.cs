using System;
using System.IO;

namespace Microsoft.SharePoint.Utilities.Sql
{
	// Token: 0x02002CEB RID: 11499
	public interface ISchemaUpgradeAction
	{
		// Token: 0x0601BD58 RID: 114008
		void UpdateSchema(SqlSchema schema, TextWriter tw);
	}
}
