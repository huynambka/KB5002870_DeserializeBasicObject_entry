using System;

namespace Microsoft.SharePoint.Administration
{
	// Token: 0x02000832 RID: 2098
	internal interface ISchemaComparisonResult
	{
		// Token: 0x1700180D RID: 6157
		// (get) Token: 0x06005650 RID: 22096
		int DatabaseId { get; }

		// Token: 0x1700180E RID: 6158
		// (get) Token: 0x06005651 RID: 22097
		string SchemaName { get; }

		// Token: 0x1700180F RID: 6159
		// (get) Token: 0x06005652 RID: 22098
		string TableName { get; }

		// Token: 0x17001810 RID: 6160
		// (get) Token: 0x06005653 RID: 22099
		string ColumnName { get; }
	}
}
