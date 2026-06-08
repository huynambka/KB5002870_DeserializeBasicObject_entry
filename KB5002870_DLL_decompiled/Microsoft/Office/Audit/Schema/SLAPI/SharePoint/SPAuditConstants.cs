using System;
using System.Collections.Generic;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Audit.Schema.SLAPI.SharePoint;

public class SPAuditConstants
{
	public const string NotAvailable = "N/A";

	public const string PolicySetting = "PolicySetting";

	public const string PolicyName = "PolicyName";

	public const string Policy = "Policy";

	public const string Enabled = "Enabled";

	public const string Disabled = "Disabled";

	public const string OperatorUserId = "OperatorUserId";

	public const string OperatorUserKey = "OperatorUserKey";

	public const string ShareToExistingGuestsOption = "ShareToExistingGuestUsers";

	public const string ShareByEmailOption = "ShareToNewGuestsUsers";

	public const string ShareByLinkOption = "ShareViaAnonymousLinks";

	public const string DomainRestrictionMode = "RestrictionMode";

	public const string AllowList = "AllowedDomains";

	public const string DenyList = "DeniedDomains";

	public const string LinkExpirationLength = "LinkExpirationLength";

	public const string BccSharingList = "List";

	public const string SiteAdmin = "SiteAdmin";

	public const string GroupString = "Group";

	public const string SharedByString = "Shared by";

	public const string InvitedAccountString = "Invited account";

	public const string AddedToGroupString = "Added to group";

	public const string PermissionsGrantedString = "Permissions granted";

	public const string SharingLevelString = "Sharing level";

	public const string TargetGroupOrUserIdString = "Target user or group id";

	public const string RemovedFromGroupString = "Removed from group";

	public const string LinkType = "Type";

	public const string LinkEditPermission = "Edit";

	public const string LinkViewPermission = "View";

	public const string SharingExpirationDate = "ExpirationDate";

	public const string AffectedODB = "AffectedODB";

	public const string WorkItemId = "WorkItemId";

	public const string UserCount = "UserCount";

	public const string PropertyCount = "PropertyCount";

	public const string Reason = "Reason";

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
