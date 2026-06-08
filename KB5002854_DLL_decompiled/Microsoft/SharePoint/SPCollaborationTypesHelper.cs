using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint;

internal static class SPCollaborationTypesHelper
{
	private delegate bool IsValidEnum<EnumType>(EnumType enumValue);

	private class PrefixSharingMap<EnumType> : Dictionary<string, EnumType> where EnumType : struct
	{
		private const char separator = '#';

		private SPSiteSubscription siteSubscription;

		private string propertyName;

		private IsValidEnum<EnumType> enumValidator;

		private PrefixSharingMap(SPSiteSubscription siteSubscription, string propertyName, IsValidEnum<EnumType> enumValidator = null)
		{
			this.siteSubscription = siteSubscription;
			this.propertyName = propertyName;
			this.enumValidator = enumValidator;
		}

		private static PrefixSharingMap<EnumType> Deserialize(string serializedMap, SPSiteSubscription siteSubscription, string propertyName, IsValidEnum<EnumType> enumValidator = null)
		{
			PrefixSharingMap<EnumType> prefixSharingMap = null;
			if (serializedMap != null)
			{
				string[] array = serializedMap.Split(new char[1] { '#' }, StringSplitOptions.None);
				if (array.Length % 2 == 1)
				{
					prefixSharingMap = new PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
					int num = (array.Length - 1) / 2;
					for (int i = 0; i < num; i++)
					{
						string key = array[i * 2];
						string value = array[i * 2 + 1];
						EnumType result = default(EnumType);
						if (!Enum.TryParse<EnumType>(value, out result))
						{
							prefixSharingMap = null;
							break;
						}
						if (enumValidator != null && !enumValidator(result))
						{
							prefixSharingMap = null;
							break;
						}
						prefixSharingMap[key] = result;
					}
				}
			}
			return prefixSharingMap;
		}

		private string SerializeToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			using (Enumerator enumerator = GetEnumerator())
			{
				while (enumerator.MoveNext())
				{
					KeyValuePair<string, EnumType> current = enumerator.Current;
					if (enumValidator != null && !enumValidator(current.Value))
					{
						string output = string.Concat("Unexpected sharing setting for this type of site: \"", current.Value, "\"");
						ULS.SendTraceTag(2476040u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
					}
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", current.Key, '#', current.Value.ToString(), '#');
				}
			}
			return stringBuilder.ToString();
		}

		internal static PrefixSharingMap<EnumType> Deserialize(SPSiteSubscription siteSubscription, string propertyName, IsValidEnum<EnumType> enumValidator = null)
		{
			return Deserialize(siteSubscription, propertyName, TenantSettingsReadMode.RequestCache, enumValidator);
		}

		internal static PrefixSharingMap<EnumType> Deserialize(SPSiteSubscription siteSubscription, string propertyName, TenantSettingsReadMode readMode, IsValidEnum<EnumType> enumValidator = null)
		{
			PrefixSharingMap<EnumType> result = null;
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (subscriptionSettings.TryGetProperty(propertyName, out string value))
				{
					string text = value;
					PrefixSharingMap<EnumType> prefixSharingMap = Deserialize(text, siteSubscription, propertyName, enumValidator);
					if (prefixSharingMap == null)
					{
						string output = "Incorrect prefix sharing map: \"" + text + "\"";
						ULS.SendTraceTag(23367749u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
						result = new PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
					}
					else
					{
						result = prefixSharingMap;
					}
				}
				else
				{
					result = new PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
				}
			});
			return result;
		}

		internal static PrefixSharingMap<EnumType> Deserialize(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, string propertyName, IsValidEnum<EnumType> enumValidator = null)
		{
			PrefixSharingMap<EnumType> prefixSharingMap = null;
			if (subscriptionSettings.TryGetProperty(propertyName, out string value))
			{
				string text = value;
				PrefixSharingMap<EnumType> prefixSharingMap2 = Deserialize(text, siteSubscription, propertyName, enumValidator);
				if (prefixSharingMap2 == null)
				{
					string output = "Incorrect prefix sharing map: \"" + text + "\"";
					ULS.SendTraceTag(22857631u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
					return new PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
				}
				return prefixSharingMap2;
			}
			return new PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
		}

		internal static PrefixSharingMap<EnumType> DeserializeCached(SPSiteSubscription siteSubscription, string propertyName, IsValidEnum<EnumType> enumValidator = null)
		{
			PrefixSharingMap<EnumType> result = null;
			GetSiteSubscriptionPropertyCached(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (subscriptionSettings.TryGetProperty(propertyName, out string value))
				{
					string text = value;
					PrefixSharingMap<EnumType> prefixSharingMap = Deserialize(text, siteSubscription, propertyName, enumValidator);
					if (prefixSharingMap == null)
					{
						string output = "Incorrect prefix sharing map: \"" + text + "\"";
						ULS.SendTraceTag(18121676u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
						result = new PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
					}
					else
					{
						result = prefixSharingMap;
					}
				}
				else
				{
					result = new PrefixSharingMap<EnumType>(siteSubscription, propertyName, enumValidator);
				}
			});
			return result;
		}

		internal void Serialize()
		{
			string serializedMap = SerializeToString();
			SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				propertyCollection.SetValue(propertyName, serializedMap);
				propertyCollection.Update();
			});
		}

		private string GetPrefixForSite(SPSite site)
		{
			return GetPrefixForSite(site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
		}

		private string GetPrefixForSite(bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
		{
			string result = string.Empty;
			if (base.Count > 0)
			{
				result = SPCollaborationTypesHelper.GetPrefixForSite(hostHeaderIsSiteName, serverRelativeUrl, webApp);
			}
			return result;
		}

		internal EnumType GetEnumForSite(SPSite site, EnumType defaultValue, out bool defaultUsed)
		{
			return GetEnumForSite(site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication, defaultValue, out defaultUsed);
		}

		internal EnumType GetEnumForSite(bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, EnumType defaultValue, out bool defaultUsed)
		{
			string prefixForSite = GetPrefixForSite(hostHeaderIsSiteName, serverRelativeUrl, webApp);
			return GetEnumForPrefix(prefixForSite, defaultValue, out defaultUsed);
		}

		internal void SetEnumForSite(SPSite site, EnumType enumValue)
		{
			string prefixForSite = GetPrefixForSite(site);
			SetEnumForPrefix(prefixForSite, enumValue);
		}

		internal EnumType GetEnumForPrefix(string prefix, EnumType defaultValue, out bool defaultUsed)
		{
			EnumType result = defaultValue;
			if (ContainsKey(prefix))
			{
				defaultUsed = false;
				result = base[prefix];
			}
			else
			{
				defaultUsed = true;
			}
			return result;
		}

		internal void SetEnumForPrefix(string prefix, EnumType enumValue)
		{
			base[prefix] = enumValue;
			Serialize();
		}
	}

	public enum PropertyName
	{
		AllUserClaim = 1,
		EveryoneClaim,
		EveryoneExceptExternalClaim,
		UsePersistentCookiesForExplorerView
	}

	private delegate void GetPropertyCallback(SPSiteSubscriptionSettings settings);

	private delegate void SetPropertyCallback(SPSiteSubscriptionPropertyCollection propertyCollection);

	internal const string CollaborationTypeKey = "CollaborationTypeKey";

	internal const SPCollaborationTypes CollaborationTypeDefault = SPCollaborationTypes.None;

	internal const string SharingEverEnabledKey = "SharingEverEnabled";

	internal const string SitePrefixSharingMapKey = "SitePrefixSharingMap";

	internal const string SitePrefixNoACPMapKey = "SitePrefixNoACPMap";

	internal const string SSSCNoACPPropertyName = "SSSCNoACP";

	internal const string GuestSharingEnabledPropertyName = "GuestSharingEnabled";

	internal const string GuestSharingUIEnabledPropertyName = "SPO-GuestSharingUIEnabled";

	internal const string ShowExternalSharingWarningPropertyName = "ShowExternalSharingWarning";

	internal const string ShowExternalSharingTipsPropertyName = "ShowExternalSharingTips";

	internal const bool ShowExternalSharingTipsDefault = false;

	internal const string ExternalSharingHelpLinkPropertyName = "ExternalSharingHelpLink";

	internal const string AllUserClaimVisibilityPropertyName = "AllUserClaimEnabled";

	internal const string EveryoneClaimVisibilityPropertyName = "EveryoneClaimEnabled";

	internal const string OfficeClientADALDisabledPropertyName = "OfficeClientADALDisabled";

	internal const string SearchResolveExactEmailOrUPNPropertyName = "DutyOfCarePeoplePicker";

	internal const string BlockMsoFbaAndIdcrlChallengesPropertyName = "SPO-BlockMsoFbaAndIdcrlChallenges";

	internal const string IPAddressEnforcementPropertyName = "IPAddressEnforcement";

	internal const string IPAddressAllowListPropertyName = "IPAddressAllowList";

	internal const string IPAddressWACTokenLifetimePropertyName = "IPAddressWACTokenLifetime";

	internal const string ShowPeoplePickerSuggestionsForGuestUsersPropertyName = "ShowPeoplePickerSuggestionsForGuestUsers";

	internal const string MySiteHostPrefix = "personal";

	internal const string EveryoneExceptExternalClaimVisibilityPropertyName = "EveryoneExceptExternalClaimEnabled";

	internal const string PreventExternalUsersFromResharingPropertyName = "PreventExternalUsersFromResharing";

	internal const bool PreventExternalUsersFromResharingDefault = false;

	internal const string ODBMembersCanSharePropertyName = "ODBMembersCanShare";

	internal const string ODBAccessRequestsPropertyName = "ODBAccessRequests";

	internal const SharingState ODBAccessRequestsDefault = SharingState.Unspecified;

	internal const string RequireAcceptingAccountMatchInvitedAccountPropertyName = "RequireAcceptingAccountMatchInvitedAccount";

	internal const bool RequireAcceptingAccountMatchInvitedAccountDefault = false;

	internal const string GenerateMobileFriendlyUrlsPropertyName = "GenerateMobileFriendlyUrls";

	internal const bool GenerateMobileFriendlyUrlsDefault = true;

	internal const string ProvisionSharedWithEveryoneFolderPropertyName = "ProvisionSharedWithEveryoneFolder";

	internal const string DefaultLinkTypePropertyName = "DefaultSharingLinkType";

	internal const SharingLinkKind DefaultLinkTypeDefault = SharingLinkKind.Uninitialized;

	internal const string FolderAnonymousLinkPermissionPropertyName = "FolderAnonymousLinkPermission";

	internal const string FileAnonymousLinkPermissionPropertyName = "FileAnonymousLinkPermission";

	internal const SharingLinkKind DefaultTenantFileAnonymousLinkPermission = SharingLinkKind.AnonymousEdit;

	internal const SharingLinkKind DefaultTenantFolderAnonymousLinkPermission = SharingLinkKind.AnonymousEdit;

	internal const string WhoCanShareAllowListPropertyName = "WhoCanShareAllowList";

	internal const int WhoCanShareAllowListMax = 1000;

	internal const string WhoCanShareAllowListDefault = "";

	internal const string AllowedSecurityGroupsForODBSharing = "AllowedSecurityGroupsForODBList";

	internal const int AllowedSecurityGroupsForODBSharingMax = 10;

	internal const string AllowedSecurityGroupsForODBSharingDefault = "";

	internal const string GuestSharingGroupAllowListPropertyName = "GuestSharingGroupAllowList";

	internal const string GuestSharingGroupAllowListDefault = "";

	internal const string OwnerNotificationResharePropertyName = "OwnerNotificationReshare";

	internal const bool OwnerNotificationReshareDefault = true;

	internal const string OwnerNotificationAcceptPropertyName = "OwnerNotificationAccept";

	internal const bool OwnerNotificationAcceptDefault = true;

	internal const string OwnerNotificationAnonymousPropertyName = "OwnerNotificationAnonymous";

	internal const bool OwnerNotificationAnonymousDefault = true;

	internal const string SignInAccelerationDomainPropertyName = "TenantWhrValue";

	internal const string UsePersistentCookiesForExplorerViewPropertyName = "TenantEnableWebDavCookieIssuance";

	internal const string BccExternalSharingInvitationsPropertyName = "BccExternalSharingInvitations";

	internal const string BccExternalSharingInvitationsListPropertyName = "BccExternalSharingInvitationsList";

	internal const string AnonymousLinksExpirationModifiedDatePropertyName = "AnonymousLinksExpirationModifiedDate";

	internal const string AnonymousLinksExpirationModifiedDateDefault = null;

	internal const int RequireAnonymousLinksExpireInDaysMin = 1;

	internal const int RequireAnonymousLinksExpireInDaysMax = 730;

	internal const int RequireAnonymousLinksExpireInDaysDefault = 0;

	internal const int RequireAnonymousLinksExpireInDaysInvalid = -1;

	internal const string RequireAnonymousLinksExpireInDaysPropertyName = "RequireAnonymousLinksExpireInDays";

	internal const string DomainRestrictionModeProp = "DomainRestrictionModeProp";

	internal const string UseFindPeopleInPeoplePickerPropertyName = "UseFindPeopleInPeoplePicker";

	internal const string BlockDownloadOfViewableFilesOnUnmanagedDevicesPropertyName = "SPO-BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy";

	internal const string BlockDownloadOfAllFilesOnUnmanagedDevicesPropertyName = "SPO-BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy";

	internal const string BlockAccessOnUnmanagedDevicesPropertyName = "SPO-BlockAccessOnUnmanagedDevices";

	internal const string LimitedAccessOnUnmanagedDevicesPropertyName = "SPO-LimitedAccessOnUnmanagedDevices";

	internal const string SPOBlockAccessPolicyPropertyName = "SPO-BlockAccessPolicy";

	internal const string SPOBlockAccessFromNativeAppPolicyPropertyName = "SPO-BlockAccessFromNativeAppPolicy";

	internal const string SPOUseAppEnforcedRestrictionPolicyPropertyName = "SPO-UseAppEnforcedRestrictionPolicy";

	internal const string BlockDownloadOfViewableFilesByIpAddressPropertyName = "SPO-BlockDownloadOfViewableFilesByIpAddress";

	internal const string BlockDownloadOfAllFilesByIpAddressPropertyName = "SPO-BlockDownloadOfAllFilesByIpAddress";

	internal const string IdleSessionSignOutForUnmanagedDevicesPropertyName = "SPO-IdleSessionSignOutForUnmanagedDevices";

	internal const string EmailAttestationRequiredPropertyName = "EmailAttestationRequired";

	internal const string EmailAttestationTimePeriodPropertyName = "EmailAttestationReAuthTime";

	internal const string EmailAuthGuestsDisabledPropertyName = "EmailAuthGuestsDisabled";

	internal const string DefaultLinkPermissionPropertyName = "DefaultLinkPermission";

	internal const string CommentsOnSitePagesDisabledPropertyName = "CommentsOnSitePagesDisabled";

	internal const string ViewOnlyForBlockDownloadPolicyPropertyName = "SPO-ViewOnlyForBlockDownloadPolicy";

	internal const string ExternalUsersLimitPerEmailSharingPropertyName = "ExternalUsersLimitPerEmailSharing";

	internal const int ExternalUsersLimitPerEmailSharingDefault = 100;

	internal const int ExternalUsersLimitPerEmailSharingMin = 1;

	internal const string ExternalSharingInvitationEmailsTenantOverridePropertyName = "ExternalSharingInvitationEmailsTenantOverride";

	internal const int ExternalSharingInvitationEmailsTenantOverrideMin = 1;

	internal const int ExternalSharingInvitationEmailsTenantOverrideDefault = 0;

	internal const string ApplyAppEnforcedRestrictionsToAdHocRecipientsPropertyName = "SPO-ApplyAppEnforcedRestrictionsToAdHocRecipients";

	internal const bool ApplyAppEnforcedRestrictionsToAdHocRecipientsDefault = true;

	internal const string LimitedAccessBlockClientSidePreviewersPropertyName = "SPO-LimitedAccessBlockClientSidePreviewers";

	internal const int DefaultEmailAttestationDays = 30;

	internal static readonly Dictionary<PropertyName, string> PropertyNameToSubscriptionSettingDictionary = new Dictionary<PropertyName, string>
	{
		{
			PropertyName.AllUserClaim,
			"AllUserClaimEnabled"
		},
		{
			PropertyName.EveryoneClaim,
			"EveryoneClaimEnabled"
		},
		{
			PropertyName.EveryoneExceptExternalClaim,
			"EveryoneExceptExternalClaimEnabled"
		},
		{
			PropertyName.UsePersistentCookiesForExplorerView,
			"TenantEnableWebDavCookieIssuance"
		}
	};

	internal static readonly string DefaultEmailAttestationTimeSpan = TimeSpan.FromDays(30.0).ToString("c");

	internal static bool GetEveryoneClaimEnabledDefaultValue(Guid siteSubscriptionId)
	{
		WriteTraceLog("SPCollaborationTypesHelper.GetEveryoneClaimEnabledDefaultValue: EveryoneClaimEnabled default value is true");
		return true;
	}

	internal static bool GetEveryoneClaimEnabledDefaultValue(SPSiteSubscription siteSubscription)
	{
		return GetEveryoneClaimEnabledDefaultValue(siteSubscription?.Id.Id ?? Guid.Empty);
	}

	internal static bool GetAllUserClaimEnabledDefaultValue(SPSiteSubscription siteSubscription)
	{
		return GetAllUserClaimEnabledDefaultValue(siteSubscription?.Id.Id ?? Guid.Empty);
	}

	internal static bool GetAllUserClaimEnabledDefaultValue(Guid siteSubscriptionId)
	{
		WriteTraceLog("SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue: AllUserClaimEnabled default value is true");
		return true;
	}

	public static bool GuestSharingEnabledOnFarm()
	{
		bool flag = false;
		if (SPFarm.Local == null)
		{
			string output = "Local farm does not exist.  Therefore, treating as if guest sharing is disabled on the farm.";
			ULS.SendTraceTag(2101259u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
		}
		else if (!SPFarm.Local.Properties.ContainsKey("GuestSharingEnabled"))
		{
			string output2 = string.Format(CultureInfo.InvariantCulture, "Local farm does not have a '{0}' property.  Therefore, guest sharing is disabled on the farm.", new object[1] { "GuestSharingEnabled" });
			ULS.SendTraceTag(2101261u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output2);
		}
		else
		{
			bool? flag2 = SPFarm.Local.Properties["GuestSharingEnabled"] as bool?;
			if (!flag2.HasValue)
			{
				string output3 = string.Format(CultureInfo.InvariantCulture, "'{0}' property on local farm is not boolean.  Therefore, guest sharing is disabled on the farm.", new object[1] { "GuestSharingEnabled" });
				ULS.SendTraceTag(2101263u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output3);
			}
			else
			{
				flag = flag2.Value;
				string output4 = string.Format(CultureInfo.InvariantCulture, "Value of '{0}' property on local farm is {1}.", new object[2] { "GuestSharingEnabled", flag });
				ULS.SendTraceTag(2101265u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output4);
			}
		}
		return flag;
	}

	public static bool GuestSharingUIEnabledOnFarm()
	{
		bool flag = false;
		if (SPFarm.Local == null)
		{
			string output = "Local farm does not exist.  Therefore, treating as if guest sharing UI is disabled on the farm.";
			ULS.SendTraceTag(2101267u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
		}
		else if (!SPFarm.Local.Properties.ContainsKey("SPO-GuestSharingUIEnabled"))
		{
			string output2 = string.Format(CultureInfo.InvariantCulture, "Local farm does not have a '{0}' property.  Therefore, guest sharing UI is disabled on the farm.", new object[1] { "SPO-GuestSharingUIEnabled" });
			ULS.SendTraceTag(2101269u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output2);
		}
		else
		{
			bool? flag2 = SPFarm.Local.Properties["SPO-GuestSharingUIEnabled"] as bool?;
			if (!flag2.HasValue)
			{
				string output3 = string.Format(CultureInfo.InvariantCulture, "'{0}' property on local farm is not boolean.  Therefore, guest sharing UIs is disabled on the farm.", new object[1] { "SPO-GuestSharingUIEnabled" });
				ULS.SendTraceTag(2101271u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, output3);
			}
			else
			{
				flag = flag2.Value;
				string output4 = string.Format(CultureInfo.InvariantCulture, "Value of '{0}' property on local farm is {1}.", new object[2] { "SPO-GuestSharingUIEnabled", flag });
				ULS.SendTraceTag(2101273u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output4);
			}
		}
		return flag;
	}

	public static bool GetShowExternalSharingWarningOnFarm()
	{
		if (SPFarm.Local != null && SPFarm.Local.Properties.ContainsKey("ShowExternalSharingWarning"))
		{
			bool? flag = SPFarm.Local.Properties["ShowExternalSharingWarning"] as bool?;
			if (flag.HasValue)
			{
				bool value = flag.Value;
				string output = string.Format(CultureInfo.InvariantCulture, "Value of '{0}' property on local farm is {1}.", new object[2] { "ShowExternalSharingWarning", value });
				ULS.SendTraceTag(2488266u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
				return value;
			}
		}
		string output2 = string.Format(CultureInfo.InvariantCulture, "'{0}' property on local farm is false because Farm doesn't exist, or property doesn't exist, or it's not a Boolean.", new object[1] { "ShowExternalSharingWarning" });
		ULS.SendTraceTag(2488268u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output2);
		return false;
	}

	public static string GetExternalSharingHelpLinkUrlWithDefault(SPSiteSubscription subscription)
	{
		string text = GetExternalSharingHelpLinkUrlInTenant(subscription);
		if (text == null)
		{
			string text2 = ((CultureInfo.CurrentUICulture != null) ? CultureInfo.CurrentUICulture.Name : "en-us");
			text = string.Format(CultureInfo.InvariantCulture, "http://office.microsoft.com/{0}/redir/HA102894713.aspx", new object[1] { text2 });
		}
		return text;
	}

	private static bool IsLimitedCollaborationTypeValidator(SPCollaborationTypes collaborationType)
	{
		bool result = false;
		if (collaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || collaborationType == SPCollaborationTypes.ExtranetWithShareByLink || collaborationType == SPCollaborationTypes.Extranet || collaborationType == SPCollaborationTypes.Intranet)
		{
			result = true;
		}
		return result;
	}

	private static SPCollaborationTypes GetMaxCollaborationTypeForSite(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		return GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, TenantSettingsReadMode.RequestCache);
	}

	private static SPCollaborationTypes GetMaxCollaborationTypeForSite(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
	{
		SPCollaborationTypes result = SPCollaborationTypes.ExtranetWithShareByLink;
		PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = PrefixSharingMap<SPCollaborationTypes>.Deserialize(siteSubscription, "SitePrefixSharingMap", readMode, IsLimitedCollaborationTypeValidator);
		if (prefixSharingMap != null)
		{
			result = prefixSharingMap.GetEnumForSite(hostHeaderIsSiteName, serverRelativeUrl, webApp, SPCollaborationTypes.ExtranetWithShareByLink, out var _);
		}
		return result;
	}

	private static SPCollaborationTypes GetMaxCollaborationTypeForSiteCached(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		SPCollaborationTypes result = SPCollaborationTypes.ExtranetWithShareByLink;
		PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = PrefixSharingMap<SPCollaborationTypes>.DeserializeCached(siteSubscription, "SitePrefixSharingMap", IsLimitedCollaborationTypeValidator);
		if (prefixSharingMap != null)
		{
			result = prefixSharingMap.GetEnumForSite(hostHeaderIsSiteName, serverRelativeUrl, webApp, SPCollaborationTypes.ExtranetWithShareByLink, out var _);
		}
		return result;
	}

	public static void SetMaxCollaborationTypeForPrefix(SPSiteSubscription siteSubscription, string prefix, SPCollaborationTypes maxCollaborationType)
	{
		PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = PrefixSharingMap<SPCollaborationTypes>.Deserialize(siteSubscription, "SitePrefixSharingMap", IsLimitedCollaborationTypeValidator);
		SPCollaborationTypes oldCollaborationType = SPCollaborationTypes.None;
		if (prefixSharingMap.ContainsKey(prefix))
		{
			oldCollaborationType = prefixSharingMap[prefix];
		}
		AuditPrefixCollaborationType(prefix, oldCollaborationType, maxCollaborationType);
		prefixSharingMap[prefix] = maxCollaborationType;
		prefixSharingMap.Serialize();
	}

	private static bool IsExistingGuestUserSignInEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		bool flag = GuestSharingEnabledOnFarm();
		if (flag && siteSubscription != null)
		{
			SPCollaborationTypes tenantLevelCollaborationType = GetTenantLevelCollaborationType(siteSubscription);
			SPCollaborationTypes maxCollaborationTypeForSite = GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
			flag = (maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || maxCollaborationTypeForSite == SPCollaborationTypes.Extranet || maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || tenantLevelCollaborationType == SPCollaborationTypes.Extranet || tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink);
		}
		return flag;
	}

	public static bool IsExistingGuestUserSignInEnabledCached(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		bool flag = GuestSharingEnabledOnFarm();
		if (flag && siteSubscription != null)
		{
			SPCollaborationTypes tenantLevelCollaborationTypeCached = GetTenantLevelCollaborationTypeCached(siteSubscription);
			SPCollaborationTypes maxCollaborationTypeForSiteCached = GetMaxCollaborationTypeForSiteCached(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
			flag = (maxCollaborationTypeForSiteCached == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || maxCollaborationTypeForSiteCached == SPCollaborationTypes.Extranet || maxCollaborationTypeForSiteCached == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationTypeCached == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || tenantLevelCollaborationTypeCached == SPCollaborationTypes.Extranet || tenantLevelCollaborationTypeCached == SPCollaborationTypes.ExtranetWithShareByLink);
		}
		return flag;
	}

	private static bool IsShareByEmailEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		if (string.IsNullOrWhiteSpace(serverRelativeUrl))
		{
			throw new ArgumentNullException("serverRelativeUrl is null or empty.");
		}
		if (webApp == null)
		{
			throw new ArgumentNullException("webApp");
		}
		bool flag = GuestSharingEnabledOnFarm();
		if (flag)
		{
			SPCollaborationTypes tenantLevelCollaborationType = GetTenantLevelCollaborationType(siteSubscription);
			SPCollaborationTypes maxCollaborationTypeForSite = GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
			flag = (maxCollaborationTypeForSite == SPCollaborationTypes.Extranet || maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationType == SPCollaborationTypes.Extranet || tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink);
		}
		return flag;
	}

	private static bool IsShareByEmailEnabledCached(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		if (string.IsNullOrWhiteSpace(serverRelativeUrl))
		{
			throw new ArgumentNullException("serverRelativeUrl is null or empty.");
		}
		if (webApp == null)
		{
			throw new ArgumentNullException("webApp");
		}
		bool flag = GuestSharingEnabledOnFarm();
		if (flag && siteSubscription != null)
		{
			SPCollaborationTypes tenantLevelCollaborationTypeCached = GetTenantLevelCollaborationTypeCached(siteSubscription);
			SPCollaborationTypes maxCollaborationTypeForSiteCached = GetMaxCollaborationTypeForSiteCached(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
			flag = (maxCollaborationTypeForSiteCached == SPCollaborationTypes.Extranet || maxCollaborationTypeForSiteCached == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationTypeCached == SPCollaborationTypes.Extranet || tenantLevelCollaborationTypeCached == SPCollaborationTypes.ExtranetWithShareByLink);
		}
		return flag;
	}

	private static bool IsShareByEmailEnabledCore(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
	{
		if (string.IsNullOrWhiteSpace(serverRelativeUrl))
		{
			throw new ArgumentNullException("serverRelativeUrl is null or empty.");
		}
		if (webApp == null)
		{
			throw new ArgumentNullException("webApp");
		}
		bool flag = GuestSharingEnabledOnFarm();
		if (flag && siteSubscription != null)
		{
			SPCollaborationTypes tenantLevelCollaborationType = GetTenantLevelCollaborationType(siteSubscription, readMode);
			SPCollaborationTypes maxCollaborationTypeForSite = GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, readMode);
			flag = (maxCollaborationTypeForSite == SPCollaborationTypes.Extranet || maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationType == SPCollaborationTypes.Extranet || tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink);
		}
		return flag;
	}

	public static bool IsShareByLinkEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		return IsShareByLinkEnabledOnSiteSubscription(siteSubscription, site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
	}

	private static bool IsShareByLinkEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		return IsShareByLinkEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, TenantSettingsReadMode.RequestCache);
	}

	private static bool IsShareByLinkEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
	{
		bool flag = GuestSharingEnabledOnFarm();
		if (flag && siteSubscription != null)
		{
			SPCollaborationTypes tenantLevelCollaborationType = GetTenantLevelCollaborationType(siteSubscription, readMode);
			SPCollaborationTypes maxCollaborationTypeForSite = GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, readMode);
			flag = tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink && maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink;
		}
		return flag;
	}

	public static bool IsShareByEmailUIEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, SPSite site)
	{
		return IsShareByEmailUIEnabledOnSiteSubscription(siteSubscription, site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
	}

	private static bool IsShareByEmailUIEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		return IsShareByEmailUIEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, TenantSettingsReadMode.RequestCache);
	}

	private static bool IsShareByEmailUIEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
	{
		if (GuestSharingUIEnabledOnFarm())
		{
			return IsShareByEmailEnabledCore(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, readMode);
		}
		return false;
	}

	public static bool IsShareByLinkUIEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, SPSite site)
	{
		if (GuestSharingUIEnabledOnFarm())
		{
			return IsShareByLinkEnabledOnSiteSubscription(siteSubscription, site);
		}
		return false;
	}

	public static SPCollaborationTypes GetMaxCollaborationTypeForPrefix(SPSiteSubscription siteSubscription, string prefix)
	{
		return GetMaxCollaborationTypeForPrefix(siteSubscription, prefix, TenantSettingsReadMode.RequestCache);
	}

	public static SPCollaborationTypes GetMaxCollaborationTypeForPrefix(SPSiteSubscription siteSubscription, string prefix, TenantSettingsReadMode readMode)
	{
		SPCollaborationTypes result = SPCollaborationTypes.ExtranetWithShareByLink;
		PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = PrefixSharingMap<SPCollaborationTypes>.Deserialize(siteSubscription, "SitePrefixSharingMap", readMode, IsLimitedCollaborationTypeValidator);
		if (prefixSharingMap != null && prefixSharingMap.ContainsKey(prefix))
		{
			result = prefixSharingMap[prefix];
		}
		return result;
	}

	private static void AuditPrefixCollaborationType(string prefix, SPCollaborationTypes oldCollaborationType, SPCollaborationTypes newCollaborationType)
	{
		if (SPAuditLog.Enabled)
		{
			if (oldCollaborationType == newCollaborationType)
			{
				ULS.SendTraceTag(23212365u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "AuditPrefixCollaborationType: Skip auditing due to no change on collaboration type. OldValue: '{0}'. NewValue: '{1}'.", oldCollaborationType, newCollaborationType);
			}
			else
			{
				SPAuditContext sPAuditContext = new SPAuditContext();
				sPAuditContext.ModifiedProperties.Add(prefix + " CollabType setting", oldCollaborationType, newCollaborationType);
				sPAuditContext.SetCurrentUserAsOriginatingUser();
				SharePointAuditRecord.WriteTenantItem(SharePointAuditOperation.SharingPolicyChanged, sPAuditContext);
			}
		}
	}

	internal static bool IsShareByLinkEnabled(SPSite.BitField flags, SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode = TenantSettingsReadMode.RequestCache)
	{
		bool flag = (flags & SPSite.BitField.shareByLinkEnabled) != 0;
		if (flag)
		{
			flag = IsShareByLinkEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, readMode);
		}
		return flag;
	}

	internal static bool IsInternalShareByLinkEnabled(SPSite.BitField flags)
	{
		return (flags & SPSite.BitField.shareByLinkEnabled) != 0;
	}

	internal static bool IsInternalShareByEmailEnabled(SPSite.BitField flags)
	{
		return ((uint)flags & 0x80000000u) != 0;
	}

	internal static bool IsShareByEmailEnabled(SPSite.BitField flags, SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		bool flag = ((uint)flags & 0x80000000u) != 0;
		if (flag)
		{
			flag = IsShareByEmailUIEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp);
		}
		return flag;
	}

	internal static bool IsInternalAllowGuestUserSignIn(SPSite.SiteFlags2Field flags2)
	{
		return (flags2 & SPSite.SiteFlags2Field.AllowGuestUserSignIn) > ~SPSite.SiteFlags2Field.Invalid;
	}

	internal static bool IsAllowGuestUserSignIn(SPSite.SiteFlags2Field flags2, SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		bool flag = (flags2 & SPSite.SiteFlags2Field.AllowGuestUserSignIn) > ~SPSite.SiteFlags2Field.Invalid;
		if (flag && siteSubscription != null)
		{
			SPCollaborationTypes tenantLevelCollaborationType = GetTenantLevelCollaborationType(siteSubscription, TenantSettingsReadMode.RequestCache);
			SPCollaborationTypes maxCollaborationTypeForSite = GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, TenantSettingsReadMode.RequestCache);
			flag = (maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || maxCollaborationTypeForSite == SPCollaborationTypes.Extranet || maxCollaborationTypeForSite == SPCollaborationTypes.ExtranetWithShareByLink) && (tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || tenantLevelCollaborationType == SPCollaborationTypes.Extranet || tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink);
		}
		return flag;
	}

	public static SPCollaborationTypes GetSiteCollaborationType(SPSite site)
	{
		SPCollaborationTypes result = SPCollaborationTypes.None;
		if (site == null)
		{
			return result;
		}
		return GetSiteCollaborationType(site.Flags, site.Flags2);
	}

	internal static SPCollaborationTypes GetSiteCollaborationType(SPSiteInfo siteInfo, SPSiteSubscription siteSubscription, SPWebApplication webApp)
	{
		SPCollaborationTypes result = SPCollaborationTypes.None;
		if (siteInfo == null)
		{
			return result;
		}
		SPSite.BitField siteFlags = (SPSite.BitField)siteInfo.SiteFlags;
		SPSite.SiteFlags2Field siteFlags2 = siteInfo.SiteFlags2;
		return GetSiteCollaborationType(siteFlags, siteFlags2);
	}

	private static SPCollaborationTypes GetSiteCollaborationType(SPSite.BitField flags, SPSite.SiteFlags2Field flags2)
	{
		SPCollaborationTypes result = SPCollaborationTypes.None;
		bool flag = IsInternalShareByLinkEnabled(flags);
		bool flag2 = IsInternalShareByEmailEnabled(flags);
		bool flag3 = IsInternalAllowGuestUserSignIn(flags2);
		if (flag2 && flag)
		{
			result = SPCollaborationTypes.ExtranetWithShareByLink;
		}
		else if (flag2 && !flag)
		{
			result = SPCollaborationTypes.Extranet;
		}
		else if (!flag2 && !flag && !flag3)
		{
			result = SPCollaborationTypes.Intranet;
		}
		else if (!flag2 && !flag && flag3)
		{
			result = SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly;
		}
		else
		{
			ULS.SendTraceTag(17647744u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "This is not supported. We shouldn't have the case where InternalShareByEmailEnabled is '{0}', InternalShareByLinkEnabled is '{1}' and InternalAllowShareByEmailtoGuest is '{2}'", flag2, flag, flag3);
		}
		return result;
	}

	public static bool TryParseCollaborationType(SPSite site, SPCollaborationTypes collaborationType, out bool? shareByEmailEnabled, out bool? shareByLinkEnabled, out bool? allowGuestUserSignIn)
	{
		bool result = false;
		shareByEmailEnabled = null;
		shareByLinkEnabled = null;
		allowGuestUserSignIn = null;
		switch (collaborationType)
		{
		case SPCollaborationTypes.Intranet:
			shareByEmailEnabled = false;
			shareByLinkEnabled = false;
			allowGuestUserSignIn = false;
			result = true;
			break;
		case SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly:
			shareByEmailEnabled = false;
			shareByLinkEnabled = false;
			allowGuestUserSignIn = true;
			result = true;
			break;
		case SPCollaborationTypes.Extranet:
			shareByEmailEnabled = true;
			shareByLinkEnabled = false;
			allowGuestUserSignIn = true;
			result = true;
			break;
		case SPCollaborationTypes.ExtranetWithShareByLink:
			shareByEmailEnabled = true;
			shareByLinkEnabled = true;
			allowGuestUserSignIn = true;
			result = true;
			break;
		default:
			shareByEmailEnabled = false;
			shareByLinkEnabled = false;
			allowGuestUserSignIn = false;
			result = true;
			break;
		case SPCollaborationTypes.None:
			break;
		}
		return result;
	}

	public static void SetSiteCollaborationType(SPSite site, SPCollaborationTypes collaborationType)
	{
		if (site == null || site.SiteSubscription == null)
		{
			return;
		}
		ULS.SendTraceTag(18112658u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SetSiteCollaborationType: Begin. SiteId: '{0}'. CollaborationType: '{1}'.", site.ID, collaborationType);
		SPCollaborationTypes siteCollaborationType = GetSiteCollaborationType(site);
		bool? shareByEmailEnabled = false;
		bool? shareByLinkEnabled = false;
		bool? allowGuestUserSignIn = false;
		if (!TryParseCollaborationType(site, collaborationType, out shareByEmailEnabled, out shareByLinkEnabled, out allowGuestUserSignIn))
		{
			ULS.SendTraceTag(17647746u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "SetSiteCollaborationType: Failed to parse collaboration type: '{0}'.", collaborationType);
			throw new InvalidOperationException();
		}
		using (SPAuditLog.SuppressActivityLoggingScope.CreateTargetedSuppression(SPAuditSuppressionFlags.SkipSharingPolicyAudit))
		{
			if (shareByEmailEnabled.HasValue)
			{
				site.InternalShareByEmailEnabled = shareByEmailEnabled.Value;
			}
			if (shareByLinkEnabled.HasValue)
			{
				site.ShareByLinkEnabled = shareByLinkEnabled.Value;
			}
			if (allowGuestUserSignIn.HasValue)
			{
				site.AllowGuestUserSignIn = allowGuestUserSignIn.Value;
			}
		}
		SPSiteSubscriptionAuditHelper.AuditCollaborationType(site, siteCollaborationType, collaborationType);
	}

	public static SPCollaborationTypes ExtractCollaborationTypeFromString(string text)
	{
		if (!Enum.TryParse<SPCollaborationTypes>(text, ignoreCase: true, out var result))
		{
			return SPCollaborationTypes.None;
		}
		return result;
	}

	private static void LogAbsentTenantSettingsProperty(string propertyName)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant cannot be retrieved, because the tenant settings don't exist, or property doesn't exist, or it's not of the intended type.", new object[1] { propertyName });
		ULS.SendTraceTag(5566733u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
	}

	private static void LogTenantSettingsPropertyValue(string propertyName, object propertyValue)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant is being reported as: {1}.", new object[2] { propertyName, propertyValue });
		ULS.SendTraceTag(5566736u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
	}

	private static void GetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, GetPropertyCallback callback)
	{
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings sPSiteSubscriptionSettings = null;
			sPSiteSubscriptionSettings = siteSubscription.SharingSettings.SiteSubscriptionSettings;
			if (sPSiteSubscriptionSettings == null)
			{
				sPSiteSubscriptionSettings = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseSssCache)) ? SPSiteSubscriptionSettings.GetSettings(siteSubscription) : SPSiteSubscriptionSettings.GetSettings(siteSubscription, useCachedValues: false));
			}
			if (sPSiteSubscriptionSettings != null)
			{
				callback(sPSiteSubscriptionSettings);
			}
		}
	}

	public static T GetSiteSubscriptionSetting<T>(SPSiteSubscription siteSubscription, string propertyName, T defaultValue, TenantSettingsReadMode readMode) where T : struct, IConvertible
	{
		T value = defaultValue;
		if (siteSubscription != null)
		{
			string valueString;
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (subscriptionSettings.TryGetProperty(propertyName, out valueString))
				{
					if (!Enum.TryParse<T>(valueString, ignoreCase: true, out value))
					{
						string message2 = "The property:" + propertyName + " stored in Subscription property bag is not of type:" + typeof(T).ToString() + ".";
						LogUnexpectedMessage(message2);
					}
					else
					{
						LogTenantSettingsPropertyValue(propertyName, valueString);
					}
				}
				else
				{
					LogAbsentTenantSettingsProperty(propertyName);
				}
			});
		}
		else
		{
			string message = $"SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{defaultValue}'. Property name: '{propertyName}'.";
			LogVerboseMessage(message);
		}
		return value;
	}

	public static string GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, string defaultValue, TenantSettingsReadMode readMode)
	{
		string value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, out value))
				{
					value = defaultValue;
					LogAbsentTenantSettingsProperty(propertyName);
				}
				else
				{
					LogTenantSettingsPropertyValue(propertyName, value);
				}
			});
		}
		else
		{
			string message = $"SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{defaultValue}'. Property name: '{propertyName}'.";
			LogVerboseMessage(message);
		}
		return value;
	}

	public static bool GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, bool defaultValue, TenantSettingsReadMode readMode)
	{
		bool value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, out value))
				{
					value = defaultValue;
					LogAbsentTenantSettingsProperty(propertyName);
				}
				else
				{
					LogTenantSettingsPropertyValue(propertyName, value);
				}
			});
		}
		else
		{
			string message = $"SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{defaultValue}'. Property name: '{propertyName}'.";
			LogVerboseMessage(message);
		}
		return value;
	}

	public static int GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, int defaultValue, TenantSettingsReadMode readMode)
	{
		int value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, out value))
				{
					value = defaultValue;
					LogAbsentTenantSettingsProperty(propertyName);
				}
				else
				{
					LogTenantSettingsPropertyValue(propertyName, value);
				}
			});
		}
		else
		{
			string message = string.Format(CultureInfo.InvariantCulture, "SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", new object[2] { defaultValue, propertyName });
			LogVerboseMessage(message);
		}
		return value;
	}

	private static void LogUnexpectedMessage(string message)
	{
		if (message != null)
		{
			ULS.SendTraceTag(23367752u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, message);
		}
	}

	private static void LogVerboseMessage(string message)
	{
		if (message != null)
		{
			ULS.SendTraceTag(23367755u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, message);
		}
	}

	private static void LogAbsentSiteSubscription(string message)
	{
		ULS.SendTraceTag(23367759u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, message);
	}

	private static void GetSiteSubscriptionPropertyCore(SPSiteSubscription siteSubscription, TenantSettingsReadMode readMode, GetPropertyCallback callback)
	{
		if (siteSubscription != null)
		{
			ULS.SendTraceTag(23367763u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore: SiteSubscriptionSettings for site subscription: {0} read mode: {1}.", siteSubscription.Id.Id, readMode);
			SPSiteSubscriptionSettings sPSiteSubscriptionSettings = null;
			switch (readMode)
			{
			case TenantSettingsReadMode.Store:
				sPSiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, useCachedValues: false);
				break;
			case TenantSettingsReadMode.StoreCache:
				sPSiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, useCachedValues: true);
				break;
			case TenantSettingsReadMode.RequestCache:
				sPSiteSubscriptionSettings = siteSubscription.SharingSettings.SiteSubscriptionSettings;
				if (sPSiteSubscriptionSettings == null)
				{
					ULS.SendTraceTag(23367764u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore: Fall back to store to get SiteSubscriptionSettings for site subscription: {0} read mode: {1}.", siteSubscription.Id.Id, readMode);
					sPSiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, useCachedValues: false);
				}
				break;
			default:
				sPSiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, useCachedValues: true);
				break;
			}
			if (sPSiteSubscriptionSettings != null)
			{
				callback(sPSiteSubscriptionSettings);
				return;
			}
			ULS.SendTraceTag(23367765u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore: subscriptionSettings is null and can not get site subscription property for site subscription:{0}, site subscription setting read mode: {1}.", siteSubscription.Id.Id, readMode);
		}
		else
		{
			ULS.SendTraceTag(23367766u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPCollaborationTypesHelper.GetSiteSubscriptionPropertyCore: siteSubscription is null and can not get site subscription property.");
		}
	}

	private static void GetSiteSubscriptionPropertyCached(SPSiteSubscription siteSubscription, GetPropertyCallback callback)
	{
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, useCachedValues: true);
			if (settings != null)
			{
				callback(settings);
			}
		}
	}

	private static void SetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, SetPropertyCallback callback, string propertyName = null, string newValue = null)
	{
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			if (local == null)
			{
				return;
			}
			SPSiteSubscriptionPropertyCollection subscriptionPropertyColl = local.GetProperties(siteSubscription);
			bool flag = false;
			if (!string.IsNullOrEmpty(propertyName))
			{
				Action setAction = delegate
				{
					callback(subscriptionPropertyColl);
				};
				SPSiteSubscriptionAuditHelper.HandleSetSiteSubscriptionSettingAudit(propertyName, setAction, subscriptionPropertyColl, newValue);
				flag = true;
			}
			if (!flag)
			{
				callback(subscriptionPropertyColl);
			}
		}
		else
		{
			string output = "Site subscription for the current tenant does not exist.";
			ULS.SendTraceTag(2131526u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
		}
	}

	public static bool GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, bool defaultValue)
	{
		bool value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, out value))
				{
					value = defaultValue;
					LogAbsentTenantSettingsProperty(propertyName);
				}
				else
				{
					LogTenantSettingsPropertyValue(propertyName, value);
				}
			});
		}
		else
		{
			string output = $"SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{defaultValue}'. Property name: '{propertyName}'.";
			ULS.SendTraceTag(16827531u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
		}
		return value;
	}

	public static bool GetSiteSubscriptionSettingCached(SPSiteSubscription siteSubscription, string propertyName, bool defaultValue)
	{
		bool value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionPropertyCached(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, out value))
				{
					value = defaultValue;
					LogAbsentTenantSettingsProperty(propertyName);
				}
				else
				{
					LogTenantSettingsPropertyValue(propertyName, value);
				}
			});
		}
		else
		{
			string output = $"SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{defaultValue}'. Property name: '{propertyName}'.";
			ULS.SendTraceTag(20555350u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
		}
		return value;
	}

	public static string GetSiteSubscriptionSettingCached(SPSiteSubscription siteSubscription, string propertyName, string defaultValue)
	{
		string value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionPropertyCached(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, out value))
				{
					value = defaultValue;
					LogAbsentTenantSettingsProperty(propertyName);
				}
				else
				{
					LogTenantSettingsPropertyValue(propertyName, value);
				}
			});
		}
		else
		{
			string output = $"SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{defaultValue}'. Property name: '{propertyName}'.";
			ULS.SendTraceTag(23352070u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
		}
		return value;
	}

	public static int GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, int defaultValue)
	{
		int value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, out value))
				{
					value = defaultValue;
					LogAbsentTenantSettingsProperty(propertyName);
				}
				else
				{
					LogTenantSettingsPropertyValue(propertyName, value);
				}
			});
		}
		else
		{
			string output = string.Format(CultureInfo.InvariantCulture, "SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{0}'. Property name: '{1}'.", new object[2] { defaultValue, propertyName });
			ULS.SendTraceTag(17158222u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
		}
		return value;
	}

	public static void SetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, int value)
	{
		string text = null;
		if (siteSubscription != null)
		{
			text = $"Setting site subscription property: '{propertyName}'. New value: '{value}'.";
			ULS.SendTraceTag(18430157u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				propertyCollection.SetValue(propertyName, value);
				propertyCollection.Update();
			}, propertyName, value.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			text = $"SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{value}' cannot be set for property: '{propertyName}'.";
			ULS.SendTraceTag(18430161u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}
	}

	public static void SetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, bool value)
	{
		string text = null;
		if (siteSubscription != null)
		{
			text = $"Setting site subscription property: '{propertyName}'. New value: '{value}'.";
			ULS.SendTraceTag(16827534u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				propertyCollection.SetValue(propertyName, value);
				propertyCollection.Update();
			}, propertyName, value.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			text = $"SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{value}' cannot be set for property: '{propertyName}'.";
			ULS.SendTraceTag(16827537u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}
	}

	public static string GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, string defaultValue)
	{
		string value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, out value))
				{
					value = defaultValue;
					LogAbsentTenantSettingsProperty(propertyName);
				}
				else
				{
					LogTenantSettingsPropertyValue(propertyName, value);
				}
			});
		}
		else
		{
			string output = $"SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{defaultValue}'. Property name: '{propertyName}'.";
			ULS.SendTraceTag(16827540u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
		}
		return value;
	}

	public static void SetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, string value)
	{
		string text = null;
		if (siteSubscription != null)
		{
			text = $"Setting site subscription property: '{propertyName}'. New value: '{value}'.";
			ULS.SendTraceTag(16827543u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				propertyCollection.SetValue(propertyName, value);
				propertyCollection.Update();
			}, propertyName, value);
		}
		else
		{
			text = $"SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{value}' cannot be set for property: '{propertyName}'.";
			ULS.SendTraceTag(16827546u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}
	}

	public static T GetSiteSubscriptionSetting<T>(SPSiteSubscription siteSubscription, string propertyName, T defaultValue) where T : struct, IConvertible
	{
		T value = defaultValue;
		if (siteSubscription != null)
		{
			string valueString;
			GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (subscriptionSettings.TryGetProperty(propertyName, out valueString))
				{
					if (!Enum.TryParse<T>(valueString, ignoreCase: true, out value))
					{
						string output2 = "The collaboration key type stored in Subscription property bag is not of String Type.";
						ULS.SendTraceTag(16827549u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output2);
					}
					else
					{
						LogTenantSettingsPropertyValue(propertyName, valueString);
					}
				}
				else
				{
					LogAbsentTenantSettingsProperty(propertyName);
				}
			});
		}
		else
		{
			string output = $"SPSiteSubscription is null in GetSiteSubscriptionSetting. Returning default value: '{defaultValue}'. Property name: '{propertyName}'.";
			ULS.SendTraceTag(16827552u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, output);
		}
		return value;
	}

	public static void SetSiteSubscriptionSetting<T>(SPSiteSubscription siteSubscription, string propertyName, T value) where T : struct, IConvertible
	{
		string text = null;
		if (siteSubscription != null)
		{
			text = $"Setting site subscription enum property: '{propertyName}'. New value: '{value}'.";
			ULS.SendTraceTag(16827555u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
			string valueString = Enum.GetName(typeof(T), value);
			SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				propertyCollection.SetValue(propertyName, valueString);
				propertyCollection.Update();
			}, propertyName, valueString);
		}
		else
		{
			text = $"SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{value}' cannot be set for property: '{propertyName}'.";
			ULS.SendTraceTag(16827586u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, text);
		}
	}

	public static bool GetStringSubscriptionSettingAsBool(SPSiteSubscription siteSubscription, PropertyName propertyName, bool defaultValue)
	{
		bool result = defaultValue;
		if (!PropertyNameToSubscriptionSettingDictionary.ContainsKey(propertyName))
		{
			throw new InvalidOperationException($"Property name not supported: '{propertyName}'.");
		}
		try
		{
			string siteSubscriptionSetting = GetSiteSubscriptionSetting(siteSubscription, PropertyNameToSubscriptionSettingDictionary[propertyName], string.Empty, TenantSettingsReadMode.RequestCache);
			if (!bool.TryParse(siteSubscriptionSetting, out result))
			{
				result = defaultValue;
			}
		}
		catch (InvalidCastException)
		{
			result = GetSiteSubscriptionSetting(siteSubscription, PropertyNameToSubscriptionSettingDictionary[propertyName], defaultValue);
		}
		return result;
	}

	public static void SetStringSubscriptionSettingFromBool(SPSiteSubscription siteSubscription, PropertyName propertyName, bool value)
	{
		if (!PropertyNameToSubscriptionSettingDictionary.ContainsKey(propertyName))
		{
			throw new InvalidOperationException($"Property name not supported: '{propertyName}'.");
		}
		SetSiteSubscriptionSetting(siteSubscription, PropertyNameToSubscriptionSettingDictionary[propertyName], value.ToString());
	}

	private static NoACP GetTenantNoACP(SPSiteSubscription siteSubscription, SPSite site, out bool isValid)
	{
		NoACP noAcp = NoACP.NotTenantControlled;
		isValid = false;
		string prefixForSite = GetPrefixForSite(site);
		if (!string.IsNullOrWhiteSpace(prefixForSite))
		{
			PrefixSharingMap<NoACP> prefixSharingMap = PrefixSharingMap<NoACP>.Deserialize(siteSubscription, "SitePrefixNoACPMap");
			if (prefixSharingMap != null)
			{
				noAcp = prefixSharingMap.GetEnumForPrefix(prefixForSite, NoACP.NotTenantControlled, out var defaultUsed);
				OverrideDefaultNoAcpForMySite(prefixForSite, ref noAcp, ref defaultUsed);
				isValid = !defaultUsed;
			}
		}
		return noAcp;
	}

	private static NoACP GetTenantNoACP(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, out bool isValid)
	{
		NoACP noAcp = NoACP.NotTenantControlled;
		isValid = false;
		string prefixForSite = GetPrefixForSite(site);
		if (!string.IsNullOrWhiteSpace(prefixForSite))
		{
			PrefixSharingMap<NoACP> prefixSharingMap = PrefixSharingMap<NoACP>.Deserialize(subscriptionSettings, siteSubscription, "SitePrefixNoACPMap");
			if (prefixSharingMap != null)
			{
				noAcp = prefixSharingMap.GetEnumForPrefix(prefixForSite, NoACP.NotTenantControlled, out var defaultUsed);
				OverrideDefaultNoAcpForMySite(prefixForSite, ref noAcp, ref defaultUsed);
				isValid = !defaultUsed;
			}
		}
		return noAcp;
	}

	public static NoACP GetTenantNoACPForPrefix(SPSiteSubscription siteSubscription, string prefix)
	{
		NoACP noAcp = NoACP.NotTenantControlled;
		PrefixSharingMap<NoACP> prefixSharingMap = PrefixSharingMap<NoACP>.Deserialize(siteSubscription, "SitePrefixNoACPMap");
		if (prefixSharingMap != null)
		{
			noAcp = prefixSharingMap.GetEnumForPrefix(prefix, NoACP.NotTenantControlled, out var defaultUsed);
			OverrideDefaultNoAcpForMySite(prefix, ref noAcp, ref defaultUsed);
		}
		return noAcp;
	}

	public static NoACP GetTenantNoACPForPrefix(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, string prefix)
	{
		NoACP noAcp = NoACP.NotTenantControlled;
		PrefixSharingMap<NoACP> prefixSharingMap = PrefixSharingMap<NoACP>.Deserialize(subscriptionSettings, siteSubscription, "SitePrefixNoACPMap");
		if (prefixSharingMap != null)
		{
			noAcp = prefixSharingMap.GetEnumForPrefix(prefix, NoACP.NotTenantControlled, out var defaultUsed);
			OverrideDefaultNoAcpForMySite(prefix, ref noAcp, ref defaultUsed);
		}
		return noAcp;
	}

	public static NoACP GetNoACPForKnownSite(SPSiteSubscription siteSubscription, string propertyName)
	{
		NoACP result = NoACP.NotTenantControlled;
		GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
		{
			bool value = false;
			if (subscriptionSettings.TryGetProperty(propertyName, out value))
			{
				result = ((!value) ? NoACP.Disabled : NoACP.Enabled);
			}
			else
			{
				result = NoACP.NotTenantControlled;
			}
		});
		return result;
	}

	public static NoACP GetNoACPForKnownSite(SPSiteSubscriptionSettings subscriptionSettings, string propertyName)
	{
		NoACP noACP = NoACP.NotTenantControlled;
		bool value = false;
		if (subscriptionSettings.TryGetProperty(propertyName, out value))
		{
			return (!value) ? NoACP.Disabled : NoACP.Enabled;
		}
		return NoACP.NotTenantControlled;
	}

	public static void SetTenantNoACP(SPSiteSubscription siteSubscription, SPSite site, NoACP noACPValue)
	{
		PrefixSharingMap<NoACP>.Deserialize(siteSubscription, "SitePrefixNoACPMap")?.SetEnumForSite(site, noACPValue);
	}

	public static void SetSSSCRootNoACPNoThrow(SPSiteSubscription siteSubscription, NoACP newNoACPValue)
	{
		SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
		{
			if (newNoACPValue == NoACP.NotTenantControlled)
			{
				propertyCollection.Remove("SSSCNoACP");
			}
			else
			{
				propertyCollection.SetValue("SSSCNoACP", newNoACPValue == NoACP.Enabled);
			}
			propertyCollection.Update();
		});
	}

	public static void SetTenantNoACPForPrefix(SPSiteSubscription siteSubscription, string prefix, NoACP noACPValue)
	{
		PrefixSharingMap<NoACP>.Deserialize(siteSubscription, "SitePrefixNoACPMap")?.SetEnumForPrefix(prefix, noACPValue);
	}

	private static SPBasePermissions ApplyNoACPToPermissions(NoACP noACPValue, SPBasePermissions initialPermissions)
	{
		SPBasePermissions sPBasePermissions = initialPermissions;
		switch (noACPValue)
		{
		case NoACP.Disabled:
			sPBasePermissions = (SPBasePermissions)((ulong)sPBasePermissions & 0xFFFFFFFFFFFBFFFFuL);
			break;
		case NoACP.Enabled:
			sPBasePermissions |= SPBasePermissions.AddAndCustomizePages;
			break;
		default:
			ULS.SendTraceTag(3973456u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Not Tenant Controlled should be the only other setting. Encountered: " + noACPValue);
			break;
		case NoACP.NotTenantControlled:
			break;
		}
		return sPBasePermissions;
	}

	private static SPBasePermissions GetACPAdjustedPermissionsForPrefixSite(SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid)
	{
		NoACP tenantNoACP = GetTenantNoACP(siteSubscription, site, out isValid);
		return ApplyNoACPToPermissions(tenantNoACP, initialPermissions);
	}

	private static SPBasePermissions GetACPAdjustedPermissionsForPrefixSite(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid)
	{
		NoACP tenantNoACP = GetTenantNoACP(subscriptionSettings, siteSubscription, site, out isValid);
		return ApplyNoACPToPermissions(tenantNoACP, initialPermissions);
	}

	private static SPBasePermissions TryGetACPAdjustedPermissionsForKnownSite(SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
	{
		SPBasePermissions result = initialPermissions;
		isValid = false;
		string url = site.Url;
		if (!string.IsNullOrEmpty(portalUrl))
		{
			string text = portalUrl;
			text = text.TrimEnd('/');
			NoACP noACPValue = NoACP.NotTenantControlled;
			if (url.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				isValid = true;
				noACPValue = GetNoACPForKnownSite(siteSubscription, "SSSCNoACP");
			}
			else if (!string.IsNullOrWhiteSpace(denyPermMaskGroupId))
			{
				isValid = true;
				noACPValue = GetNoACPForKnownSite(siteSubscription, denyPermMaskGroupId);
			}
			result = ApplyNoACPToPermissions(noACPValue, initialPermissions);
		}
		return result;
	}

	private static SPBasePermissions TryGetACPAdjustedPermissionsForKnownSite(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
	{
		SPBasePermissions result = initialPermissions;
		isValid = false;
		string url = site.Url;
		if (!string.IsNullOrEmpty(portalUrl))
		{
			string text = portalUrl;
			text = text.TrimEnd('/');
			NoACP noACPValue = NoACP.NotTenantControlled;
			if (url.Equals(text, StringComparison.OrdinalIgnoreCase))
			{
				isValid = true;
				noACPValue = GetNoACPForKnownSite(subscriptionSettings, "SSSCNoACP");
			}
			else if (!string.IsNullOrWhiteSpace(denyPermMaskGroupId))
			{
				isValid = true;
				noACPValue = GetNoACPForKnownSite(subscriptionSettings, denyPermMaskGroupId);
			}
			result = ApplyNoACPToPermissions(noACPValue, initialPermissions);
		}
		return result;
	}

	public static SPBasePermissions GetACPAdjustedPermissionsForSite(SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
	{
		SPBasePermissions sPBasePermissions = initialPermissions;
		isValid = false;
		sPBasePermissions = GetACPAdjustedPermissionsForPrefixSite(siteSubscription, site, initialPermissions, out isValid);
		if (!isValid)
		{
			sPBasePermissions = TryGetACPAdjustedPermissionsForKnownSite(siteSubscription, site, initialPermissions, out isValid, portalUrl, denyPermMaskGroupId);
		}
		if (!isValid)
		{
			sPBasePermissions = initialPermissions;
			isValid = true;
		}
		return sPBasePermissions;
	}

	public static SPBasePermissions GetACPAdjustedPermissionsForSite(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
	{
		SPBasePermissions sPBasePermissions = initialPermissions;
		isValid = false;
		sPBasePermissions = GetACPAdjustedPermissionsForPrefixSite(subscriptionSettings, siteSubscription, site, initialPermissions, out isValid);
		if (!isValid)
		{
			sPBasePermissions = TryGetACPAdjustedPermissionsForKnownSite(subscriptionSettings, siteSubscription, site, initialPermissions, out isValid, portalUrl, denyPermMaskGroupId);
		}
		if (!isValid)
		{
			sPBasePermissions = initialPermissions;
			isValid = true;
		}
		return sPBasePermissions;
	}

	public static SPCollaborationTypes GetTenantLevelCollaborationType(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "CollaborationTypeKey", SPCollaborationTypes.None, TenantSettingsReadMode.RequestCache);
	}

	public static SPCollaborationTypes GetTenantLevelCollaborationType(SPSiteSubscription siteSubscription, TenantSettingsReadMode readMode)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "CollaborationTypeKey", SPCollaborationTypes.None, readMode);
	}

	public static SPCollaborationTypes GetTenantLevelCollaborationTypeCached(SPSiteSubscription siteSubscription)
	{
		SPCollaborationTypes result = SPCollaborationTypes.None;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, useCachedValues: true);
		if (settings.TryGetProperty("CollaborationTypeKey", out string value) && !Enum.TryParse<SPCollaborationTypes>(value, ignoreCase: true, out result))
		{
			string output = "The collaboration key type stored in Subscription property bag is not of String Type.";
			ULS.SendTraceTag(18121679u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, output);
		}
		return result;
	}

	public static bool GetSharingEverEnabled(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "SharingEverEnabled", defaultValue: false, TenantSettingsReadMode.RequestCache);
	}

	public static void SetTenantLevelCollaborationType(SPSiteSubscription siteSubscription, SPCollaborationTypes collaborationType)
	{
		ULS.SendTraceTag(18112672u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "SetTenantLevelCollaborationType: Begin. CollaborationType: '{0}'.", collaborationType);
		SetSiteSubscriptionSetting(siteSubscription, "CollaborationTypeKey", collaborationType);
		SetSiteSubscriptionSetting(siteSubscription, "SharingEverEnabled", value: true);
	}

	public static bool GetExternalSharingTipsEnabledInTenant(SPSiteSubscription subscription)
	{
		return GetSiteSubscriptionSetting(subscription, "ShowExternalSharingTips", defaultValue: false);
	}

	public static void SetExternalSharingTipsEnabledInTenant(SPSiteSubscription siteSubscription, bool externalSharingTipsEnabled)
	{
		SetSiteSubscriptionSetting(siteSubscription, "ShowExternalSharingTips", value: false);
	}

	public static string GetExternalSharingHelpLinkUrlInTenant(SPSiteSubscription subscription)
	{
		return GetSiteSubscriptionSetting(subscription, "ExternalSharingHelpLink", null);
	}

	public static void SetExternalSharingHelpLinkUrlInTenant(SPSiteSubscription siteSubscription, string externalSharingHelpLinkUrl)
	{
		SetSiteSubscriptionSetting(siteSubscription, "ExternalSharingHelpLink", null);
	}

	public static bool GetSearchResolveSettingInTenant(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "DutyOfCarePeoplePicker", defaultValue: false);
	}

	public static void SetSearchResolveSettingInTenant(SPSiteSubscription siteSubscription, bool value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "DutyOfCarePeoplePicker", value);
	}

	public static SharingLinkKind GetTenantDefaultLinkType(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "DefaultSharingLinkType", SharingLinkKind.Uninitialized, TenantSettingsReadMode.RequestCache);
	}

	public static void SetTenantDefaultLinkType(SPSiteSubscription siteSubscription, SharingLinkKind defaultLinkType)
	{
		SetSiteSubscriptionSetting(siteSubscription, "DefaultSharingLinkType", defaultLinkType);
	}

	public static SharingLinkKind GetTenantFileAnonymousLinkPermission(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "FileAnonymousLinkPermission", SharingLinkKind.AnonymousEdit, TenantSettingsReadMode.RequestCache);
	}

	public static SharingLinkKind GetTenantFolderAnonymousLinkPermission(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "FolderAnonymousLinkPermission", SharingLinkKind.AnonymousEdit, TenantSettingsReadMode.RequestCache);
	}

	public static void SetTenantFileAnonymousLinkPermission(SPSiteSubscription siteSubscription, SharingLinkKind fileAnonymousLinkPermission)
	{
		if (IsValidTenantAnonymousLinkPermission(fileAnonymousLinkPermission))
		{
			SetSiteSubscriptionSetting(siteSubscription, "FileAnonymousLinkPermission", fileAnonymousLinkPermission);
		}
	}

	public static void SetTenantFolderAnonymousLinkPermission(SPSiteSubscription siteSubscription, SharingLinkKind folderAnonymousLinkPermission)
	{
		if (IsValidTenantAnonymousLinkPermission(folderAnonymousLinkPermission))
		{
			SetSiteSubscriptionSetting(siteSubscription, "FolderAnonymousLinkPermission", folderAnonymousLinkPermission);
		}
	}

	public static Role GetTenantDefaultLinkPermission(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "DefaultLinkPermission", Role.None, TenantSettingsReadMode.RequestCache);
	}

	public static void SetTenantDefaultLinkPermission(SPSiteSubscription siteSubscription, Role defaultLinkPermission)
	{
		SetSiteSubscriptionSetting(siteSubscription, "DefaultLinkPermission", defaultLinkPermission);
	}

	public static string GetTenantWhoCanShareAllowList(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "WhoCanShareAllowList", string.Empty, TenantSettingsReadMode.RequestCache);
	}

	public static void SetTenantWhoCanShareAllowList(SPSiteSubscription siteSubscription, string groupAcls)
	{
		if (string.IsNullOrWhiteSpace(groupAcls))
		{
			groupAcls = string.Empty;
		}
		string errorMessage = string.Empty;
		if (SPSharingUtility.ValidateSecurityGroupList(groupAcls, out errorMessage))
		{
			SetSiteSubscriptionSetting(siteSubscription, "WhoCanShareAllowList", groupAcls);
			ULS.SendTraceTag(22848320u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SetTenantWhoCanShareAllowList: Updated who can share acls {0} for site subscription: {1}.", groupAcls, siteSubscription.Id.Id.ToString());
			return;
		}
		ULS.SendTraceTag(19961361u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SetTenantWhoCanShareAllowList: Invalid who can share acls {0} for site subscription: {1}, error: {2}. Skipping set.", groupAcls, siteSubscription.Id.Id.ToString(), errorMessage);
		throw new SPException(errorMessage);
	}

	public static void SetGuestSharingGroupAllowList(SPSiteSubscription siteSubscription, string groupAcls)
	{
		if (string.IsNullOrWhiteSpace(groupAcls))
		{
			groupAcls = string.Empty;
		}
		string errorMessage = string.Empty;
		if (SPSharingUtility.ValidateSecurityGroupList(groupAcls, out errorMessage))
		{
			SetSiteSubscriptionSetting(siteSubscription, "GuestSharingGroupAllowList", groupAcls);
			ULS.SendTraceTag(22848321u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SetGuestSharingGroupAllowList: Updated guest sharing group acls {0} for site subscription: {1}.", groupAcls, siteSubscription.Id.Id.ToString());
			return;
		}
		ULS.SendTraceTag(22848322u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SetGuestSharingGroupAllowList: Invalid guest sharing group acls {0} for site subscription: {1}, error: {2}. Skipping set.", groupAcls, siteSubscription.Id.Id.ToString(), errorMessage);
		throw new SPException(errorMessage);
	}

	public static void SetTenantOwnerNotificationReshare(SPSiteSubscription siteSubscription, bool reshare)
	{
		SetSiteSubscriptionSetting(siteSubscription, "OwnerNotificationReshare", reshare.ToString());
	}

	public static void SetTenantOwnerNotificationAccept(SPSiteSubscription siteSubscription, bool accept)
	{
		SetSiteSubscriptionSetting(siteSubscription, "OwnerNotificationAccept", accept.ToString());
	}

	public static void SetTenantOwnerNotificationAnonymous(SPSiteSubscription siteSubscription, bool anonymous)
	{
		SetSiteSubscriptionSetting(siteSubscription, "OwnerNotificationAnonymous", anonymous.ToString());
	}

	public static SharingLinkKind GetDefaultSharingLinkTypeFromCollabrationType(SPSiteSubscription siteSubscription)
	{
		SPCollaborationTypes tenantLevelCollaborationType = GetTenantLevelCollaborationType(siteSubscription);
		if (tenantLevelCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink)
		{
			return SharingLinkKind.AnonymousEdit;
		}
		return SharingLinkKind.OrganizationEdit;
	}

	public static bool GetBlockMsoFbaAndIdcrlChallenges(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "SPO-BlockMsoFbaAndIdcrlChallenges", defaultValue: false);
	}

	public static void SetBlockMsoFbaAndIdcrlChallenges(SPSiteSubscription siteSubscription, bool value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "SPO-BlockMsoFbaAndIdcrlChallenges", value);
	}

	public static bool GetOfficeClientADALDisabledInTenant(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "OfficeClientADALDisabled", defaultValue: false);
	}

	public static void SetOfficeClientADALDisabledInTenant(SPSiteSubscription siteSubscription, bool officeClientADALDisabled)
	{
		SetSiteSubscriptionSetting(siteSubscription, "OfficeClientADALDisabled", officeClientADALDisabled);
	}

	public static bool GetRequireAcceptingAccountMatchInvitedAccountInTenant(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "RequireAcceptingAccountMatchInvitedAccount", defaultValue: false);
	}

	public static void SetRequireAcceptingAccountMatchInvitedAccountInTenant(SPSiteSubscription siteSubscription, bool value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "RequireAcceptingAccountMatchInvitedAccount", value);
	}

	public static void SetGenerateMobileFriendlyUrlsInTenant(SPSiteSubscription siteSubscription, bool value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "GenerateMobileFriendlyUrls", value);
	}

	public static bool GetPreventExternalUsersFromResharing(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "PreventExternalUsersFromResharing", defaultValue: false, TenantSettingsReadMode.RequestCache);
	}

	public static void SetPreventExternalUsersFromResharing(SPSiteSubscription siteSubscription, bool value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "PreventExternalUsersFromResharing", value);
	}

	public static SharingState GetODBMembersCanShare(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "ODBMembersCanShare", SharingState.Unspecified, TenantSettingsReadMode.RequestCache);
	}

	public static void SetODBMembersCanShare(SPSiteSubscription siteSubscription, SharingState value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "ODBMembersCanShare", value);
	}

	public static SharingState GetODBAccessRequests(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "ODBAccessRequests", SharingState.Unspecified, TenantSettingsReadMode.RequestCache);
	}

	public static void SetODBAccessRequests(SPSiteSubscription siteSubscription, SharingState value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "ODBAccessRequests", value);
	}

	public static bool GetProvisionSharedWithEveryoneFolderSetting(SPSiteSubscription siteSubscription)
	{
		bool result = false;
		if (siteSubscription == null)
		{
			result = true;
		}
		else
		{
			string siteSubscriptionSetting = GetSiteSubscriptionSetting(siteSubscription, "ProvisionSharedWithEveryoneFolder", string.Empty);
			if (!bool.TryParse(siteSubscriptionSetting, out result))
			{
				result = false;
			}
		}
		return result;
	}

	public static void SetProvisionSharedWithEveryoneFolderSetting(SPSiteSubscription siteSubscription, bool provisionSharedWithEveryoneFolder)
	{
		SetSiteSubscriptionSetting(siteSubscription, "ProvisionSharedWithEveryoneFolder", provisionSharedWithEveryoneFolder.ToString());
	}

	public static string GetSignInAccelerationDomain(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "TenantWhrValue", string.Empty);
	}

	public static void SetSignInAccelerationDomain(SPSiteSubscription siteSubscription, string value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "TenantWhrValue", value);
	}

	public static bool GetIPAddressEnforcement(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "IPAddressEnforcement", defaultValue: false);
	}

	public static void SetIPAddressEnforcement(SPSiteSubscription siteSubscription, bool value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "IPAddressEnforcement", value);
	}

	public static string GetIPAddressAllowList(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "IPAddressAllowList", string.Empty);
	}

	public static void SetIPAddressAllowList(SPSiteSubscription siteSubscription, string value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "IPAddressAllowList", value);
	}

	public static int GetIPAddressWACTokenLifetime(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "IPAddressWACTokenLifetime", 15);
	}

	public static void SetIPAddressWACTokenLifetime(SPSiteSubscription siteSubscription, int value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "IPAddressWACTokenLifetime", value);
	}

	public static bool GetUseFindPeopleInPeoplePickerInTenant(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "UseFindPeopleInPeoplePicker", defaultValue: false);
	}

	public static void SetUseFindPeopleInPeoplePickerInTenant(SPSiteSubscription siteSubscription, bool useFindPeopleInPeoplePicker)
	{
		SetSiteSubscriptionSetting(siteSubscription, "UseFindPeopleInPeoplePicker", useFindPeopleInPeoplePicker);
	}

	public static bool GetShowPeoplePickerSuggestionsForGuestUsers(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "ShowPeoplePickerSuggestionsForGuestUsers", defaultValue: false);
	}

	public static bool GetShowPeoplePickerSuggestionsForGuestUsersCached(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSettingCached(siteSubscription, "ShowPeoplePickerSuggestionsForGuestUsers", defaultValue: false);
	}

	public static void SetShowPeoplePickerSuggestionsForGuestUsers(SPSiteSubscription siteSubscription, bool enableShowPeoplePickerSuggestionsForGuestUsers)
	{
		SetSiteSubscriptionSetting(siteSubscription, "ShowPeoplePickerSuggestionsForGuestUsers", enableShowPeoplePickerSuggestionsForGuestUsers);
	}

	internal static int GetRequireAnonymousLinksExpireInDays(SPSiteSubscription subscription)
	{
		if (subscription != null)
		{
			int siteSubscriptionSetting = GetSiteSubscriptionSetting(subscription, "RequireAnonymousLinksExpireInDays", 0);
			if (IsRequireAnonymousLinksExpireInDaysValid(siteSubscriptionSetting))
			{
				return siteSubscriptionSetting;
			}
		}
		return -1;
	}

	internal static bool IsRequireAnonymousLinksExpireInDaysValid(int linkExpireInDays)
	{
		if (linkExpireInDays >= 1)
		{
			return linkExpireInDays <= 730;
		}
		return false;
	}

	internal static DateTime GetAnonymousLinksExpirationModifiedDate(SPSiteSubscription subscription)
	{
		if (subscription != null)
		{
			string siteSubscriptionSetting = GetSiteSubscriptionSetting(subscription, "AnonymousLinksExpirationModifiedDate", null, TenantSettingsReadMode.RequestCache);
			if (!string.IsNullOrWhiteSpace(siteSubscriptionSetting))
			{
				return DateTime.Parse(siteSubscriptionSetting, CultureInfo.InvariantCulture);
			}
		}
		return DateTime.UtcNow;
	}

	internal static bool IsValidTenantAnonymousLinkPermission(SharingLinkKind anonymousLinkPermission)
	{
		if (anonymousLinkPermission != SharingLinkKind.AnonymousView)
		{
			return anonymousLinkPermission == SharingLinkKind.AnonymousEdit;
		}
		return true;
	}

	public static bool GetRequiresEmailAttestation(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSettingCached(siteSubscription, "EmailAttestationRequired", defaultValue: false);
	}

	public static void SetRequiresEmailAttestation(SPSiteSubscription siteSubscription, bool value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "EmailAttestationRequired", value);
	}

	private static bool ValidateEmailAttestationReAuthTime(TimeSpan value)
	{
		if (value.TotalDays >= 1.0)
		{
			return value.TotalDays <= 365.0;
		}
		return false;
	}

	public static void SetTenantEmailAttestationReAuthTime(SPSiteSubscription siteSubscription, TimeSpan value)
	{
		if (ValidateEmailAttestationReAuthTime(value))
		{
			SetSiteSubscriptionSetting(siteSubscription, "EmailAttestationReAuthTime", value.ToString("c"));
			return;
		}
		throw new ArgumentOutOfRangeException("TimeSpan must be between 1 and 365 days. TimeSpan: {0}", value.ToString());
	}

	public static TimeSpan GetTenantEmailAttestationReAuthTime(SPSiteSubscription siteSubscription)
	{
		string siteSubscriptionSettingCached = GetSiteSubscriptionSettingCached(siteSubscription, "EmailAttestationReAuthTime", DefaultEmailAttestationTimeSpan);
		if (!TimeSpan.TryParse(siteSubscriptionSettingCached, out var result))
		{
			result = TimeSpan.FromDays(30.0);
			ULS.SendTraceTag(23352074u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "SPCollaborationTypesHelper.GetTenantEmailAttestationReAuthTime: Failed to parse the stored timespan. value: {0}", siteSubscriptionSettingCached);
		}
		return result;
	}

	internal static bool GetTenantEmailAuthGuestsDisabled(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSettingCached(siteSubscription, "EmailAuthGuestsDisabled", defaultValue: false);
	}

	private static void OverrideDefaultNoAcpForMySite(string prefix, ref NoACP noAcp, ref bool defaultUsed)
	{
		if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.FileServiceV2DefaultMySiteNoAcp) && noAcp == NoACP.NotTenantControlled && prefix != null && prefix.Equals("personal", StringComparison.OrdinalIgnoreCase))
		{
			defaultUsed = false;
			noAcp = NoACP.Enabled;
			ULS.SendTraceTag(25208218u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPCollaborationTypesHelper.OverrideDefaultNoAcpForMySite: Forcing NoACP.Enabled for my site host");
		}
	}

	public static bool GetIdleSessionSignOutForUnmanagedDevicesEnabled(SPSiteSubscription siteSubscription)
	{
		string value = false.ToString();
		SPIdleSessionSignOutSettings sPIdleSessionSignOutSettings = new SPIdleSessionSignOutSettings(enabled: false, 0L, 0L);
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (!settings.TryGetProperty("SPO-IdleSessionSignOutForUnmanagedDevices", out value))
			{
				LogAbsentTenantSettingsProperty("SPO-IdleSessionSignOutForUnmanagedDevices");
				value = false.ToString();
			}
			sPIdleSessionSignOutSettings = new SPIdleSessionSignOutSettings(value);
		}
		return sPIdleSessionSignOutSettings.Enabled;
	}

	public static bool GetIdleSessionSignOutForUnmanagedDevicesEnabled(SPSiteSubscriptionSettings siteSubscriptionSettings)
	{
		string value = false.ToString();
		SPIdleSessionSignOutSettings sPIdleSessionSignOutSettings = new SPIdleSessionSignOutSettings(enabled: false, 0L, 0L);
		if (siteSubscriptionSettings != null && !siteSubscriptionSettings.TryGetProperty("SPO-IdleSessionSignOutForUnmanagedDevices", out value))
		{
			LogAbsentTenantSettingsProperty("SPO-IdleSessionSignOutForUnmanagedDevices");
			value = false.ToString();
		}
		sPIdleSessionSignOutSettings = new SPIdleSessionSignOutSettings(value);
		return sPIdleSessionSignOutSettings.Enabled;
	}

	public static string GetIdleSessionSignOutForUnmanagedDevicesSettings(SPSiteSubscription siteSubscription)
	{
		string settingsString = false.ToString();
		if (siteSubscription != null)
		{
			GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty("SPO-IdleSessionSignOutForUnmanagedDevices", out settingsString))
				{
					LogAbsentTenantSettingsProperty("SPO-IdleSessionSignOutForUnmanagedDevices");
					settingsString = false.ToString();
				}
			});
			SPIdleSessionSignOutSettings sPIdleSessionSignOutSettings = new SPIdleSessionSignOutSettings(settingsString);
			settingsString = sPIdleSessionSignOutSettings.Serialize();
		}
		return settingsString;
	}

	public static bool SetIdleSessionSignOutForUnmanagedDevicesSettings(SPSiteSubscription siteSubscription, bool enabled, TimeSpan warnAfter, TimeSpan signOutAfter)
	{
		bool result = false;
		if (siteSubscription != null)
		{
			SPIdleSessionSignOutSettings settings = new SPIdleSessionSignOutSettings(enabled, (long)warnAfter.TotalSeconds, (long)signOutAfter.TotalSeconds);
			if (settings.Validate())
			{
				SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
				{
					propertyCollection.SetValue("SPO-IdleSessionSignOutForUnmanagedDevices", settings.Serialize());
					propertyCollection.Update();
				}, "SPO-IdleSessionSignOutForUnmanagedDevices", settings.Serialize());
				result = true;
			}
		}
		return result;
	}

	internal static bool GetCommentsOnSitePagesDisabled(SPSiteSubscription siteSubscription, bool useCache)
	{
		if (useCache)
		{
			return GetSiteSubscriptionSettingCached(siteSubscription, "CommentsOnSitePagesDisabled", defaultValue: false);
		}
		return GetSiteSubscriptionSetting(siteSubscription, "CommentsOnSitePagesDisabled", defaultValue: false);
	}

	internal static void SetCommentsOnSitePagesDisabled(SPSiteSubscription siteSubscription, bool value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "CommentsOnSitePagesDisabled", value);
	}

	internal static string GetPrefixForSite(SPSite site)
	{
		return GetPrefixForSite(site.HostHeaderIsSiteName, site.ServerRelativeUrl, site.WebApplication);
	}

	private static string GetPrefixForSite(bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp)
	{
		string result = string.Empty;
		SPPrefixCollection sPPrefixCollection = null;
		if (hostHeaderIsSiteName)
		{
			sPPrefixCollection = SPWebService.ContentService.HostHeaderPrefixes;
		}
		else
		{
			if (null == webApp)
			{
				throw new ArgumentNullException("webApp");
			}
			sPPrefixCollection = webApp.Prefixes;
		}
		if (sPPrefixCollection != null)
		{
			SPPrefix matchedPrefix = null;
			sPPrefixCollection.FindSiteRoot(serverRelativeUrl, out matchedPrefix);
			if (matchedPrefix != null)
			{
				string name = matchedPrefix.Name;
				if (!string.IsNullOrWhiteSpace(name))
				{
					result = name;
				}
			}
		}
		return result;
	}

	private static void WriteTraceLog(string message)
	{
		if (!string.IsNullOrEmpty(message))
		{
			ULS.SendTraceTag(23094338u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, message);
		}
	}

	private static void WriteUnexpectedTraceLog(string message)
	{
		if (!string.IsNullOrEmpty(message))
		{
			ULS.SendTraceTag(23094341u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, message);
		}
	}
}
