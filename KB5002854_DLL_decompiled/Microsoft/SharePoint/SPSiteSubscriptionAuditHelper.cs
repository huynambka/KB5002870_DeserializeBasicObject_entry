using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint;

internal static class SPSiteSubscriptionAuditHelper
{
	private static readonly Func<string, string> BoolPolicyDecorator = delegate(string value)
	{
		string result = value;
		if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase))
		{
			result = "Disabled";
		}
		if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase))
		{
			result = "Enabled";
		}
		return result;
	};

	private static readonly Func<string, string> FlippedBoolPolicyDecorator = delegate(string value)
	{
		string result = value;
		if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase))
		{
			result = "Enabled";
		}
		if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase))
		{
			result = "Disabled";
		}
		return result;
	};

	private static readonly IDictionary<string, SPSiteSubscriptionAuditContext> AuditDictionary = new Dictionary<string, SPSiteSubscriptionAuditContext>
	{
		{
			"RequireAcceptingAccountMatchInvitedAccount",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.RequireAcceptingAccountMatchInvitedAccount, "RequireAcceptingAccountMatchInvitedAccount", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"BccExternalSharingInvitations",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.BccSharingInvitations, "BccExternalSharingInvitations", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"BccExternalSharingInvitationsList",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.BccSharingInvitationsList, "BccExternalSharingInvitationsList", string.Empty)
		},
		{
			"RequireAnonymousLinksExpireInDays",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.RequireAnonymousLinksExpireInDays, "RequireAnonymousLinksExpireInDays", "0")
		},
		{
			"CollaborationTypeKey",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.ExternalSharing, "CollaborationTypeKey", SPCollaborationTypes.Intranet.ToString(), customEvent: true)
		},
		{
			"DomainRestrictionModeProp",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.SharingDomainRestrictionMode, "DomainRestrictionModeProp", SharingDomainRestrictionMode.None.ToString())
		},
		{
			"DefaultSharingLinkType",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.DefaultShareLinkType, "DefaultSharingLinkType", SharingLinkKind.Uninitialized.ToString())
		},
		{
			"FileAnonymousLinkPermission",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.FileAnonymousLinkPermission, "FileAnonymousLinkPermission", SharingLinkKind.Uninitialized.ToString())
		},
		{
			"FolderAnonymousLinkPermission",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.FolderAnonymousLinkPermission, "FolderAnonymousLinkPermission", SharingLinkKind.Uninitialized.ToString())
		},
		{
			"OwnerNotificationReshare",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.OwnerNotificationReshare, "OwnerNotificationReshare", true.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"OwnerNotificationAccept",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.OwnerNotificationAccept, "OwnerNotificationAccept", true.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"OwnerNotificationAnonymous",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.OwnerNotificationAnonymous, "OwnerNotificationAnonymous", true.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"WhoCanShareAllowList",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.WhoCanShareAllowList, "WhoCanShareAllowList", string.Empty)
		},
		{
			"GuestSharingGroupAllowList",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.GuestSharingGroupAllowList, "GuestSharingGroupAllowList", string.Empty)
		},
		{
			"PreventExternalUsersFromResharing",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.PreventExternalUsersFromResharing, "PreventExternalUsersFromResharing", true.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"GenerateMobileFriendlyUrls",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.GenerateMobileFriendlyUrls, "GenerateMobileFriendlyUrls", true.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"EmailAttestationRequired",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.EmailAttestationEnabled, "EmailAttestationRequired", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"EmailAttestationReAuthTime",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.EmailAttestationTimePeriod, "EmailAttestationReAuthTime", SPCollaborationTypesHelper.DefaultEmailAttestationTimeSpan)
		},
		{
			"EmailAuthGuestsDisabled",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.EmailAuthGuestsDisabledPolicy, "EmailAuthGuestsDisabled", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"IPAddressEnforcement",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.NetworkAccessPolicyChanged, SPAuditPolicy.IPAddressEnforcement, "IPAddressEnforcement", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"IPAddressAllowList",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.NetworkAccessPolicyChanged, SPAuditPolicy.IPAddressAllowList, "IPAddressAllowList", string.Empty)
		},
		{
			"SPO-IdleSessionSignOutForUnmanagedDevices",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.IdleSessionSignOutForUnmanagedDevices, "SPO-IdleSessionSignOutForUnmanagedDevices", false.ToString(CultureInfo.InvariantCulture))
		},
		{
			"SPO-BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.BlockDownloadOfViewableFilesOnUnmanagedDevices, "SPO-BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"SPO-BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.BlockDownloadOfAllFilesOnUnmanagedDevices, "SPO-BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"SPO-BlockAccessOnUnmanagedDevices",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.BlockAccessOnUnmanagedDevices, "SPO-BlockAccessOnUnmanagedDevices", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"SPO-LimitedAccessOnUnmanagedDevices",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.AllowLimitedAccessOnUnmanagedDevices, "SPO-LimitedAccessOnUnmanagedDevices", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"SPO-BlockAccessPolicy",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.SPOBlockAccessPolicy, "SPO-BlockAccessPolicy", string.Empty, customEvent: false, BoolPolicyDecorator)
		},
		{
			"SPO-BlockAccessFromNativeAppPolicy",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.SPOBlockAccessFromAppPolicy, "SPO-BlockAccessFromNativeAppPolicy", string.Empty, customEvent: false, BoolPolicyDecorator)
		},
		{
			"SPO-UseAppEnforcedRestrictionPolicy",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.SPOUseAppEnforcedRestrictionPolicy, "SPO-UseAppEnforcedRestrictionPolicy", string.Empty, customEvent: false, BoolPolicyDecorator)
		},
		{
			"SPO-BlockMsoFbaAndIdcrlChallenges",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.LegacyAuthProtocolsEnabled, "SPO-BlockMsoFbaAndIdcrlChallenges", false.ToString(CultureInfo.InvariantCulture), customEvent: false, FlippedBoolPolicyDecorator)
		},
		{
			"DefaultLinkPermission",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.DefaultLinkPermission, "DefaultLinkPermission", Role.None.ToString())
		},
		{
			"SPO-ViewOnlyForBlockDownloadPolicy",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.ViewOnlyForBlockDownloadPolicy, "SPO-ViewOnlyForBlockDownloadPolicy", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"SPO-ApplyAppEnforcedRestrictionsToAdHocRecipients",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.ApplyAppEnforcedRestrictionsToAdHocRecipients, "SPO-ApplyAppEnforcedRestrictionsToAdHocRecipients", true.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		},
		{
			"AllowedSecurityGroupsForODBList",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.AllowedSecurityGroupsForODBList, "AllowedSecurityGroupsForODBList", "")
		},
		{
			"SPO-LimitedAccessBlockClientSidePreviewers",
			new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.LimitedAccessBlockClientSidePreviewers, "SPO-LimitedAccessBlockClientSidePreviewers", false.ToString(CultureInfo.InvariantCulture), customEvent: false, BoolPolicyDecorator)
		}
	};

	public static void HandleSetSiteSubscriptionSettingAudit(string propertyName, Action setAction, SPSiteSubscriptionPropertyCollection propertyCollection, string newValue)
	{
		if (setAction == null)
		{
			ULS.SendTraceTag(17647748u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleSetSiteSubscriptionSettingAudit: Delegate setAction is null.");
			return;
		}
		bool flag = false;
		bool flag2 = SPAuditLog.Enabled && !string.IsNullOrEmpty(propertyName);
		if (flag2 && AuditDictionary != null && AuditDictionary.ContainsKey(propertyName) && AuditDictionary[propertyName] != null)
		{
			SPSiteSubscriptionAuditContext sPSiteSubscriptionAuditContext = AuditDictionary[propertyName];
			string currentValue = sPSiteSubscriptionAuditContext.GetCurrentValue(propertyCollection);
			try
			{
				setAction();
				flag = true;
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(17647749u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleSetSiteSubscriptionSettingAudit: Failed to set new site subscription value. Key: '{0}'. Ex: '{1}'.", propertyName, ex.ToString());
				throw;
			}
			sPSiteSubscriptionAuditContext.WriteAuditEvent(currentValue, newValue);
		}
		else
		{
			ULS.SendTraceTag(18112674u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "HandleSetSiteSubscriptionSettingAudit: Skipping audit. ShouldAudit: '{0}'. PropertyName: '{1}'. NewValue: '{2}'.", flag2, propertyName, newValue);
		}
		if (!flag)
		{
			setAction();
		}
	}

	public static void AuditCollaborationType(SPSite site, SPCollaborationTypes oldCollaborationType, SPCollaborationTypes newCollaborationType, string siteUrl = null)
	{
		if (!SPAuditLog.Enabled)
		{
			return;
		}
		if (oldCollaborationType == newCollaborationType)
		{
			ULS.SendTraceTag(18952911u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "AuditCollaborationType: Skip auditing due to no change on collaboration type. OldValue: '{0}'. NewValue: '{1}'.", oldCollaborationType, newCollaborationType);
			return;
		}
		if (!SPCollaborationTypesHelper.TryParseCollaborationType(site, newCollaborationType, out var shareByEmailEnabled, out var shareByLinkEnabled, out var allowGuestUserSignIn))
		{
			ULS.SendTraceTag(17647750u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditCollaborationType: Invalid new collaboration type for audit: '{0}'. Skipping audit.", newCollaborationType);
			return;
		}
		if (!SPCollaborationTypesHelper.TryParseCollaborationType(site, oldCollaborationType, out var shareByEmailEnabled2, out var shareByLinkEnabled2, out var allowGuestUserSignIn2))
		{
			ULS.SendTraceTag(17647751u, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditCollaborationType: Invalid current collaboration type for audit: '{0}'.", oldCollaborationType);
		}
		SPAuditContext sPAuditContext = new SPAuditContext();
		if (allowGuestUserSignIn.HasValue)
		{
			sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.ShareWithExistingGuestsOnly, allowGuestUserSignIn2, allowGuestUserSignIn, BoolPolicyDecorator);
		}
		if (shareByEmailEnabled.HasValue)
		{
			sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.ShareWithGuests, shareByEmailEnabled2, shareByEmailEnabled, BoolPolicyDecorator);
		}
		if (shareByLinkEnabled.HasValue)
		{
			sPAuditContext.ModifiedProperties.Add(SPAuditPolicy.ShareUsingAnonymousLinks, shareByLinkEnabled2, shareByLinkEnabled, BoolPolicyDecorator);
		}
		sPAuditContext.SetCurrentUserAsOriginatingUser();
		if (site != null)
		{
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteSiteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, site, sPAuditContext);
		}
		else if (!string.IsNullOrEmpty(siteUrl))
		{
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Site, siteUrl, sPAuditContext);
		}
		else
		{
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteTenantItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, sPAuditContext);
		}
	}

	public static void AuditTenantCollaborationType(string oldValue, string newValue)
	{
		SPCollaborationTypes oldCollaborationType = SPCollaborationTypesHelper.ExtractCollaborationTypeFromString(oldValue);
		SPCollaborationTypes newCollaborationType = SPCollaborationTypesHelper.ExtractCollaborationTypeFromString(newValue);
		AuditCollaborationType(null, oldCollaborationType, newCollaborationType);
	}
}
