using System.Web.UI;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.SharePoint.Portal.WebControls;

internal class PersonalSpaceGlobal2
{
	internal static UserProfile GetUserProfileNotPersonalPage(Page objPage)
	{
		ProfilePropertyLoader profilePropertyLoader = ProfilePropertyLoader.FindLoader(objPage);
		if (profilePropertyLoader != null && !profilePropertyLoader.IsError)
		{
			return profilePropertyLoader.ProfileLoaded;
		}
		return ProfileLoader.GetProfileLoader().GetUserProfile();
	}
}
