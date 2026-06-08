using System;
using System.Xml;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.SharePoint;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal abstract class UserProfileWebServiceRedirectionBase : WebServiceRedirectionBase
{
	private XmlNamespaceManager _manager;

	protected override XmlNamespaceManager InputDOMNamespaceManager
	{
		get
		{
			if (_manager == null)
			{
				_manager = WebServiceHelper.CreateNamespaceManager("tns", "http://microsoft.com/webservices/SharePointPortalServer/UserProfileService");
			}
			return _manager;
		}
	}

	internal static bool ValidateRequestType(Uri destination)
	{
		return destination.AbsolutePath.IndexOf("_vti_bin/UserProfileService.asmx", StringComparison.OrdinalIgnoreCase) >= 0;
	}

	protected static UserProfile GetUserProfile(string accountName)
	{
		SPSite val = SiteAndWebCache.Fetch().EnsureRequestSite();
		SPServiceContext context = SPServiceContext.GetContext(val);
		UserProfileManager userProfileManager = new UserProfileManager(context);
		if (userProfileManager.UserExists(accountName))
		{
			return userProfileManager.GetUserProfile(accountName);
		}
		return null;
	}

	protected static XmlDocument GetUserProfileByNameInternal(string userName)
	{
		UserProfile userProfile = GetUserProfile(userName);
		PropertyData[] data = LoadProfileData(userProfile);
		return WebServiceRedirectionBase.SerializeData(data);
	}

	protected static PropertyData[] LoadProfileData(UserProfile userProfile)
	{
		bool bCanGetPrivacy = userProfile.IsSelf || userProfile.ProfileManager.IsProfileAdmin;
		return ProfileServiceHelper.LoadPropertiesDataForProfile(userProfile.Properties, bCanGetPrivacy, userProfile);
	}
}
