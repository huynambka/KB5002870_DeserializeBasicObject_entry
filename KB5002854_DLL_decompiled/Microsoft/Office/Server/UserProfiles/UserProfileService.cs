using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.Security.Permissions;
using System.Web.Script.Services;
using System.Web.Services;
using System.Web.Services.Protocols;
using System.Xml;
using System.Xml.Serialization;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Data;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.WebControls;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.SoapServer;

namespace Microsoft.Office.Server.UserProfiles;

[ScriptService]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[WebService(Namespace = "http://microsoft.com/webservices/SharePointPortalServer/UserProfileService", Description = "User Profile Service")]
[WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
[XmlInclude(typeof(SPTimeZone))]
public class UserProfileService : GenericService
{
	private const string strStoredProc = "profile_GetNextUserProfileData";

	private const string strUserProfileServiceNamespace = "http://microsoft.com/webservices/SharePointPortalServer/UserProfileService";

	private int m_nPropCount = -1;

	private static Dictionary<Type, string> exceptionErrorCodes = null;

	private static object errorCodesPopulationSyncObject = new object();

	private UserProfileManager upManager;

	private ProfileSubtypeManager subtypeManager;

	private static Dictionary<Type, string> ExceptionErrorCodes
	{
		get
		{
			if (exceptionErrorCodes == null)
			{
				lock (errorCodesPopulationSyncObject)
				{
					if (exceptionErrorCodes == null)
					{
						exceptionErrorCodes = new Dictionary<Type, string>();
						exceptionErrorCodes.Add(typeof(MemberGroupExistsException), "MemberGroupExists");
						exceptionErrorCodes.Add(typeof(MemberGroupNotFoundException), "MemberGroupNotFound");
						exceptionErrorCodes.Add(typeof(MembershipException), "MembershipError");
						exceptionErrorCodes.Add(typeof(MembershipInvalidValueException), "MembershipInvalidValue");
						exceptionErrorCodes.Add(typeof(MembershipNotFoundException), "MembershipNotFound");
						exceptionErrorCodes.Add(typeof(MembershipRequiredValueException), "MembershipRequiredValueError");
						exceptionErrorCodes.Add(typeof(PrivacyItemDataException), "PrivacyItemDataError");
						exceptionErrorCodes.Add(typeof(PrivacyItemException), "PrivacyItemError");
						exceptionErrorCodes.Add(typeof(PrivacyItemExistsException), "PrivacyItemExists");
						exceptionErrorCodes.Add(typeof(PrivacyItemFieldNotEditableException), "PrivacyItemFieldNotEditable");
						exceptionErrorCodes.Add(typeof(PrivacyItemFieldRequiredException), "PrivacyItemFieldRequired");
						exceptionErrorCodes.Add(typeof(PrivacyItemInvalidValueException), "PrivacyItemInvalidValue");
						exceptionErrorCodes.Add(typeof(PrivacyItemLimitReachedException), "PrivacyItemLimitReached");
						exceptionErrorCodes.Add(typeof(PrivacyItemNotFoundException), "PrivacyItemNotFound");
						exceptionErrorCodes.Add(typeof(UnauthorizedAccessException), "UnauthorizedAccess");
						exceptionErrorCodes.Add(typeof(UserExistsException), "UserExists");
						exceptionErrorCodes.Add(typeof(UserNameFormatException), "UserNameFormatError");
						exceptionErrorCodes.Add(typeof(UserNotFoundException), "UserCannotBeFound");
						exceptionErrorCodes.Add(typeof(UserProfileException), "UserProfileError");
					}
				}
			}
			return exceptionErrorCodes;
		}
	}

	private int PropertyCount
	{
		get
		{
			checked
			{
				if (m_nPropCount == -1)
				{
					m_nPropCount = 0;
					ProfileSubtypePropertyManager profileSubtypeProperties = ProfilePropertyManager.Get(upManager.UserProfileApplicationProxy, upManager.PartitionID).GetProfileSubtypeProperties(ProfileSubtypeManager.GetDefaultProfileName(ProfileType.User));
					foreach (ProfileSubtypeProperty item in profileSubtypeProperties)
					{
						if (item.CoreProperty.IsAvailableByWebService)
						{
							m_nPropCount++;
						}
					}
				}
				return m_nPropCount;
			}
		}
	}

	public UserProfileService()
	{
		PublishedLinksService.EnsureUserProfileReadPermissions();
		InitProfileManager();
	}

	[WebMethod]
	public GetUserProfileByIndexResult GetUserProfileByIndex(int index)
	{
		try
		{
			Guid rawPartitionID = UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current);
			Guid guid = rawPartitionID;
			UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
			if ((SPPersistedObject)(object)proxy == (SPPersistedObject)null)
			{
				throw new NoPortalContextException(StringResourceManager.GetString((LocStringId)7247));
			}
			long num;
			using (SqlCommand sqlCommand = new SqlCommand())
			{
				string dbSchema;
				SqlSession profileDatabaseSqlSession = proxy.GetProfileDatabaseSqlSession(guid, out dbSchema);
				sqlCommand.CommandType = CommandType.StoredProcedure;
				sqlCommand.SetCommandText(dbSchema, "profile_GetNextUserProfileData");
				sqlCommand.Parameters.Add("@partitionID", SqlDbType.UniqueIdentifier).Value = guid;
				sqlCommand.Parameters.Add("@CurrentRecordID", SqlDbType.BigInt).Value = index;
				SqlParameter sqlParameter = sqlCommand.Parameters.Add("@NextCurrentRecordID", SqlDbType.BigInt);
				sqlParameter.Direction = ParameterDirection.Output;
				try
				{
					profileDatabaseSqlSession.ExecuteNonQuery(sqlCommand);
					num = (long)sqlParameter.Value;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(946433398u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Unknown error in GetUserProfileByIndex. Exception: {0}.", ex);
					throw new SoapException(StringResourceManager.GetString((LocStringId)7248), SoapException.ServerFaultCode, null, MakeDetailsNode(ex), ex);
				}
			}
			GetUserProfileByIndexResult getUserProfileByIndexResult = new GetUserProfileByIndexResult();
			getUserProfileByIndexResult.NextValue = num.ToString(CultureInfo.InvariantCulture);
			if (num > 0)
			{
				try
				{
					UserProfile userProfile = upManager.GetUserProfile(num);
					getUserProfileByIndexResult.UserProfile = LoadProfileData(userProfile);
					getUserProfileByIndexResult.Colleagues = GetUserColleagues(userProfile);
					getUserProfileByIndexResult.QuickLinks = GetUserLinks(userProfile);
					getUserProfileByIndexResult.Memberships = GetUserMemberships(userProfile);
					getUserProfileByIndexResult.PinnedLinks = GetUserPinnedLinks(userProfile);
				}
				catch (UserNotFoundException ex2)
				{
					ULS.SendTraceTag(946433399u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Could not find user, possibly been deleted (RecordID = {0}). Exception={1}.", num, ex2);
					throw new SoapException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7249), new object[1] { num }), SoapException.ClientFaultCode, null, MakeDetailsNode(ex2), ex2);
				}
			}
			else
			{
				getUserProfileByIndexResult.UserProfile = null;
			}
			return getUserProfileByIndexResult;
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public PropertyData[] CreateUserProfileByAccountName(string accountName)
	{
		try
		{
			if (upManager.UserProfileApplicationProxy.DisableProfileCreationWebServicesForTenants && !((SPPersistedObject)SPContext.Current.Site.WebApplication).Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException(StringResourceManager.GetString((LocStringId)7260));
			}
			try
			{
				UserProfile userProfile = upManager.CreateUserProfile(accountName);
				return LoadProfileData(userProfile);
			}
			catch (UserExistsException ex)
			{
				throw new SoapException(StringResourceManager.GetString((LocStringId)7250), SoapException.ClientFaultCode, null, MakeDetailsNode(ex), ex);
			}
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public PropertyData[] GetUserProfileByName(string AccountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(AccountName);
			return LoadProfileData(userProfile);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public PropertyData[] GetUserProfileByGuid(Guid guid)
	{
		try
		{
			if (guid == Guid.Empty)
			{
				throw new SoapException(StringResourceManager.GetString((LocStringId)7251), SoapException.ClientFaultCode, null, MakeDetailsNode(null, "EmptyGuid"));
			}
			UserProfile userProfile;
			try
			{
				userProfile = upManager.GetUserProfile(guid);
			}
			catch (UserNotFoundException ex)
			{
				throw new SoapException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7252), new object[1] { guid.ToString() }), SoapException.ClientFaultCode, null, MakeDetailsNode(ex), ex);
			}
			catch (Exception ex2)
			{
				ULS.SendTraceTag(946433400u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Exception in GetUserProfileByGuid (web service), guid is {0}, exception is: {1}", guid.ToString(), ex2);
				throw;
			}
			return LoadProfileData(userProfile);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public PropertyInfo[] GetUserProfileSchema()
	{
		try
		{
			PropertyInfo[] array = new PropertyInfo[PropertyCount];
			int num = 0;
			foreach (ProfileSubtypeProperty defaultProfileSubtypeProperty in upManager.DefaultProfileSubtypeProperties)
			{
				Property property = new Property(defaultProfileSubtypeProperty);
				if (property.IsAvailableByWebService)
				{
					PropertyInfo propertyInfo = new PropertyInfo(property);
					array[num] = propertyInfo;
					num = checked(num + 1);
				}
			}
			return array;
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public string GetProfileSchemaNameByAccountName(string accountName)
	{
		UserProfile userProfile = GetUserProfile(accountName);
		return subtypeManager.GetProfileSubtype(userProfile.ProfileSubtype.SubtypeID).Name;
	}

	[Obsolete]
	[WebMethod]
	public string[] GetPropertyChoiceList(string propertyName)
	{
		try
		{
			ProfileSubtypeProperty propertyByName = upManager.DefaultProfileSubtypeProperties.GetPropertyByName(propertyName);
			if (propertyByName == null)
			{
				throw new SoapException(StringResourceManager.GetString((LocStringId)7253), SoapException.ClientFaultCode, null, MakeDetailsNode(null, "PropertyNotFound"));
			}
			Property property = new Property(propertyByName);
			if (!property.IsAvailableByWebService)
			{
				throw new SoapException(StringResourceManager.GetString((LocStringId)7254), SoapException.ClientFaultCode, null, MakeDetailsNode(null, "PropertyNotAvailableThroughWebService"));
			}
			if (property.ChoiceList == null)
			{
				throw new SoapException(StringResourceManager.GetString((LocStringId)7255), SoapException.ClientFaultCode, null, MakeDetailsNode(null, "PropertyMissingChoiceList"));
			}
			return property.ChoiceList.GetAllTerms(refresh: false);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void ModifyUserPropertyByAccountName(string accountName, PropertyData[] newData)
	{
		try
		{
			if (newData == null)
			{
				return;
			}
			Guid guid = Guid.Empty;
			foreach (PropertyData propertyData in newData)
			{
				if (propertyData != null && propertyData.Name == "UserProfile_GUID" && propertyData.Values != null && propertyData.Values.Length > 0)
				{
					guid = (Guid)propertyData.Values[0].Value;
					break;
				}
			}
			UserProfile userProfile = null;
			userProfile = ((!string.IsNullOrEmpty(accountName) || !(guid != Guid.Empty)) ? GetUserProfile(accountName) : GetUserProfile(guid));
			if (guid != Guid.Empty && userProfile.ID != guid)
			{
				throw new SoapException(StringResourceManager.GetString((LocStringId)7256), SoapException.ClientFaultCode, null, MakeDetailsNode(null, "UpdatedDataAccountMismatch"));
			}
			foreach (PropertyData propertyData2 in newData)
			{
				if (propertyData2 == null || (!propertyData2.IsPrivacyChanged && !propertyData2.IsValueChanged))
				{
					continue;
				}
				ProfileSubtypeProperty propertyByName = subtypeManager.GetProfileSubtype(userProfile.ProfileSubtype.SubtypeID).Properties.GetPropertyByName(propertyData2.Name);
				if (propertyByName == null)
				{
					throw new SoapException(StringResourceManager.GetString((LocStringId)7253), SoapException.ClientFaultCode, null, MakeDetailsNode(null, "PropertyNotFound"));
				}
				Property property = new Property(propertyByName);
				if (!property.IsUserEditable && !property.IsAdminEditable)
				{
					continue;
				}
				UserProfileValueCollection userProfileValueCollection = userProfile[propertyData2.Name];
				if (propertyData2.IsPrivacyChanged)
				{
					userProfileValueCollection.Privacy = propertyData2.Privacy;
				}
				if (!propertyData2.IsValueChanged)
				{
					continue;
				}
				userProfileValueCollection.Clear();
				if (propertyData2.Values != null)
				{
					ValueData[] values = propertyData2.Values;
					foreach (ValueData valueData in values)
					{
						userProfileValueCollection.Add(valueData.Value);
					}
				}
			}
			userProfile.Commit();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public PropertyData GetUserPropertyByAccountName(string accountName, string propertyName)
	{
		try
		{
			if (string.IsNullOrEmpty(propertyName))
			{
				return null;
			}
			UserProfile userProfile = GetUserProfile(accountName);
			bool bCanGetPrivacy = userProfile.IsSelf || userProfile.ProfileManager.IsProfileAdmin;
			return LoadProfileDataForOneProperty(userProfile, subtypeManager.GetProfileSubtype(userProfile.ProfileSubtype.SubtypeID).Properties.GetPropertyByName(propertyName), bCanGetPrivacy);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void CreateMemberGroup(MembershipData membershipInfo)
	{
		try
		{
			if (upManager.UserProfileApplicationProxy.DisableProfileCreationWebServicesForTenants && !((SPPersistedObject)SPContext.Current.Site.WebApplication).Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException(StringResourceManager.GetString((LocStringId)7260));
			}
			MemberGroupManager memberGroups = upManager.GetMemberGroups();
			memberGroups.CreateMemberGroup(membershipInfo.MemberGroup.SourceInternal, membershipInfo.DisplayName, membershipInfo.MailNickname, membershipInfo.DisplayName, membershipInfo.Url, membershipInfo.MemberGroup.SourceReference);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public MembershipData AddMembership(string accountName, MembershipData membershipInfo, string group, Privacy privacy)
	{
		try
		{
			MemberGroup memberGroupBySourceAndSourceReference = upManager.GetMemberGroups().GetMemberGroupBySourceAndSourceReference(membershipInfo.MemberGroup.SourceInternal, membershipInfo.MemberGroup.SourceReference);
			UserProfile userProfile = GetUserProfile(accountName);
			Membership membership = userProfile.Memberships.Create(memberGroupBySourceAndSourceReference, MembershipGroupType.UserSpecified, group, privacy);
			return MembershipDataFromMembership(membership, bCanGetPrivacy: true);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void RemoveMembership(string accountName, Guid sourceInternal, string sourceReference)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			MemberGroup memberGroupBySourceAndSourceReference = upManager.GetMemberGroups().GetMemberGroupBySourceAndSourceReference(sourceInternal, sourceReference);
			userProfile.Memberships[memberGroupBySourceAndSourceReference]?.Delete();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void UpdateMembershipPrivacy(string accountName, Guid sourceInternal, string sourceReference, Privacy newPrivacy)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			MemberGroup memberGroupBySourceAndSourceReference = upManager.GetMemberGroups().GetMemberGroupBySourceAndSourceReference(sourceInternal, sourceReference);
			Membership membership = userProfile.Memberships[memberGroupBySourceAndSourceReference];
			if (membership != null)
			{
				membership.PrivacyLevel = newPrivacy;
				membership.Commit();
			}
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public MembershipData[] GetUserMemberships(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			return GetUserMemberships(userProfile);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	private MembershipData[] GetUserMemberships(UserProfile objProfile)
	{
		try
		{
			bool bCanGetPrivacy = objProfile.IsSelf || objProfile.ProfileManager.IsProfileAdmin;
			Membership[] items = objProfile.Memberships.GetItems();
			List<MembershipData> list = new List<MembershipData>(items.Length);
			Membership[] array = items;
			foreach (Membership membership in array)
			{
				list.Add(MembershipDataFromMembership(membership, bCanGetPrivacy));
			}
			return list.ToArray();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[Obsolete("This method is no longer supported.")]
	[WebMethod]
	public OrganizationProfileData[] GetUserOrganizations(string accountName)
	{
		try
		{
			List<OrganizationProfileData> list = new List<OrganizationProfileData>();
			UserProfile userProfile = GetUserProfile(accountName);
			OrganizationProfile[] myOrganizations = userProfile.GetMyOrganizations();
			OrganizationProfile[] array = myOrganizations;
			foreach (OrganizationProfile organizationProfile in array)
			{
				OrganizationProfileData organizationProfileData = new OrganizationProfileData();
				organizationProfileData.DisplayName = organizationProfile.DisplayName;
				organizationProfileData.RecordID = organizationProfile.RecordId;
				list.Add(organizationProfileData);
			}
			return list.ToArray();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public ContactData[] GetUserColleagues(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			return GetUserColleagues(userProfile);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	private ContactData[] GetUserColleagues(UserProfile objProfile)
	{
		bool bCanGetPrivacy = objProfile.IsSelf || objProfile.ProfileManager.IsProfileAdmin;
		ColleagueManager colleagues = objProfile.Colleagues;
		Colleague[] items = colleagues.GetItems();
		List<ContactData> list = new List<ContactData>(items.Length);
		Colleague[] array = items;
		foreach (Colleague colleague in array)
		{
			ContactData contactData = GetContactData(colleague, bCanGetPrivacy);
			list.Add(contactData);
		}
		return list.ToArray();
	}

	[WebMethod]
	public QuickLinkData[] GetUserLinks(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			return GetUserLinks(userProfile);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	private QuickLinkData[] GetUserLinks(UserProfile objProfile)
	{
		bool bCanGetPrivacy = objProfile.IsSelf || objProfile.ProfileManager.IsProfileAdmin;
		QuickLink[] items = objProfile.QuickLinks.GetItems();
		List<QuickLinkData> list = new List<QuickLinkData>(items.Length);
		QuickLink[] array = items;
		foreach (QuickLink link in array)
		{
			list.Add(GetLinkData(link, bCanGetPrivacy));
		}
		return list.ToArray();
	}

	[WebMethod]
	public PinnedLinkData[] GetUserPinnedLinks(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			return GetUserPinnedLinks(userProfile);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	private PinnedLinkData[] GetUserPinnedLinks(UserProfile objProfile)
	{
		PersonalizationLink[] items = objProfile.PersonalizationLinks.GetItems();
		List<PinnedLinkData> list = new List<PinnedLinkData>(items.Length);
		PersonalizationLink[] array = items;
		foreach (PersonalizationLink link in array)
		{
			list.Add(GetPinnedLinkData(link));
		}
		return list.ToArray();
	}

	[WebMethod]
	public InCommonData GetInCommon(string accountName)
	{
		try
		{
			InCommonData inCommonData = new InCommonData();
			inCommonData.Manager = GetCommonManager(accountName);
			inCommonData.Colleagues = GetCommonColleagues(accountName);
			inCommonData.Memberships = GetCommonMemberships(accountName);
			return inCommonData;
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public ContactData GetCommonManager(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			return GetContactData(userProfile.GetCommonManager());
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public ContactData[] GetCommonColleagues(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			ColleagueManager colleagues = userProfile.Colleagues;
			UserProfile[] commonColleagues = colleagues.GetCommonColleagues();
			List<ContactData> list = new List<ContactData>(commonColleagues.Length);
			UserProfile[] array = commonColleagues;
			foreach (UserProfile colleague in array)
			{
				list.Add(GetContactData(colleague));
			}
			return list.ToArray();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public MembershipData[] GetCommonMemberships(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			MemberGroup[] commonMemberships = userProfile.Memberships.GetCommonMemberships();
			List<MembershipData> list = new List<MembershipData>(commonMemberships.Length);
			MemberGroup[] array = commonMemberships;
			foreach (MemberGroup memberGroup in array)
			{
				list.Add(MembershipDataFromMemberGroup(memberGroup));
			}
			return list.ToArray();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public ContactData AddColleague(string accountName, string colleagueAccountName, string group, Privacy privacy, bool isInWorkGroup)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			UserProfile userProfile2 = GetUserProfile(colleagueAccountName);
			Colleague colleague = userProfile.Colleagues.Create(userProfile2, string.IsNullOrEmpty(group) ? ColleagueGroupType.General : ColleagueGroupType.UserSpecified, group, isInWorkGroup, privacy);
			return GetContactData(colleague, bCanGetPrivacy: true);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public ContactData AddColleagueWithoutEmailNotification(string accountName, string colleagueAccountName, string group, Privacy privacy, bool isInWorkGroup)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			UserProfile userProfile2 = GetUserProfile(colleagueAccountName);
			Colleague colleague = userProfile.Colleagues.CreateWithoutEmailNotification(userProfile2, ColleagueGroupType.UserSpecified, group, isInWorkGroup, privacy);
			return GetContactData(colleague, bCanGetPrivacy: true);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void RemoveColleague(string accountName, string colleagueAccountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			UserProfile userProfile2 = GetUserProfile(colleagueAccountName);
			userProfile.Colleagues[userProfile2]?.Delete();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void UpdateColleaguePrivacy(string accountName, string colleagueAccountName, Privacy newPrivacy)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			UserProfile userProfile2 = GetUserProfile(colleagueAccountName);
			Colleague colleague = userProfile.Colleagues[userProfile2];
			if (colleague != null)
			{
				colleague.PrivacyLevel = newPrivacy;
				colleague.Commit();
			}
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public PinnedLinkData AddPinnedLink(string accountName, string name, string url)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			PersonalizationLink link = userProfile.PersonalizationLinks.Create(name, new Uri(url));
			return GetPinnedLinkData(link);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void UpdatePinnedLink(string accountName, PinnedLinkData data)
	{
		try
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			UserProfile userProfile = GetUserProfile(accountName);
			PersonalizationLink personalizationLink = userProfile.PersonalizationLinks[data.ID];
			if (personalizationLink != null)
			{
				personalizationLink.Title = data.Name;
				personalizationLink.Url = data.Url;
				personalizationLink.Commit();
			}
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void RemovePinnedLink(string accountName, int id)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			userProfile.PersonalizationLinks[id]?.Delete();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public QuickLinkData AddLink(string accountName, string name, string url, string group, Privacy privacy)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			QuickLink link = userProfile.QuickLinks.Create(name, url, QuickLinkGroupType.UserSpecified, group, privacy);
			return GetLinkData(link, bCanGetPrivacy: true);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void UpdateLink(string accountName, QuickLinkData data)
	{
		try
		{
			if (data == null)
			{
				throw new ArgumentNullException("data");
			}
			UserProfile userProfile = GetUserProfile(accountName);
			QuickLink quickLink = userProfile.QuickLinks[data.ID];
			quickLink.Title = data.Name;
			quickLink.Url = data.Url;
			quickLink.Group = data.Group;
			quickLink.PrivacyLevel = data.Privacy;
			quickLink.Commit();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void RemoveLink(string accountName, int id)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			userProfile.QuickLinks[id]?.Delete();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void RemoveAllLinks(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			userProfile.QuickLinks.DeleteAll();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void RemoveAllPinnedLinks(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			userProfile.PersonalizationLinks.DeleteAll();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void RemoveAllColleagues(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			userProfile.Colleagues.DeleteAll();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void RemoveAllMemberships(string accountName)
	{
		try
		{
			UserProfile userProfile = GetUserProfile(accountName);
			userProfile.Memberships.DeleteAll();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public long GetUserProfileCount()
	{
		try
		{
			return upManager.Count;
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void AddSuggestions(SuggestionType type, string[] suggestions, double[] weights)
	{
		checked
		{
			try
			{
				if (suggestions == null || weights == null || suggestions.Length != weights.Length)
				{
					return;
				}
				List<string> list = new List<string>();
				for (int i = 0; i < suggestions.Length; i++)
				{
					if (!string.IsNullOrEmpty(suggestions[i]) && type == SuggestionType.Colleague && suggestions[i].Contains("@"))
					{
						list.Add(suggestions[i]);
					}
					else
					{
						list.Add("");
					}
				}
				UserProfile userProfile = GetUserProfile(null);
				long lFailedCount = 0L;
				List<UserProfile> bulkUserProfilesByEmail = UserProfileCache.GetBulkUserProfilesByEmail(userProfile.ProfileManager, list, includeNullsForUnresolvableUsers: true, ref lFailedCount);
				KeyValuePair<string, double>[] array = new KeyValuePair<string, double>[suggestions.Length];
				for (int j = 0; j < bulkUserProfilesByEmail.Count; j++)
				{
					if (bulkUserProfilesByEmail[j] != null)
					{
						try
						{
							suggestions[j] = (string)bulkUserProfilesByEmail[j]["AccountName"].Value;
						}
						catch
						{
							continue;
						}
					}
					ref KeyValuePair<string, double> reference = ref array[j];
					reference = new KeyValuePair<string, double>(suggestions[j], weights[j]);
				}
				userProfile.Suggestions.DeleteAllSuggested(type);
				userProfile.Suggestions.AddMultiple(type, array);
			}
			catch (Exception exception)
			{
				WrapClientFaultAndThrow(exception);
				throw;
			}
		}
	}

	[WebMethod]
	public string[] GetProfileSchemaNames()
	{
		try
		{
			ICollection subtypesForProfileType = upManager.ProfileSubtypeManager.GetSubtypesForProfileType(ProfileType.User);
			List<string> list = new List<string>();
			foreach (ProfileSubtype item in subtypesForProfileType)
			{
				list.Add(item.Name);
			}
			return list.ToArray();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public PropertyInfo[] GetProfileSchema(string schemaName)
	{
		try
		{
			ProfileSubtypePropertyManager properties = upManager.ProfileSubtypeManager.GetProfileSubtype(schemaName).Properties;
			List<PropertyInfo> list = new List<PropertyInfo>();
			foreach (ProfileSubtypeProperty item2 in properties)
			{
				if (item2.CoreProperty.IsAvailableByWebService)
				{
					PropertyInfo item = new PropertyInfo(new Property(item2));
					list.Add(item);
				}
			}
			return list.ToArray();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public Leader[] GetLeaders()
	{
		try
		{
			CommonUtility.ConfirmNotNull(upManager, "UserProfileManager");
			return upManager.GetLeaders()?.ToArray();
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void AddLeader(string accountName)
	{
		try
		{
			CommonUtility.ConfirmNotNull(upManager, "UserProfileManager");
			upManager.AddLeader(accountName);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	[WebMethod]
	public void RemoveLeader(string accountName)
	{
		try
		{
			CommonUtility.ConfirmNotNull(upManager, "UserProfileManager");
			upManager.RemoveLeader(accountName);
		}
		catch (Exception exception)
		{
			WrapClientFaultAndThrow(exception);
			throw;
		}
	}

	private static XmlNode MakeDetailsNode(Exception exception)
	{
		string errorCodeForClientFault = GetErrorCodeForClientFault(exception);
		XmlNode result = null;
		if (errorCodeForClientFault != null)
		{
			result = MakeDetailsNode(exception.Message, errorCodeForClientFault);
		}
		return result;
	}

	private static XmlNode MakeDetailsNode(string errorMessageString, string errorCodeString)
	{
		XmlNode xmlNode = null;
		if (errorMessageString != null || errorCodeString != null)
		{
			XmlDocument xmlDocument = new XmlDocument();
			xmlNode = xmlDocument.CreateNode(XmlNodeType.Element, SoapException.DetailElementName.Name, SoapException.DetailElementName.Namespace);
			if (errorCodeString != null)
			{
				XmlNode xmlNode2 = xmlNode.OwnerDocument.CreateNode(XmlNodeType.Element, "ErrorCode", "http://microsoft.com/webservices/SharePointPortalServer/UserProfileService");
				xmlNode2.InnerText = errorCodeString;
				xmlNode.AppendChild(xmlNode2);
			}
			if (errorMessageString != null)
			{
				XmlNode xmlNode3 = xmlNode.OwnerDocument.CreateNode(XmlNodeType.Element, "ErrorMessage", "http://microsoft.com/webservices/SharePointPortalServer/UserProfileService");
				xmlNode3.InnerText = errorMessageString;
				xmlNode.AppendChild(xmlNode3);
			}
		}
		return xmlNode;
	}

	private static string GetErrorCodeForClientFault(Exception exception)
	{
		string value = null;
		ExceptionErrorCodes.TryGetValue(exception.GetType(), out value);
		return value;
	}

	private static void WrapClientFaultAndThrow(Exception exception)
	{
		SoapException ex = null;
		SoapException ex2 = exception as SoapException;
		if (ex2 == null)
		{
			XmlNode xmlNode = MakeDetailsNode(exception);
			if (xmlNode != null)
			{
				ex = new SoapException(StringResourceManager.GetString((LocStringId)825), SoapException.ClientFaultCode, null, xmlNode, exception);
			}
		}
		if (ex != null)
		{
			throw ex;
		}
	}

	private ContactData GetContactData(Colleague colleague, bool bCanGetPrivacy)
	{
		ContactData contactData = GetContactData(colleague.Profile);
		contactData.Group = colleague.Group;
		contactData.ID = colleague.ID;
		if (bCanGetPrivacy)
		{
			contactData.Privacy = colleague.PrivacyLevel;
			contactData.IsInWorkGroup = colleague.IsInWorkGroup;
		}
		return contactData;
	}

	private ContactData GetContactData(UserProfile colleague)
	{
		if (colleague == null)
		{
			return null;
		}
		ContactData contactData = new ContactData();
		contactData.UserProfileID = (Guid)colleague["UserProfile_GUID"].Value;
		contactData.AccountName = (string)colleague["AccountName"].Value;
		contactData.Email = (string)colleague["WorkEmail"].Value;
		contactData.Name = (string)colleague["PreferredName"].Value;
		contactData.Title = (string)colleague["Title"].Value;
		if (colleague.PublicUrl != null)
		{
			contactData.Url = colleague.PublicUrl.ToString();
		}
		return contactData;
	}

	private UserProfile GetUserProfile(Guid guid)
	{
		UserProfile userProfile = null;
		try
		{
			return upManager.GetUserProfile(guid);
		}
		catch (UserNotFoundException ex)
		{
			throw new SoapException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7257), new object[1] { guid.ToString() }), SoapException.ClientFaultCode, null, MakeDetailsNode(ex), ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(946433401u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Exception in GetUserProfile(guid={0}). Error: {1}", guid, ex2);
			throw;
		}
	}

	private UserProfile GetUserProfile(string AccountName)
	{
		UserProfile userProfile = null;
		try
		{
			if (string.IsNullOrEmpty(AccountName))
			{
				return upManager.GetUserProfile(bCreateIfNotExist: true);
			}
			return upManager.GetUserProfile(AccountName);
		}
		catch (UserNotFoundException ex)
		{
			throw new SoapException(string.Format(CultureInfo.InvariantCulture, StringResourceManager.GetString((LocStringId)7258), new object[1] { AccountName }), SoapException.ClientFaultCode, null, MakeDetailsNode(ex), ex);
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(946433402u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Exception in GetUserProfile(AccountName={0}). Error: {1}", AccountName, ex2);
			throw;
		}
	}

	private static PropertyData LoadProfileDataForOneProperty(UserProfile userProfile, ProfileSubtypeProperty prop, bool bCanGetPrivacy)
	{
		UserProfileValueCollection userProfileValueCollection = userProfile[prop.Name];
		if (prop.CoreProperty.IsAvailableByWebService && userProfileValueCollection.PrivacyCheck())
		{
			PropertyData propertyData = new PropertyData();
			propertyData.Name = prop.Name;
			if (bCanGetPrivacy)
			{
				propertyData.Privacy = userProfileValueCollection.Privacy;
			}
			if (userProfileValueCollection.Value == null)
			{
				propertyData.Values = new ValueData[0];
			}
			else if (UserProfileGlobal.UseEnhancedBrowserCachingForUserPhotos && prop.Name == "PictureURL" && string.IsNullOrEmpty(userProfile.ValidatedPictureUrlWithParameters))
			{
				propertyData.Values = new ValueData[0];
			}
			else
			{
				List<ValueData> list = new List<ValueData>(userProfileValueCollection.Count);
				foreach (object item in userProfileValueCollection)
				{
					ValueData valueData = new ValueData();
					valueData.Value = item;
					list.Add(valueData);
				}
				propertyData.Values = list.ToArray();
			}
			return propertyData;
		}
		return null;
	}

	private PropertyData[] LoadProfileData(UserProfile userProfile)
	{
		bool bCanGetPrivacy = userProfile.IsSelf || userProfile.ProfileManager.IsProfileAdmin;
		return ProfileServiceHelper.LoadPropertiesDataForProfile(userProfile.Properties, bCanGetPrivacy, userProfile);
	}

	private void InitProfileManager()
	{
		try
		{
			upManager = new UserProfileManager();
			subtypeManager = ProfileSubtypeManager.Get(upManager.UserProfileApplicationProxy, upManager.PartitionID);
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(946433584u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "Exception instantiating UserProfileManager, exception is {0}", ex);
			throw new SoapException(StringResourceManager.GetString((LocStringId)7259), SoapException.ServerFaultCode, null, MakeDetailsNode(ex), ex);
		}
	}

	private MembershipData MembershipDataFromMembership(Membership membership, bool bCanGetPrivacy)
	{
		MembershipData membershipData = MembershipDataFromMemberGroup(membership.MembershipGroup);
		membershipData.Group = membership.Group;
		membershipData.ID = membership.ID;
		if (bCanGetPrivacy)
		{
			membershipData.Privacy = membership.PrivacyLevel;
		}
		return membershipData;
	}

	private MembershipData MembershipDataFromMemberGroup(MemberGroup group)
	{
		MembershipData membershipData = new MembershipData();
		membershipData.DisplayName = group.DisplayName;
		membershipData.MemberGroupID = group.Id;
		membershipData.MailNickname = group.MailNickName;
		membershipData.Source = group.Source;
		membershipData.Url = group.Url;
		membershipData.MemberGroup = new MemberGroupData();
		membershipData.MemberGroup.SourceInternal = group.SourceInternal;
		membershipData.MemberGroup.SourceReference = group.SourceReference;
		return membershipData;
	}

	private QuickLinkData GetLinkData(QuickLink link, bool bCanGetPrivacy)
	{
		QuickLinkData quickLinkData = new QuickLinkData();
		quickLinkData.ID = link.ID;
		quickLinkData.Name = link.Title;
		quickLinkData.Url = link.Url;
		quickLinkData.Group = link.Group;
		if (bCanGetPrivacy)
		{
			quickLinkData.Privacy = link.PrivacyLevel;
		}
		return quickLinkData;
	}

	private PinnedLinkData GetPinnedLinkData(PersonalizationLink link)
	{
		PinnedLinkData pinnedLinkData = new PinnedLinkData();
		pinnedLinkData.ID = link.ID;
		pinnedLinkData.Name = link.Title;
		pinnedLinkData.Url = link.Url;
		return pinnedLinkData;
	}
}
