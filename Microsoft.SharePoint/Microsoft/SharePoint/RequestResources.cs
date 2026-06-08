using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011C4 RID: 4548
	[Flags]
	public enum RequestResources
	{
		// Token: 0x04006AE9 RID: 27369
		None = 0,
		// Token: 0x04006AEA RID: 27370
		UserInfoList = 1,
		// Token: 0x04006AEB RID: 27371
		WebProperties = 2,
		// Token: 0x04006AEC RID: 27372
		Features = 4,
		// Token: 0x04006AED RID: 27373
		NavigationStructure = 8,
		// Token: 0x04006AEE RID: 27374
		RelatedFields = 16,
		// Token: 0x04006AEF RID: 27375
		List = 32
	}
}
