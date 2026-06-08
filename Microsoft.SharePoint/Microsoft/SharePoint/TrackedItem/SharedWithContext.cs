using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Administration.CrossFarm;

namespace Microsoft.SharePoint.TrackedItem
{
	// Token: 0x02001BF2 RID: 7154
	internal class SharedWithContext
	{
		// Token: 0x170056C3 RID: 22211
		// (get) Token: 0x06011C58 RID: 72792 RVA: 0x006E0D7C File Offset: 0x006DEF7C
		// (set) Token: 0x06011C59 RID: 72793 RVA: 0x006E0D84 File Offset: 0x006DEF84
		public SharedWithEntryPointType SharedWithEntryPointType { get; set; }

		// Token: 0x170056C4 RID: 22212
		// (get) Token: 0x06011C5A RID: 72794 RVA: 0x006E0D8D File Offset: 0x006DEF8D
		// (set) Token: 0x06011C5B RID: 72795 RVA: 0x006E0D95 File Offset: 0x006DEF95
		public SPListItem SourceItem { get; set; }

		// Token: 0x170056C5 RID: 22213
		// (get) Token: 0x06011C5C RID: 72796 RVA: 0x006E0D9E File Offset: 0x006DEF9E
		// (set) Token: 0x06011C5D RID: 72797 RVA: 0x006E0DA6 File Offset: 0x006DEFA6
		internal SPTimeZone SourceItemTimeZone { get; set; }

		// Token: 0x170056C6 RID: 22214
		// (get) Token: 0x06011C5E RID: 72798 RVA: 0x006E0DAF File Offset: 0x006DEFAF
		// (set) Token: 0x06011C5F RID: 72799 RVA: 0x006E0DB7 File Offset: 0x006DEFB7
		public SPUser SharedByUser { get; set; }

		// Token: 0x170056C7 RID: 22215
		// (get) Token: 0x06011C60 RID: 72800 RVA: 0x006E0DC0 File Offset: 0x006DEFC0
		// (set) Token: 0x06011C61 RID: 72801 RVA: 0x006E0DC8 File Offset: 0x006DEFC8
		public SPUser SharingInitiator { get; set; }

		// Token: 0x170056C8 RID: 22216
		// (get) Token: 0x06011C62 RID: 72802 RVA: 0x006E0DD1 File Offset: 0x006DEFD1
		// (set) Token: 0x06011C63 RID: 72803 RVA: 0x006E0DD9 File Offset: 0x006DEFD9
		public DateTime? SharingInitiatedDateTime { get; set; }

		// Token: 0x170056C9 RID: 22217
		// (get) Token: 0x06011C64 RID: 72804 RVA: 0x006E0DE2 File Offset: 0x006DEFE2
		// (set) Token: 0x06011C65 RID: 72805 RVA: 0x006E0DEA File Offset: 0x006DEFEA
		public List<SPPrincipal> SharedToPrincipals { get; set; }

		// Token: 0x170056CA RID: 22218
		// (get) Token: 0x06011C66 RID: 72806 RVA: 0x006E0DF3 File Offset: 0x006DEFF3
		// (set) Token: 0x06011C67 RID: 72807 RVA: 0x006E0DFB File Offset: 0x006DEFFB
		public string ClickThroughId { get; set; }

		// Token: 0x170056CB RID: 22219
		// (get) Token: 0x06011C68 RID: 72808 RVA: 0x006E0E04 File Offset: 0x006DF004
		// (set) Token: 0x06011C69 RID: 72809 RVA: 0x006E0E0C File Offset: 0x006DF00C
		internal UserObjectTypeEnum SharedToUserObjectType { get; set; }

		// Token: 0x170056CC RID: 22220
		// (get) Token: 0x06011C6A RID: 72810 RVA: 0x006E0E15 File Offset: 0x006DF015
		// (set) Token: 0x06011C6B RID: 72811 RVA: 0x006E0E1D File Offset: 0x006DF01D
		internal List<string> SharedToUserObjects { get; set; }

		// Token: 0x170056CD RID: 22221
		// (get) Token: 0x06011C6C RID: 72812 RVA: 0x006E0E26 File Offset: 0x006DF026
		// (set) Token: 0x06011C6D RID: 72813 RVA: 0x006E0E2E File Offset: 0x006DF02E
		internal int SharedToPrincipalsCount { get; set; }

		// Token: 0x170056CE RID: 22222
		// (get) Token: 0x06011C6E RID: 72814 RVA: 0x006E0E37 File Offset: 0x006DF037
		// (set) Token: 0x06011C6F RID: 72815 RVA: 0x006E0E3F File Offset: 0x006DF03F
		internal List<string> SharedToUserObjectsAsLogin { get; set; }

		// Token: 0x170056CF RID: 22223
		// (get) Token: 0x06011C70 RID: 72816 RVA: 0x006E0E48 File Offset: 0x006DF048
		// (set) Token: 0x06011C71 RID: 72817 RVA: 0x006E0E50 File Offset: 0x006DF050
		internal List<string> SharedToUserObjectsAsEmail { get; set; }

		// Token: 0x170056D0 RID: 22224
		// (get) Token: 0x06011C72 RID: 72818 RVA: 0x006E0E59 File Offset: 0x006DF059
		// (set) Token: 0x06011C73 RID: 72819 RVA: 0x006E0E61 File Offset: 0x006DF061
		internal SPUser SourceItemOwner { get; set; }

		// Token: 0x170056D1 RID: 22225
		// (get) Token: 0x06011C74 RID: 72820 RVA: 0x006E0E6A File Offset: 0x006DF06A
		// (set) Token: 0x06011C75 RID: 72821 RVA: 0x006E0E72 File Offset: 0x006DF072
		internal SPWeb SourceItemParentWeb { get; set; }

		// Token: 0x170056D2 RID: 22226
		// (get) Token: 0x06011C76 RID: 72822 RVA: 0x006E0E7B File Offset: 0x006DF07B
		// (set) Token: 0x06011C77 RID: 72823 RVA: 0x006E0E83 File Offset: 0x006DF083
		internal SPSite SourceItemParentSite { get; set; }

		// Token: 0x170056D3 RID: 22227
		// (get) Token: 0x06011C78 RID: 72824 RVA: 0x006E0E8C File Offset: 0x006DF08C
		// (set) Token: 0x06011C79 RID: 72825 RVA: 0x006E0E94 File Offset: 0x006DF094
		internal DateTime? ContentMigrationDateTime { get; set; }
	}
}
