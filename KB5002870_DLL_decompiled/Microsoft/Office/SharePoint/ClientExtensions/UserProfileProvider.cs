using System;
using Microsoft.BusinessData.Runtime;
using Microsoft.Office.Server.UserProfiles;

namespace Microsoft.Office.SharePoint.ClientExtensions;

public class UserProfileProvider : IProfileProvider
{
	private UserProfile profile;

	public UserProfileProvider()
	{
		ProfileLoader profileLoader = ProfileLoader.GetProfileLoader();
		profile = profileLoader.GetUserProfile();
	}

	public object GetProfileValue(string propertyName)
	{
		if (string.IsNullOrEmpty(propertyName))
		{
			throw new ArgumentNullException("propertyName");
		}
		return profile[propertyName].Value;
	}
}
