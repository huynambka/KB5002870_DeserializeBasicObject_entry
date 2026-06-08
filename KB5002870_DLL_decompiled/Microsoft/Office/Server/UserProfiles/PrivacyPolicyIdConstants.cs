using System;
using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PrivacyPolicyIdConstants
{
	public static readonly Guid AskMeAboutUpdateOnMySite;

	public static readonly Guid AutoPopulateColleaguesFromOrgs;

	public static readonly Guid BirthdayCelebrationOnMySite;

	public static readonly Guid BlogPostNotification;

	public static readonly Guid DiscussionPostNotification;

	public static readonly Guid FollowContentOnMySite;

	public static readonly Guid FollowPersonOnMySite;

	public static readonly Guid FollowTagOnMySite;

	public static readonly Guid JobTitleChangeOnMySite;

	public static readonly Guid MembershipsFromDistributionLists;

	public static readonly Guid MembershipsFromSharePointSites;

	public static readonly Guid MyColleaguesOnMySite;

	public static readonly Guid MyColleaguesRecommendations;

	public static readonly Guid MyLinksOnMySite;

	public static readonly Guid MyPersonalizationLinksOnMySite;

	public static readonly Guid NoteBoardPostOnMySite;

	public static readonly Guid RatingItemOnMySite;

	public static readonly Guid TagItemOnMySite;

	public static readonly Guid WorkplaceAnniversaryOnMySite;
}
