using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Permissions;
using System.Web.Services;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebService(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/UserProfileChangeService")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
public class UserProfileChangeService : GenericService
{
	public UserProfileChangeService()
	{
		PublishedLinksService.EnsureUserProfileReadPermissions();
	}

	[WebMethod]
	public UserProfileChangeDataContainer GetAllChanges()
	{
		UserProfileChangeCollection changes = new UserProfileManager().GetChanges();
		return ConvertObjectModelToWebServiceData(changes);
	}

	[WebMethod]
	public UserProfileChangeDataContainer GetChanges(string changeToken, UserProfileChangeQuery changeQuery)
	{
		if (changeQuery == null)
		{
			changeQuery = new UserProfileChangeQuery();
		}
		UserProfileChangeToken changeTokenStart = new UserProfileChangeToken(changeToken);
		changeQuery.ChangeTokenStart = changeTokenStart;
		UserProfileChangeCollection changes = new UserProfileManager().GetChanges(changeQuery);
		return ConvertObjectModelToWebServiceData(changes);
	}

	[WebMethod]
	public string GetCurrentChangeToken()
	{
		return new UserProfileManager().CurrentChangeToken.ToString();
	}

	[WebMethod]
	public UserProfileChangeDataContainer GetUserAllChanges(string userAccountName)
	{
		UserProfile userProfile = GetUserProfile(userAccountName);
		UserProfileChangeCollection changes = userProfile.GetChanges();
		return ConvertObjectModelToWebServiceData(changes);
	}

	[WebMethod]
	public UserProfileChangeDataContainer GetUserChanges(string userAccountName, string changeToken, UserProfileChangeQuery changeQuery)
	{
		if (changeQuery == null)
		{
			changeQuery = new UserProfileChangeQuery();
		}
		UserProfile userProfile = GetUserProfile(userAccountName);
		UserProfileChangeToken changeTokenStart = new UserProfileChangeToken(changeToken);
		changeQuery.ChangeTokenStart = changeTokenStart;
		UserProfileChangeCollection changes = userProfile.GetChanges(changeQuery);
		return ConvertObjectModelToWebServiceData(changes);
	}

	[WebMethod]
	public UserProfileChangeDataContainer GetChangesWithRemotePersonalSiteHostUrl(string changeToken, UserProfileChangeQuery changeQuery)
	{
		if (changeQuery == null)
		{
			changeQuery = new UserProfileChangeQuery();
		}
		UserProfileChangeToken changeTokenStart = new UserProfileChangeToken(changeToken);
		changeQuery.ChangeTokenStart = changeTokenStart;
		UserProfileChangeCollection changes = new UserProfileManager().GetChanges(changeQuery);
		return ConvertObjectModelToWebServiceData(changes, GetRemoteHostUri: true);
	}

	[WebMethod]
	public string GetUserCurrentChangeToken(string userAccountName)
	{
		return GetUserProfile(userAccountName).CurrentChangeToken.ToString();
	}

	private static UserProfileChangeDataContainer ConvertObjectModelToWebServiceData(UserProfileChangeCollection changes)
	{
		return ConvertObjectModelToWebServiceData(changes, GetRemoteHostUri: false);
	}

	private static UserProfileChangeDataContainer ConvertObjectModelToWebServiceData(UserProfileChangeCollection changes, bool GetRemoteHostUri)
	{
		try
		{
			List<UserProfileChangeData> list = new List<UserProfileChangeData>();
			Hashtable hashtable = new Hashtable();
			foreach (UserProfileChange change in changes)
			{
				try
				{
					PrivacyPolicyItem privacyPolicyItem = change.PrivacyPolicy as PrivacyPolicyItem;
					UserProfileChangeData userProfileChangeData = new UserProfileChangeData();
					userProfileChangeData.Id = change.Id;
					userProfileChangeData.EventTime = change.EventTime;
					userProfileChangeData.PolicyId = privacyPolicyItem?.Id ?? Guid.Empty;
					userProfileChangeData.ChangeType = change.ChangeType;
					userProfileChangeData.ObjectType = change.ObjectType;
					userProfileChangeData.UserAccountName = change.AccountName;
					if (string.IsNullOrEmpty(userProfileChangeData.UserAccountName) && userProfileChangeData.ObjectType != ObjectTypes.UserProfile)
					{
						userProfileChangeData.UserAccountName = (string)change.ChangedUser["AccountName"].Value;
					}
					Uri uri = null;
					if (GetRemoteHostUri && !string.IsNullOrEmpty(userProfileChangeData.UserAccountName))
					{
						if (!hashtable.Contains(userProfileChangeData.UserAccountName))
						{
							uri = change.ChangedUser.RemotePersonalSiteHostUrl;
							hashtable.Add(userProfileChangeData.UserAccountName, uri);
						}
						else
						{
							uri = (Uri)hashtable[userProfileChangeData.UserAccountName];
						}
					}
					userProfileChangeData.UserRemotePersonalSiteHostUrl = ((uri == null) ? null : uri.AbsoluteUri);
					switch (userProfileChangeData.ObjectType)
					{
					case ObjectTypes.Anniversary:
						userProfileChangeData.Value = ((UserProfileAnniversaryChange)change).Anniversary;
						break;
					case ObjectTypes.SingleValueProperty:
					{
						UserProfileSingleValueChange userProfileSingleValueChange = (UserProfileSingleValueChange)change;
						userProfileChangeData.PropertyName = userProfileSingleValueChange.ProfileProperty.Name;
						userProfileChangeData.Value = userProfileSingleValueChange.NewValue;
						break;
					}
					case ObjectTypes.MultiValueProperty:
					{
						UserProfileMultiValueChange userProfileMultiValueChange = (UserProfileMultiValueChange)change;
						userProfileChangeData.PropertyName = userProfileMultiValueChange.ProfileProperty.Name;
						userProfileChangeData.Value = userProfileMultiValueChange.ChangedValue;
						break;
					}
					case ObjectTypes.QuickLink:
					case ObjectTypes.PersonalizationSite:
						userProfileChangeData.Value = ((UserProfileLinkItemChange)change).Url;
						break;
					case ObjectTypes.Colleague:
						userProfileChangeData.Value = ((UserProfileColleagueChange)change).ColleagueAccountName;
						break;
					case ObjectTypes.DLMembership:
					case ObjectTypes.SiteMembership:
						userProfileChangeData.Value = ((UserProfileMembershipChange)change).SourceReference;
						break;
					case ObjectTypes.WebLog:
					{
						UserProfileWebLogChange userProfileWebLogChange = (UserProfileWebLogChange)change;
						userProfileChangeData.Value = userProfileWebLogChange.PermaLink + "," + userProfileWebLogChange.Title;
						break;
					}
					}
					list.Add(userProfileChangeData);
				}
				catch (UserNotFoundException)
				{
				}
				catch (Exception ex2)
				{
					ULS.SendTraceTag(959473767u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "UserProfileChangeService.ConvertObjectModelToWebServiceData() Exception enumerating one change (ID = {0}): {1}.", change.Id, ex2);
					throw;
				}
			}
			return new UserProfileChangeDataContainer(list, changes.ChangeToken, changes.HasExceededCountLimit);
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(959473768u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "UserProfileChangeService.ConvertObjectModelToWebServiceData() Exception: {0}.", ex3);
			throw;
		}
	}

	private UserProfile GetUserProfile(string userAccountName)
	{
		if (string.IsNullOrEmpty(userAccountName))
		{
			return new UserProfileManager().GetUserProfile(bCreateIfNotExist: true);
		}
		return new UserProfileManager().GetUserProfile(userAccountName);
	}
}
