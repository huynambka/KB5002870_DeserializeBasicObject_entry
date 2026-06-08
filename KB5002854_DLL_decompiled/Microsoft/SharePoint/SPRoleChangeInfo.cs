using System;

namespace Microsoft.SharePoint;

internal class SPRoleChangeInfo
{
	internal SPChangeCollection.SPRoleChangeType RoleChangeType { get; set; }

	internal int? PrincipalId { get; set; }

	internal int? RoleId { get; set; }

	internal static SPRoleChangeInfo GetRoleChangeInfo(SPChange change)
	{
		if (((change.ChangeType != SPChangeType.AssignmentAdd && change.ChangeType != SPChangeType.AssignmentDelete) || (!(change is SPChangeItem) && !(change is SPChangeList))) && ((change.ChangeType != SPChangeType.AssignmentAdd && change.ChangeType != SPChangeType.AssignmentDelete && change.ChangeType != SPChangeType.RoleAdd && change.ChangeType != SPChangeType.RoleDelete && change.ChangeType != SPChangeType.RoleUpdate) || !(change is SPChangeWeb)))
		{
			throw new NotSupportedException();
		}
		SPRoleChangeInfo sPRoleChangeInfo = new SPRoleChangeInfo();
		sPRoleChangeInfo.PrincipalId = change.InternalInt0;
		if (change.InternalInt1.HasValue)
		{
			if (change.InternalInt1.Value < 1073741824)
			{
				sPRoleChangeInfo.RoleChangeType = (SPChangeCollection.SPRoleChangeType)change.InternalInt1.Value;
			}
			else
			{
				sPRoleChangeInfo.RoleId = change.InternalInt1.Value;
			}
		}
		return sPRoleChangeInfo;
	}
}
