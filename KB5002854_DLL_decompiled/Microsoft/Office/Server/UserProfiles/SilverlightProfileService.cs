using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Script.Services;
using System.Web.Services;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.Office.Server.UserProfiles;

[ScriptService]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebService(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/SilverlightProfileService", Description = "Silverlight Profile Service")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
internal class SilverlightProfileService : GenericService
{
	public enum SLProfileDataOption
	{
		None,
		RetrieveRelatedUsers
	}

	private OrganizationProfileManager m_orgManager;

	private UserProfileManager m_userManager;

	public SilverlightProfileService()
	{
		m_orgManager = new OrganizationProfileManager(SPServiceContext.Current);
		m_userManager = new UserProfileManager(SPServiceContext.Current);
	}

	[Obsolete("This method is no longer supported.")]
	[WebMethod]
	public SLProfileData[] GetOrganizationSLProfileData(string[] RecordIDs)
	{
		ArrayList arrayList = new ArrayList();
		foreach (string text in RecordIDs)
		{
			long num = Convert.ToInt64(text, CultureInfo.InvariantCulture.NumberFormat);
			if (num == -1)
			{
				continue;
			}
			OrganizationProfile organizationProfile = m_orgManager.GetOrganizationProfile(num);
			SLProfileData sLProfileData = new SLProfileData();
			sLProfileData.ProfileId = text;
			sLProfileData.Type = (int)organizationProfile.ProfileType;
			sLProfileData.AddProperty("DisplayName", organizationProfile, "PreferredName");
			if (organizationProfile.PublicUrl != null)
			{
				sLProfileData.AddProperty("DisplayName_Url", organizationProfile.PublicUrl.AbsoluteUri.ToString());
			}
			sLProfileData.AddProperty("MemberCount", organizationProfile.MembersCount + " " + StringResourceManager.GetString((LocStringId)7805));
			if (organizationProfile["SPS-AboutUs"] != null)
			{
				sLProfileData.AddProperty("AboutUs", SPHttpUtility.ConvertSimpleHtmlToText((string)organizationProfile["SPS-AboutUs"].Value, -1));
			}
			sLProfileData.AddProperty("PictureUrl", organizationProfile, "SPS-LogoURL");
			string text2 = string.Empty;
			string[] usersAccountName = organizationProfile.GetUsersAccountName(OrganizationMembershipType.Leader);
			if (usersAccountName.GetLength(0) > 0)
			{
				string[] array = usersAccountName;
				foreach (string text3 in array)
				{
					text2 = text2 + text3 + ";";
				}
				sLProfileData.AddProperty("Leaders", text2);
			}
			ProfileBase parent = organizationProfile.Parent;
			if (parent != null)
			{
				if (parent.ProfileType == ProfileType.Organization)
				{
					sLProfileData.Parent = parent.RecordId.ToString(CultureInfo.InvariantCulture);
					sLProfileData.ParentType = (int)parent.ProfileType;
				}
				else if (parent.ProfileType == ProfileType.User)
				{
					sLProfileData.Parent = (string)(parent as UserProfile)["AccountName"].Value;
					sLProfileData.ParentType = (int)parent.ProfileType;
				}
			}
			List<string> list = new List<string>();
			sLProfileData.Ancestors = list.ToArray();
			OrganizationProfile[] siblings = organizationProfile.GetSiblings();
			List<string> list2 = new List<string>();
			OrganizationProfile[] array2 = siblings;
			foreach (OrganizationProfile organizationProfile2 in array2)
			{
				list2.Add(organizationProfile2.RecordId.ToString(CultureInfo.InvariantCulture));
			}
			sLProfileData.Siblings = list2.ToArray();
			OrganizationProfile[] children = organizationProfile.GetChildren();
			List<string> list3 = new List<string>();
			OrganizationProfile[] array3 = children;
			foreach (OrganizationProfile organizationProfile3 in array3)
			{
				list3.Add(organizationProfile3.RecordId.ToString(CultureInfo.InvariantCulture));
			}
			sLProfileData.Children = list3.ToArray();
			arrayList.Add(sLProfileData);
		}
		return (SLProfileData[])arrayList.ToArray(typeof(SLProfileData));
	}

	private Dictionary<long, UserProfile> GetAllRelatedUsers(List<UserProfile> users, SLProfileDataOption DataOptions)
	{
		Dictionary<long, UserProfile> dictionary = new Dictionary<long, UserProfile>();
		if ((DataOptions & SLProfileDataOption.RetrieveRelatedUsers) != SLProfileDataOption.None)
		{
			HashSet<long> hashSet = new HashSet<long>();
			foreach (UserProfile user in users)
			{
				List<long> list = new List<long>();
				list.AddRange(user.GetManagerRecordIDsFromCache());
				list.AddRange(user.GetPeerRecordIDsFromCache());
				list.AddRange(user.GetDirectReportRecordIDsFromCache());
				hashSet.UnionWith(list);
			}
			foreach (UserProfile user2 in users)
			{
				dictionary[user2.RecordId] = user2;
				hashSet.Remove(user2.RecordId);
			}
			if (hashSet.Count > 0)
			{
				long lFailedCount = 0L;
				List<UserProfile> bulkUserProfiles = UserProfileCache.GetBulkUserProfiles(m_userManager, new List<long>(hashSet), includeNullsForUnresolvableUsers: false, ref lFailedCount);
				if (bulkUserProfiles != null)
				{
					foreach (UserProfile item in bulkUserProfiles)
					{
						dictionary[item.RecordId] = item;
					}
				}
			}
		}
		return dictionary;
	}

	[ScriptMethod]
	[WebMethod]
	public SLProfileData[] GetUserSLProfileData(string[] AccountNames)
	{
		return GetUserSLProfileData2(AccountNames, SLProfileDataOption.RetrieveRelatedUsers);
	}

	[ScriptMethod]
	[WebMethod]
	public SLProfileData[] GetUserSLProfileData2(string[] AccountNames, SLProfileDataOption DataOptions)
	{
		long lFailedCount = 0L;
		List<UserProfile> list = UserProfileCache.GetBulkUserProfilesByAccount(m_userManager, new List<string>(AccountNames), includeNullsForUnresolvableUsers: false, ref lFailedCount);
		if (list == null)
		{
			list = new List<UserProfile>();
		}
		Dictionary<long, UserProfile> allRelatedUsers = GetAllRelatedUsers(list, DataOptions);
		ArrayList arrayList = new ArrayList();
		foreach (UserProfile item in list)
		{
			SLProfileData sLProfileData = new SLProfileData();
			sLProfileData.ProfileId = (string)item["AccountName"].Value;
			sLProfileData.Type = (int)item.ProfileType;
			sLProfileData.AddProperty("DisplayName", item, "PreferredName");
			if (item.PublicUrl != null)
			{
				sLProfileData.AddProperty("DisplayName_Url", item.PublicUrl.AbsoluteUri.ToString());
			}
			sLProfileData.AddProperty("AccountName", item, "AccountName");
			sLProfileData.AddProperty("Title", item, "Title");
			if (item["AboutMe"] != null)
			{
				sLProfileData.AddProperty("AboutMe", SPHttpUtility.ConvertSimpleHtmlToText((string)item["AboutMe"].Value, -1));
			}
			if (item["Department"] != null)
			{
				sLProfileData.AddProperty("Department", item, "Department");
			}
			string text = (string)item.GetProfileValueCollection("PictureURL").Value;
			if (!string.IsNullOrEmpty(text))
			{
				text = ServerApplication.GetCanonicalUrl(text);
				text = ServerApplication.GetMappedUrl(text);
				sLProfileData.AddProperty("PictureUrl", text);
			}
			if ((DataOptions & SLProfileDataOption.RetrieveRelatedUsers) != SLProfileDataOption.None)
			{
				List<long> managerRecordIDsFromCache = item.GetManagerRecordIDsFromCache();
				long num = ((managerRecordIDsFromCache.Count > 0) ? managerRecordIDsFromCache[checked(managerRecordIDsFromCache.Count - 1)] : (-1));
				if (num != -1)
				{
					UserProfile userProfile = allRelatedUsers[num];
					sLProfileData.Parent = (string)userProfile["AccountName"].Value;
					if (sLProfileData.Parent == sLProfileData.ProfileId)
					{
						sLProfileData.Parent = null;
					}
					else
					{
						sLProfileData.ParentType = (int)userProfile.ProfileType;
					}
				}
				List<string> list2 = new List<string>();
				foreach (long item2 in managerRecordIDsFromCache)
				{
					UserProfile userProfile2 = allRelatedUsers[item2];
					if (userProfile2["AccountName"] != null)
					{
						list2.Add((string)userProfile2["AccountName"].Value);
					}
				}
				sLProfileData.Ancestors = list2.ToArray();
				List<string> list3 = new List<string>();
				List<long> peerRecordIDsFromCache = item.GetPeerRecordIDsFromCache();
				foreach (long item3 in peerRecordIDsFromCache)
				{
					UserProfile userProfile3 = allRelatedUsers[item3];
					if ((userProfile3["AccountName"] == null || !string.Equals((string)userProfile3["AccountName"].Value, sLProfileData.Parent, StringComparison.OrdinalIgnoreCase)) && sLProfileData.Parent != null && userProfile3["AccountName"] != null)
					{
						list3.Add((string)userProfile3["AccountName"].Value);
					}
				}
				sLProfileData.Siblings = list3.ToArray();
				List<string> list4 = new List<string>();
				List<long> directReportRecordIDsFromCache = item.GetDirectReportRecordIDsFromCache();
				foreach (long item4 in directReportRecordIDsFromCache)
				{
					UserProfile userProfile4 = allRelatedUsers[item4];
					if ((userProfile4["AccountName"] == null || item["AccountName"] == null || !string.Equals((string)userProfile4["AccountName"].Value, (string)item["AccountName"].Value, StringComparison.OrdinalIgnoreCase)) && userProfile4["AccountName"] != null)
					{
						list4.Add((string)userProfile4["AccountName"].Value);
					}
				}
				sLProfileData.Children = list4.ToArray();
			}
			else
			{
				sLProfileData.Parent = (string)item["Manager"].Value;
				sLProfileData.ParentType = (int)item.ProfileType;
			}
			arrayList.Add(sLProfileData);
		}
		return (SLProfileData[])arrayList.ToArray(typeof(SLProfileData));
	}
}
