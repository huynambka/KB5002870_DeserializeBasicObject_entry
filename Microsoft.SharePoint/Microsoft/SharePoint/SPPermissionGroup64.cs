using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011A7 RID: 4519
	[Flags]
	public enum SPPermissionGroup64 : ulong
	{
		// Token: 0x04006A19 RID: 27161
		None = 0UL,
		// Token: 0x04006A1A RID: 27162
		Guest = 206292717568UL,
		// Token: 0x04006A1B RID: 27163
		RestrictedReader = 281681269559297UL,
		// Token: 0x04006A1C RID: 27164
		Reader = 756052856929UL,
		// Token: 0x04006A1D RID: 27165
		Contributor = 1856436900591UL,
		// Token: 0x04006A1E RID: 27166
		Reviewer = 756052873313UL,
		// Token: 0x04006A1F RID: 27167
		Editor = 1856436902639UL,
		// Token: 0x04006A20 RID: 27168
		WebDesigner = 1856438737919UL,
		// Token: 0x04006A21 RID: 27169
		Administrator = 9223372036854775807UL,
		// Token: 0x04006A22 RID: 27170
		All = 9223372036854775807UL,
		// Token: 0x04006A23 RID: 27171
		ValidPermissions = 4611688084306607103UL
	}
}
