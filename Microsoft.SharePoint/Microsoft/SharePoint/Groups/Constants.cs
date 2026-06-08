using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Groups
{
	// Token: 0x02001AD1 RID: 6865
	internal static class Constants
	{
		// Token: 0x0400B529 RID: 46377
		internal const char ClaimTupleSeparator = '_';

		// Token: 0x0400B52A RID: 46378
		internal const string DescriptionKey = "Description";

		// Token: 0x0400B52B RID: 46379
		internal const string GroupIdPropertyName = "GroupId";

		// Token: 0x0400B52C RID: 46380
		internal const string HasAccessToClaimValue = "h";

		// Token: 0x0400B52D RID: 46381
		internal const int LinkRetrievalCount = 1000;

		// Token: 0x0400B52E RID: 46382
		internal const string OwnershipClaimValue = "o";

		// Token: 0x0400B52F RID: 46383
		internal static Dictionary<UserToGroupLinkType, string> LinkTypeToFederatedDirectoryLinkTypeMap = new Dictionary<UserToGroupLinkType, string>
		{
			{
				UserToGroupLinkType.Member,
				"Membership"
			},
			{
				UserToGroupLinkType.Owner,
				"Ownership"
			},
			{
				UserToGroupLinkType.HasAccessTo,
				"HasAccessTo"
			}
		};

		// Token: 0x0400B530 RID: 46384
		internal static Dictionary<UserToGroupLinkType, string> LinkTypeToClaimValueMap = new Dictionary<UserToGroupLinkType, string>
		{
			{
				UserToGroupLinkType.Owner,
				"o"
			},
			{
				UserToGroupLinkType.HasAccessTo,
				"h"
			}
		};

		// Token: 0x0400B531 RID: 46385
		internal static Dictionary<string, UserToGroupLinkType> ClaimValueToLinkTypeMap = new Dictionary<string, UserToGroupLinkType>(StringComparer.OrdinalIgnoreCase)
		{
			{
				"o",
				UserToGroupLinkType.Owner
			},
			{
				"h",
				UserToGroupLinkType.HasAccessTo
			}
		};

		// Token: 0x02001AD2 RID: 6866
		internal static class CreationOptions
		{
			// Token: 0x0400B532 RID: 46386
			public const string PLC = "PLC";

			// Token: 0x0400B533 RID: 46387
			public const string ReadOnlyMembers = "SharePointReadOnlyMembers";

			// Token: 0x0400B534 RID: 46388
			public const string AllowFileSharingForGuestUsers = "AllowFileSharingForGuestUsers";

			// Token: 0x0400B535 RID: 46389
			public const string SitePagePublishingSite = "SitePagePublishingSite";

			// Token: 0x0400B536 RID: 46390
			public const string Groupify = "Groupify";

			// Token: 0x0400B537 RID: 46391
			public const string PreferredSiteAliasPrefix = "SiteAlias:";

			// Token: 0x0400B538 RID: 46392
			public const string SharePointKeepOldHomepage = "SharePointKeepOldHomepage";
		}

		// Token: 0x02001AD3 RID: 6867
		internal static class ReliabilityMonitors
		{
			// Token: 0x0400B539 RID: 46393
			internal const string JustInTimeAugmentation = "JustInTimeAugmentation";

			// Token: 0x0400B53A RID: 46394
			internal const string Prefetch = "Prefetch";

			// Token: 0x0400B53B RID: 46395
			internal const string Resolve = "Resolve";

			// Token: 0x0400B53C RID: 46396
			internal const string Search = "Search";

			// Token: 0x0400B53D RID: 46397
			internal const string TryCheckUserLinks = "TryCheckUserLinks";

			// Token: 0x0400B53E RID: 46398
			internal const string TryFindGroups = "TryFindUnifiedGroups";

			// Token: 0x0400B53F RID: 46399
			internal const string TryFindUsers = "TryFindUsers";

			// Token: 0x0400B540 RID: 46400
			internal const string TryGetGroup = "TryGetUnifiedGroup";

			// Token: 0x0400B541 RID: 46401
			internal const string TryGetUser = "TryGetUser";
		}
	}
}
