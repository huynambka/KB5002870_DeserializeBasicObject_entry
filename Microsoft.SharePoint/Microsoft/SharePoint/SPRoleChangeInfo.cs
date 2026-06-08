using System;

namespace Microsoft.SharePoint
{
	// Token: 0x020012DE RID: 4830
	internal class SPRoleChangeInfo
	{
		// Token: 0x1700392A RID: 14634
		// (get) Token: 0x0600BE84 RID: 48772 RVA: 0x004D12AA File Offset: 0x004CF4AA
		// (set) Token: 0x0600BE85 RID: 48773 RVA: 0x004D12B2 File Offset: 0x004CF4B2
		internal SPChangeCollection.SPRoleChangeType RoleChangeType { get; set; }

		// Token: 0x1700392B RID: 14635
		// (get) Token: 0x0600BE86 RID: 48774 RVA: 0x004D12BB File Offset: 0x004CF4BB
		// (set) Token: 0x0600BE87 RID: 48775 RVA: 0x004D12C3 File Offset: 0x004CF4C3
		internal int? PrincipalId { get; set; }

		// Token: 0x1700392C RID: 14636
		// (get) Token: 0x0600BE88 RID: 48776 RVA: 0x004D12CC File Offset: 0x004CF4CC
		// (set) Token: 0x0600BE89 RID: 48777 RVA: 0x004D12D4 File Offset: 0x004CF4D4
		internal int? RoleId { get; set; }

		// Token: 0x0600BE8A RID: 48778 RVA: 0x004D12E0 File Offset: 0x004CF4E0
		internal static SPRoleChangeInfo GetRoleChangeInfo(SPChange change)
		{
			if (((change.ChangeType != SPChangeType.AssignmentAdd && change.ChangeType != SPChangeType.AssignmentDelete) || (!(change is SPChangeItem) && !(change is SPChangeList))) && ((change.ChangeType != SPChangeType.AssignmentAdd && change.ChangeType != SPChangeType.AssignmentDelete && change.ChangeType != SPChangeType.RoleAdd && change.ChangeType != SPChangeType.RoleDelete && change.ChangeType != SPChangeType.RoleUpdate) || !(change is SPChangeWeb)))
			{
				throw new NotSupportedException();
			}
			SPRoleChangeInfo sproleChangeInfo = new SPRoleChangeInfo();
			sproleChangeInfo.PrincipalId = change.InternalInt0;
			if (change.InternalInt1 != null)
			{
				if (change.InternalInt1.Value < 1073741824)
				{
					sproleChangeInfo.RoleChangeType = (SPChangeCollection.SPRoleChangeType)change.InternalInt1.Value;
				}
				else
				{
					sproleChangeInfo.RoleId = new int?(change.InternalInt1.Value);
				}
			}
			return sproleChangeInfo;
		}
	}
}
