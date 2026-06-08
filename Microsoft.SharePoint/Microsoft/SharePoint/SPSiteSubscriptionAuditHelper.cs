using System;
using System.Collections.Generic;
using System.Globalization;
using Microsoft.Office.Audit.Schema.SharePoint;
using Microsoft.Office.Audit.Schema.SLAPI.SharePoint;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Sharing;

namespace Microsoft.SharePoint
{
	// Token: 0x02001302 RID: 4866
	internal static class SPSiteSubscriptionAuditHelper
	{
		// Token: 0x0600C0E0 RID: 49376 RVA: 0x004DDF14 File Offset: 0x004DC114
		public static void HandleSetSiteSubscriptionSettingAudit(string propertyName, Action setAction, SPSiteSubscriptionPropertyCollection propertyCollection, string newValue)
		{
			if (setAction == null)
			{
				ULS.SendTraceTag(17647748U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleSetSiteSubscriptionSettingAudit: Delegate setAction is null.");
				return;
			}
			bool flag = false;
			bool flag2 = SPAuditLog.Enabled && !string.IsNullOrEmpty(propertyName);
			if (flag2 && SPSiteSubscriptionAuditHelper.AuditDictionary != null && SPSiteSubscriptionAuditHelper.AuditDictionary.ContainsKey(propertyName) && SPSiteSubscriptionAuditHelper.AuditDictionary[propertyName] != null)
			{
				SPSiteSubscriptionAuditContext spsiteSubscriptionAuditContext = SPSiteSubscriptionAuditHelper.AuditDictionary[propertyName];
				string currentValue = spsiteSubscriptionAuditContext.GetCurrentValue(propertyCollection);
				try
				{
					setAction();
					flag = true;
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(17647749U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "HandleSetSiteSubscriptionSettingAudit: Failed to set new site subscription value. Key: '{0}'. Ex: '{1}'.", new object[]
					{
						propertyName,
						ex.ToString()
					});
					throw;
				}
				spsiteSubscriptionAuditContext.WriteAuditEvent(currentValue, newValue);
			}
			else
			{
				ULS.SendTraceTag(18112674U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Verbose, "HandleSetSiteSubscriptionSettingAudit: Skipping audit. ShouldAudit: '{0}'. PropertyName: '{1}'. NewValue: '{2}'.", new object[] { flag2, propertyName, newValue });
			}
			if (!flag)
			{
				setAction();
			}
		}

		// Token: 0x0600C0E1 RID: 49377 RVA: 0x004DE020 File Offset: 0x004DC220
		public static void AuditCollaborationType(SPSite site, SPCollaborationTypes oldCollaborationType, SPCollaborationTypes newCollaborationType, string siteUrl = null)
		{
			if (!SPAuditLog.Enabled)
			{
				return;
			}
			if (oldCollaborationType == newCollaborationType)
			{
				ULS.SendTraceTag(18952911U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Medium, "AuditCollaborationType: Skip auditing due to no change on collaboration type. OldValue: '{0}'. NewValue: '{1}'.", new object[] { oldCollaborationType, newCollaborationType });
				return;
			}
			bool? flag;
			bool? flag2;
			bool? flag3;
			if (!SPCollaborationTypesHelper.TryParseCollaborationType(site, newCollaborationType, out flag, out flag2, out flag3))
			{
				ULS.SendTraceTag(17647750U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditCollaborationType: Invalid new collaboration type for audit: '{0}'. Skipping audit.", new object[] { newCollaborationType });
				return;
			}
			bool? flag4;
			bool? flag5;
			bool? flag6;
			if (!SPCollaborationTypesHelper.TryParseCollaborationType(site, oldCollaborationType, out flag4, out flag5, out flag6))
			{
				ULS.SendTraceTag(17647751U, ULSCat.msoulscat_WSS_UnifiedAudit, ULSTraceLevel.Unexpected, "AuditCollaborationType: Invalid current collaboration type for audit: '{0}'.", new object[] { oldCollaborationType });
			}
			SPAuditContext spauditContext = new SPAuditContext();
			if (flag3 != null)
			{
				spauditContext.ModifiedProperties.Add(SPAuditPolicy.ShareWithExistingGuestsOnly, flag6, flag3, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator);
			}
			if (flag != null)
			{
				spauditContext.ModifiedProperties.Add(SPAuditPolicy.ShareWithGuests, flag4, flag, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator);
			}
			if (flag2 != null)
			{
				spauditContext.ModifiedProperties.Add(SPAuditPolicy.ShareUsingAnonymousLinks, flag5, flag2, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator);
			}
			spauditContext.SetCurrentUserAsOriginatingUser();
			if (site != null)
			{
				Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteSiteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, site, spauditContext, false);
				return;
			}
			if (!string.IsNullOrEmpty(siteUrl))
			{
				Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, Microsoft.Office.Audit.Schema.SharePoint.ItemType.Site, siteUrl, spauditContext, default(Guid), default(Guid), default(Guid), default(Guid), default(Guid), null, false);
				return;
			}
			Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditRecord.WriteTenantItem(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, spauditContext);
		}

		// Token: 0x0600C0E2 RID: 49378 RVA: 0x004DE1A8 File Offset: 0x004DC3A8
		public static void AuditTenantCollaborationType(string oldValue, string newValue)
		{
			SPCollaborationTypes spcollaborationTypes = SPCollaborationTypesHelper.ExtractCollaborationTypeFromString(oldValue);
			SPCollaborationTypes spcollaborationTypes2 = SPCollaborationTypesHelper.ExtractCollaborationTypeFromString(newValue);
			SPSiteSubscriptionAuditHelper.AuditCollaborationType(null, spcollaborationTypes, spcollaborationTypes2, null);
		}

		// Token: 0x040071AA RID: 29098
		private static readonly Func<string, string> BoolPolicyDecorator = delegate(string value)
		{
			string text = value;
			if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase))
			{
				text = "Disabled";
			}
			if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase))
			{
				text = "Enabled";
			}
			return text;
		};

		// Token: 0x040071AB RID: 29099
		private static readonly Func<string, string> FlippedBoolPolicyDecorator = delegate(string value)
		{
			string text2 = value;
			if (string.Equals(value, "false", StringComparison.OrdinalIgnoreCase))
			{
				text2 = "Enabled";
			}
			if (string.Equals(value, "true", StringComparison.OrdinalIgnoreCase))
			{
				text2 = "Disabled";
			}
			return text2;
		};

		// Token: 0x040071AC RID: 29100
		private static readonly IDictionary<string, SPSiteSubscriptionAuditContext> AuditDictionary = new Dictionary<string, SPSiteSubscriptionAuditContext>
		{
			{
				"RequireAcceptingAccountMatchInvitedAccount",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.RequireAcceptingAccountMatchInvitedAccount, "RequireAcceptingAccountMatchInvitedAccount", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"BccExternalSharingInvitations",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.BccSharingInvitations, "BccExternalSharingInvitations", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"BccExternalSharingInvitationsList",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.BccSharingInvitationsList, "BccExternalSharingInvitationsList", string.Empty, false, null)
			},
			{
				"RequireAnonymousLinksExpireInDays",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.RequireAnonymousLinksExpireInDays, "RequireAnonymousLinksExpireInDays", "0", false, null)
			},
			{
				"CollaborationTypeKey",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.ExternalSharing, "CollaborationTypeKey", SPCollaborationTypes.Intranet.ToString(), true, null)
			},
			{
				"DomainRestrictionModeProp",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.SharingDomainRestrictionMode, "DomainRestrictionModeProp", SharingDomainRestrictionMode.None.ToString(), false, null)
			},
			{
				"DefaultSharingLinkType",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.DefaultShareLinkType, "DefaultSharingLinkType", SharingLinkKind.Uninitialized.ToString(), false, null)
			},
			{
				"FileAnonymousLinkPermission",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.FileAnonymousLinkPermission, "FileAnonymousLinkPermission", SharingLinkKind.Uninitialized.ToString(), false, null)
			},
			{
				"FolderAnonymousLinkPermission",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.FolderAnonymousLinkPermission, "FolderAnonymousLinkPermission", SharingLinkKind.Uninitialized.ToString(), false, null)
			},
			{
				"OwnerNotificationReshare",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.OwnerNotificationReshare, "OwnerNotificationReshare", true.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"OwnerNotificationAccept",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.OwnerNotificationAccept, "OwnerNotificationAccept", true.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"OwnerNotificationAnonymous",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.OwnerNotificationAnonymous, "OwnerNotificationAnonymous", true.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"WhoCanShareAllowList",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.WhoCanShareAllowList, "WhoCanShareAllowList", string.Empty, false, null)
			},
			{
				"GuestSharingGroupAllowList",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.GuestSharingGroupAllowList, "GuestSharingGroupAllowList", string.Empty, false, null)
			},
			{
				"PreventExternalUsersFromResharing",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.PreventExternalUsersFromResharing, "PreventExternalUsersFromResharing", true.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"GenerateMobileFriendlyUrls",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.GenerateMobileFriendlyUrls, "GenerateMobileFriendlyUrls", true.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"EmailAttestationRequired",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.EmailAttestationEnabled, "EmailAttestationRequired", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"EmailAttestationReAuthTime",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.EmailAttestationTimePeriod, "EmailAttestationReAuthTime", SPCollaborationTypesHelper.DefaultEmailAttestationTimeSpan, false, null)
			},
			{
				"EmailAuthGuestsDisabled",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.EmailAuthGuestsDisabledPolicy, "EmailAuthGuestsDisabled", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"IPAddressEnforcement",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.NetworkAccessPolicyChanged, SPAuditPolicy.IPAddressEnforcement, "IPAddressEnforcement", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"IPAddressAllowList",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.NetworkAccessPolicyChanged, SPAuditPolicy.IPAddressAllowList, "IPAddressAllowList", string.Empty, false, null)
			},
			{
				"SPO-IdleSessionSignOutForUnmanagedDevices",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.IdleSessionSignOutForUnmanagedDevices, "SPO-IdleSessionSignOutForUnmanagedDevices", false.ToString(CultureInfo.InvariantCulture), false, null)
			},
			{
				"SPO-BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.BlockDownloadOfViewableFilesOnUnmanagedDevices, "SPO-BlockDownloadOfViewableFilesOnUnmanagedDevicesPolicy", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"SPO-BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.BlockDownloadOfAllFilesOnUnmanagedDevices, "SPO-BlockDownloadOfAllFilesOnUnmanagedDevicesPolicy", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"SPO-BlockAccessOnUnmanagedDevices",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.BlockAccessOnUnmanagedDevices, "SPO-BlockAccessOnUnmanagedDevices", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"SPO-LimitedAccessOnUnmanagedDevices",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.AllowLimitedAccessOnUnmanagedDevices, "SPO-LimitedAccessOnUnmanagedDevices", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"SPO-BlockAccessPolicy",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.SPOBlockAccessPolicy, "SPO-BlockAccessPolicy", string.Empty, false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"SPO-BlockAccessFromNativeAppPolicy",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.SPOBlockAccessFromAppPolicy, "SPO-BlockAccessFromNativeAppPolicy", string.Empty, false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"SPO-UseAppEnforcedRestrictionPolicy",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.SPOUseAppEnforcedRestrictionPolicy, "SPO-UseAppEnforcedRestrictionPolicy", string.Empty, false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"SPO-BlockMsoFbaAndIdcrlChallenges",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.LegacyAuthProtocolsEnabled, "SPO-BlockMsoFbaAndIdcrlChallenges", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.FlippedBoolPolicyDecorator)
			},
			{
				"DefaultLinkPermission",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.DefaultLinkPermission, "DefaultLinkPermission", Role.None.ToString(), false, null)
			},
			{
				"SPO-ViewOnlyForBlockDownloadPolicy",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.ViewOnlyForBlockDownloadPolicy, "SPO-ViewOnlyForBlockDownloadPolicy", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"SPO-ApplyAppEnforcedRestrictionsToAdHocRecipients",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.ApplyAppEnforcedRestrictionsToAdHocRecipients, "SPO-ApplyAppEnforcedRestrictionsToAdHocRecipients", true.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			},
			{
				"AllowedSecurityGroupsForODBList",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.SharingPolicyChanged, SPAuditPolicy.AllowedSecurityGroupsForODBList, "AllowedSecurityGroupsForODBList", "", false, null)
			},
			{
				"SPO-LimitedAccessBlockClientSidePreviewers",
				new SPSiteSubscriptionAuditContext(Microsoft.Office.Audit.Schema.SLAPI.SharePoint.SharePointAuditOperation.DeviceAccessPolicyChanged, SPAuditPolicy.LimitedAccessBlockClientSidePreviewers, "SPO-LimitedAccessBlockClientSidePreviewers", false.ToString(CultureInfo.InvariantCulture), false, SPSiteSubscriptionAuditHelper.BoolPolicyDecorator)
			}
		};
	}
}
