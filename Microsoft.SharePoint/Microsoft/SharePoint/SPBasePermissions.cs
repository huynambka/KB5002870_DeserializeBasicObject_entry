using System;
using Microsoft.SharePoint.Client;

namespace Microsoft.SharePoint
{
	// Token: 0x020011A4 RID: 4516
	[SubsetCallableTreatAsExternalType]
	[Flags]
	public enum SPBasePermissions : ulong
	{
		// Token: 0x040069D1 RID: 27089
		EmptyMask = 0UL,
		// Token: 0x040069D2 RID: 27090
		ViewListItems = 1UL,
		// Token: 0x040069D3 RID: 27091
		AddListItems = 2UL,
		// Token: 0x040069D4 RID: 27092
		EditListItems = 4UL,
		// Token: 0x040069D5 RID: 27093
		DeleteListItems = 8UL,
		// Token: 0x040069D6 RID: 27094
		ApproveItems = 16UL,
		// Token: 0x040069D7 RID: 27095
		OpenItems = 32UL,
		// Token: 0x040069D8 RID: 27096
		ViewVersions = 64UL,
		// Token: 0x040069D9 RID: 27097
		DeleteVersions = 128UL,
		// Token: 0x040069DA RID: 27098
		CancelCheckout = 256UL,
		// Token: 0x040069DB RID: 27099
		ManagePersonalViews = 512UL,
		// Token: 0x040069DC RID: 27100
		ManageLists = 2048UL,
		// Token: 0x040069DD RID: 27101
		ViewFormPages = 4096UL,
		// Token: 0x040069DE RID: 27102
		AnonymousSearchAccessList = 8192UL,
		// Token: 0x040069DF RID: 27103
		ReviewListItems = 16384UL,
		// Token: 0x040069E0 RID: 27104
		Open = 65536UL,
		// Token: 0x040069E1 RID: 27105
		ViewPages = 131072UL,
		// Token: 0x040069E2 RID: 27106
		AddAndCustomizePages = 262144UL,
		// Token: 0x040069E3 RID: 27107
		ApplyThemeAndBorder = 524288UL,
		// Token: 0x040069E4 RID: 27108
		ApplyStyleSheets = 1048576UL,
		// Token: 0x040069E5 RID: 27109
		ViewUsageData = 2097152UL,
		// Token: 0x040069E6 RID: 27110
		CreateSSCSite = 4194304UL,
		// Token: 0x040069E7 RID: 27111
		ManageSubwebs = 8388608UL,
		// Token: 0x040069E8 RID: 27112
		CreateGroups = 16777216UL,
		// Token: 0x040069E9 RID: 27113
		ManagePermissions = 33554432UL,
		// Token: 0x040069EA RID: 27114
		BrowseDirectories = 67108864UL,
		// Token: 0x040069EB RID: 27115
		BrowseUserInfo = 134217728UL,
		// Token: 0x040069EC RID: 27116
		AddDelPrivateWebParts = 268435456UL,
		// Token: 0x040069ED RID: 27117
		UpdatePersonalWebParts = 536870912UL,
		// Token: 0x040069EE RID: 27118
		ManageWeb = 1073741824UL,
		// Token: 0x040069EF RID: 27119
		AnonymousSearchAccessWebLists = 2147483648UL,
		// Token: 0x040069F0 RID: 27120
		UseClientIntegration = 68719476736UL,
		// Token: 0x040069F1 RID: 27121
		UseRemoteAPIs = 137438953472UL,
		// Token: 0x040069F2 RID: 27122
		ManageAlerts = 274877906944UL,
		// Token: 0x040069F3 RID: 27123
		CreateAlerts = 549755813888UL,
		// Token: 0x040069F4 RID: 27124
		EditMyUserInfo = 1099511627776UL,
		// Token: 0x040069F5 RID: 27125
		ViewItemsRequiresOpen = 281474976710656UL,
		// Token: 0x040069F6 RID: 27126
		EnumeratePermissions = 4611686018427387904UL,
		// Token: 0x040069F7 RID: 27127
		FullMask = 9223372036854775807UL
	}
}
