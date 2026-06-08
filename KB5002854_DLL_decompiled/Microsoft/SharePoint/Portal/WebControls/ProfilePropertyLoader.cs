using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Web.UI;
using Microsoft.Office.Server;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Search.WebControls;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.Office.Server.WebControls.UserProfileHelper;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Administration.Claims;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Portal.UserProfiles.AdminUI;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Taxonomy;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint.Portal.WebControls;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[DefaultProperty("ErrorText")]
[SharePointPermission(SecurityAction.Demand, ObjectModel = true)]
[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
public class ProfilePropertyLoader : PageLevelError
{
	private const string c_QueryStringLoadProfile = "LoadProfile";

	internal const string c_MaintainUserChrome = "MaintainUserChrome";

	private const string c_strUserAccountsToFetchKey = "UserAccountsToFetch";

	private const string c_strUserProfilesFetchedKey = "UserProfilesFetched";

	private static readonly Guid QuickRedirectToProfileKillSwitch = new Guid("FB26EE2C-DD08-4BFF-BBC4-5B5272ED3E05");

	private bool m_IsMajorError;

	private bool m_IgnoreUserPrivacy;

	private bool m_LoadFullProfileOfCurrentUser;

	private bool m_IsNewProfileMode;

	private bool m_AutodetectProfileType;

	private ProfileBase m_LoadedProfile;

	private ProfileManagerBase m_LoadedProfileManager;

	internal Dictionary<string, object> HighlightedProfileProperties = new Dictionary<string, object>();

	private UserProfileManager m_UserProfileManager;

	private OrganizationProfileManager m_OrganizationProfileManager;

	private UserProfile m_MyProfile;

	private bool m_ProfileTypeSetExplicit;

	private ProfileType m_ProfileType = ProfileType.User;

	private UserProfile m_CommonManagerProfile;

	private UserProfile[] m_CommonContacts;

	private MemberGroup[] m_CommonMemberships;

	private Hashtable m_ContactsDisplayed = new Hashtable();

	private Hashtable m_MembershipsDisplayed = new Hashtable();

	internal Dictionary<long, object> HighlightedMemberships = new Dictionary<long, object>();

	private List<Guid> m_termGuids = new List<Guid>();

	private TermCollection termCollection;

	private bool fMembershipsLoaded;

	private bool fContactsLoaded;

	internal ProfileType Type => m_ProfileType;

	internal string ProfileUserEditPage => ProfileTypeUserEditPage(m_ProfileType);

	internal string ProfileAdminEditPage => ProfileTypeAdminEditPage(m_ProfileType);

	internal string ProfileAdminCreatePage => ProfileTypeAdminCreatePage(m_ProfileType, redirectToProfileOnSave: false);

	internal string ProfileAdminCreatePageWithRedirect => ProfileTypeAdminCreatePage(m_ProfileType, redirectToProfileOnSave: true);

	internal string ProfileUserEditUrl => ProfileTypeUserEditUrl(m_ProfileType);

	internal Hashtable DisplayContacts => m_ContactsDisplayed;

	internal Hashtable DisplayMemberships => m_MembershipsDisplayed;

	internal bool IsSelf
	{
		get
		{
			if (ProfileLoaded == null)
			{
				return false;
			}
			return ProfileLoaded.IsSelf;
		}
	}

	internal bool IsProfileAdmin
	{
		get
		{
			try
			{
				return m_UserProfileManager.IsProfileAdmin;
			}
			catch
			{
				return false;
			}
		}
	}

	internal int? MySiteHostCompatibilityVersion { get; set; }

	private static UserProfileApplicationProxy CurrentApplicationProxy
	{
		get
		{
			if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
			{
				return ProfileAdminPage.CurrentApplicationProxy;
			}
			return UserProfileApplicationProxy.GetProxy(SPServiceContext.Current);
		}
	}

	private static Guid CurrentPartitionId
	{
		get
		{
			if (SPContext.Current.Site.WebApplication.IsAdministrationWebApplication)
			{
				return ProfileAdminPage.CurrentPartitionId;
			}
			return UserProfileApplicationProxy.GetRawPartitionID(SPServiceContext.Current);
		}
	}

	private ProfileType ProfileType
	{
		set
		{
			m_ProfileType = value;
			SetTypeSpecificProperties();
		}
	}

	private UserProfileManager UserProfileManager
	{
		set
		{
			m_UserProfileManager = value;
			SetTypeSpecificProperties();
		}
	}

	[Obsolete("This property is no longer supported.")]
	private OrganizationProfileManager OrganizationProfileManager
	{
		set
		{
			m_OrganizationProfileManager = value;
			SetTypeSpecificProperties();
		}
	}

	public UserProfile ProfileLoaded => m_LoadedProfile as UserProfile;

	public UserProfileManager ProfileManager => m_UserProfileManager;

	public ProfileBase LoadedProfile => m_LoadedProfile;

	public ProfileManagerBase LoadedProfileManager => m_LoadedProfileManager;

	public UserProfile ProfileCurrentUser
	{
		get
		{
			ProfileLoader profileLoader = ProfileLoader.GetProfileLoader(CurrentApplicationProxy, CurrentPartitionId);
			profileLoader.LoadFullProfile = LoadFullProfileOfCurrentUser;
			try
			{
				m_MyProfile = profileLoader.GetUserProfile();
			}
			catch
			{
			}
			return m_MyProfile;
		}
	}

	public bool IsProfileOwner
	{
		get
		{
			if (m_LoadedProfile != null)
			{
				return m_LoadedProfile.IsProfileOwner(m_MyProfile);
			}
			if (Type == ProfileType.User)
			{
				return false;
			}
			return true;
		}
	}

	public bool IsProfileEditableByMe
	{
		get
		{
			if (m_LoadedProfile != null)
			{
				return m_LoadedProfile.CheckEditPermission(m_MyProfile);
			}
			return false;
		}
	}

	public bool IgnoreUserPrivacy
	{
		get
		{
			return m_IgnoreUserPrivacy;
		}
		set
		{
			m_IgnoreUserPrivacy = value;
		}
	}

	public bool LoadFullProfileOfCurrentUser
	{
		get
		{
			return m_LoadFullProfileOfCurrentUser;
		}
		set
		{
			m_LoadFullProfileOfCurrentUser = value;
		}
	}

	public bool IsError => m_IsMajorError;

	public UserProfile CommonManager
	{
		get
		{
			if (m_ProfileType == ProfileType.User)
			{
				LoadContacts();
				return m_CommonManagerProfile;
			}
			return null;
		}
	}

	public UserProfile[] CommonColleagues
	{
		get
		{
			if (m_ProfileType == ProfileType.User)
			{
				LoadContacts();
				return m_CommonContacts;
			}
			return null;
		}
	}

	public MemberGroup[] CommonMemberships
	{
		get
		{
			if (m_ProfileType == ProfileType.User)
			{
				LoadMemberships();
				return m_CommonMemberships;
			}
			return null;
		}
	}

	public bool IgnoreMajorError { get; set; }

	public bool IsSkyDrivePage { get; set; }

	private bool UsePlaceHolderProfile
	{
		get
		{
			if (IsSkyDrivePage && string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "LoadProfile")) && string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "MaintainUserChrome")) && string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "DocumentsWeHaveInCommon")))
			{
				return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.OneDrivePerf);
			}
			return false;
		}
	}

	public string TypeOfLoader
	{
		set
		{
			try
			{
				m_ProfileTypeSetExplicit = true;
				m_AutodetectProfileType = false;
				ProfileType = (ProfileType)Enum.Parse(typeof(ProfileType), value, ignoreCase: true);
			}
			catch (ArgumentException)
			{
				ProfileType = ProfileType.User;
			}
		}
	}

	public bool Autodetect
	{
		set
		{
			if (SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType") != null)
			{
				TypeOfLoader = SPRequestParameterUtility.GetValue<string>(HttpContext.Current.Request, "ProfileType");
			}
			if (!m_ProfileTypeSetExplicit)
			{
				m_AutodetectProfileType = value;
			}
		}
	}

	public bool IsNewProfileMode
	{
		get
		{
			return m_IsNewProfileMode;
		}
		set
		{
			m_IsNewProfileMode = value;
		}
	}

	internal ProfileValueCollectionBase GetProfileValueCollection(string propertyName)
	{
		if (m_LoadedProfile != null)
		{
			return m_LoadedProfile.GetProfileValueCollection(propertyName);
		}
		return null;
	}

	private IEnumerable<Guid> GetTermGuids(ProfileValueCollectionBase valueCollection)
	{
		foreach (Guid? guid in valueCollection.GetTaxonomyTermIds())
		{
			Guid? guid2 = guid;
			if (guid2.HasValue)
			{
				Guid? guid3 = guid;
				if (guid3.HasValue)
				{
					Guid? guid4 = guid;
					yield return guid4.Value;
				}
			}
		}
	}

	internal void AddTaxonomyTermsToFetch(ProfileValueCollectionBase valueCollection)
	{
		m_termGuids.AddRange(GetTermGuids(valueCollection));
	}

	internal void EnsureTermCollectionCache()
	{
		if (termCollection == null)
		{
			UserProfileApplicationProxy userProfileApplicationProxy = m_UserProfileManager.UserProfileApplicationProxy;
			TaxonomySession taxonomySession = userProfileApplicationProxy.GetTaxonomySession(m_UserProfileManager.PartitionID);
			if (taxonomySession != null)
			{
				termCollection = taxonomySession.GetTerms(m_termGuids.ToArray());
			}
		}
	}

	internal string[] GetTaxonomyTermValues(ProfileValueCollectionBase valueCollection)
	{
		EnsureTermCollectionCache();
		List<string> list = new List<string>();
		if (termCollection != null)
		{
			foreach (Guid termGuid in GetTermGuids(valueCollection))
			{
				Term item = termCollection.GetItem(termGuid);
				if (item != null)
				{
					list.Add(item.Name);
				}
			}
		}
		return list.ToArray();
	}

	internal Term[] GetTaxonomyTerms(ProfileValueCollectionBase valueCollection)
	{
		EnsureTermCollectionCache();
		List<Term> list = new List<Term>();
		if (termCollection != null)
		{
			foreach (Guid termGuid in GetTermGuids(valueCollection))
			{
				Term item = termCollection.GetItem(termGuid);
				if (item != null)
				{
					list.Add(item);
				}
			}
		}
		return list.ToArray();
	}

	internal void AddPersonPropertyToFetch(string propertyName)
	{
		if (HttpContext.Current == null)
		{
			return;
		}
		HashSet<string> hashSet = (HashSet<string>)HttpContext.Current.Items["UserAccountsToFetch"];
		if (hashSet == null)
		{
			hashSet = new HashSet<string>();
		}
		object[] array = ValueEx(propertyName);
		object[] array2 = array;
		foreach (object obj in array2)
		{
			if (obj is string text)
			{
				hashSet.Add(text.ToUpperInvariant());
			}
		}
		HttpContext.Current.Items["UserAccountsToFetch"] = hashSet;
	}

	internal static UserProfile FetchPerson(UserProfileManager userProfileManager, string userAccount)
	{
		if (HttpContext.Current != null)
		{
			HashSet<string> hashSet = (HashSet<string>)HttpContext.Current.Items["UserAccountsToFetch"];
			if (hashSet != null)
			{
				List<UserProfile> list = (List<UserProfile>)HttpContext.Current.Items["UserProfilesFetched"];
				if (list == null)
				{
					long lFailedCount = 0L;
					list = UserProfileCache.GetBulkUserProfilesByAccount(userProfileManager, new List<string>(hashSet), includeNullsForUnresolvableUsers: false, ref lFailedCount);
					HttpContext.Current.Items["UserProfilesFetched"] = list;
				}
				foreach (UserProfile item in list)
				{
					if (userAccount.Equals((string)item["AccountName"].Value, StringComparison.OrdinalIgnoreCase))
					{
						return item;
					}
				}
			}
		}
		return userProfileManager.GetUserProfile(userAccount);
	}

	internal static string[] GetValueCollectionStringRepresentation(ProfileValueCollectionBase valueCollection)
	{
		if (valueCollection == null)
		{
			return null;
		}
		if (valueCollection.ProfileSubtypeProperty.CoreProperty.IsTaxonomic)
		{
			Term[] taxonomyTerms = valueCollection.GetTaxonomyTerms();
			if (taxonomyTerms == null)
			{
				return new string[0];
			}
			return taxonomyTerms.Select((Term i) => i.Name).ToArray();
		}
		List<string> list = new List<string>();
		for (int num = 0; num < valueCollection.Count; num = checked(num + 1))
		{
			list.Add(GetStringRepresentation(new Property(valueCollection.ProfileSubtypeProperty), valueCollection[num]));
		}
		return list.ToArray();
	}

	internal static string GetStringRepresentation(Property prop, object propValue)
	{
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		if (prop.Type.StartsWith("date", StringComparison.OrdinalIgnoreCase))
		{
			DateTime dateTime = (DateTime)propValue;
			try
			{
				switch (prop.Type)
				{
				case "date":
					return SPUtility.FormatDate(SPContext.Current.Web, SPContext.Current.Web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime), (SPDateFormat)1);
				case "date time":
					return SPUtility.FormatDate(SPContext.Current.Web, dateTime, (SPDateFormat)0);
				case "datenoyear":
				{
					DateTime dateTime2 = SPContext.Current.Web.RegionalSettings.TimeZone.LocalTimeToUTC(dateTime);
					return SPUtility.FormatDate(SPContext.Current.Web, dateTime2, (SPDateFormat)4);
				}
				default:
					return null;
				}
			}
			catch
			{
				ULS.SendTraceTag(929640548u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfilePropertyLoader.GetStringRepresentation: Invalid DateTime value, possibly due to calendars being changed.");
				return "#VALUE";
			}
		}
		PropertyDataType propertyDataType = prop.DataTypes[prop.Type];
		if (propertyDataType.IsURL)
		{
			string text = (string)propValue;
			try
			{
				return ServerApplication.GetMappedUrl(text);
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(926036599u, ULSCat.msoulscat_profilepropertyloader_cs, ULSTraceLevel.Medium, "ProfilePropertyLoader.GetStringRepresentation: Invalid URL value '{0}', ignored: {1}.", text, ex);
				return text;
			}
		}
		if (propertyDataType.Name == "timezone")
		{
			if (propValue == null)
			{
				return string.Empty;
			}
			return ((SPTimeZone)propValue).ID.ToString(CultureInfo.InvariantCulture);
		}
		if (propValue == null)
		{
			return string.Empty;
		}
		return propValue.ToString();
	}

	internal static Property GetProperty(ProfileManagerBase objManager, string strPropName)
	{
		return new Property(objManager.DefaultProfileSubtypeProperties.GetPropertyByName(strPropName));
	}

	internal static string ApplyFormattingEx(UserProfileManager objManager, Dictionary<string, object> highlightedProperties, Property prop, object[] propValue, bool ignoreFormat)
	{
		return ApplyFormattingEx(objManager, highlightedProperties, prop, propValue, ignoreFormat, allowLinkToSearch: false);
	}

	internal static string ApplyFormattingEx(ProfileManagerBase objManager, Dictionary<string, object> highlightedProperties, Property prop, object[] propValue, bool ignoreFormat, bool allowLinkToSearch)
	{
		return ApplyFormattingEx(objManager, highlightedProperties, prop, propValue, ignoreFormat, allowLinkToSearch, allowBooleanCheckbox: true);
	}

	internal static string ApplyFormattingEx(ProfileManagerBase objManager, Dictionary<string, object> highlightedProperties, Property prop, object[] propValue, bool ignoreFormat, bool allowLinkToSearch, bool allowBooleanCheckbox)
	{
		//IL_0338: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Expected O, but got Unknown
		StringBuilder stringBuilder = new StringBuilder(4096);
		string text = string.Empty;
		bool flag = false;
		if (propValue == null || prop == null || (!prop.IsMultivalued && propValue.Length != 1))
		{
			return text;
		}
		if (prop.IsAuxiliary)
		{
			return null;
		}
		string type = prop.Type;
		PropertyDataType propertyDataType = objManager.PropertyDataTypes[prop.Type];
		string value = string.Empty;
		if (prop.IsTaxonomic)
		{
			value = Property.GetOutputSeparator(prop.Separator);
			if (propertyDataType.IsHTML)
			{
				return null;
			}
			flag = true;
		}
		if (propertyDataType == null)
		{
			return text;
		}
		bool flag2 = false;
		for (int i = 0; i < propValue.Length; i = checked(i + 1))
		{
			if (prop.MaximumShown > 0 && !flag2 && i >= prop.MaximumShown)
			{
				flag2 = true;
				stringBuilder.Append("<a href='#' onclick=\"javascript:showProperties('" + SPHttpUtility.EcmaScriptStringLiteralEncode(prop.Name) + "', this);return false;\">" + SPHttpUtility.HtmlEncode(StringResourceManager.GetString((LocStringId)6619)) + "</a><span style='display: none;' id='" + SPHttpUtility.HtmlUrlAttributeEncode(prop.Name) + "'>");
			}
			object obj = propValue[i];
			Term term = obj as Term;
			string text2 = ((flag && term != null) ? term.Name : (obj as string));
			if (text2 == null)
			{
				continue;
			}
			text2 = text2.Trim();
			if (ignoreFormat)
			{
				text = SPHttpUtility.HtmlEncode(text2);
			}
			else if (propertyDataType.IsEmail)
			{
				text = "<a href=\"mailto:" + SPHttpUtility.HtmlUrlAttributeEncode(text2) + "\">" + SPHttpUtility.HtmlEncode(text2) + "</a>";
			}
			else if (propertyDataType.IsURL)
			{
				text = "<a href=\"" + SPHttpUtility.HtmlUrlAttributeEncode(text2) + "\">" + SPHttpUtility.HtmlEncode(text2) + "</a>";
			}
			else if (propertyDataType.IsPerson)
			{
				string text3 = text2;
				bool flag3 = false;
				if (text2 != null && text2.Length > 0)
				{
					flag3 = true;
					UserProfileManager userProfileManager = (UserProfileManager)objManager;
					try
					{
						UserProfile userProfile = FetchPerson(userProfileManager, text2);
						text3 = (string)userProfile["PreferredName"].Value;
					}
					catch (UserNotFoundException)
					{
						flag3 = false;
					}
					if (string.IsNullOrEmpty(text3))
					{
						text3 = text2;
					}
				}
				if (flag3)
				{
					string userProfileURL = UserProfileGlobal.GetUserProfileURL("?accountname=", text2);
					text = "<a href=\"" + userProfileURL + "\">" + SPHttpUtility.HtmlEncode(text3) + "</a>";
				}
			}
			else if (type.Equals("boolean", StringComparison.OrdinalIgnoreCase))
			{
				if (allowBooleanCheckbox)
				{
					string text4 = (text2.Equals("True") ? " checked" : "");
					text = "<input type=checkbox" + text4 + " disabled>";
				}
				else
				{
					text = SPHttpUtility.HtmlEncode(text2);
				}
			}
			else if (propertyDataType.IsHTML)
			{
				text = text2;
			}
			else if (propertyDataType.Name == "timezone")
			{
				foreach (SPTimeZone item in (SPBaseCollection)SPRegionalSettings.GlobalTimeZones)
				{
					SPTimeZone val = item;
					if (string.Equals(val.ID.ToString(CultureInfo.InvariantCulture), text2, StringComparison.Ordinal))
					{
						text = val.Description;
						break;
					}
				}
			}
			else
			{
				SPServiceContext current = SPServiceContext.Current;
				UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(current);
				string searchCenterUrl = SearchCommon.GetSearchCenterUrl();
				int peopleResultsScope = proxy.GetPeopleResultsScope(current);
				string text5 = ((peopleResultsScope == -1) ? null : SearchBoxEx.GetScopeAlternateResultsPage(peopleResultsScope));
				if (allowLinkToSearch && prop.IsSearchable && !string.IsNullOrEmpty(searchCenterUrl) && !string.IsNullOrEmpty(text5))
				{
					searchCenterUrl = PersonalSpaceGlobal.EnsureTrailingSlash(searchCenterUrl) + text5 + "?k=";
					string managedPropertyName = prop.ManagedPropertyName;
					if (string.IsNullOrEmpty(managedPropertyName))
					{
						searchCenterUrl = searchCenterUrl + "\"" + SPHttpUtility.UrlKeyValueEncode(text2) + "\"";
					}
					else
					{
						string text6 = searchCenterUrl;
						searchCenterUrl = text6 + SPHttpUtility.UrlKeyValueEncode(managedPropertyName) + ":\"" + SPHttpUtility.UrlKeyValueEncode(text2) + "\"";
					}
					text = string.Format(CultureInfo.InvariantCulture, "<a href='{0}'>{1}</a>", new object[2]
					{
						searchCenterUrl,
						SPHttpUtility.HtmlEncode(text2)
					});
				}
				else
				{
					text = SPHttpUtility.HtmlEncode(text2);
				}
			}
			if (prop.IsTaxonomic)
			{
				if (i > 0)
				{
					stringBuilder.Append(value);
				}
				stringBuilder.Append(text);
			}
			else
			{
				stringBuilder.Append(text);
			}
		}
		if (flag2)
		{
			stringBuilder.Append("</span>");
		}
		string text7 = stringBuilder.ToString();
		if (highlightedProperties.ContainsKey(prop.Name))
		{
			CssRegistration.Register("Themable/portal.css");
			text7 = "<span class='ms-diffchange'>" + text7 + "</span>";
		}
		return text7;
	}

	internal UserProfile GetUserProfileWithOnPremIdentities(string onPremSid, string accountName, string userPrincipalName, string emailAddress, string sipAddress)
	{
		UserProfile userProfile = null;
		if (m_UserProfileManager == null)
		{
			ULS.SendTraceTag(8721948u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Cannot retrieve UserProfile, the UserProfileManager is not initialized.");
			return null;
		}
		try
		{
			if (!string.IsNullOrWhiteSpace(accountName))
			{
				userProfile = m_UserProfileManager.GetUserProfile(accountName);
				if (userProfile == null)
				{
					string value = SPClaimProviderManager.Local.DecodeClaim(accountName).Value;
					if (!string.IsNullOrWhiteSpace(value))
					{
						userProfile = m_UserProfileManager.GetUserProfile(accountName);
					}
				}
			}
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(8721949u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Retrieve UserProfile by AccountName [{0}] failed: {1}", onPremSid, ex.ToString());
		}
		try
		{
			if (userProfile == null && !string.IsNullOrWhiteSpace(userPrincipalName))
			{
				userProfile = m_UserProfileManager.GetUserProfileByEmail(userPrincipalName, doNotResolveToMasterAccount: false, loadFullProfile: true);
			}
		}
		catch (Exception ex2)
		{
			ULS.SendTraceTag(8721950u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Retrieve UserProfile by UserPrincipalName [{0}] failed: {1}", userPrincipalName, ex2.ToString());
		}
		try
		{
			if (userProfile == null && !string.IsNullOrWhiteSpace(emailAddress))
			{
				userProfile = m_UserProfileManager.GetUserProfileByEmail(emailAddress, doNotResolveToMasterAccount: false, loadFullProfile: true);
			}
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(8721951u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Retrieve UserProfile by EmailAddress [{0}] failed: {1}", emailAddress, ex3.ToString());
		}
		try
		{
			if (userProfile == null && !string.IsNullOrWhiteSpace(sipAddress))
			{
				userProfile = m_UserProfileManager.GetUserProfileByEmail(sipAddress, doNotResolveToMasterAccount: false, loadFullProfile: true);
			}
		}
		catch (Exception ex4)
		{
			ULS.SendTraceTag(8721952u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Retrieve UserProfile by SipAddress [{0}] failed: {1}", sipAddress, ex4.ToString());
		}
		return userProfile;
	}

	internal static bool IsHybridUserProfileFlightOn()
	{
		if (SPContext.Current != null)
		{
			return VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.HybridUserProfile);
		}
		return false;
	}

	protected override void OnInit(EventArgs e)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected O, but got Unknown
		SPMonitoredScope val = new SPMonitoredScope("ProfilePropertyLoader.OnInit");
		try
		{
			if (SPServiceContext.Current == (SPServiceContext)null)
			{
				ULS.SendTraceTag(947352417u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "ProfilePropertyLoader expected ServerContext, but no SSP was found: {0}.", SPAlternateUrl.ContextUri.PathAndQuery);
				m_IsMajorError = true;
				base.ErrorText = StringResourceManager.GetString((LocStringId)2038);
				ErrorUtility.RedirectToStandardErrorPage(base.ErrorText);
				return;
			}
			if (!m_IsNewProfileMode && SPAlternateUrl.ContextUri.LocalPath.EndsWith(ProfileAdminCreatePage, StringComparison.InvariantCultureIgnoreCase))
			{
				m_IsNewProfileMode = true;
			}
			string redirectionUrl = string.Empty;
			try
			{
				UserProfileApplicationProxy currentApplicationProxy = CurrentApplicationProxy;
				Guid currentPartitionId = CurrentPartitionId;
				ProfileLoader profileLoader = ProfileLoader.GetProfileLoader(currentApplicationProxy, currentPartitionId, m_IgnoreUserPrivacy);
				profileLoader.LoadFullProfile = LoadFullProfileOfCurrentUser;
				UserProfileManager = profileLoader.GetUserProfileManager();
				OrganizationProfileManager = new OrganizationProfileManager(currentApplicationProxy, currentPartitionId);
				m_MyProfile = profileLoader.GetUserProfile(bCreateIfNotExist: true, UsePlaceHolderProfile);
				if (LoadRequestedProfile(out redirectionUrl) == null)
				{
					if (m_IsNewProfileMode)
					{
						m_IsMajorError = false;
					}
					else
					{
						m_IsMajorError = true;
					}
				}
			}
			catch (UnauthorizedAccessException ex)
			{
				ULS.SendTraceTag(2451594u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception loading user profile ({0}): {1}.", SPAlternateUrl.ContextUri.PathAndQuery, ex.ToString());
				redirectionUrl = ResourceFilePath.LayoutsPageUrlWithSubWeb("AccessDenied.aspx");
			}
			catch (UpdateReadOnlyDatabaseException ex2)
			{
				redirectionUrl = GetRedirectFromSourceParam();
				ULS.SendTraceTag(1667675u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception occurred loading user profile ({0}): {1}.", SPAlternateUrl.ContextUri.PathAndQuery, ex2);
				base.ErrorText = StringResourceManager.GetString((LocStringId)2099);
			}
			catch (Exception ex3)
			{
				redirectionUrl = GetRedirectFromSourceParam();
				ULS.SendTraceTag(929640546u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception occurred loading user profile ({0}): {1}.", SPAlternateUrl.ContextUri.PathAndQuery, ex3);
				if (SPContext.Current.Web != null)
				{
					base.ErrorText = SPUtility.GetLocalizedString("$Resources:core,UPADownMessage", (string)null, checked((uint)SPContext.Current.Web.UICulture.LCID));
				}
				else
				{
					base.ErrorText = StringResourceManager.GetString((LocStringId)2037);
				}
				base.ErrorColor = ErrorColorType.yellow;
			}
			if (!IsSPOHybridRequest())
			{
				if (!string.IsNullOrEmpty(redirectionUrl))
				{
					m_IsMajorError = true;
					if (string.IsNullOrEmpty(base.ErrorText))
					{
						base.ErrorText = StringResourceManager.GetString((LocStringId)2034);
					}
					SPUtility.Redirect(redirectionUrl, (SPRedirectFlags)64, HttpContext.Current);
				}
				if (!string.IsNullOrEmpty(base.ErrorText))
				{
					if (IgnoreMajorError)
					{
						ULS.SendTraceTag(4235992u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Unexpected, "User Profile loading error: {0}.", base.ErrorText);
					}
					else
					{
						m_IsMajorError = true;
						ErrorUtility.RedirectToStandardErrorPage(base.ErrorText);
					}
				}
			}
			base.OnInit(e);
		}
		finally
		{
			((IDisposable)val)?.Dispose();
		}
	}

	private static string GetRedirectFromSourceParam()
	{
		HttpRequest request = HttpContext.Current.Request;
		if (!string.IsNullOrEmpty(SPRequestParameterUtility.GetValue<string>(request, "Source")))
		{
			return SPRequestParameterUtility.GetValue<string>(request, "Source");
		}
		return string.Empty;
	}

	[Obsolete("This method is no longer supported.")]
	private void LoadRequestedOrganizationProfile(out string redirectionUrl)
	{
		redirectionUrl = null;
		if (m_AutodetectProfileType || m_ProfileType == ProfileType.Organization)
		{
			OrganizationProfile organizationProfile = null;
			redirectionUrl = null;
			HttpRequest request = HttpContext.Current.Request;
			if (SPRequestParameterUtility.GetValue<string>(request, "ID") != null)
			{
				long value = SPRequestParameterUtility.GetValue<long?>(request, "ID").Value;
				organizationProfile = m_OrganizationProfileManager.GetOrganizationProfile(value);
			}
			else if (SPRequestParameterUtility.GetValue<string>(request, "guid") != null)
			{
				Guid value2 = SPRequestParameterUtility.GetValue<Guid?>(request, "guid").Value;
				organizationProfile = m_OrganizationProfileManager.GetOrganizationProfile(value2);
			}
			if (organizationProfile == null || !organizationProfile.IsValid)
			{
				organizationProfile = m_OrganizationProfileManager.RootOrganization;
			}
			if (organizationProfile != null)
			{
				ProfileType = ProfileType.Organization;
				m_LoadedProfile = organizationProfile;
			}
		}
	}

	private void LoadRequestedUserProfile(out string redirectionUrl)
	{
		uint startTag = TaggingUtilities.ReserveTag(5592973u);
		uint successTag = TaggingUtilities.ReserveTag(5592974u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(5592975u);
		string scenarioName = "GetUserProfile_LoadRequestedUserProfile";
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		redirectionUrl = null;
		if (!m_AutodetectProfileType && m_ProfileType != ProfileType.User)
		{
			return;
		}
		UserProfile userProfile = null;
		redirectionUrl = null;
		try
		{
			HttpRequest request = HttpContext.Current.Request;
			if (ServerApplication.IsSPO)
			{
				userProfile = TryLoadHybridUserProfile();
			}
			if (userProfile == null)
			{
				if (SPRequestParameterUtility.GetValue<string>(request, "accountname") != null)
				{
					ULS.SendTraceTag(18916363u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Looking up user using accountname.");
					string value = SPRequestParameterUtility.GetValue<string>(request, "accountname");
					userProfile = ((!((string)m_MyProfile["AccountName"].Value).Equals(value, StringComparison.OrdinalIgnoreCase)) ? m_UserProfileManager.GetUserProfile(value, doNotResolveToMasterAccount: false, loadFullProfile: true, loadColleagueRecordIds: true) : m_MyProfile);
				}
				else if (SPRequestParameterUtility.GetValue<string>(request, "guid") != null)
				{
					ULS.SendTraceTag(18916364u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Looking up user using guid.");
					Guid value2 = SPRequestParameterUtility.GetValue<Guid?>(request, "guid").Value;
					userProfile = ((!m_MyProfile.ID.Equals(value2)) ? m_UserProfileManager.GetUserProfile(value2, loadFullProfile: true) : m_MyProfile);
				}
				else if (SPRequestParameterUtility.GetValue<string>(request, "sid") != null)
				{
					ULS.SendTraceTag(18916365u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Looking up user using sid.");
					string value3 = SPRequestParameterUtility.GetValue<string>(request, "sid");
					byte[] array = Helpers.ConvertStringToSid(value3);
					userProfile = ((!UserProfileGlobal.ByteValueEquals(m_MyProfile.BinaryID, array)) ? m_UserProfileManager.GetUserProfile(array, loadFullProfile: true, loadColleagueRecordIds: true) : m_MyProfile);
				}
				else if (SPRequestParameterUtility.GetValue<string>(request, "preferredname") != null)
				{
					ULS.SendTraceTag(18916366u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Looking up user using preferredname.");
					redirectionUrl = ResourceFilePath.LayoutsPageUrlWithSubWeb("SelectUser.aspx") + "?preferredname=" + HttpUtility.UrlEncode(SPRequestParameterUtility.GetValue<string>(request, "preferredname"));
				}
				else if (SPRequestParameterUtility.GetValue<string>(request, "user") != null)
				{
					ULS.SendTraceTag(18916367u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Looking up user using user.");
					if (!SPKillSwitch.IsActivated(QuickRedirectToProfileKillSwitch, "4/26/2016", "FASTFX_LiveProfile") && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.ProfileExperienceInDelve))
					{
						userProfile = MySitePublicWebPartPage.TryLoadUserProfileFromHttpUserParameter();
						if (userProfile != null)
						{
							ULS.SendTraceTag(18916368u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "Loaded user profile from 'user' parameter.");
							MySitePublicWebPartPage.GetRedirectUrl(userProfile, out redirectionUrl);
						}
						else
						{
							ULS.SendTraceTag(18916369u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Loaded user profile from 'user' parameter, but casting failed.");
						}
					}
					if (userProfile == null)
					{
						string text = string.Empty;
						if (SPRequestParameterUtility.GetValue<string>(request, "sr") != null)
						{
							text = "&sr=" + SPRequestParameterUtility.GetValue<string>(request, "sr");
						}
						redirectionUrl = ResourceFilePath.LayoutsPageUrlWithSubWeb("SelectUser.aspx") + "?user=" + HttpUtility.UrlEncode(SPRequestParameterUtility.GetValue<string>(request, "user")) + text;
					}
				}
				else if (SPRequestParameterUtility.GetValue<string>(request, "aadObjectId") != null)
				{
					Guid value4 = SPRequestParameterUtility.GetValue<Guid>(request, "aadObjectId");
					MySitePublicWebPartPage.GetRedirectUrl(value4, out redirectionUrl);
				}
				else if (!m_IsNewProfileMode)
				{
					SPSite site = SPContext.Current.Site;
					if (site.RootWeb.WebTemplateId == 21)
					{
						userProfile = TryLoadUserProfileForSiteOwner(site);
					}
					if (userProfile == null)
					{
						userProfile = m_MyProfile;
					}
				}
			}
			if (userProfile != null)
			{
				ProfileType = ProfileType.User;
				m_LoadedProfile = userProfile;
				if (SPRequestParameterUtility.GetValue<string>(request, "Highlight") != null)
				{
					DateTime date = DateTime.UtcNow.Subtract(TimeSpan.FromDays(3.0));
					UserProfileChangeQuery userProfileChangeQuery = new UserProfileChangeQuery(AllChangeObjectTypes: false, AllChangeTypes: true);
					UserProfileChangeToken changeTokenStart = new UserProfileChangeToken(date);
					userProfileChangeQuery.ChangeTokenStart = changeTokenStart;
					userProfileChangeQuery.Anniversary = true;
					userProfileChangeQuery.SingleValueProperty = true;
					userProfileChangeQuery.MultiValueProperty = true;
					userProfileChangeQuery.DistributionListMembership = true;
					userProfileChangeQuery.SiteMembership = true;
					userProfileChangeQuery.UpdateMetadata = false;
					UserProfileChangeCollection changes = userProfile.GetChanges(userProfileChangeQuery);
					foreach (UserProfileChange item in changes)
					{
						if (item is UserProfilePropertyValueChange)
						{
							UserProfilePropertyValueChange userProfilePropertyValueChange = (UserProfilePropertyValueChange)item;
							if (!HighlightedProfileProperties.ContainsKey(userProfilePropertyValueChange.ProfileProperty.Name))
							{
								HighlightedProfileProperties.Add(userProfilePropertyValueChange.ProfileProperty.Name, null);
							}
						}
						else if (item is UserProfileMembershipChange)
						{
							UserProfileMembershipChange userProfileMembershipChange = (UserProfileMembershipChange)item;
							if (!HighlightedMemberships.ContainsKey(userProfileMembershipChange.MemberGroupId))
							{
								HighlightedMemberships.Add(userProfileMembershipChange.MemberGroupId, null);
							}
						}
					}
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (UserNotFoundException ex)
		{
			sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(5592976u), "GetUserProfile_LoadRequestedUserProfile User Not Found");
			ULS.SendTraceTag(2451595u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "Exception in LoadRequestedUserProfile: ({0})", ex.ToString());
			redirectionUrl = GetRedirectFromSourceParam();
			base.ErrorText = StringResourceManager.GetString((LocStringId)2034);
		}
	}

	private UserProfile TryLoadHybridUserProfile()
	{
		if (!IsSPOHybridRequest() || !IsHybridUserProfileFlightOn())
		{
			return null;
		}
		HttpRequest request = HttpContext.Current.Request;
		string value = SPRequestParameterUtility.GetValue<string>(request, "SourceVersion");
		ULS.SendTraceTag(8721953u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Verbose, "Got Redirection Request From OnPrem Version: {0}.", value);
		if (value == "SP15")
		{
			SPReliabilityMonitorBase.WriteUsageTag(8721954u, "Got Redirection Request From OnPrem 15", null, default(Guid), new Dictionary<string, object> { { "HybridUserProfileOnPremVersion", value } });
		}
		else if (value == "SP16")
		{
			SPReliabilityMonitorBase.WriteUsageTag(8721955u, "Got Redirection Request From OnPrem 16", null, default(Guid), new Dictionary<string, object> { { "HybridUserProfileOnPremVersion", value } });
		}
		string value2 = SPRequestParameterUtility.GetValue<string>(request, "AccountName");
		string value3 = SPRequestParameterUtility.GetValue<string>(request, "Sid");
		string value4 = SPRequestParameterUtility.GetValue<string>(request, "UPN");
		string value5 = SPRequestParameterUtility.GetValue<string>(request, "Email");
		string value6 = SPRequestParameterUtility.GetValue<string>(request, "SipAddress");
		return GetUserProfileWithOnPremIdentities(value3, value2, value4, value5, value6);
	}

	private bool IsSPOHybridRequest()
	{
		if (!ServerApplication.IsSPO)
		{
			return false;
		}
		HttpRequest request = HttpContext.Current.Request;
		string value = SPRequestParameterUtility.GetValue<string>(request, "SourceVersion");
		return !string.IsNullOrWhiteSpace(value);
	}

	private UserProfile TryLoadUserProfileForSiteOwner(SPSite site)
	{
		UserProfile result = null;
		string text = (string)m_MyProfile["PersonalSpace"].Value;
		text = ((text != null) ? PersonalSpaceGlobal.EnsureTrailingSlash(text) : string.Empty);
		bool flag = PersonalSpaceGlobal.EnsureTrailingSlash(site.ServerRelativeUrl).Equals(text, StringComparison.OrdinalIgnoreCase);
		if (!flag && string.IsNullOrEmpty(text) && UsePlaceHolderProfile && SPContext.Current != null && SPContext.Current.Web != null && SPContext.Current.Web.CurrentUser != null && SPContext.Current.Web.CurrentUser.IsSiteAuditor)
		{
			flag = true;
		}
		if (flag)
		{
			result = m_MyProfile;
		}
		else
		{
			try
			{
				string strAccountName = (UsePlaceHolderProfile ? (m_MyProfile.AccountName + " ") : SPSUserUtils.GetSiteOwnerLoginName(site.ID, site.SystemAccount.UserToken));
				result = m_UserProfileManager.GetUserProfile(strAccountName, doNotResolveToMasterAccount: false, loadFullProfile: true, loadColleagueRecordIds: true, UsePlaceHolderProfile);
			}
			catch (UserNotFoundException ex)
			{
				ULS.SendTraceTag(2421914u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.Medium, "ProfilePropertyLoader.LoadRequestedUserProfile: Failed to load profile for owner of personal site. Exception: {0}", ex.ToString());
			}
		}
		return result;
	}

	protected ProfileBase LoadRequestedProfile(out string redirectionUrl)
	{
		redirectionUrl = null;
		if (!m_AutodetectProfileType)
		{
			LoadRequestedProfileType(m_ProfileType, out redirectionUrl);
		}
		else
		{
			foreach (ProfileType value in Enum.GetValues(typeof(ProfileType)))
			{
				if (value != ProfileType.User)
				{
					LoadRequestedProfileType(value, out redirectionUrl);
					if (m_LoadedProfile != null)
					{
						break;
					}
				}
			}
			if (m_LoadedProfile == null)
			{
				LoadRequestedProfileType(ProfileType.User, out redirectionUrl);
			}
		}
		return m_LoadedProfile;
	}

	private void LoadMemberships()
	{
		if (ProfileLoaded == null || fMembershipsLoaded)
		{
			return;
		}
		if (!IsSelf)
		{
			m_CommonMemberships = ProfileLoaded.Memberships.GetCommonMemberships();
			MemberGroup[] commonMemberships = m_CommonMemberships;
			foreach (MemberGroup memberGroup in commonMemberships)
			{
				m_MembershipsDisplayed.Add(memberGroup.Id, null);
			}
		}
		fMembershipsLoaded = true;
	}

	private void LoadContacts()
	{
		if (ProfileLoaded == null || fContactsLoaded)
		{
			return;
		}
		ColleagueManager colleagues = ProfileLoaded.Colleagues;
		if (!IsSelf)
		{
			m_CommonManagerProfile = ProfileLoaded.GetCommonManager();
			if (m_CommonManagerProfile != null && m_ContactsDisplayed[m_CommonManagerProfile.ID] == null)
			{
				m_ContactsDisplayed[m_CommonManagerProfile.ID] = ContactDisplayPart.CommonManager;
			}
			m_CommonContacts = colleagues.GetCommonColleagues(MySiteHostCompatibilityVersion);
			UserProfile[] commonContacts = m_CommonContacts;
			foreach (UserProfile userProfile in commonContacts)
			{
				if (m_ContactsDisplayed[userProfile.ID] == null)
				{
					m_ContactsDisplayed[userProfile.ID] = ContactDisplayPart.CommonContacts;
				}
			}
		}
		fContactsLoaded = true;
	}

	private void SetTypeSpecificProperties()
	{
		m_LoadedProfileManager = null;
		switch (m_ProfileType)
		{
		case ProfileType.Organization:
			m_LoadedProfileManager = m_OrganizationProfileManager;
			break;
		case ProfileType.User:
			m_LoadedProfileManager = m_UserProfileManager;
			break;
		default:
			new UserProfileException(StringResourceManager.GetString((LocStringId)7656));
			break;
		}
	}

	private void LoadRequestedProfileType(ProfileType type, out string redirectionUrl)
	{
		redirectionUrl = null;
		switch (type)
		{
		case ProfileType.User:
			LoadRequestedUserProfile(out redirectionUrl);
			break;
		case ProfileType.Organization:
			LoadRequestedOrganizationProfile(out redirectionUrl);
			break;
		default:
			new UserProfileException(StringResourceManager.GetString((LocStringId)7656));
			break;
		}
	}

	private string ProfileTypeUserEditPage(ProfileType type)
	{
		switch (type)
		{
		case ProfileType.User:
			return "EditProfile.aspx";
		case ProfileType.Organization:
			return "EditOrgProfile.aspx";
		default:
			new UserProfileException(StringResourceManager.GetString((LocStringId)7656));
			return null;
		}
	}

	internal string ProfileTypeAdminEditPage(ProfileType type)
	{
		switch (type)
		{
		case ProfileType.User:
			return "ProfAdminEdit.aspx";
		case ProfileType.Organization:
			return "OrgAdminEdit.aspx";
		default:
			new UserProfileException(StringResourceManager.GetString((LocStringId)7656));
			return null;
		}
	}

	internal string ProfileTypeAdminCreatePage(ProfileType type, bool redirectToProfileOnSave)
	{
		switch (type)
		{
		case ProfileType.User:
			return "ProfNew.aspx";
		case ProfileType.Organization:
			if (m_LoadedProfile != null)
			{
				return "OrgNew.aspx?ParentType=" + m_LoadedProfile.ProfileType.ToString() + "&ParentID=" + m_LoadedProfile.RecordId.ToString(CultureInfo.InvariantCulture) + (redirectToProfileOnSave ? ("&RedirectToProfileOnSave=" + bool.TrueString) : "");
			}
			return "OrgNew.aspx" + (redirectToProfileOnSave ? ("?RedirectToProfileOnSave=" + bool.TrueString) : "");
		default:
			new UserProfileException(StringResourceManager.GetString((LocStringId)7656));
			return null;
		}
	}

	internal string ProfileTypeUserEditUrl(ProfileType type)
	{
		switch (type)
		{
		case ProfileType.User:
			return "EditProfile.aspx";
		case ProfileType.Organization:
			return "EditOrgProfile.aspx?ID=" + m_LoadedProfile.RecordId.ToString(CultureInfo.InvariantCulture) + "&ProfileType=Organization";
		default:
			new UserProfileException(StringResourceManager.GetString((LocStringId)7656));
			return null;
		}
	}

	public string DisplayName(string strPropName)
	{
		return DisplayName(m_LoadedProfileManager, strPropName);
	}

	internal static string DisplayName(ProfileManagerBase objManager, string strPropName)
	{
		if (objManager != null)
		{
			Property property = GetProperty(objManager, strPropName);
			if (property == null)
			{
				return StringResourceManager.GetString((LocStringId)2035);
			}
			if (property.IsSection)
			{
				return property.Name;
			}
			return property.DisplayName;
		}
		return string.Empty;
	}

	public object[] ValueEx(string strPropName)
	{
		return GetValueCollectionStringRepresentation(GetProfileValueCollection(strPropName));
	}

	public Property GetProperty(string strPropName)
	{
		return new Property(m_LoadedProfileManager.DefaultProfileSubtypeProperties.GetPropertyByName(strPropName));
	}

	public string ApplyFormattingEx(Property prop, object[] propValue)
	{
		return ApplyFormattingEx(m_LoadedProfileManager, HighlightedProfileProperties, prop, propValue, ignoreFormat: false, allowLinkToSearch: false);
	}

	public string ApplyFormattingEx(Property prop, object[] propValue, bool ignoreFormat)
	{
		return ApplyFormattingEx(m_LoadedProfileManager, HighlightedProfileProperties, prop, propValue, ignoreFormat, allowLinkToSearch: false);
	}

	public static Control FindControl(Page objPage, Type controlType)
	{
		if (objPage == null)
		{
			return null;
		}
		return FindControlHelper(objPage.Controls, controlType);
	}

	public static Control FindControlHelper(ControlCollection cRoot, Type controlType)
	{
		if (cRoot == null)
		{
			return null;
		}
		Control control = null;
		foreach (Control item in cRoot)
		{
			if (item == null)
			{
				continue;
			}
			if (item.GetType().Equals(controlType))
			{
				control = item;
				break;
			}
			if (item.HasControls())
			{
				control = FindControlHelper(item.Controls, controlType);
				if (control != null)
				{
					break;
				}
			}
		}
		return control;
	}

	public static ProfilePropertyLoader FindLoader(Page objPage)
	{
		ProfilePropertyLoader profilePropertyLoader = (ProfilePropertyLoader)HttpContext.Current.Items["ProfilePropertyLoader"];
		if (objPage == null)
		{
			return null;
		}
		if (profilePropertyLoader == null)
		{
			profilePropertyLoader = (ProfilePropertyLoader)FindControl(objPage, typeof(ProfilePropertyLoader));
			if (profilePropertyLoader == null)
			{
				profilePropertyLoader = (ProfilePropertyLoader)objPage.FindControl("m_objLoader");
			}
			if (profilePropertyLoader != null)
			{
				HttpContext.Current.Items["ProfileProfileLoader"] = profilePropertyLoader;
			}
		}
		return profilePropertyLoader;
	}

	public static UserProfile GetPageProfile(Page page)
	{
		ProfilePropertyLoader profilePropertyLoader = FindLoader(page);
		return (page is IPersonalPage personalPage) ? personalPage.Profile : profilePropertyLoader?.ProfileLoaded;
	}
}
