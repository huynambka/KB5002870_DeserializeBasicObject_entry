using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint.Sharing
{
	// Token: 0x02001E15 RID: 7701
	[ClientCallableType(ServerTypeId = "303C5101-90D6-4CD0-A49B-CE0F71A45D69")]
	public enum Role
	{
		// Token: 0x0400C6F1 RID: 50929
		None,
		// Token: 0x0400C6F2 RID: 50930
		View,
		// Token: 0x0400C6F3 RID: 50931
		Edit,
		// Token: 0x0400C6F4 RID: 50932
		Owner,
		// Token: 0x0400C6F5 RID: 50933
		LimitedView,
		// Token: 0x0400C6F6 RID: 50934
		LimitedEdit,
		// Token: 0x0400C6F7 RID: 50935
		Review,
		// Token: 0x0400C6F8 RID: 50936
		RestrictedView
	}
}
