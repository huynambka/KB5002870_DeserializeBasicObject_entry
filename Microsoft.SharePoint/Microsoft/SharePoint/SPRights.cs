using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020011A6 RID: 4518
	[Obsolete("Use SPBasePermissions instead")]
	[Flags]
	public enum SPRights
	{
		// Token: 0x040069FD RID: 27133
		EmptyMask = 0,
		// Token: 0x040069FE RID: 27134
		ViewListItems = 1,
		// Token: 0x040069FF RID: 27135
		AddListItems = 2,
		// Token: 0x04006A00 RID: 27136
		EditListItems = 4,
		// Token: 0x04006A01 RID: 27137
		DeleteListItems = 8,
		// Token: 0x04006A02 RID: 27138
		CancelCheckout = 256,
		// Token: 0x04006A03 RID: 27139
		ManagePersonalViews = 512,
		// Token: 0x04006A04 RID: 27140
		ManageListPermissions = 1024,
		// Token: 0x04006A05 RID: 27141
		ManageLists = 2048,
		// Token: 0x04006A06 RID: 27142
		AnonymousSearchAccessList = 8192,
		// Token: 0x04006A07 RID: 27143
		AnonymousSearchAccessWebLists = 16384,
		// Token: 0x04006A08 RID: 27144
		OpenWeb = 65536,
		// Token: 0x04006A09 RID: 27145
		ViewPages = 131072,
		// Token: 0x04006A0A RID: 27146
		AddAndCustomizePages = 262144,
		// Token: 0x04006A0B RID: 27147
		ApplyThemeAndBorder = 524288,
		// Token: 0x04006A0C RID: 27148
		ApplyStyleSheets = 1048576,
		// Token: 0x04006A0D RID: 27149
		ViewUsageData = 2097152,
		// Token: 0x04006A0E RID: 27150
		CreateSSCSite = 4194304,
		// Token: 0x04006A0F RID: 27151
		ManageSubwebs = 8388608,
		// Token: 0x04006A10 RID: 27152
		CreatePersonalGroups = 16777216,
		// Token: 0x04006A11 RID: 27153
		ManageRoles = 33554432,
		// Token: 0x04006A12 RID: 27154
		BrowseDirectories = 67108864,
		// Token: 0x04006A13 RID: 27155
		BrowseUserInfo = 134217728,
		// Token: 0x04006A14 RID: 27156
		AddDelPrivateWebParts = 268435456,
		// Token: 0x04006A15 RID: 27157
		UpdatePersonalWebParts = 536870912,
		// Token: 0x04006A16 RID: 27158
		ManageWeb = 1073741824,
		// Token: 0x04006A17 RID: 27159
		FullMask = -1
	}
}
