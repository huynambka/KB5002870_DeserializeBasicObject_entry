using System;
using System.Collections.Generic;

namespace Microsoft.SharePoint.Groups;

internal static class Constants
{
	internal static class CreationOptions
	{
		public const string PLC = "PLC";

		public const string ReadOnlyMembers = "SharePointReadOnlyMembers";

		public const string AllowFileSharingForGuestUsers = "AllowFileSharingForGuestUsers";

		public const string SitePagePublishingSite = "SitePagePublishingSite";

		public const string Groupify = "Groupify";

		public const string PreferredSiteAliasPrefix = "SiteAlias:";

		public const string SharePointKeepOldHomepage = "SharePointKeepOldHomepage";
	}

	internal static class ReliabilityMonitors
	{
		internal const string JustInTimeAugmentation = "JustInTimeAugmentation";

		internal const string Prefetch = "Prefetch";

		internal const string Resolve = "Resolve";

		internal const string Search = "Search";

		internal const string TryCheckUserLinks = "TryCheckUserLinks";

		internal const string TryFindGroups = "TryFindUnifiedGroups";

		internal const string TryFindUsers = "TryFindUsers";

		internal const string TryGetGroup = "TryGetUnifiedGroup";

		internal const string TryGetUser = "TryGetUser";
	}

	internal const char ClaimTupleSeparator = '_';

	internal const string DescriptionKey = "Description";

	internal const string GroupIdPropertyName = "GroupId";

	internal const string HasAccessToClaimValue = "h";

	internal const int LinkRetrievalCount = 1000;

	internal const string OwnershipClaimValue = "o";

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
}
