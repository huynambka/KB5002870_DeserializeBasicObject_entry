using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint
{
	// Token: 0x02000295 RID: 661
	public class SPAuditConstants
	{
		// Token: 0x04001623 RID: 5667
		public const string NotAvailable = "N/A";

		// Token: 0x04001624 RID: 5668
		public const string PolicySetting = "PolicySetting";

		// Token: 0x04001625 RID: 5669
		public const string PolicyName = "PolicyName";

		// Token: 0x04001626 RID: 5670
		public const string Policy = "Policy";

		// Token: 0x04001627 RID: 5671
		public const string Enabled = "Enabled";

		// Token: 0x04001628 RID: 5672
		public const string Disabled = "Disabled";

		// Token: 0x04001629 RID: 5673
		public const string OperatorUserId = "OperatorUserId";

		// Token: 0x0400162A RID: 5674
		public const string OperatorUserKey = "OperatorUserKey";

		// Token: 0x0400162B RID: 5675
		public const string ShareToExistingGuestsOption = "ShareToExistingGuestUsers";

		// Token: 0x0400162C RID: 5676
		public const string ShareByEmailOption = "ShareToNewGuestsUsers";

		// Token: 0x0400162D RID: 5677
		public const string ShareByLinkOption = "ShareViaAnonymousLinks";

		// Token: 0x0400162E RID: 5678
		public const string DomainRestrictionMode = "RestrictionMode";

		// Token: 0x0400162F RID: 5679
		public const string AllowList = "AllowedDomains";

		// Token: 0x04001630 RID: 5680
		public const string DenyList = "DeniedDomains";

		// Token: 0x04001631 RID: 5681
		public const string LinkExpirationLength = "LinkExpirationLength";

		// Token: 0x04001632 RID: 5682
		public const string BccSharingList = "List";

		// Token: 0x04001633 RID: 5683
		public const string SiteAdmin = "SiteAdmin";

		// Token: 0x04001634 RID: 5684
		public const string GroupString = "Group";

		// Token: 0x04001635 RID: 5685
		public const string SharedByString = "Shared by";

		// Token: 0x04001636 RID: 5686
		public const string InvitedAccountString = "Invited account";

		// Token: 0x04001637 RID: 5687
		public const string AddedToGroupString = "Added to group";

		// Token: 0x04001638 RID: 5688
		public const string PermissionsGrantedString = "Permissions granted";

		// Token: 0x04001639 RID: 5689
		public const string SharingLevelString = "Sharing level";

		// Token: 0x0400163A RID: 5690
		public const string TargetGroupOrUserIdString = "Target user or group id";

		// Token: 0x0400163B RID: 5691
		public const string RemovedFromGroupString = "Removed from group";

		// Token: 0x0400163C RID: 5692
		public const string LinkType = "Type";

		// Token: 0x0400163D RID: 5693
		public const string LinkEditPermission = "Edit";

		// Token: 0x0400163E RID: 5694
		public const string LinkViewPermission = "View";

		// Token: 0x0400163F RID: 5695
		public const string SharingExpirationDate = "ExpirationDate";

		// Token: 0x04001640 RID: 5696
		public const string AffectedODB = "AffectedODB";

		// Token: 0x04001641 RID: 5697
		public const string WorkItemId = "WorkItemId";

		// Token: 0x04001642 RID: 5698
		public const string UserCount = "UserCount";

		// Token: 0x04001643 RID: 5699
		public const string PropertyCount = "PropertyCount";

		// Token: 0x04001644 RID: 5700
		public const string Reason = "Reason";

		// Token: 0x04001645 RID: 5701
		internal static readonly Dictionary<SPAuditSuppressionFlags, HashSet<string>> SuppressionDictionary = new Dictionary<SPAuditSuppressionFlags, HashSet<string>>
		{
			{
				SPAuditSuppressionFlags.SkipSharingPolicyAudit,
				new HashSet<string>(StringComparer.OrdinalIgnoreCase) { SharePointAuditOperation.SharingPolicyChanged.FastToString() }
			},
			{
				SPAuditSuppressionFlags.SkipSharingEventsAudit,
				new HashSet<string>(StringComparer.OrdinalIgnoreCase)
				{
					SharePointAuditOperation.SharingInvitationAccepted.FastToString(),
					SharePointAuditOperation.SharingInvitationCreated.FastToString(),
					SharePointAuditOperation.SharingInvitationRevoked.FastToString(),
					SharePointAuditOperation.SharingInvitationUpdated.FastToString(),
					SharePointAuditOperation.SharingSet.FastToString(),
					SharePointAuditOperation.SharingRevoked.FastToString(),
					SharePointAuditOperation.AddedToGroup.FastToString(),
					SharePointAuditOperation.RemovedFromGroup.FastToString()
				}
			},
			{
				SPAuditSuppressionFlags.SkipFileAccessedAudit,
				new HashSet<string>(StringComparer.OrdinalIgnoreCase) { SharePointAuditOperation.FileAccessed.FastToString() }
			}
		};
	}
}
