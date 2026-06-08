using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x0200169D RID: 5789
	[SubsetCallableType]
	[ClientCallableType(Name = "AlertType", ServerTypeId = "{f85cc567-3843-4630-abe8-e49f46365b7f}")]
	public enum SPAlertType
	{
		// Token: 0x040093ED RID: 37869
		List,
		// Token: 0x040093EE RID: 37870
		Item,
		// Token: 0x040093EF RID: 37871
		Custom
	}
}
