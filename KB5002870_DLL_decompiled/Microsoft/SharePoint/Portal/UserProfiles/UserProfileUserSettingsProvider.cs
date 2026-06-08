using System;
using System.Globalization;
using System.Security.Permissions;
using Microsoft.Office.Server.Administration;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.UserProfiles;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Portal.ClaimProviders;
using Microsoft.SharePoint.Security;

namespace Microsoft.SharePoint.Portal.UserProfiles;

[SharePointPermission(SecurityAction.InheritanceDemand, ObjectModel = true)]
[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
public class UserProfileUserSettingsProvider : SPUserSettingsProvider
{
	internal const string _langFollowDisplayLanguages = "ui-ui";

	internal const string _userSettingsProviderName = "User Profile User Settings Provider";

	private const string SHAREPOINT_SYSTEM_LOGIN = "SHAREPOINT\\system";

	public override string Name => "User Profile User Settings Provider";

	private static UserProfile GetUserProfileForSPUser(object providerContext, SPUser user)
	{
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		//IL_0129: Expected O, but got Unknown
		uint startTag = TaggingUtilities.ReserveTag(5592962u);
		uint successTag = TaggingUtilities.ReserveTag(5592963u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(5592964u);
		string scenarioName = "GetUserProfile_GetUserProfileForSPUser";
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		if (user == null)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592965u), "User equals null");
			throw new ArgumentNullException("user");
		}
		if (providerContext is UserProfile userProfile && userProfile.AccountName.Equals(((SPPrincipal)user).LoginName, StringComparison.CurrentCultureIgnoreCase))
		{
			sPReliabilityMonitor.Success();
			return userProfile;
		}
		string text = ((SPPrincipal)user).LoginName;
		if (((SPPrincipal)user).ParentWeb == null || string.IsNullOrEmpty(((SPPrincipal)user).ParentWeb.Url))
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592966u), "User does not have a parent web.");
			ULS.SendTraceTag(820575u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "User '{0}' does not have a parent web.", new object[1] { ((SPPrincipal)user).LoginName }));
			return null;
		}
		if (string.Compare(text, "SHAREPOINT\\system", StringComparison.OrdinalIgnoreCase) == 0)
		{
			SPSite val = new SPSite(((SPPrincipal)user).ParentWeb.Site.ID);
			try
			{
				SPWebApplication webApplication = val.WebApplication;
				text = ((SPProcessIdentity)webApplication.ApplicationPool).ManagedAccount.Username;
			}
			finally
			{
				((IDisposable)val)?.Dispose();
			}
		}
		SPServiceContext serviceContextFromUri = ClaimProvider.GetServiceContextFromUri(new Uri(((SPPrincipal)user).ParentWeb.Url));
		if ((SPServiceContext)null == serviceContextFromUri)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592967u), "serviceContext equals null");
			return null;
		}
		UserProfileApplicationProxy proxy = UserProfileApplicationProxy.GetProxy(serviceContextFromUri);
		if ((SPPersistedObject)null == (SPPersistedObject)(object)proxy)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592968u), "upaProxy equals null");
			return null;
		}
		UserProfileManager userProfileManager = new UserProfileManager(serviceContextFromUri);
		UserProfile result;
		try
		{
			result = userProfileManager.GetUserProfile(text);
		}
		catch (UserNotFoundException)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(5592969u), "User Not Found");
			ULS.SendTraceTag(820576u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.VerboseEx, string.Format(CultureInfo.InvariantCulture, "User '{0}' does not exist in the user profile database.", new object[1] { ((SPPrincipal)user).LoginName }));
			result = null;
		}
		sPReliabilityMonitor.Success();
		return result;
	}

	private static string GetUserProfilePropertyFromSettingsProperty(SPUserSettingsProperty prop)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected I4, but got Unknown
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Expected I4, but got Unknown
		return (prop - 100) switch
		{
			0 => "SPS-RegionalSettings-FollowWeb", 
			1 => "SPS-TimeZone", 
			2 => "SPS-Time24", 
			3 => "SPS-Locale", 
			4 => "SPS-AdjustHijriDays", 
			5 => "SPS-CalendarType", 
			6 => "SPS-AltCalendarType", 
			7 => "SPS-ShowWeeks", 
			8 => "SPS-WorkDays", 
			9 => "SPS-WorkDayStartHour", 
			10 => "SPS-WorkDayEndHour", 
			11 => "SPS-FirstDayOfWeek", 
			12 => "SPS-FirstWeekOfYear", 
			13 => "SPS-RegionalSettings-Initialized", 
			_ => (prop - 200) switch
			{
				0 => "SPS-MUILanguages", 
				1 => "SPS-ContentLanguages", 
				_ => throw new NotSupportedException(), 
			}, 
		};
	}

	public override bool IsValid()
	{
		if (SPServiceContext.Current == (SPServiceContext)null)
		{
			ULS.SendTraceTag(2214037u, ULSCat.msoulscat_SPS_UserProfiles, ULSTraceLevel.High, "SPServiceContext.Current is null in UserProfileUserSettingsProvider::IsValid()");
			return false;
		}
		return UserProfileApplicationProxy.IsAvailable(SPServiceContext.Current);
	}

	protected override bool FillUserSettingsEditorUri(object providerContext, SPUser user, string source, out string userSettingsEditorUri)
	{
		UserProfile userProfileForSPUser = GetUserProfileForSPUser(providerContext, user);
		if (SPServiceContext.Current != (SPServiceContext)null)
		{
			userSettingsEditorUri = UserProfileGlobal.GetEditProfileUrl(SPServiceContext.Current, source);
		}
		else
		{
			userSettingsEditorUri = UserProfileGlobal.GetEditProfileUrl(userProfileForSPUser, (SPUserSettingsProvider)(object)this);
		}
		return !string.IsNullOrEmpty(userSettingsEditorUri);
	}

	protected override bool FillIsUserSettingsInitialized(object providerContext, SPUser user, out bool isUserRegionalSettingsInitialized)
	{
		bool result = true;
		UserProfile userProfileForSPUser = GetUserProfileForSPUser(providerContext, user);
		if (userProfileForSPUser != null)
		{
			isUserRegionalSettingsInitialized = (bool)userProfileForSPUser["SPS-RegionalSettings-Initialized"].Value;
		}
		else
		{
			isUserRegionalSettingsInitialized = false;
			result = false;
		}
		return result;
	}

	protected override bool FillUserSettingsPropertyValue(object providerContext, SPUser user, SPUserSettingsProperty property, out object value)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Invalid comparison between Unknown and I4
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Invalid comparison between Unknown and I4
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		value = null;
		UserProfile userProfileForSPUser = GetUserProfileForSPUser(providerContext, user);
		if (userProfileForSPUser != null)
		{
			if ((int)property == 100 && userProfileForSPUser[GetUserProfilePropertyFromSettingsProperty(property)].Count == 0)
			{
				value = true;
			}
			else
			{
				value = userProfileForSPUser[GetUserProfilePropertyFromSettingsProperty(property)].Value;
			}
			if ((int)property == 201 && value != null && "ui-ui".Equals(value.ToString(), StringComparison.OrdinalIgnoreCase))
			{
				value = userProfileForSPUser[GetUserProfilePropertyFromSettingsProperty(property)].Value;
			}
			result = true;
		}
		return result;
	}

	protected override bool FillProviderContext(SPUser user, out object providerContext)
	{
		providerContext = GetUserProfileForSPUser(null, user);
		return true;
	}

	protected override bool FillIsUserSettingsPropertyEditable(object providerContext, SPUser user, SPUserSettingsProperty property, out bool isUserEditable)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		bool result = false;
		isUserEditable = false;
		UserProfile userProfileForSPUser = GetUserProfileForSPUser(providerContext, user);
		if (userProfileForSPUser != null)
		{
			ProfileSubtypeProperty propertyByName = userProfileForSPUser.ProfileSubtype.Properties.GetPropertyByName(GetUserProfilePropertyFromSettingsProperty(property));
			isUserEditable = propertyByName.IsUserEditable;
			result = true;
		}
		return result;
	}

	protected override bool UpdateUserSettingsProperties(object providerContext, SPUser user, SPUserSettingsProperty[] properties, object[] values)
	{
		uint startTag = TaggingUtilities.ReserveTag(5592970u);
		uint successTag = TaggingUtilities.ReserveTag(5592971u);
		uint unexpectedFailureTag = TaggingUtilities.ReserveTag(5592972u);
		string scenarioName = "EditUserProfile_UpdateUserSettingsProperties";
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor(scenarioName, startTag, successTag, unexpectedFailureTag, (SPLogType)0);
		bool result = false;
		UserProfile userProfileForSPUser = GetUserProfileForSPUser(providerContext, user);
		if (userProfileForSPUser != null)
		{
			for (int i = 0; i < properties.Length; i = checked(i + 1))
			{
				UserProfileValueCollection userProfileValueCollection = userProfileForSPUser[GetUserProfilePropertyFromSettingsProperty(properties[i])];
				userProfileValueCollection.Value = values[i];
			}
			userProfileForSPUser.Commit();
			sPReliabilityMonitor.Success();
			result = true;
		}
		sPReliabilityMonitor.Success();
		return result;
	}
}
