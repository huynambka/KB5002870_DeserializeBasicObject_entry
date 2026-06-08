using System.Security.Permissions;
using Microsoft.SharePoint.Security;

namespace Microsoft.Office.Server.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class PropertyConstants
{
	public const string ADGuid = "ADGuid";

	public const string AboutMe = "AboutMe";

	public const string AboutUs = "SPS-AboutUs";

	public const string AccountName = "AccountName";

	public const string AdjustHijriDays = "SPS-AdjustHijriDays";

	public const string AltCalendarType = "SPS-AltCalendarType";

	public const string Assistant = "Assistant";

	public const string Birthday = "SPS-Birthday";

	public const string CAPSSMTPPrefix = "SMTP:";

	public const string CalendarType = "SPS-CalendarType";

	public const string CellPhone = "CellPhone";

	public const string ClaimID = "SPS-ClaimID";

	public const string ClaimProviderID = "SPS-ClaimProviderID";

	public const string ClaimProviderType = "SPS-ClaimProviderType";

	public const string ContentLanguages = "SPS-ContentLanguages";

	public const string DCId = "DCId";

	public const string DataSource = "domain";

	public const string DelveFlags = "DelveFlags";

	public const string Department = "Department";

	public const string Description = "Description";

	public const string DirectReports = "DirectReports";

	public const string DisplayOrder = "SPS-DisplayOrder";

	public const string DistinguishedName = "SPS-DistinguishedName";

	public const string Domain = "domain";

	public const string DontSuggestList = "SPS-DontSuggestList";

	public const string Dottedline = "SPS-Dotted-line";

	public const string EmailOptin = "SPS-EmailOptin";

	public const string Fax = "Fax";

	public const string FeedIdentifier = "SPS-FeedIdentifier";

	public const string FilterOutUserCreation = "FilterOutUserCreation";

	public const string FirstDayOfWeek = "SPS-FirstDayOfWeek";

	public const string FirstName = "FirstName";

	public const string FirstWeekOfYear = "SPS-FirstWeekOfYear";

	public const string GroupType = "GroupType";

	public const string HashTags = "SPS-HashTags";

	public const string HideFromAddressLists = "SPS-HideFromAddressLists";

	public const string HireDate = "SPS-HireDate";

	public const string HomePhone = "HomePhone";

	public const string Interests = "SPS-Interests";

	public const string IsDeleted = "IsDeleted";

	public const string IsPlaceholderObject = "SPO-IsPlaceholder";

	public const string IsPublic = "IsPublic";

	public const string IsSharePointOnlineObject = "SPO-IsSPO";

	public const string IsUnifiedGroup = "IsUnifiedGroup";

	public const string JobTitle = "SPS-JobTitle";

	public const string LastColleagueAdded = "SPS-LastColleagueAdded";

	public const string LastKeywordAdded = "SPS-LastKeywordAdded";

	public const string LastName = "LastName";

	public const string Locale = "SPS-Locale";

	public const string Location = "SPS-Location";

	public const string LogoUrl = "SPS-LogoURL";

	public const string MSOnlineObjectId = "msOnline-ObjectId";

	public const string MUILanguages = "SPS-MUILanguages";

	public const string MailNickName = "MailNickName";

	public const string Manager = "Manager";

	public const string MasterAccountName = "SPS-MasterAccountName";

	public const string Member = "Member";

	public const string MultiGeoFlags = "SPS-MultiGeoFlags";

	public const string MySiteUpgrade = "SPS-MySiteUpgrade";

	public const string O15FirstRunExperience = "SPS-O15FirstRunExperience";

	public const string ObjectExistsAttribute = "SPS-ObjectExists";

	public const string ObjectGuidAttribute = "SPS-ObjectGuid";

	public const string Office = "Office";

	public const string OfficeGraphEnabled = "OfficeGraphEnabled";

	public const string OutlookWebAccessUrl = "SPS-OWAUrl";

	public const string Parent = "SPS-Parent";

	public const string ParentType = "SPS-ParentType";

	public const string PartitionId = "PartitionId";

	public const string PastProjects = "SPS-PastProjects";

	public const string Peers = "SPS-Peers";

	public const string PersonalSiteCapabilities = "SPS-PersonalSiteCapabilities";

	public const string PersonalSiteFirstCreationError = "SPS-PersonalSiteFirstCreationError";

	public const string PersonalSiteFirstCreationTime = "SPS-PersonalSiteFirstCreationTime";

	public const string PersonalSiteInstantiationState = "SPS-PersonalSiteInstantiationState";

	public const string PersonalSiteLastCreationTime = "SPS-PersonalSiteLastCreationTime";

	public const string PersonalSiteNumberOfRetries = "SPS-PersonalSiteNumberOfRetries";

	public const string PersonalSpace = "PersonalSpace";

	public const string PhoneticDisplayName = "SPS-PhoneticDisplayName";

	public const string PhoneticFirstName = "SPS-PhoneticFirstName";

	public const string PhoneticLastName = "SPS-PhoneticLastName";

	public const string PictureExchangeSyncState = "SPS-PictureExchangeSyncState";

	public const string PicturePlaceholderState = "SPS-PicturePlaceholderState";

	public const string PictureTimestamp = "SPS-PictureTimestamp";

	public const string PictureUrl = "PictureURL";

	public const string PointPublishingPersonalSiteUrl = "SPS-PointPublishingUrl";

	public const string Preferences = "SPS-Section-Preferences";

	public const string PreferredDataLocation = "PreferredDataLocation";

	public const string PreferredName = "PreferredName";

	public const string PrivacyActivity = "SPS-PrivacyActivity";

	public const string PrivacyPeople = "SPS-PrivacyPeople";

	public const string PublicSiteRedirect = "PublicSiteRedirect";

	public const string PulseMRUPeople = "PulseMRUPeople";

	public const string QuickLinks = "QuickLinks";

	public const string RecipientTypeDetails = "SPS-RecipientTypeDetails";

	public const string RefreshToken = "SPS-RefreshToken";

	public const string RegionalSettingsFollowWeb = "SPS-RegionalSettings-FollowWeb";

	public const string RegionalSettingsInitialized = "SPS-RegionalSettings-Initialized";

	public const string ResourceAccountName = "SPS-ResourceAccountName";

	public const string ResourceSID = "SPS-ResourceSID";

	public const string Responsibility = "SPS-Responsibility";

	public const string SID = "SID";

	public const string SIPPrefix = "sip:";

	public const int SIPPrefixLength = 4;

	public const string SMTPPrefix = "smtp:";

	public const int SMTPPrefixLength = 5;

	public const string SPSClaimProviderID = "SPS-ClaimProviderID";

	public const string SPSClaimProviderType = "SPS-ClaimProviderType";

	public const string SPSDepartment = "SPS-Department";

	public const string SavedSID = "SPS-SavedSID";

	public const string SavedUserName = "SPS-SavedAccountName";

	public const string School = "SPS-School";

	public const string SharePointHomeExperienceState = "SPS-SharePointHomeExperienceState";

	public const string ShowWeeks = "SPS-ShowWeeks";

	public const string SipAddress = "SPS-SipAddress";

	public const string Skills = "SPS-Skills";

	public const string SoftDeletionTimestamp = "SoftDeletionTimestamp";

	public const string SourceObjectDN = "SPS-SourceObjectDN";

	public const string SourceReference = "SourceReference";

	public const string StatusNotes = "SPS-StatusNotes";

	public const string TenantDN = "TenantDN";

	public const string TenantInstanceId = "SPS-TenantInstanceId";

	public const string Time24 = "SPS-Time24";

	public const string TimeFormat = "SPS-TimeFormat";

	public const string TimeZone = "SPS-TimeZone";

	public const string Title = "Title";

	public const string Url = "Url";

	public const string UserGuid = "UserProfile_GUID";

	public const string UserName = "UserName";

	public const string UserPrincipalName = "SPS-UserPrincipalName";

	public const string UserType = "SPS-UserType";

	public const string WebSite = "WebSite";

	public const string WorkDayEndHour = "SPS-WorkDayEndHour";

	public const string WorkDayStartHour = "SPS-WorkDayStartHour";

	public const string WorkDays = "SPS-WorkDays";

	public const string WorkEmail = "WorkEmail";

	public const string WorkPhone = "WorkPhone";

	internal PropertyConstants()
	{
	}

	internal static bool IsOOBPhone(ProfileSubtypeProperty prop)
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}
}
