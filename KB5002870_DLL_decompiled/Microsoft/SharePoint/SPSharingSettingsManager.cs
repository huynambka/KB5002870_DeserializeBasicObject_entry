using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint;

internal class SPSharingSettingsManager
{
	internal static bool IsShareByEmailAllowed(SPSecurableObject secObject)
	{
		SharingSettingValidationResult result;
		return IsShareByEmailAllowed(secObject, out result);
	}

	internal static bool IsShareByEmailAllowed(SPSecurableObject secObject, out SharingSettingValidationResult result)
	{
		result = new SharingSettingValidationResult();
		if (secObject == null)
		{
			ULS.SendTraceTag(20480642u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByEmailAllowed: securable object is null.");
			return false;
		}
		SPSharedObjectInfo sPSharedObjectInfo = new SPSharedObjectInfo(secObject);
		if (!IsValidSharedObject(sPSharedObjectInfo))
		{
			ULS.SendTraceTag(20480643u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByEmailAllowed: securable object is not valid.");
			return false;
		}
		if (!sPSharedObjectInfo.Site.ShareByEmailEnabled)
		{
			ULS.SendTraceTag(22848335u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsShareByEmailAllowed: Site :{0} ShareByEmail is not enabled.", sPSharedObjectInfo.Site.Url);
			SetFailureResult(result, SharingSettingType.CollaborationType);
			return false;
		}
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
		{
			if (!CheckCommonShareByEmailSettings(sPSharedObjectInfo, out result))
			{
				return false;
			}
		}
		else if (!CheckCommonExternalSharingSettings(sPSharedObjectInfo, out result))
		{
			return false;
		}
		return true;
	}

	internal static bool IsShareByEmailToExistingGuestAllowed(SPSecurableObject secObject)
	{
		SharingSettingValidationResult result;
		return IsShareByEmailToExistingGuestAllowed(secObject, out result);
	}

	internal static bool IsShareByEmailToExistingGuestAllowed(SPSecurableObject secObject, out SharingSettingValidationResult result)
	{
		result = new SharingSettingValidationResult();
		if (secObject == null)
		{
			ULS.SendTraceTag(22358241u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed: securable object is null.");
			throw new ArgumentNullException("secObject");
		}
		SPSharedObjectInfo sPSharedObjectInfo = new SPSharedObjectInfo(secObject);
		if (!IsValidSharedObject(sPSharedObjectInfo))
		{
			ULS.SendTraceTag(22358242u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed: securable object is not valid.");
			throw new ArgumentException("Parameter is invalid", "secObject");
		}
		if (!IsShareByEmailToExistingGuestEnabledOnSite(sPSharedObjectInfo.Site))
		{
			ULS.SendTraceTag(22848336u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed: Site:{0} guest sharing to existing guest users is not enabled.", sPSharedObjectInfo.Site.Url);
			SetFailureResult(result, SharingSettingType.CollaborationType);
			return false;
		}
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
		{
			if (!CheckCommonShareByEmailSettings(sPSharedObjectInfo, out result))
			{
				return false;
			}
		}
		else if (!CheckCommonExternalSharingSettings(sPSharedObjectInfo, out result))
		{
			return false;
		}
		return true;
	}

	internal static bool IsEmailAuthGuestAllowed(SPSite site)
	{
		if (site == null)
		{
			ULS.SendTraceTag(24462095u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsEmailAuthGuestAllowed: site object is null.");
			throw new ArgumentNullException("site");
		}
		SPCollaborationTypes siteEffectiveCollaborationType = GetSiteEffectiveCollaborationType(site);
		if (siteEffectiveCollaborationType == SPCollaborationTypes.Extranet || siteEffectiveCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink)
		{
			return true;
		}
		string output = "IsSharingLinksEnabledOnSite: AllowExternalUsers disabled at SPSite level. siteEffectiveCollaborationType=" + siteEffectiveCollaborationType;
		ULS.SendTraceTag(24462096u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, output);
		return false;
	}

	internal static bool IsShareByLinkAllowed(SPListItem item, bool isEditLink)
	{
		SharingSettingValidationResult result;
		return IsShareByLinkAllowed(item, isEditLink, out result);
	}

	internal static bool IsShareByLinkAllowed(SPListItem item, bool isEditLink, out SharingSettingValidationResult result)
	{
		result = new SharingSettingValidationResult();
		if (item == null)
		{
			ULS.SendTraceTag(20480644u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByLinkAllowed: item is null.");
			return false;
		}
		SPSharedObjectInfo sPSharedObjectInfo = new SPSharedObjectInfo(item);
		SPSiteSubscription siteSubscription = sPSharedObjectInfo.Site.SiteSubscription;
		if (!sPSharedObjectInfo.Site.ShareByLinkEnabled)
		{
			ULS.SendTraceTag(22848337u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsShareByLinkAllowed: Site :{0} ShareByLink is not enabled.", sPSharedObjectInfo.Site.Url);
			SetFailureResult(result, SharingSettingType.CollaborationType);
			return false;
		}
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
		{
			if (!CheckCommonShareByLinkSettings(sPSharedObjectInfo, out result))
			{
				return false;
			}
		}
		else if (!CheckCommonExternalSharingSettings(sPSharedObjectInfo, out result))
		{
			return false;
		}
		if (isEditLink && !CheckAnonymousLinkTypeSetting(siteSubscription, item))
		{
			if (SPShareByLinkHelper.IsFolder(item))
			{
				SetFailureResult(result, SharingSettingType.TenantFolderAnonymousLinkPermission);
			}
			else
			{
				SetFailureResult(result, SharingSettingType.TenantFileAnonymousLinkPermission);
			}
			return false;
		}
		return true;
	}

	internal static bool IsShareByLinkForNewDocumentAllowed(SPList list, bool isEditLink, out SharingSettingValidationResult result)
	{
		result = new SharingSettingValidationResult();
		if (list == null)
		{
			throw new ArgumentNullException("list");
		}
		SPSharedObjectInfo sharedObjectInfo = new SPSharedObjectInfo(list);
		SPSiteSubscription siteSubscription = sharedObjectInfo.Site.SiteSubscription;
		return SPSiteSubscriptionSharingSettings.ValidateWithTenantStoreCache(sharedObjectInfo, out result, delegate(out SharingSettingValidationResult validationResult)
		{
			validationResult = new SharingSettingValidationResult();
			if (!sharedObjectInfo.Site.ShareByLinkEnabled)
			{
				ULS.SendTraceTag(23131544u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsShareByLinkForNewDocumentAllowed: Site :{0} ShareByLink is not enabled.", sharedObjectInfo.Site.ID);
				SetFailureResult(validationResult, SharingSettingType.CollaborationType);
				return false;
			}
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
			{
				if (!CheckCommonShareByLinkSettings(sharedObjectInfo, out validationResult))
				{
					return false;
				}
			}
			else if (!CheckCommonExternalSharingSettings(sharedObjectInfo, out validationResult))
			{
				return false;
			}
			if (isEditLink && !CheckAnonymousLinkTypeSetting(siteSubscription, isFolderSharing: false))
			{
				SetFailureResult(validationResult, SharingSettingType.TenantFileAnonymousLinkPermission);
				return false;
			}
			return true;
		}, "IsShareByLinkForNewDocumentAllowed");
	}

	private static bool CheckWhoCanShareSetting(SPSiteSubscription siteSubscription)
	{
		bool result = true;
		if (siteSubscription != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAWhoCanShareSetting))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TAWhoCanShareSetting_SPSharingSettingsManager_CheckWhoCanShareSetting", TaggingUtilities.ReserveTag(20480645u), TaggingUtilities.ReserveTag(20480646u), TaggingUtilities.ReserveTag(20480647u));
			SPAcl<SPShareRights> whoCanShareAcls = siteSubscription.SharingSettings.WhoCanShareAcls;
			if (whoCanShareAcls != null && whoCanShareAcls.Count > 0)
			{
				result = whoCanShareAcls.DoesUserHavePermissions(SPShareRights.GuestView | SPShareRights.GuestEdit | SPShareRights.AnonymousView | SPShareRights.AnonymousEdit);
				ULS.SendTraceTag(22848339u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.CheckWhoCanShareSetting: can current user share by who can share settings for site subscription:{0} ? {1}.", siteSubscription.Id.Id.ToString(), result.ToString());
			}
			else
			{
				ULS.SendTraceTag(20480648u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckWhoCanShareSetting: who can share settings for site subscription:{0} is invalid or not enabled.", siteSubscription.Id.Id.ToString());
			}
			sPReliabilityMonitor.Success();
		}
		return result;
	}

	internal static bool CheckPrincipalCanBeSharedToOnODB(SPWeb web, SPSiteSubscriptionSharingSettings sharingSettings, DocumentSharingKnownPrincipal principal)
	{
		return true;
	}

	internal static bool CheckEntityCanBeSharedToOnODB(SPWeb web, SPSiteSubscriptionSharingSettings siteSubscriptionSharingSettings, PickerEntity entity)
	{
		ULS.SendTraceTag(36300762u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.CheckEntityCanBeSharedToOnODB: User is allowed to be shared to. SiteSubscriptionSharingSettings is null: {0}, WebTemplateID: {1}", siteSubscriptionSharingSettings == null, web.WebTemplateId);
		return true;
	}

	private static bool CheckShareyByEmailGroupSettings(SPSiteSubscription siteSubscription)
	{
		bool flag = true;
		if (siteSubscription != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TAGroupExternalSharingPolicy_SPSharingSettingsManager_CheckShareyByEmailGroupSettings", TaggingUtilities.ReserveTag(22848340u), TaggingUtilities.ReserveTag(22848341u), TaggingUtilities.ReserveTag(22848342u));
			SPCollaborationTypes collaborationType = siteSubscription.SharingSettings.CollaborationType;
			bool flag2 = !string.IsNullOrEmpty(siteSubscription.SharingSettings.WhoCanShareAclsSetting);
			bool flag3 = !string.IsNullOrEmpty(siteSubscription.SharingSettings.GuestSharingGroupAclsSetting);
			switch (collaborationType)
			{
			case SPCollaborationTypes.Extranet:
			case SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly:
				flag = CheckGuestSharingGroupSetting(siteSubscription);
				ULS.SendTraceTag(22848343u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByEmailGroupSettings: Site subscription:{0} with tenant collaboration type:{1}, guest sharing group settings allow current user to share externally?{2}.", siteSubscription.Id.Id.ToString(), collaborationType, flag.ToString());
				break;
			case SPCollaborationTypes.ExtranetWithShareByLink:
				flag = (flag2 && CheckWhoCanShareSetting(siteSubscription)) || (flag3 && CheckGuestSharingGroupSetting(siteSubscription)) || (!flag2 && !flag3);
				ULS.SendTraceTag(22848344u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByEmailGroupSettings: for site subscription:{0} with tenant collaboration type {1},  share by email group settings validation result:{2}.", siteSubscription.Id.Id.ToString(), collaborationType, flag);
				break;
			default:
				flag = false;
				ULS.SendTraceTag(22848345u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByEmailGroupSettings: tenant collaboration type {0} does not allow guest sharing for site subscription:{1}.", collaborationType.ToString(), siteSubscription.Id.Id.ToString());
				break;
			}
			sPReliabilityMonitor.Success();
		}
		return flag;
	}

	private static bool CheckShareyByLinkGroupSettings(SPSiteSubscription siteSubscription)
	{
		bool flag = true;
		if (siteSubscription != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TAGroupExternalSharingPolicy_SPSharingSettingsManager_CheckShareyByLinkGroupSettings", TaggingUtilities.ReserveTag(22848346u), TaggingUtilities.ReserveTag(22848347u), TaggingUtilities.ReserveTag(22848348u));
			SPCollaborationTypes collaborationType = siteSubscription.SharingSettings.CollaborationType;
			bool flag2 = !string.IsNullOrEmpty(siteSubscription.SharingSettings.WhoCanShareAclsSetting);
			bool flag3 = !string.IsNullOrEmpty(siteSubscription.SharingSettings.GuestSharingGroupAclsSetting);
			if (collaborationType == SPCollaborationTypes.ExtranetWithShareByLink)
			{
				flag = (flag2 && CheckWhoCanShareSetting(siteSubscription)) || (!flag2 && !flag3);
				ULS.SendTraceTag(22848349u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByLinkGroupSettings: for site subscription:{0} with tenant collaboration type {1},  share by link group settings validation result:{2}.", siteSubscription.Id.Id.ToString(), collaborationType, flag);
			}
			else
			{
				flag = false;
				ULS.SendTraceTag(22848350u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByLinkGroupSettings: tenant collaboration type {0} does not allow share by link for site subscription:{1}.", collaborationType.ToString(), siteSubscription.Id.Id.ToString());
			}
			sPReliabilityMonitor.Success();
		}
		return flag;
	}

	private static bool CheckGuestSharingGroupSetting(SPSiteSubscription siteSubscription)
	{
		bool result = true;
		if (siteSubscription != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
		{
			using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("TAGroupExternalSharingPolicy_SPSharingSettingsManager_CheckGuestSharingGroupSetting", TaggingUtilities.ReserveTag(22848351u), TaggingUtilities.ReserveTag(22848352u), TaggingUtilities.ReserveTag(22848353u));
			SPAcl<SPShareRights> guestSharingGroupAcls = siteSubscription.SharingSettings.GuestSharingGroupAcls;
			if (guestSharingGroupAcls != null && guestSharingGroupAcls.Count > 0)
			{
				result = guestSharingGroupAcls.DoesUserHavePermissions(SPShareRights.GuestView | SPShareRights.GuestEdit);
				ULS.SendTraceTag(22848354u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckGuestSharingGroupSetting: Site subscription:{0} guest sharing group settings allow current user to share externally? {1}.", siteSubscription.Id.Id.ToString(), result.ToString());
			}
			else
			{
				ULS.SendTraceTag(22848355u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckGuestSharingGroupSetting: Guest sharing group settings for site subscription:{0} is invalid or not enabled.", siteSubscription.Id.Id.ToString());
			}
			sPReliabilityMonitor.Success();
		}
		return result;
	}

	internal static SharingLinkKind GetDefaultLinkKind(SPWeb web, SPSecurableObject securable)
	{
		ULS.SendTraceTag(20480649u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingSettingsManager::GetDefaultLinkKind: Getting the default permitted linkKind allowed by TenantAdmin");
		SharingLinkKind result = SharingLinkKind.Uninitialized;
		if (web == null || web.Site == null)
		{
			return result;
		}
		bool flag = false;
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
		{
			flag = IsShareByLinkAllowed(securable as SPListItem, isEditLink: false);
		}
		else
		{
			bool flag2 = IsCurrentUserAllowedByWhoCanShareSetting();
			bool flag3 = IsExternalSharingAllowedByDLP(securable as SPListItem);
			flag = flag2 && flag3;
		}
		SPSiteSubscriptionSharingSettings sPSiteSubscriptionSharingSettings = null;
		if (web.Site.SiteSubscription != null)
		{
			sPSiteSubscriptionSharingSettings = web.Site.SiteSubscription.SharingSettings;
		}
		if (sPSiteSubscriptionSharingSettings == null)
		{
			ULS.SendTraceTag(20480650u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingSettingsManager::GetDefaultLinkKind: siteSubscriptionSharingSettings is null. site:{0}", web.Site.Url);
			return result;
		}
		Role defaultLinkPermission = GetDefaultLinkPermission(web);
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingDefaultsOnSiteCollection) && web.Site.ContentDatabase.SupportsSiteSharingProperties)
		{
			SharingLinkKind defaultLinkType = web.Site.DefaultLinkType;
			if (defaultLinkType == SharingLinkKind.Uninitialized)
			{
				defaultLinkType = sPSiteSubscriptionSharingSettings.DefaultLinkType;
			}
			switch (defaultLinkType)
			{
			case SharingLinkKind.Uninitialized:
			case SharingLinkKind.AnonymousEdit:
			{
				bool flag4 = false;
				if ((!SPContext.IsCurrentContextInitialized || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy)) ? (flag && web.Site.ShareByLinkEnabled) : flag)
				{
					SharingLinkKind sharingLinkKind = SharingLinkKind.AnonymousEdit;
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAAnonymousLinkPermissionsSetting) && securable is SPListItem sPListItem && (sPListItem.FileSystemObjectType == SPFileSystemObjectType.File || sPListItem.FileSystemObjectType == SPFileSystemObjectType.Folder))
					{
						sharingLinkKind = ((!SPShareByLinkHelper.IsFolder(securable)) ? sPSiteSubscriptionSharingSettings.FileAnonymousLinkPermission : sPSiteSubscriptionSharingSettings.FolderAnonymousLinkPermission);
					}
					result = ((sharingLinkKind != SharingLinkKind.AnonymousEdit || defaultLinkPermission != Role.Edit) ? SharingLinkKind.AnonymousView : SharingLinkKind.AnonymousEdit);
					break;
				}
				goto case SharingLinkKind.OrganizationEdit;
			}
			case SharingLinkKind.OrganizationEdit:
				if (!web.Site.DisableCompanyWideSharingLinks && web.EnableCompanyWideSharingLinks)
				{
					result = ((defaultLinkPermission != Role.Edit) ? SharingLinkKind.OrganizationView : SharingLinkKind.OrganizationEdit);
					break;
				}
				goto default;
			default:
				result = SharingLinkKind.Direct;
				break;
			}
		}
		else
		{
			SharingLinkKind sharingLinkKind2 = sPSiteSubscriptionSharingSettings.DefaultLinkType;
			if (sharingLinkKind2 == SharingLinkKind.Uninitialized)
			{
				SPCollaborationTypes collaborationType = sPSiteSubscriptionSharingSettings.CollaborationType;
				sharingLinkKind2 = ((collaborationType != SPCollaborationTypes.ExtranetWithShareByLink || !flag) ? SharingLinkKind.OrganizationEdit : SharingLinkKind.AnonymousEdit);
			}
			switch (sharingLinkKind2)
			{
			case SharingLinkKind.AnonymousEdit:
				if (web.Site.ShareByLinkEnabled && flag)
				{
					SharingLinkKind sharingLinkKind3 = SharingLinkKind.AnonymousEdit;
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAAnonymousLinkPermissionsSetting) && securable is SPListItem sPListItem2 && (sPListItem2.FileSystemObjectType == SPFileSystemObjectType.File || sPListItem2.FileSystemObjectType == SPFileSystemObjectType.Folder))
					{
						sharingLinkKind3 = ((!SPShareByLinkHelper.IsFolder(securable)) ? sPSiteSubscriptionSharingSettings.FileAnonymousLinkPermission : sPSiteSubscriptionSharingSettings.FolderAnonymousLinkPermission);
					}
					result = ((sharingLinkKind3 != SharingLinkKind.AnonymousEdit || defaultLinkPermission != Role.Edit) ? SharingLinkKind.AnonymousView : SharingLinkKind.AnonymousEdit);
					break;
				}
				goto case SharingLinkKind.OrganizationEdit;
			case SharingLinkKind.OrganizationEdit:
				if (!web.Site.DisableCompanyWideSharingLinks && web.EnableCompanyWideSharingLinks)
				{
					result = ((defaultLinkPermission != Role.Edit) ? SharingLinkKind.OrganizationView : SharingLinkKind.OrganizationEdit);
					break;
				}
				goto default;
			default:
				result = SharingLinkKind.Direct;
				break;
			}
		}
		ULS.SendTraceTag(20480651u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingSettingsManager::GetDefaultLinkKind: default link type is:{0} for site {1}.", result.ToString(), web.Site.Url);
		return result;
	}

	internal static Role GetDefaultLinkPermission(SPWeb web)
	{
		if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingDefaultsOnSiteCollection))
		{
			if (web == null || web.Site == null || web.Site.DefaultLinkPermission == Role.None)
			{
				return GetTenantDefaultLinkPermission(web);
			}
			return web.Site.DefaultLinkPermission;
		}
		return GetTenantDefaultLinkPermission(web);
	}

	private static Role GetTenantDefaultLinkPermission(SPWeb web)
	{
		Role role = Role.Edit;
		if (web == null || web.Site == null)
		{
			return role;
		}
		SPSiteSubscription siteSubscription = web.Site.SiteSubscription;
		if (siteSubscription != null && siteSubscription.SharingSettings != null)
		{
			role = siteSubscription.SharingSettings.DefaultLinkPermission;
		}
		if (role == Role.None)
		{
			role = Role.Edit;
		}
		return role;
	}

	internal static bool IsExternalSharingAllowedByDLP(SPListItem listItem)
	{
		return true;
	}

	internal static bool IsCurrentUserAllowedByWhoCanShareSetting()
	{
		if (SPContext.Current != null)
		{
			return IsCurrentUserAllowedByWhoCanShareSetting(SPContext.Current.SiteSubscription);
		}
		ULS.SendTraceTag(23212362u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting: SPContext is null.");
		return true;
	}

	internal static bool IsCurrentUserAllowedByWhoCanShareSetting(SPSiteSubscription siteSubscription)
	{
		bool flag = true;
		if (siteSubscription != null && ShouldValidateWhoCanShareSetting(siteSubscription))
		{
			flag = ((!SPContext.IsCurrentContextInitialized || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy)) ? CheckWhoCanShareSetting(siteSubscription) : CheckShareyByLinkGroupSettings(siteSubscription));
		}
		else if (siteSubscription == null)
		{
			ULS.SendTraceTag(23212363u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting: site subscription is null.");
		}
		else
		{
			ULS.SendTraceTag(23212364u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting: ShouldValidateWhoCanShareSetting is false for site subscription:{0}.", siteSubscription.Id.Id);
		}
		ULS.SendTraceTag(22848384u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting: is current user allowed by who can sharing setting? {0}.", flag);
		return flag;
	}

	internal static ShareByLinkFailureReason GetShareByLinkFailureReason(SharingSettingType failureSetting)
	{
		ShareByLinkFailureReason result = ShareByLinkFailureReason.None;
		switch (failureSetting)
		{
		case SharingSettingType.CollaborationType:
			result = ShareByLinkFailureReason.Disabled;
			break;
		case SharingSettingType.TenantFolderAnonymousLinkPermission:
		case SharingSettingType.TenantFileAnonymousLinkPermission:
			result = ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant;
			break;
		case SharingSettingType.ItemDLP:
			result = ShareByLinkFailureReason.DocumentIsProtectedByDLP;
			break;
		case SharingSettingType.TenantWhoCanShare:
			result = ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings;
			break;
		}
		return result;
	}

	internal static SharingAbilities GetSharingAbilites(SPSecurableObject securable)
	{
		if (securable == null)
		{
			throw new ArgumentNullException("securable");
		}
		SPListItem listItem = securable as SPListItem;
		DocumentInformation documentInformation = new DocumentInformation(listItem);
		bool currentUserCanShareUsingMCS = false;
		bool currentUserCanShareInternally = false;
		bool flag = false;
		bool enabled = false;
		SharingCapabilityDisabledReason allSharingDisabledReason = SharingCapabilityDisabledReason.None;
		SharingCapabilityDisabledReason sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.None;
		SharingCapabilityDisabledReason disabledReason = SharingCapabilityDisabledReason.None;
		Role role = DocumentInformation.MapToRole(securable.EffectiveBasePermissions);
		if (!documentInformation.IsDocumentSharingSupported)
		{
			allSharingDisabledReason = SharingCapabilityDisabledReason.Disabled;
			sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.Disabled;
		}
		else if (role != Role.Owner && !documentInformation.MembersCanShare)
		{
			allSharingDisabledReason = SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions;
			sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions;
		}
		else
		{
			currentUserCanShareInternally = true;
			currentUserCanShareUsingMCS = documentInformation.MembersCanShare;
			SharingSettingValidationResult result = null;
			flag = IsShareByEmailAllowed(securable, out result);
			if (!flag)
			{
				sharingCapabilityDisabledReason = GetSharingCapabilityDisabledReason(result);
			}
		}
		if (listItem.Web.RequestAccessEnabled && listItem.ParentList.RequestAccessEnabled)
		{
			enabled = true;
		}
		else
		{
			disabledReason = SharingCapabilityDisabledReason.Disabled;
		}
		bool anonLinksAvailable = false;
		bool anonEditLinksAvailable = false;
		bool orgLinksAvailable = false;
		bool peopleSharingLinksLinksAvailable = false;
		SharingCapabilityDisabledReason allLinksDisabledReason = SharingCapabilityDisabledReason.None;
		SharingCapabilityDisabledReason anonLinksDisabledReason = SharingCapabilityDisabledReason.None;
		SharingCapabilityDisabledReason anonEditLinksDisabledReason = SharingCapabilityDisabledReason.None;
		SharingCapabilityDisabledReason orgLinksDisabledReason = SharingCapabilityDisabledReason.None;
		SharingCapabilityDisabledReason peopleSharingLinksDisabledReason = SharingCapabilityDisabledReason.None;
		bool currentUserHasManagePermissionsWithoutMCS = securable.DoesUserHavePermissions(SPBasePermissions.ManagePermissions);
		bool currentUserHasViewPermissionsWithoutMCS = securable.DoesUserHavePermissions(SPBasePermissions.ViewListItems);
		bool currentUserHasEditPermissionsWithoutMCS = securable.DoesUserHavePermissions(SPBasePermissions.EditListItems);
		bool currentUserIsExternal = false;
		bool currentUserCanGetExistingAnonLinks = false;
		bool currentUserCanGetExistingAnonEditLinks = false;
		bool currentUserCanManageAnonLinks = false;
		bool currentUserCanGetExistingLinks = false;
		bool currentUserCanGetExistingEditLinks = false;
		bool currentUserCanManageLinks = false;
		bool passwordsSupportedForCSL = false;
		bool forceCheckoutForEdit = false;
		int anonymousLinksExpireInDays = 0;
		if (allSharingDisabledReason == SharingCapabilityDisabledReason.None)
		{
			ULS.SendTraceTag(25216282u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : current user can share using MCS is {0}", currentUserCanShareUsingMCS);
			SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(currentUserCanShareUsingMCS, delegate
			{
				bool flag2 = false;
				ISPShareableByLinkObject iSPShareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(listItem);
				if (iSPShareableByLinkObject == null)
				{
					ULS.SendTraceTag(25216283u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : object is not shareable by link");
					flag2 = true;
					allLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
					anonLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
					anonEditLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
					orgLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
					peopleSharingLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
				}
				else
				{
					SPWeb web = iSPShareableByLinkObject.Web;
					SPSite site = web.Site;
					SPSiteSubscription siteSubscription = site.SiteSubscription;
					SPList sPList = ((iSPShareableByLinkObject.Item != null) ? iSPShareableByLinkObject.Item.ParentList : null);
					SPDocumentLibrary sPDocumentLibrary = sPList as SPDocumentLibrary;
					currentUserIsExternal = iSPShareableByLinkObject.Web.CurrentUser != null && iSPShareableByLinkObject.Web.CurrentUser.IsShareByEmailGuestUser;
					if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
					{
						ULS.SendTraceTag(25216284u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : The current user is anonymous and cannot share by link");
						allLinksDisabledReason = SharingCapabilityDisabledReason.AccessDeniedToAnonGuest;
					}
					else if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(web.CurrentUser, listItem, siteSubscription))
					{
						ULS.SendTraceTag(25216285u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : External Users without Manage Permissions are not allowed to reshare");
						allLinksDisabledReason = SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions;
					}
					else if (sPList.IsPrivate)
					{
						ULS.SendTraceTag(25216286u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : Sharing links can't be generated for items in private list");
						allLinksDisabledReason = SharingCapabilityDisabledReason.ParentListIsPrivate;
					}
					else if (sPDocumentLibrary != null && sPDocumentLibrary.IsCatalog)
					{
						ULS.SendTraceTag(25216287u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : Sharing links can't be generated for items in catalog document libraries");
						allLinksDisabledReason = SharingCapabilityDisabledReason.ParentListIsCatalogDocLib;
					}
					else if (sPList.IrmEnabled)
					{
						ULS.SendTraceTag(25216288u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : Sharing links can't be generated for items in IrmEnabled list");
						allLinksDisabledReason = SharingCapabilityDisabledReason.IRMIsEnabled;
					}
					else if (iSPShareableByLinkObject.IsContainer && !SPWOPIHost.IsWOPIEnabled(string.Empty, iSPShareableByLinkObject.ProgID, SPWOPIAction.Default, isShareByLinkRequest: true) && sPList.BaseType != SPBaseType.DocumentLibrary)
					{
						ULS.SendTraceTag(25216289u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : The specified container object is not supported by WOPI and so cannot be shared by link");
						allLinksDisabledReason = SharingCapabilityDisabledReason.NotSupportedByWOPI;
					}
					if (allLinksDisabledReason != SharingCapabilityDisabledReason.None)
					{
						flag2 = true;
					}
					if (!site.WebApplication.UseClaimsAuthentication)
					{
						ULS.SendTraceTag(25216290u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : The web app is a non-claims web app - which is not supported");
						anonLinksDisabledReason = SharingCapabilityDisabledReason.NonClaimsWebapp;
						anonEditLinksDisabledReason = SharingCapabilityDisabledReason.NonClaimsWebapp;
					}
					else
					{
						SharingSettingValidationResult result2 = null;
						anonLinksAvailable = !flag2 && iSPShareableByLinkObject.Item != null && IsShareByLinkAllowed(iSPShareableByLinkObject.Item, isEditLink: false, out result2);
						if (!anonLinksAvailable)
						{
							anonLinksDisabledReason = (flag2 ? allLinksDisabledReason : GetSharingCapabilityDisabledReason(result2));
						}
						SharingSettingValidationResult result3 = null;
						anonEditLinksAvailable = !flag2 && iSPShareableByLinkObject.Item != null && IsShareByLinkAllowed(iSPShareableByLinkObject.Item, isEditLink: true, out result3);
						if (!anonEditLinksAvailable)
						{
							anonEditLinksDisabledReason = (flag2 ? allLinksDisabledReason : GetSharingCapabilityDisabledReason(result3));
						}
					}
					orgLinksAvailable = !flag2 && iSPShareableByLinkObject.Web.EnableCompanyWideSharingLinks;
					if (!orgLinksAvailable)
					{
						orgLinksDisabledReason = ((!flag2) ? SharingCapabilityDisabledReason.Disabled : allLinksDisabledReason);
					}
					peopleSharingLinksLinksAvailable = !flag2 && currentUserCanShareInternally && SPSharingUtility.IsEmailAuthenticationGuestUsersEnabled();
					if (!peopleSharingLinksLinksAvailable)
					{
						peopleSharingLinksDisabledReason = ((!currentUserCanShareInternally) ? allSharingDisabledReason : ((!flag2) ? SharingCapabilityDisabledReason.Disabled : allLinksDisabledReason));
					}
					forceCheckoutForEdit = sPList.ForceCheckout;
					currentUserCanGetExistingAnonLinks = currentUserHasViewPermissionsWithoutMCS;
					currentUserCanGetExistingAnonEditLinks = currentUserHasEditPermissionsWithoutMCS;
					currentUserCanManageAnonLinks = currentUserHasManagePermissionsWithoutMCS || currentUserCanShareUsingMCS;
					currentUserCanGetExistingLinks = currentUserHasManagePermissionsWithoutMCS || (currentUserHasViewPermissionsWithoutMCS && currentUserCanShareUsingMCS);
					currentUserCanGetExistingEditLinks = currentUserHasManagePermissionsWithoutMCS || (currentUserHasEditPermissionsWithoutMCS && currentUserCanShareUsingMCS);
					currentUserCanManageLinks = currentUserHasManagePermissionsWithoutMCS || currentUserCanShareUsingMCS;
					anonymousLinksExpireInDays = ((siteSubscription != null && siteSubscription.SharingSettings != null) ? siteSubscription.SharingSettings.AnonymousLinkExpirationInDays : SPCollaborationTypesHelper.GetRequireAnonymousLinksExpireInDays(siteSubscription));
					passwordsSupportedForCSL = SPShareByLinkHelper.CSLSupportsPasswordsFlightEnabled();
				}
			});
		}
		SharingAbilities sharingAbilities = new SharingAbilities();
		sharingAbilities.DirectSharingAbilities = new DirectSharingAbilities
		{
			CanAddInternalPrincipal = new SharingAbilityStatus
			{
				Enabled = currentUserCanShareInternally,
				DisabledReason = allSharingDisabledReason
			},
			CanAddExternalPrincipal = new SharingAbilityStatus
			{
				Enabled = flag,
				DisabledReason = sharingCapabilityDisabledReason
			},
			CanRequestGrantAccess = new SharingAbilityStatus
			{
				Enabled = enabled,
				DisabledReason = disabledReason
			}
		};
		sharingAbilities.AnonymousLinkAbilities = new SharingLinkAbilities
		{
			CanGetReadLink = new SharingAbilityStatus
			{
				Enabled = (anonLinksAvailable && currentUserCanGetExistingAnonLinks),
				DisabledReason = ((!anonLinksAvailable) ? anonLinksDisabledReason : ((!currentUserCanGetExistingAnonLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : SharingCapabilityDisabledReason.None))
			},
			CanGetEditLink = new SharingAbilityStatus
			{
				Enabled = (anonEditLinksAvailable && currentUserCanGetExistingAnonEditLinks && !forceCheckoutForEdit),
				DisabledReason = ((!anonEditLinksAvailable) ? anonEditLinksDisabledReason : ((!currentUserCanGetExistingAnonEditLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : (forceCheckoutForEdit ? SharingCapabilityDisabledReason.ForceCheckoutEditLink : SharingCapabilityDisabledReason.None)))
			},
			CanManageReadLink = new SharingAbilityStatus
			{
				Enabled = (anonLinksAvailable && currentUserCanManageAnonLinks),
				DisabledReason = ((!anonLinksAvailable) ? anonLinksDisabledReason : ((!currentUserCanManageAnonLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : SharingCapabilityDisabledReason.None))
			},
			CanManageEditLink = new SharingAbilityStatus
			{
				Enabled = (anonEditLinksAvailable && currentUserCanManageAnonLinks && !forceCheckoutForEdit),
				DisabledReason = ((!anonEditLinksAvailable) ? anonEditLinksDisabledReason : ((!currentUserCanManageAnonLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : (forceCheckoutForEdit ? SharingCapabilityDisabledReason.ForceCheckoutEditLink : SharingCapabilityDisabledReason.None)))
			},
			CanHaveExternalUsers = new SharingAbilityStatus
			{
				Enabled = flag,
				DisabledReason = ((!flag) ? sharingCapabilityDisabledReason : SharingCapabilityDisabledReason.None)
			},
			LinkExpiration = new SharingLinkExpirationAbilityStatus
			{
				Enabled = true,
				DisabledReason = SharingCapabilityDisabledReason.None,
				DefaultExpirationInDays = anonymousLinksExpireInDays
			},
			PasswordProtected = new SharingLinkPasswordAbilityStatus
			{
				Enabled = true,
				DisabledReason = SharingCapabilityDisabledReason.None
			}
		};
		sharingAbilities.OrganizationLinkAbilities = new SharingLinkAbilities
		{
			CanGetReadLink = new SharingAbilityStatus
			{
				Enabled = (orgLinksAvailable && currentUserCanGetExistingLinks && !currentUserIsExternal),
				DisabledReason = ((!orgLinksAvailable) ? orgLinksDisabledReason : ((!currentUserCanGetExistingLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : (currentUserIsExternal ? SharingCapabilityDisabledReason.AccessDeniedToExternalUser : SharingCapabilityDisabledReason.None)))
			},
			CanGetEditLink = new SharingAbilityStatus
			{
				Enabled = (orgLinksAvailable && currentUserCanGetExistingEditLinks && !currentUserIsExternal && !forceCheckoutForEdit),
				DisabledReason = ((!orgLinksAvailable) ? orgLinksDisabledReason : ((!currentUserCanGetExistingEditLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : (currentUserIsExternal ? SharingCapabilityDisabledReason.AccessDeniedToExternalUser : (forceCheckoutForEdit ? SharingCapabilityDisabledReason.ForceCheckoutEditLink : SharingCapabilityDisabledReason.None))))
			},
			CanManageReadLink = new SharingAbilityStatus
			{
				Enabled = (orgLinksAvailable && currentUserCanManageLinks && !currentUserIsExternal),
				DisabledReason = ((!orgLinksAvailable) ? orgLinksDisabledReason : ((!currentUserCanManageLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : (currentUserIsExternal ? SharingCapabilityDisabledReason.AccessDeniedToExternalUser : SharingCapabilityDisabledReason.None)))
			},
			CanManageEditLink = new SharingAbilityStatus
			{
				Enabled = (orgLinksAvailable && currentUserCanManageLinks && !currentUserIsExternal && !forceCheckoutForEdit),
				DisabledReason = ((!orgLinksAvailable) ? orgLinksDisabledReason : ((!currentUserCanManageLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : (currentUserIsExternal ? SharingCapabilityDisabledReason.AccessDeniedToExternalUser : (forceCheckoutForEdit ? SharingCapabilityDisabledReason.ForceCheckoutEditLink : SharingCapabilityDisabledReason.None))))
			},
			CanHaveExternalUsers = new SharingAbilityStatus
			{
				Enabled = false,
				DisabledReason = SharingCapabilityDisabledReason.Unavailable
			},
			LinkExpiration = new SharingLinkExpirationAbilityStatus
			{
				Enabled = false,
				DisabledReason = SharingCapabilityDisabledReason.Unavailable,
				DefaultExpirationInDays = 0
			},
			PasswordProtected = new SharingLinkPasswordAbilityStatus
			{
				Enabled = passwordsSupportedForCSL,
				DisabledReason = ((!passwordsSupportedForCSL) ? SharingCapabilityDisabledReason.Unavailable : SharingCapabilityDisabledReason.None)
			}
		};
		sharingAbilities.PeopleSharingLinkAbilities = new SharingLinkAbilities
		{
			CanGetReadLink = new SharingAbilityStatus
			{
				Enabled = (peopleSharingLinksLinksAvailable && currentUserCanGetExistingLinks),
				DisabledReason = ((!peopleSharingLinksLinksAvailable) ? peopleSharingLinksDisabledReason : ((!currentUserCanGetExistingLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : SharingCapabilityDisabledReason.None))
			},
			CanGetEditLink = new SharingAbilityStatus
			{
				Enabled = (peopleSharingLinksLinksAvailable && currentUserCanGetExistingEditLinks && !forceCheckoutForEdit),
				DisabledReason = ((!peopleSharingLinksLinksAvailable) ? peopleSharingLinksDisabledReason : ((!currentUserCanGetExistingEditLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : (forceCheckoutForEdit ? SharingCapabilityDisabledReason.ForceCheckoutEditLink : SharingCapabilityDisabledReason.None)))
			},
			CanManageReadLink = new SharingAbilityStatus
			{
				Enabled = (peopleSharingLinksLinksAvailable && currentUserCanManageLinks),
				DisabledReason = ((!peopleSharingLinksLinksAvailable) ? peopleSharingLinksDisabledReason : ((!currentUserCanManageLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : SharingCapabilityDisabledReason.None))
			},
			CanManageEditLink = new SharingAbilityStatus
			{
				Enabled = (peopleSharingLinksLinksAvailable && currentUserCanManageLinks && !forceCheckoutForEdit),
				DisabledReason = ((!peopleSharingLinksLinksAvailable) ? peopleSharingLinksDisabledReason : ((!currentUserCanManageLinks) ? SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions : (forceCheckoutForEdit ? SharingCapabilityDisabledReason.ForceCheckoutEditLink : SharingCapabilityDisabledReason.None)))
			},
			CanHaveExternalUsers = new SharingAbilityStatus
			{
				Enabled = flag,
				DisabledReason = ((!flag) ? sharingCapabilityDisabledReason : SharingCapabilityDisabledReason.None)
			},
			LinkExpiration = new SharingLinkExpirationAbilityStatus
			{
				Enabled = false,
				DisabledReason = SharingCapabilityDisabledReason.Unavailable,
				DefaultExpirationInDays = 0
			},
			PasswordProtected = new SharingLinkPasswordAbilityStatus
			{
				Enabled = false,
				DisabledReason = SharingCapabilityDisabledReason.Unavailable
			}
		};
		return sharingAbilities;
	}

	public static SPCollaborationTypes GetSiteEffectiveCollaborationType(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPCollaborationTypes sPCollaborationTypes = SPCollaborationTypes.None;
		SPCollaborationTypes sPCollaborationTypes2 = SPCollaborationTypes.None;
		if (site.RootWebTemplateId == SPWebTemplate.WebTemplate.MySiteHostWebTemplateID)
		{
			sPCollaborationTypes2 = SPCollaborationTypesHelper.GetMaxCollaborationTypeForPrefix(site.SiteSubscription, "personal", TenantSettingsReadMode.RequestCache);
			ULS.SendTraceTag(23367767u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got the site defined collaboration type: '{0}' for mySiteHost '{1}'.", sPCollaborationTypes2, site.ID);
		}
		else
		{
			sPCollaborationTypes2 = SPCollaborationTypesHelper.GetSiteCollaborationType(site);
			ULS.SendTraceTag(23367768u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got the site defined collaboration type: '{0}' for site '{1}'.", sPCollaborationTypes2, site.Url);
		}
		SPCollaborationTypes sPCollaborationTypes3 = SPCollaborationTypes.None;
		if (site.SiteSubscription != null)
		{
			sPCollaborationTypes3 = site.SiteSubscription.SharingSettings.CollaborationType;
		}
		else
		{
			ULS.SendTraceTag(23367769u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "GetSiteEffectiveCollaborationType: Site subscription is null for site {0}.", site.Url);
		}
		ULS.SendTraceTag(23367770u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got the tenant collaboration type: '{0}' for site '{1}'.", sPCollaborationTypes3, site.Url);
		if (site.RootWebTemplateId == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
		{
			SPCollaborationTypes maxCollaborationTypeForPrefix = SPCollaborationTypesHelper.GetMaxCollaborationTypeForPrefix(site.SiteSubscription, "personal", TenantSettingsReadMode.RequestCache);
			ULS.SendTraceTag(23367771u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got the my site host defined collaboration type: '{0}' for my site '{1}'.", maxCollaborationTypeForPrefix, site.ID);
			sPCollaborationTypes3 = GetEffectiveCollaborationType(maxCollaborationTypeForPrefix, sPCollaborationTypes3);
			ULS.SendTraceTag(23367772u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got my site host effective collaboration type: '{0}' for my site '{1}'.", sPCollaborationTypes3, site.ID);
		}
		sPCollaborationTypes = GetEffectiveCollaborationType(sPCollaborationTypes2, sPCollaborationTypes3);
		ULS.SendTraceTag(23367773u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "TryGetSharingCapability: Got site effective collaboration type: '{0}' for site '{1}'.", sPCollaborationTypes, site.ID);
		return sPCollaborationTypes;
	}

	public static SPCollaborationTypes GetEffectiveCollaborationType(SPCollaborationTypes siteCollaborationType, SPCollaborationTypes tenantCollaborationType)
	{
		if (siteCollaborationType == SPCollaborationTypes.None)
		{
			ULS.SendTraceTag(36775815u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetEffectiveCollaborationType: since site CollaborationType is SPCollaborationTypes.None, use tenant CollaborationType: {1}.", tenantCollaborationType);
			return tenantCollaborationType;
		}
		SPCollaborationTypes sPCollaborationTypes = siteCollaborationType;
		ULS.SendTraceTag(23367774u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetEffectiveCollaborationType: site CollaborationType: {0}, tenant CollaborationType: {1}.", siteCollaborationType, tenantCollaborationType);
		switch (tenantCollaborationType)
		{
		case SPCollaborationTypes.Extranet:
			if (siteCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink)
			{
				sPCollaborationTypes = tenantCollaborationType;
			}
			break;
		case SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly:
			if (siteCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink || siteCollaborationType == SPCollaborationTypes.Extranet)
			{
				sPCollaborationTypes = tenantCollaborationType;
			}
			break;
		case SPCollaborationTypes.Intranet:
			sPCollaborationTypes = tenantCollaborationType;
			break;
		default:
			ULS.SendTraceTag(23367775u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "GetEffectiveCollaborationType: invalid tenant CollaborationType: {0}.", tenantCollaborationType);
			break;
		case SPCollaborationTypes.ExtranetWithShareByLink:
			break;
		}
		ULS.SendTraceTag(23367776u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetEffectiveCollaborationType: site effective CollaborationType: {0}.", sPCollaborationTypes);
		return sPCollaborationTypes;
	}

	private static bool CheckCommonExternalSharingSettings(SPSharedObjectInfo sharedObjectInfo, out SharingSettingValidationResult result)
	{
		result = new SharingSettingValidationResult();
		if (!IsValidSharedObject(sharedObjectInfo))
		{
			ULS.SendTraceTag(20480654u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsValidSharedObject: securable object is not valid.");
			return false;
		}
		if (ShouldValidateWhoCanShareSetting(sharedObjectInfo.Site.SiteSubscription) && !CheckWhoCanShareSetting(sharedObjectInfo.Site.SiteSubscription))
		{
			SetFailureResult(result, SharingSettingType.TenantWhoCanShare);
			return false;
		}
		if (sharedObjectInfo.ObjectType == SPSharedObjectType.Item && !IsExternalSharingAllowedByDLP(sharedObjectInfo.SecurableObject as SPListItem))
		{
			SetFailureResult(result, SharingSettingType.ItemDLP);
			return false;
		}
		return true;
	}

	private static bool CheckCommonShareByEmailSettings(SPSharedObjectInfo sharedObjectInfo, out SharingSettingValidationResult result)
	{
		result = new SharingSettingValidationResult();
		if (!IsValidSharedObject(sharedObjectInfo))
		{
			ULS.SendTraceTag(22848385u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckCommonShareByEmailSettings: securable object is not valid.");
			throw new ArgumentException("Invalid shared object", "sharedObjectInfo");
		}
		if (!CheckShareyByEmailGroupSettings(sharedObjectInfo.Site.SiteSubscription))
		{
			SetFailureResult(result, SharingSettingType.TenantExternalSharingGroupPolicy);
			return false;
		}
		if (sharedObjectInfo.ObjectType == SPSharedObjectType.Item && !IsExternalSharingAllowedByDLP(sharedObjectInfo.SecurableObject as SPListItem))
		{
			SetFailureResult(result, SharingSettingType.ItemDLP);
			return false;
		}
		return true;
	}

	private static bool CheckCommonShareByLinkSettings(SPSharedObjectInfo sharedObjectInfo, out SharingSettingValidationResult result)
	{
		result = new SharingSettingValidationResult();
		if (!IsValidSharedObject(sharedObjectInfo))
		{
			ULS.SendTraceTag(22848386u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckCommonShareByLinkSettings: securable object is not valid.");
			throw new ArgumentException("Invalid shared object", "sharedObjectInfo");
		}
		if (!CheckShareyByLinkGroupSettings(sharedObjectInfo.Site.SiteSubscription))
		{
			SetFailureResult(result, SharingSettingType.TenantWhoCanShare);
			return false;
		}
		if (sharedObjectInfo.ObjectType == SPSharedObjectType.Item && !IsExternalSharingAllowedByDLP(sharedObjectInfo.SecurableObject as SPListItem))
		{
			SetFailureResult(result, SharingSettingType.ItemDLP);
			return false;
		}
		return true;
	}

	private static bool CheckAnonymousLinkTypeSetting(SPSiteSubscription siteSubscription, SPListItem item)
	{
		if (siteSubscription != null && item != null && (item.FileSystemObjectType == SPFileSystemObjectType.File || item.FileSystemObjectType == SPFileSystemObjectType.Folder))
		{
			return CheckAnonymousLinkTypeSetting(siteSubscription, SPShareByLinkHelper.IsFolder(item));
		}
		return true;
	}

	private static bool CheckAnonymousLinkTypeSetting(SPSiteSubscription siteSubscription, bool isFolderSharing)
	{
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAAnonymousLinkPermissionsSetting) && siteSubscription != null)
		{
			if (isFolderSharing)
			{
				if (siteSubscription.SharingSettings.FolderAnonymousLinkPermission != SharingLinkKind.AnonymousEdit)
				{
					ULS.SendTraceTag(20480655u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.CheckAnonymousLinkTypeSetting: Anonymous edit link not allowed on folder for tenant:{0}.", siteSubscription.Id.Id.ToString());
					return false;
				}
			}
			else if (siteSubscription.SharingSettings.FileAnonymousLinkPermission != SharingLinkKind.AnonymousEdit)
			{
				ULS.SendTraceTag(20480656u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.CheckAnonymousLinkTypeSetting: Anonymous edit link not allowed on file for tenant:{0}.", siteSubscription.Id.Id.ToString());
				return false;
			}
		}
		return true;
	}

	private static bool IsAnonymousEditSharingLinkAllowedByTenant(ISPShareableByLinkObject shareableObject)
	{
		SPContext current = SPContext.Current;
		if (current != null && VariantConfiguration.IsExpFeatureToggleEnabled(current, ExpFeatureId.TAAnonymousLinkPermissionsSetting))
		{
			if (shareableObject == null || shareableObject.Item == null || shareableObject.Web == null || shareableObject.Web.Site == null)
			{
				ULS.SendTraceTag(20480657u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsAnonymousEditSharingLinkAllowedByTenant : shareableObject or site is null");
				return true;
			}
			if (shareableObject.Item.FileSystemObjectType == SPFileSystemObjectType.File || shareableObject.Item.FileSystemObjectType == SPFileSystemObjectType.Folder)
			{
				SPSiteSubscription siteSubscription = shareableObject.Web.Site.SiteSubscription;
				if (SPShareByLinkHelper.IsFolder(shareableObject.Item))
				{
					SharingLinkKind sharingLinkKind = siteSubscription?.SharingSettings.FolderAnonymousLinkPermission ?? SPCollaborationTypesHelper.GetTenantFolderAnonymousLinkPermission(shareableObject.Web.Site.SiteSubscription);
					if (SharingLinkKind.AnonymousEdit != sharingLinkKind)
					{
						ULS.SendTraceTag(22848387u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsAnonymousEditSharingLinkAllowedByTenant : Anonymous edit sharing link on item:{0} is not allowed by tenant link permission settings.", shareableObject.Item.Url);
						return false;
					}
				}
				else
				{
					SharingLinkKind sharingLinkKind2 = siteSubscription?.SharingSettings.FileAnonymousLinkPermission ?? SPCollaborationTypesHelper.GetTenantFileAnonymousLinkPermission(shareableObject.Web.Site.SiteSubscription);
					if (SharingLinkKind.AnonymousEdit != sharingLinkKind2)
					{
						ULS.SendTraceTag(22848388u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsAnonymousEditSharingLinkAllowedByTenant : Anonymous edit sharing link on item:{0} is not allowed by tenant link permission settings.", shareableObject.Item.Url);
						return false;
					}
				}
			}
		}
		return true;
	}

	private static void SetFailureResult(SharingSettingValidationResult result, SharingSettingType settingType)
	{
		if (result != null && settingType != SharingSettingType.None)
		{
			result.Succeed = false;
			result.FailureSetting = settingType;
			result.FailureMessage = GetFailureSettingMessage(settingType);
			ULS.SendTraceTag(20480658u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.SetFailureResult: Sharing Setting: {0} validation failed.", settingType.ToString());
		}
	}

	private static string GetFailureSettingMessage(SharingSettingType settingType)
	{
		string result = string.Empty;
		switch (settingType)
		{
		default:
			result = SPResource.GetString("ExternalSharingDefaultFailureMessage");
			break;
		case SharingSettingType.None:
			break;
		}
		return result;
	}

	private static bool IsValidSharedObject(SPSharedObjectInfo sharedObjectInfo)
	{
		if (sharedObjectInfo != null && sharedObjectInfo.SecurableObject != null)
		{
			if (sharedObjectInfo.ObjectType != SPSharedObjectType.Item && sharedObjectInfo.ObjectType != SPSharedObjectType.List)
			{
				return sharedObjectInfo.ObjectType == SPSharedObjectType.Web;
			}
			return true;
		}
		return false;
	}

	internal static bool IsShareByEmailToExistingGuestEnabledOnSite(SPSite site)
	{
		if (site == null)
		{
			throw new ArgumentNullException("site");
		}
		SPCollaborationTypes siteEffectiveCollaborationType = GetSiteEffectiveCollaborationType(site);
		if (SPCollaborationTypesHelper.GuestSharingUIEnabledOnFarm() && SPCollaborationTypesHelper.GuestSharingEnabledOnFarm())
		{
			if (siteEffectiveCollaborationType != SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly && siteEffectiveCollaborationType != SPCollaborationTypes.Extranet)
			{
				return siteEffectiveCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink;
			}
			return true;
		}
		return false;
	}

	private static bool ShouldValidateWhoCanShareSetting(SPSiteSubscription siteSubscription)
	{
		if (siteSubscription == null)
		{
			ULS.SendTraceTag(22878048u, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.ShouldValidateWhoCanShareSetting: siteSubscription is null, no need to validate who can share settings.");
			return false;
		}
		if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAWhoCanShareSetting))
		{
			return siteSubscription.SharingSettings.CollaborationType == SPCollaborationTypes.ExtranetWithShareByLink;
		}
		return false;
	}

	private static SharingCapabilityDisabledReason GetSharingCapabilityDisabledReason(SharingSettingValidationResult result)
	{
		SharingCapabilityDisabledReason result2 = SharingCapabilityDisabledReason.None;
		switch (result.FailureSetting)
		{
		case SharingSettingType.None:
			result2 = SharingCapabilityDisabledReason.None;
			break;
		case SharingSettingType.CollaborationType:
			result2 = SharingCapabilityDisabledReason.Disabled;
			break;
		case SharingSettingType.ItemDLP:
			result2 = SharingCapabilityDisabledReason.DocumentIsProtectedByDLP;
			break;
		case SharingSettingType.TenantExternalSharingGroupPolicy:
			result2 = SharingCapabilityDisabledReason.BlockedByExternalShareSettings;
			break;
		case SharingSettingType.TenantFolderAnonymousLinkPermission:
		case SharingSettingType.TenantFileAnonymousLinkPermission:
			result2 = SharingCapabilityDisabledReason.AnonymousEditLinkNotAllowedByTenant;
			break;
		case SharingSettingType.TenantWhoCanShare:
			result2 = SharingCapabilityDisabledReason.BlockedByWhoCanShareSettings;
			break;
		}
		return result2;
	}
}
