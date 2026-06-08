using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011A8 RID: 4520
	[Flags]
	public enum SPPermissionGroup
	{
		// Token: 0x04006A25 RID: 27173
		None = 0,
		// Token: 0x04006A26 RID: 27174
		Guest = 134283264,
		// Token: 0x04006A27 RID: 27175
		Reader = 138608641,
		// Token: 0x04006A28 RID: 27176
		Contributor = 1027801615,
		// Token: 0x04006A29 RID: 27177
		Editor = 1027803663,
		// Token: 0x04006A2A RID: 27178
		WebDesigner = 1029638927,
		// Token: 0x04006A2B RID: 27179
		Administrator = -1,
		// Token: 0x04006A2C RID: 27180
		All = -1,
		// Token: 0x04006A2D RID: 27181
		ValidPermissions = 2147446543
	}
}
