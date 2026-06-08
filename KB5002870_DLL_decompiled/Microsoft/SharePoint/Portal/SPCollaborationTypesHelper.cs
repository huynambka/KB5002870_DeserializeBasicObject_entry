using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint.Portal;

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
					int num = checked(array.Length - 1) / 2;
					checked
					{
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
						ULS.SendTraceTag(4990049u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output);
					}
					stringBuilder.AppendFormat(CultureInfo.InvariantCulture, "{0}{1}{2}{3}", current.Key, '#', current.Value.ToString(), '#');
				}
			}
			return stringBuilder.ToString();
		}

		internal static PrefixSharingMap<EnumType> Deserialize(SPSiteSubscription siteSubscription, string propertyName, IsValidEnum<EnumType> enumValidator = null)
		{
			return Deserialize(siteSubscription, propertyName, (TenantSettingsReadMode)2, enumValidator);
		}

		internal static PrefixSharingMap<EnumType> Deserialize(SPSiteSubscription siteSubscription, string propertyName, TenantSettingsReadMode readMode, IsValidEnum<EnumType> enumValidator = null)
		{
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			PrefixSharingMap<EnumType> result = null;
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				string text = default(string);
				if (subscriptionSettings.TryGetProperty(propertyName, ref text))
				{
					string text2 = text;
					PrefixSharingMap<EnumType> prefixSharingMap = Deserialize(text2, siteSubscription, propertyName, enumValidator);
					if (prefixSharingMap == null)
					{
						string output = "Incorrect prefix sharing map: \"" + text2 + "\"";
						ULS.SendTraceTag(23367750u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output);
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
			string text = default(string);
			if (subscriptionSettings.TryGetProperty(propertyName, ref text))
			{
				string text2 = text;
				PrefixSharingMap<EnumType> prefixSharingMap2 = Deserialize(text2, siteSubscription, propertyName, enumValidator);
				if (prefixSharingMap2 == null)
				{
					string output = "Incorrect prefix sharing map: \"" + text2 + "\"";
					ULS.SendTraceTag(22857632u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output);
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
				string text = default(string);
				if (subscriptionSettings.TryGetProperty(propertyName, ref text))
				{
					string text2 = text;
					PrefixSharingMap<EnumType> prefixSharingMap = Deserialize(text2, siteSubscription, propertyName, enumValidator);
					if (prefixSharingMap == null)
					{
						string output = "Incorrect prefix sharing map: \"" + text2 + "\"";
						ULS.SendTraceTag(18121677u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output);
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
				((SPSiteSubscriptionSettingsObject)propertyCollection).Update();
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

	internal const SharingState ODBAccessRequestsDefault = (SharingState)0;

	internal const string RequireAcceptingAccountMatchInvitedAccountPropertyName = "RequireAcceptingAccountMatchInvitedAccount";

	internal const bool RequireAcceptingAccountMatchInvitedAccountDefault = false;

	internal const string GenerateMobileFriendlyUrlsPropertyName = "GenerateMobileFriendlyUrls";

	internal const bool GenerateMobileFriendlyUrlsDefault = true;

	internal const string ProvisionSharedWithEveryoneFolderPropertyName = "ProvisionSharedWithEveryoneFolder";

	internal const string DefaultLinkTypePropertyName = "DefaultSharingLinkType";

	internal const SharingLinkKind DefaultLinkTypeDefault = (SharingLinkKind)0;

	internal const string FolderAnonymousLinkPermissionPropertyName = "FolderAnonymousLinkPermission";

	internal const string FileAnonymousLinkPermissionPropertyName = "FileAnonymousLinkPermission";

	internal const SharingLinkKind DefaultTenantFileAnonymousLinkPermission = (SharingLinkKind)5;

	internal const SharingLinkKind DefaultTenantFolderAnonymousLinkPermission = (SharingLinkKind)5;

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
		return GetEveryoneClaimEnabledDefaultValue((siteSubscription == null) ? Guid.Empty : siteSubscription.Id.Id);
	}

	internal static bool GetAllUserClaimEnabledDefaultValue(SPSiteSubscription siteSubscription)
	{
		return GetAllUserClaimEnabledDefaultValue((siteSubscription == null) ? Guid.Empty : siteSubscription.Id.Id);
	}

	internal static bool GetAllUserClaimEnabledDefaultValue(Guid siteSubscriptionId)
	{
		WriteTraceLog("SPCollaborationTypesHelper.GetAllUserClaimEnabledDefaultValue: AllUserClaimEnabled default value is true");
		return true;
	}

	public static bool GuestSharingEnabledOnFarm()
	{
		bool flag = false;
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			string output = "Local farm does not exist.  Therefore, treating as if guest sharing is disabled on the farm.";
			ULS.SendTraceTag(4990081u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output);
		}
		else if (!((SPPersistedObject)SPFarm.Local).Properties.ContainsKey("GuestSharingEnabled"))
		{
			string output2 = string.Format(CultureInfo.InvariantCulture, "Local farm does not have a '{0}' property.  Therefore, guest sharing is disabled on the farm.", new object[1] { "GuestSharingEnabled" });
			ULS.SendTraceTag(4990082u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output2);
		}
		else
		{
			bool? flag2 = ((SPPersistedObject)SPFarm.Local).Properties["GuestSharingEnabled"] as bool?;
			if (!flag2.HasValue)
			{
				string output3 = string.Format(CultureInfo.InvariantCulture, "'{0}' property on local farm is not boolean.  Therefore, guest sharing is disabled on the farm.", new object[1] { "GuestSharingEnabled" });
				ULS.SendTraceTag(4990083u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output3);
			}
			else
			{
				flag = flag2.Value;
				string output4 = string.Format(CultureInfo.InvariantCulture, "Value of '{0}' property on local farm is {1}.", new object[2] { "GuestSharingEnabled", flag });
				ULS.SendTraceTag(4990084u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output4);
			}
		}
		return flag;
	}

	public static bool GuestSharingUIEnabledOnFarm()
	{
		bool flag = false;
		if ((SPPersistedObject)(object)SPFarm.Local == (SPPersistedObject)null)
		{
			string output = "Local farm does not exist.  Therefore, treating as if guest sharing UI is disabled on the farm.";
			ULS.SendTraceTag(4990085u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output);
		}
		else if (!((SPPersistedObject)SPFarm.Local).Properties.ContainsKey("SPO-GuestSharingUIEnabled"))
		{
			string output2 = string.Format(CultureInfo.InvariantCulture, "Local farm does not have a '{0}' property.  Therefore, guest sharing UI is disabled on the farm.", new object[1] { "SPO-GuestSharingUIEnabled" });
			ULS.SendTraceTag(4990086u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output2);
		}
		else
		{
			bool? flag2 = ((SPPersistedObject)SPFarm.Local).Properties["SPO-GuestSharingUIEnabled"] as bool?;
			if (!flag2.HasValue)
			{
				string output3 = string.Format(CultureInfo.InvariantCulture, "'{0}' property on local farm is not boolean.  Therefore, guest sharing UIs is disabled on the farm.", new object[1] { "SPO-GuestSharingUIEnabled" });
				ULS.SendTraceTag(4990087u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, output3);
			}
			else
			{
				flag = flag2.Value;
				string output4 = string.Format(CultureInfo.InvariantCulture, "Value of '{0}' property on local farm is {1}.", new object[2] { "SPO-GuestSharingUIEnabled", flag });
				ULS.SendTraceTag(4990088u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output4);
			}
		}
		return flag;
	}

	public static bool GetShowExternalSharingWarningOnFarm()
	{
		if ((SPPersistedObject)(object)SPFarm.Local != (SPPersistedObject)null && ((SPPersistedObject)SPFarm.Local).Properties.ContainsKey("ShowExternalSharingWarning"))
		{
			bool? flag = ((SPPersistedObject)SPFarm.Local).Properties["ShowExternalSharingWarning"] as bool?;
			if (flag.HasValue)
			{
				bool value = flag.Value;
				string output = string.Format(CultureInfo.InvariantCulture, "Value of '{0}' property on local farm is {1}.", new object[2] { "ShowExternalSharingWarning", value });
				ULS.SendTraceTag(4990089u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output);
				return value;
			}
		}
		string output2 = string.Format(CultureInfo.InvariantCulture, "'{0}' property on local farm is false because Farm doesn't exist, or property doesn't exist, or it's not a Boolean.", new object[1] { "ShowExternalSharingWarning" });
		ULS.SendTraceTag(4990090u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output2);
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
		return GetMaxCollaborationTypeForSite(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, (TenantSettingsReadMode)2);
	}

	private static SPCollaborationTypes GetMaxCollaborationTypeForSite(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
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
		PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = PrefixSharingMap<SPCollaborationTypes>.Deserialize(siteSubscription, "SitePrefixSharingMap", (IsValidEnum<SPCollaborationTypes>)IsLimitedCollaborationTypeValidator);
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
		if ((SPPersistedObject)(object)webApp == (SPPersistedObject)null)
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
		if ((SPPersistedObject)(object)webApp == (SPPersistedObject)null)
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
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrWhiteSpace(serverRelativeUrl))
		{
			throw new ArgumentNullException("serverRelativeUrl is null or empty.");
		}
		if ((SPPersistedObject)(object)webApp == (SPPersistedObject)null)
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
		return IsShareByLinkEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, (TenantSettingsReadMode)2);
	}

	private static bool IsShareByLinkEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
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
		return IsShareByEmailUIEnabledOnSiteSubscription(siteSubscription, hostHeaderIsSiteName, serverRelativeUrl, webApp, (TenantSettingsReadMode)2);
	}

	private static bool IsShareByEmailUIEnabledOnSiteSubscription(SPSiteSubscription siteSubscription, bool hostHeaderIsSiteName, string serverRelativeUrl, SPWebApplication webApp, TenantSettingsReadMode readMode)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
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
		return GetMaxCollaborationTypeForPrefix(siteSubscription, prefix, (TenantSettingsReadMode)2);
	}

	public static SPCollaborationTypes GetMaxCollaborationTypeForPrefix(SPSiteSubscription siteSubscription, string prefix, TenantSettingsReadMode readMode)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		SPCollaborationTypes result = SPCollaborationTypes.ExtranetWithShareByLink;
		PrefixSharingMap<SPCollaborationTypes> prefixSharingMap = PrefixSharingMap<SPCollaborationTypes>.Deserialize(siteSubscription, "SitePrefixSharingMap", readMode, IsLimitedCollaborationTypeValidator);
		if (prefixSharingMap != null && prefixSharingMap.ContainsKey(prefix))
		{
			result = prefixSharingMap[prefix];
		}
		return result;
	}

	private static void LogAbsentTenantSettingsProperty(string propertyName)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant cannot be retrieved, because the tenant settings don't exist, or property doesn't exist, or it's not of the intended type.", new object[1] { propertyName });
		ULS.SendTraceTag(5566734u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output);
	}

	private static void LogTenantSettingsPropertyValue(string propertyName, object propertyValue)
	{
		string output = string.Format(CultureInfo.InvariantCulture, "'{0}' property in tenant is being reported as: {1}.", new object[2] { propertyName, propertyValue });
		ULS.SendTraceTag(5566737u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output);
	}

	private static void GetSiteSubscriptionProperty(SPSiteSubscription siteSubscription, GetPropertyCallback callback)
	{
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings val = null;
			if (val == null)
			{
				val = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseSssCache)) ? SPSiteSubscriptionSettings.GetSettings(siteSubscription) : SPSiteSubscriptionSettings.GetSettings(siteSubscription, false));
			}
			if (val != null)
			{
				callback(val);
			}
		}
	}

	public static T GetSiteSubscriptionSetting<T>(SPSiteSubscription siteSubscription, string propertyName, T defaultValue, TenantSettingsReadMode readMode) where T : struct, IConvertible
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		T value = defaultValue;
		if (siteSubscription != null)
		{
			string valueString = default(string);
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (subscriptionSettings.TryGetProperty(propertyName, ref valueString))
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
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		string value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, ref value))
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
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		bool value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, ref value))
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
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		int value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionPropertyCore(siteSubscription, readMode, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, ref value))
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
			ULS.SendTraceTag(23367753u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, message);
		}
	}

	private static void LogVerboseMessage(string message)
	{
		if (message != null)
		{
			ULS.SendTraceTag(23367756u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, message);
		}
	}

	private static void LogAbsentSiteSubscription(string message)
	{
		ULS.SendTraceTag(23367760u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, message);
	}

	private static void GetSiteSubscriptionPropertyCore(SPSiteSubscription siteSubscription, TenantSettingsReadMode readMode, GetPropertyCallback callback)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Expected I4, but got Unknown
		if (siteSubscription == null)
		{
			return;
		}
		SPSiteSubscriptionSettings val = null;
		switch ((int)readMode)
		{
		case 0:
			val = SPSiteSubscriptionSettings.GetSettings(siteSubscription, false);
			break;
		case 1:
			val = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
			break;
		case 2:
			if (val == null)
			{
				val = SPSiteSubscriptionSettings.GetSettings(siteSubscription, false);
			}
			break;
		default:
			val = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
			break;
		}
		if (val != null)
		{
			callback(val);
		}
	}

	private static void GetSiteSubscriptionPropertyCached(SPSiteSubscription siteSubscription, GetPropertyCallback callback)
	{
		if (siteSubscription != null)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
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
			if (local != null)
			{
				SPSiteSubscriptionPropertyCollection properties = local.GetProperties(siteSubscription);
				if (0 == 0)
				{
					callback(properties);
				}
			}
		}
		else
		{
			string output = "Site subscription for the current tenant does not exist.";
			ULS.SendTraceTag(4990051u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output);
		}
	}

	public static bool GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, bool defaultValue)
	{
		bool value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, ref value))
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
			ULS.SendTraceTag(16827532u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output);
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
				if (!subscriptionSettings.TryGetProperty(propertyName, ref value))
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
			ULS.SendTraceTag(20555351u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output);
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
				if (!subscriptionSettings.TryGetProperty(propertyName, ref value))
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
			ULS.SendTraceTag(23352071u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output);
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
				if (!subscriptionSettings.TryGetProperty(propertyName, ref value))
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
			ULS.SendTraceTag(17158223u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output);
		}
		return value;
	}

	public static void SetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, int value)
	{
		string text = null;
		if (siteSubscription != null)
		{
			text = $"Setting site subscription property: '{propertyName}'. New value: '{value}'.";
			ULS.SendTraceTag(18430158u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, text);
			SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				propertyCollection.SetValue(propertyName, value);
				((SPSiteSubscriptionSettingsObject)propertyCollection).Update();
			}, propertyName, value.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			text = $"SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{value}' cannot be set for property: '{propertyName}'.";
			ULS.SendTraceTag(18430162u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, text);
		}
	}

	public static void SetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, bool value)
	{
		string text = null;
		if (siteSubscription != null)
		{
			text = $"Setting site subscription property: '{propertyName}'. New value: '{value}'.";
			ULS.SendTraceTag(16827535u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, text);
			SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				propertyCollection.SetValue(propertyName, value);
				((SPSiteSubscriptionSettingsObject)propertyCollection).Update();
			}, propertyName, value.ToString(CultureInfo.InvariantCulture));
		}
		else
		{
			text = $"SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{value}' cannot be set for property: '{propertyName}'.";
			ULS.SendTraceTag(16827538u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, text);
		}
	}

	public static string GetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, string defaultValue)
	{
		string value = defaultValue;
		if (siteSubscription != null)
		{
			GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (!subscriptionSettings.TryGetProperty(propertyName, ref value))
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
			ULS.SendTraceTag(16827541u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output);
		}
		return value;
	}

	public static void SetSiteSubscriptionSetting(SPSiteSubscription siteSubscription, string propertyName, string value)
	{
		string text = null;
		if (siteSubscription != null)
		{
			text = $"Setting site subscription property: '{propertyName}'. New value: '{value}'.";
			ULS.SendTraceTag(16827544u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, text);
			SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				propertyCollection.SetValue(propertyName, value);
				((SPSiteSubscriptionSettingsObject)propertyCollection).Update();
			}, propertyName, value);
		}
		else
		{
			text = $"SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{value}' cannot be set for property: '{propertyName}'.";
			ULS.SendTraceTag(16827547u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, text);
		}
	}

	public static T GetSiteSubscriptionSetting<T>(SPSiteSubscription siteSubscription, string propertyName, T defaultValue) where T : struct, IConvertible
	{
		T value = defaultValue;
		if (siteSubscription != null)
		{
			string valueString = default(string);
			GetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionSettings subscriptionSettings)
			{
				if (subscriptionSettings.TryGetProperty(propertyName, ref valueString))
				{
					if (!Enum.TryParse<T>(valueString, ignoreCase: true, out value))
					{
						string output2 = "The collaboration key type stored in Subscription property bag is not of String Type.";
						ULS.SendTraceTag(16827550u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output2);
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
			ULS.SendTraceTag(16827553u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, output);
		}
		return value;
	}

	public static void SetSiteSubscriptionSetting<T>(SPSiteSubscription siteSubscription, string propertyName, T value) where T : struct, IConvertible
	{
		string text = null;
		if (siteSubscription != null)
		{
			text = $"Setting site subscription enum property: '{propertyName}'. New value: '{value}'.";
			ULS.SendTraceTag(16827584u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, text);
			string valueString = Enum.GetName(typeof(T), value);
			SetSiteSubscriptionProperty(siteSubscription, delegate(SPSiteSubscriptionPropertyCollection propertyCollection)
			{
				propertyCollection.SetValue(propertyName, valueString);
				((SPSiteSubscriptionSettingsObject)propertyCollection).Update();
			}, propertyName, valueString);
		}
		else
		{
			text = $"SPSiteSubscription is null in SetSiteSubscriptionSetting. New value '{value}' cannot be set for property: '{propertyName}'.";
			ULS.SendTraceTag(16827587u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Verbose, text);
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
			string siteSubscriptionSetting = GetSiteSubscriptionSetting(siteSubscription, PropertyNameToSubscriptionSettingDictionary[propertyName], string.Empty, (TenantSettingsReadMode)2);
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
			bool flag = false;
			if (subscriptionSettings.TryGetProperty(propertyName, ref flag))
			{
				result = ((!flag) ? NoACP.Disabled : NoACP.Enabled);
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
		bool flag = false;
		if (subscriptionSettings.TryGetProperty(propertyName, ref flag))
		{
			return (!flag) ? NoACP.Disabled : NoACP.Enabled;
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
			((SPSiteSubscriptionSettingsObject)propertyCollection).Update();
		});
	}

	public static void SetTenantNoACPForPrefix(SPSiteSubscription siteSubscription, string prefix, NoACP noACPValue)
	{
		PrefixSharingMap<NoACP>.Deserialize(siteSubscription, "SitePrefixNoACPMap")?.SetEnumForPrefix(prefix, noACPValue);
	}

	private static SPBasePermissions ApplyNoACPToPermissions(NoACP noACPValue, SPBasePermissions initialPermissions)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions val = initialPermissions;
		switch (noACPValue)
		{
		case NoACP.Disabled:
			val = (SPBasePermissions)(val & -262145);
			break;
		case NoACP.Enabled:
			val = (SPBasePermissions)(val | 0x40000);
			break;
		default:
			ULS.SendTraceTag(4990091u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, "Not Tenant Controlled should be the only other setting. Encountered: " + noACPValue);
			break;
		case NoACP.NotTenantControlled:
			break;
		}
		return val;
	}

	private static SPBasePermissions GetACPAdjustedPermissionsForPrefixSite(SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		NoACP tenantNoACP = GetTenantNoACP(siteSubscription, site, out isValid);
		return ApplyNoACPToPermissions(tenantNoACP, initialPermissions);
	}

	private static SPBasePermissions GetACPAdjustedPermissionsForPrefixSite(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		NoACP tenantNoACP = GetTenantNoACP(subscriptionSettings, siteSubscription, site, out isValid);
		return ApplyNoACPToPermissions(tenantNoACP, initialPermissions);
	}

	private static SPBasePermissions TryGetACPAdjustedPermissionsForKnownSite(SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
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
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions val = initialPermissions;
		isValid = false;
		val = GetACPAdjustedPermissionsForPrefixSite(siteSubscription, site, initialPermissions, out isValid);
		if (!isValid)
		{
			val = TryGetACPAdjustedPermissionsForKnownSite(siteSubscription, site, initialPermissions, out isValid, portalUrl, denyPermMaskGroupId);
		}
		if (!isValid)
		{
			val = initialPermissions;
			isValid = true;
		}
		return val;
	}

	public static SPBasePermissions GetACPAdjustedPermissionsForSite(SPSiteSubscriptionSettings subscriptionSettings, SPSiteSubscription siteSubscription, SPSite site, SPBasePermissions initialPermissions, out bool isValid, string portalUrl = null, string denyPermMaskGroupId = null)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		SPBasePermissions val = initialPermissions;
		isValid = false;
		val = GetACPAdjustedPermissionsForPrefixSite(subscriptionSettings, siteSubscription, site, initialPermissions, out isValid);
		if (!isValid)
		{
			val = TryGetACPAdjustedPermissionsForKnownSite(subscriptionSettings, siteSubscription, site, initialPermissions, out isValid, portalUrl, denyPermMaskGroupId);
		}
		if (!isValid)
		{
			val = initialPermissions;
			isValid = true;
		}
		return val;
	}

	public static SPCollaborationTypes GetTenantLevelCollaborationType(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "CollaborationTypeKey", SPCollaborationTypes.None, (TenantSettingsReadMode)2);
	}

	public static SPCollaborationTypes GetTenantLevelCollaborationType(SPSiteSubscription siteSubscription, TenantSettingsReadMode readMode)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetSiteSubscriptionSetting(siteSubscription, "CollaborationTypeKey", SPCollaborationTypes.None, readMode);
	}

	public static SPCollaborationTypes GetTenantLevelCollaborationTypeCached(SPSiteSubscription siteSubscription)
	{
		SPCollaborationTypes result = SPCollaborationTypes.None;
		SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
		string value = default(string);
		if (settings.TryGetProperty("CollaborationTypeKey", ref value) && !Enum.TryParse<SPCollaborationTypes>(value, ignoreCase: true, out result))
		{
			string output = "The collaboration key type stored in Subscription property bag is not of String Type.";
			ULS.SendTraceTag(18121680u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, output);
		}
		return result;
	}

	public static bool GetSharingEverEnabled(SPSiteSubscription siteSubscription)
	{
		return GetSiteSubscriptionSetting(siteSubscription, "SharingEverEnabled", defaultValue: false, (TenantSettingsReadMode)2);
	}

	public static void SetTenantLevelCollaborationType(SPSiteSubscription siteSubscription, SPCollaborationTypes collaborationType)
	{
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
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "DefaultSharingLinkType", (SharingLinkKind)0, (TenantSettingsReadMode)2);
	}

	public static void SetTenantDefaultLinkType(SPSiteSubscription siteSubscription, SharingLinkKind defaultLinkType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "DefaultSharingLinkType", defaultLinkType);
	}

	public static SharingLinkKind GetTenantFileAnonymousLinkPermission(SPSiteSubscription siteSubscription)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "FileAnonymousLinkPermission", (SharingLinkKind)5, (TenantSettingsReadMode)2);
	}

	public static SharingLinkKind GetTenantFolderAnonymousLinkPermission(SPSiteSubscription siteSubscription)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "FolderAnonymousLinkPermission", (SharingLinkKind)5, (TenantSettingsReadMode)2);
	}

	public static void SetTenantFileAnonymousLinkPermission(SPSiteSubscription siteSubscription, SharingLinkKind fileAnonymousLinkPermission)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidTenantAnonymousLinkPermission(fileAnonymousLinkPermission))
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "FileAnonymousLinkPermission", fileAnonymousLinkPermission);
		}
	}

	public static void SetTenantFolderAnonymousLinkPermission(SPSiteSubscription siteSubscription, SharingLinkKind folderAnonymousLinkPermission)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		if (IsValidTenantAnonymousLinkPermission(folderAnonymousLinkPermission))
		{
			SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingLinkKind>(siteSubscription, "FolderAnonymousLinkPermission", folderAnonymousLinkPermission);
		}
	}

	public static Role GetTenantDefaultLinkPermission(SPSiteSubscription siteSubscription)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<Role>(siteSubscription, "DefaultLinkPermission", (Role)0, (TenantSettingsReadMode)2);
	}

	public static void SetTenantDefaultLinkPermission(SPSiteSubscription siteSubscription, Role defaultLinkPermission)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPCollaborationTypesHelper.SetSiteSubscriptionSetting<Role>(siteSubscription, "DefaultLinkPermission", defaultLinkPermission);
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
		if (tenantLevelCollaborationType != SPCollaborationTypes.ExtranetWithShareByLink)
		{
			return (SharingLinkKind)3;
		}
		return (SharingLinkKind)5;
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
		return GetSiteSubscriptionSetting(siteSubscription, "PreventExternalUsersFromResharing", defaultValue: false, (TenantSettingsReadMode)2);
	}

	public static void SetPreventExternalUsersFromResharing(SPSiteSubscription siteSubscription, bool value)
	{
		SetSiteSubscriptionSetting(siteSubscription, "PreventExternalUsersFromResharing", value);
	}

	public static SharingState GetODBMembersCanShare(SPSiteSubscription siteSubscription)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingState>(siteSubscription, "ODBMembersCanShare", (SharingState)0, (TenantSettingsReadMode)2);
	}

	public static void SetODBMembersCanShare(SPSiteSubscription siteSubscription, SharingState value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingState>(siteSubscription, "ODBMembersCanShare", value);
	}

	public static SharingState GetODBAccessRequests(SPSiteSubscription siteSubscription)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return SPCollaborationTypesHelper.GetSiteSubscriptionSetting<SharingState>(siteSubscription, "ODBAccessRequests", (SharingState)0, (TenantSettingsReadMode)2);
	}

	public static void SetODBAccessRequests(SPSiteSubscription siteSubscription, SharingState value)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SPCollaborationTypesHelper.SetSiteSubscriptionSetting<SharingState>(siteSubscription, "ODBAccessRequests", value);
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
			string siteSubscriptionSetting = GetSiteSubscriptionSetting(subscription, "AnonymousLinksExpirationModifiedDate", null, (TenantSettingsReadMode)2);
			if (!string.IsNullOrWhiteSpace(siteSubscriptionSetting))
			{
				return DateTime.Parse(siteSubscriptionSetting, CultureInfo.InvariantCulture);
			}
		}
		return DateTime.UtcNow;
	}

	internal static bool IsValidTenantAnonymousLinkPermission(SharingLinkKind anonymousLinkPermission)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)anonymousLinkPermission != 4)
		{
			return (int)anonymousLinkPermission == 5;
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
			return TimeSpan.FromDays(30.0);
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
		}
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
		SPPrefixCollection val = null;
		if (hostHeaderIsSiteName)
		{
			val = SPWebService.ContentService.HostHeaderPrefixes;
		}
		else
		{
			if ((SPPersistedObject)null == (SPPersistedObject)(object)webApp)
			{
				throw new ArgumentNullException("webApp");
			}
			val = webApp.Prefixes;
		}
		if (val != null)
		{
			SPPrefix val2 = null;
			val.FindSiteRoot(serverRelativeUrl, ref val2);
			if (val2 != null)
			{
				string name = val2.Name;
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
			ULS.SendTraceTag(23094339u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Medium, message);
		}
	}

	private static void WriteUnexpectedTraceLog(string message)
	{
		if (!string.IsNullOrEmpty(message))
		{
			ULS.SendTraceTag(23094342u, ULSCat.msoulscat_SPS_Runtime, ULSTraceLevel.Unexpected, message);
		}
	}
}
