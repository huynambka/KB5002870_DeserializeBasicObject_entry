using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.SharePoint.Portal.WebControls;

internal sealed class DiscussionHelper
{
	internal static long GetDBMemberGroupIDFromNormalizedID(long id)
	{
		return checked(id + long.MinValue - 1);
	}

	internal static long GetNormalizedIDFromDBMemberGroupID(long id)
	{
		return checked(id - long.MinValue + 1);
	}

	internal static MemberGroup GetMemberGroup(long NormalizedID)
	{
		UserProfileManager userProfileManager = new UserProfileManager();
		MemberGroupManager memberGroups = userProfileManager.GetMemberGroups();
		long dBMemberGroupIDFromNormalizedID = GetDBMemberGroupIDFromNormalizedID(NormalizedID);
		return memberGroups[dBMemberGroupIDFromNormalizedID];
	}
}
