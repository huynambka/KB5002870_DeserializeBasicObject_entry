using System;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Sharing;
using Microsoft.SharePoint.Utilities;
using Microsoft.SharePoint.WebControls;

namespace Microsoft.SharePoint
{
	// Token: 0x02001EE4 RID: 7908
	internal class SPSharingSettingsManager
	{
		// Token: 0x060139C9 RID: 80329 RVA: 0x007991D4 File Offset: 0x007973D4
		internal static bool IsShareByEmailAllowed(SPSecurableObject secObject)
		{
			SharingSettingValidationResult sharingSettingValidationResult;
			return SPSharingSettingsManager.IsShareByEmailAllowed(secObject, out sharingSettingValidationResult);
		}

		// Token: 0x060139CA RID: 80330 RVA: 0x007991EC File Offset: 0x007973EC
		internal static bool IsShareByEmailAllowed(SPSecurableObject secObject, out SharingSettingValidationResult result)
		{
			result = new SharingSettingValidationResult();
			if (secObject == null)
			{
				ULS.SendTraceTag(20480642U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByEmailAllowed: securable object is null.");
				return false;
			}
			SPSharedObjectInfo spsharedObjectInfo = new SPSharedObjectInfo(secObject);
			if (!SPSharingSettingsManager.IsValidSharedObject(spsharedObjectInfo))
			{
				ULS.SendTraceTag(20480643U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByEmailAllowed: securable object is not valid.");
				return false;
			}
			if (!spsharedObjectInfo.Site.ShareByEmailEnabled)
			{
				ULS.SendTraceTag(22848335U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsShareByEmailAllowed: Site :{0} ShareByEmail is not enabled.", new object[] { spsharedObjectInfo.Site.Url });
				SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.CollaborationType);
				return false;
			}
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
			{
				if (!SPSharingSettingsManager.CheckCommonShareByEmailSettings(spsharedObjectInfo, out result))
				{
					return false;
				}
			}
			else if (!SPSharingSettingsManager.CheckCommonExternalSharingSettings(spsharedObjectInfo, out result))
			{
				return false;
			}
			return true;
		}

		// Token: 0x060139CB RID: 80331 RVA: 0x007992B4 File Offset: 0x007974B4
		internal static bool IsShareByEmailToExistingGuestAllowed(SPSecurableObject secObject)
		{
			SharingSettingValidationResult sharingSettingValidationResult;
			return SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed(secObject, out sharingSettingValidationResult);
		}

		// Token: 0x060139CC RID: 80332 RVA: 0x007992CC File Offset: 0x007974CC
		internal static bool IsShareByEmailToExistingGuestAllowed(SPSecurableObject secObject, out SharingSettingValidationResult result)
		{
			result = new SharingSettingValidationResult();
			if (secObject == null)
			{
				ULS.SendTraceTag(22358241U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed: securable object is null.");
				throw new ArgumentNullException("secObject");
			}
			SPSharedObjectInfo spsharedObjectInfo = new SPSharedObjectInfo(secObject);
			if (!SPSharingSettingsManager.IsValidSharedObject(spsharedObjectInfo))
			{
				ULS.SendTraceTag(22358242U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed: securable object is not valid.");
				throw new ArgumentException("Parameter is invalid", "secObject");
			}
			if (!SPSharingSettingsManager.IsShareByEmailToExistingGuestEnabledOnSite(spsharedObjectInfo.Site))
			{
				ULS.SendTraceTag(22848336U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsShareByEmailToExistingGuestAllowed: Site:{0} guest sharing to existing guest users is not enabled.", new object[] { spsharedObjectInfo.Site.Url });
				SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.CollaborationType);
				return false;
			}
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
			{
				if (!SPSharingSettingsManager.CheckCommonShareByEmailSettings(spsharedObjectInfo, out result))
				{
					return false;
				}
			}
			else if (!SPSharingSettingsManager.CheckCommonExternalSharingSettings(spsharedObjectInfo, out result))
			{
				return false;
			}
			return true;
		}

		// Token: 0x060139CD RID: 80333 RVA: 0x007993AC File Offset: 0x007975AC
		internal static bool IsEmailAuthGuestAllowed(SPSite site)
		{
			if (site == null)
			{
				ULS.SendTraceTag(24462095U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsEmailAuthGuestAllowed: site object is null.");
				throw new ArgumentNullException("site");
			}
			SPCollaborationTypes siteEffectiveCollaborationType = SPSharingSettingsManager.GetSiteEffectiveCollaborationType(site);
			if (siteEffectiveCollaborationType == SPCollaborationTypes.Extranet || siteEffectiveCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink)
			{
				return true;
			}
			string text = "IsSharingLinksEnabledOnSite: AllowExternalUsers disabled at SPSite level. siteEffectiveCollaborationType=" + siteEffectiveCollaborationType.ToString();
			ULS.SendTraceTag(24462096U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, text);
			return false;
		}

		// Token: 0x060139CE RID: 80334 RVA: 0x00799418 File Offset: 0x00797618
		internal static bool IsShareByLinkAllowed(SPListItem item, bool isEditLink)
		{
			SharingSettingValidationResult sharingSettingValidationResult;
			return SPSharingSettingsManager.IsShareByLinkAllowed(item, isEditLink, out sharingSettingValidationResult);
		}

		// Token: 0x060139CF RID: 80335 RVA: 0x00799430 File Offset: 0x00797630
		internal static bool IsShareByLinkAllowed(SPListItem item, bool isEditLink, out SharingSettingValidationResult result)
		{
			result = new SharingSettingValidationResult();
			if (item == null)
			{
				ULS.SendTraceTag(20480644U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsShareByLinkAllowed: item is null.");
				return false;
			}
			SPSharedObjectInfo spsharedObjectInfo = new SPSharedObjectInfo(item);
			SPSiteSubscription siteSubscription = spsharedObjectInfo.Site.SiteSubscription;
			if (!spsharedObjectInfo.Site.ShareByLinkEnabled)
			{
				ULS.SendTraceTag(22848337U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsShareByLinkAllowed: Site :{0} ShareByLink is not enabled.", new object[] { spsharedObjectInfo.Site.Url });
				SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.CollaborationType);
				return false;
			}
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
			{
				if (!SPSharingSettingsManager.CheckCommonShareByLinkSettings(spsharedObjectInfo, out result))
				{
					return false;
				}
			}
			else if (!SPSharingSettingsManager.CheckCommonExternalSharingSettings(spsharedObjectInfo, out result))
			{
				return false;
			}
			if (isEditLink && !SPSharingSettingsManager.CheckAnonymousLinkTypeSetting(siteSubscription, item))
			{
				if (SPShareByLinkHelper.IsFolder(item))
				{
					SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.TenantFolderAnonymousLinkPermission);
				}
				else
				{
					SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.TenantFileAnonymousLinkPermission);
				}
				return false;
			}
			return true;
		}

		// Token: 0x060139D0 RID: 80336 RVA: 0x007995D4 File Offset: 0x007977D4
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
					ULS.SendTraceTag(23131544U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsShareByLinkForNewDocumentAllowed: Site :{0} ShareByLink is not enabled.", new object[] { sharedObjectInfo.Site.ID });
					SPSharingSettingsManager.SetFailureResult(validationResult, SharingSettingType.CollaborationType);
					return false;
				}
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
				{
					if (!SPSharingSettingsManager.CheckCommonShareByLinkSettings(sharedObjectInfo, out validationResult))
					{
						return false;
					}
				}
				else if (!SPSharingSettingsManager.CheckCommonExternalSharingSettings(sharedObjectInfo, out validationResult))
				{
					return false;
				}
				if (isEditLink && !SPSharingSettingsManager.CheckAnonymousLinkTypeSetting(siteSubscription, false))
				{
					SPSharingSettingsManager.SetFailureResult(validationResult, SharingSettingType.TenantFileAnonymousLinkPermission);
					return false;
				}
				return true;
			}, "IsShareByLinkForNewDocumentAllowed");
		}

		// Token: 0x060139D1 RID: 80337 RVA: 0x00799644 File Offset: 0x00797844
		private static bool CheckWhoCanShareSetting(SPSiteSubscription siteSubscription)
		{
			bool flag = true;
			if (siteSubscription != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAWhoCanShareSetting))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TAWhoCanShareSetting_SPSharingSettingsManager_CheckWhoCanShareSetting", TaggingUtilities.ReserveTag(20480645U), TaggingUtilities.ReserveTag(20480646U), TaggingUtilities.ReserveTag(20480647U), SPLogType.Engagement, null))
				{
					SPAcl<SPShareRights> whoCanShareAcls = siteSubscription.SharingSettings.WhoCanShareAcls;
					if (whoCanShareAcls != null && whoCanShareAcls.Count > 0)
					{
						flag = whoCanShareAcls.DoesUserHavePermissions(SPShareRights.GuestView | SPShareRights.GuestEdit | SPShareRights.AnonymousView | SPShareRights.AnonymousEdit);
						ULS.SendTraceTag(22848339U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.CheckWhoCanShareSetting: can current user share by who can share settings for site subscription:{0} ? {1}.", new object[]
						{
							siteSubscription.Id.Id.ToString(),
							flag.ToString()
						});
					}
					else
					{
						ULS.SendTraceTag(20480648U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckWhoCanShareSetting: who can share settings for site subscription:{0} is invalid or not enabled.", new object[] { siteSubscription.Id.Id.ToString() });
					}
					spreliabilityMonitor.Success(null);
				}
			}
			return flag;
		}

		// Token: 0x060139D2 RID: 80338 RVA: 0x00799770 File Offset: 0x00797970
		internal static bool CheckPrincipalCanBeSharedToOnODB(SPWeb web, SPSiteSubscriptionSharingSettings sharingSettings, DocumentSharingKnownPrincipal principal)
		{
			return true;
		}

		// Token: 0x060139D3 RID: 80339 RVA: 0x00799774 File Offset: 0x00797974
		internal static bool CheckEntityCanBeSharedToOnODB(SPWeb web, SPSiteSubscriptionSharingSettings siteSubscriptionSharingSettings, PickerEntity entity)
		{
			ULS.SendTraceTag(36300762U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.CheckEntityCanBeSharedToOnODB: User is allowed to be shared to. SiteSubscriptionSharingSettings is null: {0}, WebTemplateID: {1}", new object[]
			{
				siteSubscriptionSharingSettings == null,
				web.WebTemplateId
			});
			return true;
		}

		// Token: 0x060139D4 RID: 80340 RVA: 0x007997BC File Offset: 0x007979BC
		private static bool CheckShareyByEmailGroupSettings(SPSiteSubscription siteSubscription)
		{
			bool flag = true;
			if (siteSubscription != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TAGroupExternalSharingPolicy_SPSharingSettingsManager_CheckShareyByEmailGroupSettings", TaggingUtilities.ReserveTag(22848340U), TaggingUtilities.ReserveTag(22848341U), TaggingUtilities.ReserveTag(22848342U), SPLogType.Engagement, null))
				{
					SPCollaborationTypes collaborationType = siteSubscription.SharingSettings.CollaborationType;
					bool flag2 = !string.IsNullOrEmpty(siteSubscription.SharingSettings.WhoCanShareAclsSetting);
					bool flag3 = !string.IsNullOrEmpty(siteSubscription.SharingSettings.GuestSharingGroupAclsSetting);
					if (collaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || collaborationType == SPCollaborationTypes.Extranet)
					{
						flag = SPSharingSettingsManager.CheckGuestSharingGroupSetting(siteSubscription);
						ULS.SendTraceTag(22848343U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByEmailGroupSettings: Site subscription:{0} with tenant collaboration type:{1}, guest sharing group settings allow current user to share externally?{2}.", new object[]
						{
							siteSubscription.Id.Id.ToString(),
							collaborationType,
							flag.ToString()
						});
					}
					else if (collaborationType == SPCollaborationTypes.ExtranetWithShareByLink)
					{
						flag = (flag2 && SPSharingSettingsManager.CheckWhoCanShareSetting(siteSubscription)) || (flag3 && SPSharingSettingsManager.CheckGuestSharingGroupSetting(siteSubscription)) || (!flag2 && !flag3);
						ULS.SendTraceTag(22848344U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByEmailGroupSettings: for site subscription:{0} with tenant collaboration type {1},  share by email group settings validation result:{2}.", new object[]
						{
							siteSubscription.Id.Id.ToString(),
							collaborationType,
							flag
						});
					}
					else
					{
						flag = false;
						ULS.SendTraceTag(22848345U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByEmailGroupSettings: tenant collaboration type {0} does not allow guest sharing for site subscription:{1}.", new object[]
						{
							collaborationType.ToString(),
							siteSubscription.Id.Id.ToString()
						});
					}
					spreliabilityMonitor.Success(null);
				}
			}
			return flag;
		}

		// Token: 0x060139D5 RID: 80341 RVA: 0x007999B8 File Offset: 0x00797BB8
		private static bool CheckShareyByLinkGroupSettings(SPSiteSubscription siteSubscription)
		{
			bool flag = true;
			if (siteSubscription != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TAGroupExternalSharingPolicy_SPSharingSettingsManager_CheckShareyByLinkGroupSettings", TaggingUtilities.ReserveTag(22848346U), TaggingUtilities.ReserveTag(22848347U), TaggingUtilities.ReserveTag(22848348U), SPLogType.Engagement, null))
				{
					SPCollaborationTypes collaborationType = siteSubscription.SharingSettings.CollaborationType;
					bool flag2 = !string.IsNullOrEmpty(siteSubscription.SharingSettings.WhoCanShareAclsSetting);
					bool flag3 = !string.IsNullOrEmpty(siteSubscription.SharingSettings.GuestSharingGroupAclsSetting);
					if (collaborationType == SPCollaborationTypes.ExtranetWithShareByLink)
					{
						flag = (flag2 && SPSharingSettingsManager.CheckWhoCanShareSetting(siteSubscription)) || (!flag2 && !flag3);
						ULS.SendTraceTag(22848349U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByLinkGroupSettings: for site subscription:{0} with tenant collaboration type {1},  share by link group settings validation result:{2}.", new object[]
						{
							siteSubscription.Id.Id.ToString(),
							collaborationType,
							flag
						});
					}
					else
					{
						flag = false;
						ULS.SendTraceTag(22848350U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckShareyByLinkGroupSettings: tenant collaboration type {0} does not allow share by link for site subscription:{1}.", new object[]
						{
							collaborationType.ToString(),
							siteSubscription.Id.Id.ToString()
						});
					}
					spreliabilityMonitor.Success(null);
				}
			}
			return flag;
		}

		// Token: 0x060139D6 RID: 80342 RVA: 0x00799B40 File Offset: 0x00797D40
		private static bool CheckGuestSharingGroupSetting(SPSiteSubscription siteSubscription)
		{
			bool flag = true;
			if (siteSubscription != null && SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
			{
				using (SPReliabilityMonitor spreliabilityMonitor = new SPReliabilityMonitor("TAGroupExternalSharingPolicy_SPSharingSettingsManager_CheckGuestSharingGroupSetting", TaggingUtilities.ReserveTag(22848351U), TaggingUtilities.ReserveTag(22848352U), TaggingUtilities.ReserveTag(22848353U), SPLogType.Engagement, null))
				{
					SPAcl<SPShareRights> guestSharingGroupAcls = siteSubscription.SharingSettings.GuestSharingGroupAcls;
					if (guestSharingGroupAcls != null && guestSharingGroupAcls.Count > 0)
					{
						flag = guestSharingGroupAcls.DoesUserHavePermissions(SPShareRights.GuestView | SPShareRights.GuestEdit);
						ULS.SendTraceTag(22848354U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckGuestSharingGroupSetting: Site subscription:{0} guest sharing group settings allow current user to share externally? {1}.", new object[]
						{
							siteSubscription.Id.Id.ToString(),
							flag.ToString()
						});
					}
					else
					{
						ULS.SendTraceTag(22848355U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckGuestSharingGroupSetting: Guest sharing group settings for site subscription:{0} is invalid or not enabled.", new object[] { siteSubscription.Id.Id.ToString() });
					}
					spreliabilityMonitor.Success(null);
				}
			}
			return flag;
		}

		// Token: 0x060139D7 RID: 80343 RVA: 0x00799C68 File Offset: 0x00797E68
		internal static SharingLinkKind GetDefaultLinkKind(SPWeb web, SPSecurableObject securable)
		{
			ULS.SendTraceTag(20480649U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPSharingSettingsManager::GetDefaultLinkKind: Getting the default permitted linkKind allowed by TenantAdmin");
			SharingLinkKind sharingLinkKind = SharingLinkKind.Uninitialized;
			if (web == null || web.Site == null)
			{
				return sharingLinkKind;
			}
			bool flag;
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
			{
				flag = SPSharingSettingsManager.IsShareByLinkAllowed(securable as SPListItem, false);
			}
			else
			{
				bool flag2 = SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting();
				bool flag3 = SPSharingSettingsManager.IsExternalSharingAllowedByDLP(securable as SPListItem);
				flag = flag2 && flag3;
			}
			SPSiteSubscriptionSharingSettings spsiteSubscriptionSharingSettings = null;
			if (web.Site.SiteSubscription != null)
			{
				spsiteSubscriptionSharingSettings = web.Site.SiteSubscription.SharingSettings;
			}
			if (spsiteSubscriptionSharingSettings == null)
			{
				ULS.SendTraceTag(20480650U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPSharingSettingsManager::GetDefaultLinkKind: siteSubscriptionSharingSettings is null. site:{0}", new object[] { web.Site.Url });
				return sharingLinkKind;
			}
			Role defaultLinkPermission = SPSharingSettingsManager.GetDefaultLinkPermission(web);
			if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingDefaultsOnSiteCollection) && web.Site.ContentDatabase.SupportsSiteSharingProperties)
			{
				SharingLinkKind sharingLinkKind2 = web.Site.DefaultLinkType;
				if (sharingLinkKind2 == SharingLinkKind.Uninitialized)
				{
					sharingLinkKind2 = spsiteSubscriptionSharingSettings.DefaultLinkType;
				}
				SharingLinkKind sharingLinkKind3 = sharingLinkKind2;
				if (sharingLinkKind3 != SharingLinkKind.Uninitialized)
				{
					switch (sharingLinkKind3)
					{
					case SharingLinkKind.OrganizationEdit:
						goto IL_01DC;
					case SharingLinkKind.AnonymousView:
						goto IL_0204;
					case SharingLinkKind.AnonymousEdit:
						break;
					default:
						goto IL_0204;
					}
				}
				bool flag4;
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
				{
					flag4 = flag;
				}
				else
				{
					flag4 = flag && web.Site.ShareByLinkEnabled;
				}
				if (flag4)
				{
					SharingLinkKind sharingLinkKind4 = SharingLinkKind.AnonymousEdit;
					if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAAnonymousLinkPermissionsSetting))
					{
						SPListItem splistItem = securable as SPListItem;
						if (splistItem != null && (splistItem.FileSystemObjectType == SPFileSystemObjectType.File || splistItem.FileSystemObjectType == SPFileSystemObjectType.Folder))
						{
							if (SPShareByLinkHelper.IsFolder(securable))
							{
								sharingLinkKind4 = spsiteSubscriptionSharingSettings.FolderAnonymousLinkPermission;
							}
							else
							{
								sharingLinkKind4 = spsiteSubscriptionSharingSettings.FileAnonymousLinkPermission;
							}
						}
					}
					if (sharingLinkKind4 == SharingLinkKind.AnonymousEdit && defaultLinkPermission == Role.Edit)
					{
						sharingLinkKind = SharingLinkKind.AnonymousEdit;
						goto IL_02EC;
					}
					sharingLinkKind = SharingLinkKind.AnonymousView;
					goto IL_02EC;
				}
				IL_01DC:
				if (!web.Site.DisableCompanyWideSharingLinks && web.EnableCompanyWideSharingLinks)
				{
					if (defaultLinkPermission == Role.Edit)
					{
						sharingLinkKind = SharingLinkKind.OrganizationEdit;
						goto IL_02EC;
					}
					sharingLinkKind = SharingLinkKind.OrganizationView;
					goto IL_02EC;
				}
				IL_0204:
				sharingLinkKind = SharingLinkKind.Direct;
			}
			else
			{
				SharingLinkKind sharingLinkKind5 = spsiteSubscriptionSharingSettings.DefaultLinkType;
				if (sharingLinkKind5 == SharingLinkKind.Uninitialized)
				{
					SPCollaborationTypes collaborationType = spsiteSubscriptionSharingSettings.CollaborationType;
					if (collaborationType == SPCollaborationTypes.ExtranetWithShareByLink && flag)
					{
						sharingLinkKind5 = SharingLinkKind.AnonymousEdit;
					}
					else
					{
						sharingLinkKind5 = SharingLinkKind.OrganizationEdit;
					}
				}
				switch (sharingLinkKind5)
				{
				case SharingLinkKind.OrganizationEdit:
					break;
				case SharingLinkKind.AnonymousView:
					goto IL_02EA;
				case SharingLinkKind.AnonymousEdit:
					if (web.Site.ShareByLinkEnabled && flag)
					{
						SharingLinkKind sharingLinkKind6 = SharingLinkKind.AnonymousEdit;
						if (SPContext.Current != null && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAAnonymousLinkPermissionsSetting))
						{
							SPListItem splistItem2 = securable as SPListItem;
							if (splistItem2 != null && (splistItem2.FileSystemObjectType == SPFileSystemObjectType.File || splistItem2.FileSystemObjectType == SPFileSystemObjectType.Folder))
							{
								if (SPShareByLinkHelper.IsFolder(securable))
								{
									sharingLinkKind6 = spsiteSubscriptionSharingSettings.FolderAnonymousLinkPermission;
								}
								else
								{
									sharingLinkKind6 = spsiteSubscriptionSharingSettings.FileAnonymousLinkPermission;
								}
							}
						}
						if (sharingLinkKind6 == SharingLinkKind.AnonymousEdit && defaultLinkPermission == Role.Edit)
						{
							sharingLinkKind = SharingLinkKind.AnonymousEdit;
							goto IL_02EC;
						}
						sharingLinkKind = SharingLinkKind.AnonymousView;
						goto IL_02EC;
					}
					break;
				default:
					goto IL_02EA;
				}
				if (!web.Site.DisableCompanyWideSharingLinks && web.EnableCompanyWideSharingLinks)
				{
					if (defaultLinkPermission == Role.Edit)
					{
						sharingLinkKind = SharingLinkKind.OrganizationEdit;
						goto IL_02EC;
					}
					sharingLinkKind = SharingLinkKind.OrganizationView;
					goto IL_02EC;
				}
				IL_02EA:
				sharingLinkKind = SharingLinkKind.Direct;
			}
			IL_02EC:
			ULS.SendTraceTag(20480651U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPSharingSettingsManager::GetDefaultLinkKind: default link type is:{0} for site {1}.", new object[]
			{
				sharingLinkKind.ToString(),
				web.Site.Url
			});
			return sharingLinkKind;
		}

		// Token: 0x060139D8 RID: 80344 RVA: 0x00799FA0 File Offset: 0x007981A0
		internal static Role GetDefaultLinkPermission(SPWeb web)
		{
			if (SPContext.Current == null || !VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SharingDefaultsOnSiteCollection))
			{
				return SPSharingSettingsManager.GetTenantDefaultLinkPermission(web);
			}
			if (web == null || web.Site == null || web.Site.DefaultLinkPermission == Role.None)
			{
				return SPSharingSettingsManager.GetTenantDefaultLinkPermission(web);
			}
			return web.Site.DefaultLinkPermission;
		}

		// Token: 0x060139D9 RID: 80345 RVA: 0x00799FF8 File Offset: 0x007981F8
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

		// Token: 0x060139DA RID: 80346 RVA: 0x0079A040 File Offset: 0x00798240
		internal static bool IsExternalSharingAllowedByDLP(SPListItem listItem)
		{
			return true;
		}

		// Token: 0x060139DB RID: 80347 RVA: 0x0079A050 File Offset: 0x00798250
		internal static bool IsCurrentUserAllowedByWhoCanShareSetting()
		{
			if (SPContext.Current != null)
			{
				return SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting(SPContext.Current.SiteSubscription);
			}
			ULS.SendTraceTag(23212362U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting: SPContext is null.");
			return true;
		}

		// Token: 0x060139DC RID: 80348 RVA: 0x0079A080 File Offset: 0x00798280
		internal static bool IsCurrentUserAllowedByWhoCanShareSetting(SPSiteSubscription siteSubscription)
		{
			bool flag = true;
			if (siteSubscription != null && SPSharingSettingsManager.ShouldValidateWhoCanShareSetting(siteSubscription))
			{
				if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAGroupExternalSharingPolicy))
				{
					flag = SPSharingSettingsManager.CheckShareyByLinkGroupSettings(siteSubscription);
				}
				else
				{
					flag = SPSharingSettingsManager.CheckWhoCanShareSetting(siteSubscription);
				}
			}
			else if (siteSubscription == null)
			{
				ULS.SendTraceTag(23212363U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting: site subscription is null.");
			}
			else
			{
				ULS.SendTraceTag(23212364U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting: ShouldValidateWhoCanShareSetting is false for site subscription:{0}.", new object[] { siteSubscription.Id.Id });
			}
			ULS.SendTraceTag(22848384U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsCurrentUserAllowedByWhoCanShareSetting: is current user allowed by who can sharing setting? {0}.", new object[] { flag });
			return flag;
		}

		// Token: 0x060139DD RID: 80349 RVA: 0x0079A138 File Offset: 0x00798338
		internal static ShareByLinkFailureReason GetShareByLinkFailureReason(SharingSettingType failureSetting)
		{
			ShareByLinkFailureReason shareByLinkFailureReason = ShareByLinkFailureReason.None;
			switch (failureSetting)
			{
			case SharingSettingType.CollaborationType:
				shareByLinkFailureReason = ShareByLinkFailureReason.Disabled;
				break;
			case SharingSettingType.TenantWhoCanShare:
				shareByLinkFailureReason = ShareByLinkFailureReason.UserBlockedByWhoCanShareSettings;
				break;
			case SharingSettingType.ItemDLP:
				shareByLinkFailureReason = ShareByLinkFailureReason.DocumentIsProtectedByDLP;
				break;
			case SharingSettingType.TenantFolderAnonymousLinkPermission:
			case SharingSettingType.TenantFileAnonymousLinkPermission:
				shareByLinkFailureReason = ShareByLinkFailureReason.AnonymousEditLinkNotAllowedByTenant;
				break;
			}
			return shareByLinkFailureReason;
		}

		// Token: 0x060139DE RID: 80350 RVA: 0x0079A578 File Offset: 0x00798778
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
			bool flag2 = false;
			SharingCapabilityDisabledReason allSharingDisabledReason = SharingCapabilityDisabledReason.None;
			SharingCapabilityDisabledReason sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.None;
			SharingCapabilityDisabledReason sharingCapabilityDisabledReason2 = SharingCapabilityDisabledReason.None;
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
				SharingSettingValidationResult sharingSettingValidationResult = null;
				flag = SPSharingSettingsManager.IsShareByEmailAllowed(securable, out sharingSettingValidationResult);
				if (!flag)
				{
					sharingCapabilityDisabledReason = SPSharingSettingsManager.GetSharingCapabilityDisabledReason(sharingSettingValidationResult);
				}
			}
			if (listItem.Web.RequestAccessEnabled && listItem.ParentList.RequestAccessEnabled)
			{
				flag2 = true;
			}
			else
			{
				sharingCapabilityDisabledReason2 = SharingCapabilityDisabledReason.Disabled;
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
				ULS.SendTraceTag(25216282U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : current user can share using MCS is {0}", new object[] { currentUserCanShareUsingMCS });
				SPMembersCanShareUtility.ExecuteCodeWithAdditionalPermissionsIfNeeded(currentUserCanShareUsingMCS, delegate
				{
					bool flag3 = false;
					ISPShareableByLinkObject ispshareableByLinkObject = SPShareByLinkHelper.GetISPShareableByLinkObject(listItem);
					if (ispshareableByLinkObject == null)
					{
						ULS.SendTraceTag(25216283U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : object is not shareable by link");
						allLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
						anonLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
						anonEditLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
						orgLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
						peopleSharingLinksDisabledReason = SharingCapabilityDisabledReason.NotShareableByLink;
						return;
					}
					SPWeb web = ispshareableByLinkObject.Web;
					SPSite site = web.Site;
					SPSiteSubscription siteSubscription = site.SiteSubscription;
					SPList splist = ((ispshareableByLinkObject.Item != null) ? ispshareableByLinkObject.Item.ParentList : null);
					SPDocumentLibrary spdocumentLibrary = splist as SPDocumentLibrary;
					currentUserIsExternal = ispshareableByLinkObject.Web.CurrentUser != null && ispshareableByLinkObject.Web.CurrentUser.IsShareByEmailGuestUser;
					if (SPGuestSharingHandler.IsCurrentUserAnonymousGuest())
					{
						ULS.SendTraceTag(25216284U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : The current user is anonymous and cannot share by link");
						allLinksDisabledReason = SharingCapabilityDisabledReason.AccessDeniedToAnonGuest;
					}
					else if (SPGlobal.IsSPO && SPPreventExternalUsersFromResharingUtility.IsPreventExternalUsersFromResharingFlightOn() && !SPPreventExternalUsersFromResharingUtility.CanExternalUserReshare(web.CurrentUser, listItem, siteSubscription))
					{
						ULS.SendTraceTag(25216285U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : External Users without Manage Permissions are not allowed to reshare");
						allLinksDisabledReason = SharingCapabilityDisabledReason.AccessDeniedNotEnoughPermissions;
					}
					else if (splist.IsPrivate)
					{
						ULS.SendTraceTag(25216286U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : Sharing links can't be generated for items in private list");
						allLinksDisabledReason = SharingCapabilityDisabledReason.ParentListIsPrivate;
					}
					else if (spdocumentLibrary != null && spdocumentLibrary.IsCatalog)
					{
						ULS.SendTraceTag(25216287U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : Sharing links can't be generated for items in catalog document libraries");
						allLinksDisabledReason = SharingCapabilityDisabledReason.ParentListIsCatalogDocLib;
					}
					else if (splist.IrmEnabled)
					{
						ULS.SendTraceTag(25216288U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : Sharing links can't be generated for items in IrmEnabled list");
						allLinksDisabledReason = SharingCapabilityDisabledReason.IRMIsEnabled;
					}
					else if (ispshareableByLinkObject.IsContainer && !SPWOPIHost.IsWOPIEnabled(string.Empty, ispshareableByLinkObject.ProgID, SPWOPIAction.Default, true) && splist.BaseType != SPBaseType.DocumentLibrary)
					{
						ULS.SendTraceTag(25216289U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : The specified container object is not supported by WOPI and so cannot be shared by link");
						allLinksDisabledReason = SharingCapabilityDisabledReason.NotSupportedByWOPI;
					}
					if (allLinksDisabledReason != SharingCapabilityDisabledReason.None)
					{
						flag3 = true;
					}
					if (!site.WebApplication.UseClaimsAuthentication)
					{
						ULS.SendTraceTag(25216290U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.GetSharingAbilites : The web app is a non-claims web app - which is not supported");
						anonLinksDisabledReason = SharingCapabilityDisabledReason.NonClaimsWebapp;
						anonEditLinksDisabledReason = SharingCapabilityDisabledReason.NonClaimsWebapp;
					}
					else
					{
						SharingSettingValidationResult sharingSettingValidationResult2 = null;
						anonLinksAvailable = !flag3 && ispshareableByLinkObject.Item != null && SPSharingSettingsManager.IsShareByLinkAllowed(ispshareableByLinkObject.Item, false, out sharingSettingValidationResult2);
						if (!anonLinksAvailable)
						{
							anonLinksDisabledReason = (flag3 ? allLinksDisabledReason : SPSharingSettingsManager.GetSharingCapabilityDisabledReason(sharingSettingValidationResult2));
						}
						SharingSettingValidationResult sharingSettingValidationResult3 = null;
						anonEditLinksAvailable = !flag3 && ispshareableByLinkObject.Item != null && SPSharingSettingsManager.IsShareByLinkAllowed(ispshareableByLinkObject.Item, true, out sharingSettingValidationResult3);
						if (!anonEditLinksAvailable)
						{
							anonEditLinksDisabledReason = (flag3 ? allLinksDisabledReason : SPSharingSettingsManager.GetSharingCapabilityDisabledReason(sharingSettingValidationResult3));
						}
					}
					orgLinksAvailable = !flag3 && ispshareableByLinkObject.Web.EnableCompanyWideSharingLinks;
					if (!orgLinksAvailable)
					{
						orgLinksDisabledReason = (flag3 ? allLinksDisabledReason : SharingCapabilityDisabledReason.Disabled);
					}
					peopleSharingLinksLinksAvailable = !flag3 && currentUserCanShareInternally && SPSharingUtility.IsEmailAuthenticationGuestUsersEnabled();
					if (!peopleSharingLinksLinksAvailable)
					{
						peopleSharingLinksDisabledReason = ((!currentUserCanShareInternally) ? allSharingDisabledReason : (flag3 ? allLinksDisabledReason : SharingCapabilityDisabledReason.Disabled));
					}
					forceCheckoutForEdit = splist.ForceCheckout;
					currentUserCanGetExistingAnonLinks = currentUserHasViewPermissionsWithoutMCS;
					currentUserCanGetExistingAnonEditLinks = currentUserHasEditPermissionsWithoutMCS;
					currentUserCanManageAnonLinks = currentUserHasManagePermissionsWithoutMCS || currentUserCanShareUsingMCS;
					currentUserCanGetExistingLinks = currentUserHasManagePermissionsWithoutMCS || (currentUserHasViewPermissionsWithoutMCS && currentUserCanShareUsingMCS);
					currentUserCanGetExistingEditLinks = currentUserHasManagePermissionsWithoutMCS || (currentUserHasEditPermissionsWithoutMCS && currentUserCanShareUsingMCS);
					currentUserCanManageLinks = currentUserHasManagePermissionsWithoutMCS || currentUserCanShareUsingMCS;
					anonymousLinksExpireInDays = ((siteSubscription != null && siteSubscription.SharingSettings != null) ? siteSubscription.SharingSettings.AnonymousLinkExpirationInDays : SPCollaborationTypesHelper.GetRequireAnonymousLinksExpireInDays(siteSubscription));
					passwordsSupportedForCSL = SPShareByLinkHelper.CSLSupportsPasswordsFlightEnabled();
				});
			}
			return new SharingAbilities
			{
				DirectSharingAbilities = new DirectSharingAbilities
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
						Enabled = flag2,
						DisabledReason = sharingCapabilityDisabledReason2
					}
				},
				AnonymousLinkAbilities = new SharingLinkAbilities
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
				},
				OrganizationLinkAbilities = new SharingLinkAbilities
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
						DisabledReason = (passwordsSupportedForCSL ? SharingCapabilityDisabledReason.None : SharingCapabilityDisabledReason.Unavailable)
					}
				},
				PeopleSharingLinkAbilities = new SharingLinkAbilities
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
				}
			};
		}

		// Token: 0x060139DF RID: 80351 RVA: 0x0079AE5C File Offset: 0x0079905C
		public static SPCollaborationTypes GetSiteEffectiveCollaborationType(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			SPCollaborationTypes spcollaborationTypes;
			if (site.RootWebTemplateId == SPWebTemplate.WebTemplate.MySiteHostWebTemplateID)
			{
				spcollaborationTypes = SPCollaborationTypesHelper.GetMaxCollaborationTypeForPrefix(site.SiteSubscription, "personal", TenantSettingsReadMode.RequestCache);
				ULS.SendTraceTag(23367767U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got the site defined collaboration type: '{0}' for mySiteHost '{1}'.", new object[] { spcollaborationTypes, site.ID });
			}
			else
			{
				spcollaborationTypes = SPCollaborationTypesHelper.GetSiteCollaborationType(site);
				ULS.SendTraceTag(23367768U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got the site defined collaboration type: '{0}' for site '{1}'.", new object[] { spcollaborationTypes, site.Url });
			}
			SPCollaborationTypes spcollaborationTypes2 = SPCollaborationTypes.None;
			if (site.SiteSubscription != null)
			{
				spcollaborationTypes2 = site.SiteSubscription.SharingSettings.CollaborationType;
			}
			else
			{
				ULS.SendTraceTag(23367769U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "GetSiteEffectiveCollaborationType: Site subscription is null for site {0}.", new object[] { site.Url });
			}
			ULS.SendTraceTag(23367770U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got the tenant collaboration type: '{0}' for site '{1}'.", new object[] { spcollaborationTypes2, site.Url });
			if (site.RootWebTemplateId == SPWebTemplate.WebTemplate.MySitePersonalWebTemplate)
			{
				SPCollaborationTypes maxCollaborationTypeForPrefix = SPCollaborationTypesHelper.GetMaxCollaborationTypeForPrefix(site.SiteSubscription, "personal", TenantSettingsReadMode.RequestCache);
				ULS.SendTraceTag(23367771U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got the my site host defined collaboration type: '{0}' for my site '{1}'.", new object[] { maxCollaborationTypeForPrefix, site.ID });
				spcollaborationTypes2 = SPSharingSettingsManager.GetEffectiveCollaborationType(maxCollaborationTypeForPrefix, spcollaborationTypes2);
				ULS.SendTraceTag(23367772U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetSiteEffectiveCollaborationType: Got my site host effective collaboration type: '{0}' for my site '{1}'.", new object[] { spcollaborationTypes2, site.ID });
			}
			SPCollaborationTypes effectiveCollaborationType = SPSharingSettingsManager.GetEffectiveCollaborationType(spcollaborationTypes, spcollaborationTypes2);
			ULS.SendTraceTag(23367773U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "TryGetSharingCapability: Got site effective collaboration type: '{0}' for site '{1}'.", new object[] { effectiveCollaborationType, site.ID });
			return effectiveCollaborationType;
		}

		// Token: 0x060139E0 RID: 80352 RVA: 0x0079B064 File Offset: 0x00799264
		public static SPCollaborationTypes GetEffectiveCollaborationType(SPCollaborationTypes siteCollaborationType, SPCollaborationTypes tenantCollaborationType)
		{
			if (siteCollaborationType == SPCollaborationTypes.None)
			{
				ULS.SendTraceTag(36775815U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetEffectiveCollaborationType: since site CollaborationType is SPCollaborationTypes.None, use tenant CollaborationType: {1}.", new object[] { tenantCollaborationType });
				return tenantCollaborationType;
			}
			SPCollaborationTypes spcollaborationTypes = siteCollaborationType;
			ULS.SendTraceTag(23367774U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetEffectiveCollaborationType: site CollaborationType: {0}, tenant CollaborationType: {1}.", new object[] { siteCollaborationType, tenantCollaborationType });
			switch (tenantCollaborationType)
			{
			case SPCollaborationTypes.Intranet:
				spcollaborationTypes = tenantCollaborationType;
				break;
			case SPCollaborationTypes.Extranet:
				if (siteCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink)
				{
					spcollaborationTypes = tenantCollaborationType;
				}
				break;
			default:
				if (tenantCollaborationType != SPCollaborationTypes.ExtranetWithShareByLink)
				{
					if (tenantCollaborationType != SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly)
					{
						ULS.SendTraceTag(23367775U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Unexpected, "GetEffectiveCollaborationType: invalid tenant CollaborationType: {0}.", new object[] { tenantCollaborationType });
					}
					else if (siteCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink || siteCollaborationType == SPCollaborationTypes.Extranet)
					{
						spcollaborationTypes = tenantCollaborationType;
					}
				}
				break;
			}
			ULS.SendTraceTag(23367776U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "GetEffectiveCollaborationType: site effective CollaborationType: {0}.", new object[] { spcollaborationTypes });
			return spcollaborationTypes;
		}

		// Token: 0x060139E1 RID: 80353 RVA: 0x0079B15C File Offset: 0x0079935C
		private static bool CheckCommonExternalSharingSettings(SPSharedObjectInfo sharedObjectInfo, out SharingSettingValidationResult result)
		{
			result = new SharingSettingValidationResult();
			if (!SPSharingSettingsManager.IsValidSharedObject(sharedObjectInfo))
			{
				ULS.SendTraceTag(20480654U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsValidSharedObject: securable object is not valid.");
				return false;
			}
			if (SPSharingSettingsManager.ShouldValidateWhoCanShareSetting(sharedObjectInfo.Site.SiteSubscription) && !SPSharingSettingsManager.CheckWhoCanShareSetting(sharedObjectInfo.Site.SiteSubscription))
			{
				SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.TenantWhoCanShare);
				return false;
			}
			if (sharedObjectInfo.ObjectType == SPSharedObjectType.Item && !SPSharingSettingsManager.IsExternalSharingAllowedByDLP(sharedObjectInfo.SecurableObject as SPListItem))
			{
				SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.ItemDLP);
				return false;
			}
			return true;
		}

		// Token: 0x060139E2 RID: 80354 RVA: 0x0079B1E4 File Offset: 0x007993E4
		private static bool CheckCommonShareByEmailSettings(SPSharedObjectInfo sharedObjectInfo, out SharingSettingValidationResult result)
		{
			result = new SharingSettingValidationResult();
			if (!SPSharingSettingsManager.IsValidSharedObject(sharedObjectInfo))
			{
				ULS.SendTraceTag(22848385U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckCommonShareByEmailSettings: securable object is not valid.");
				throw new ArgumentException("Invalid shared object", "sharedObjectInfo");
			}
			if (!SPSharingSettingsManager.CheckShareyByEmailGroupSettings(sharedObjectInfo.Site.SiteSubscription))
			{
				SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.TenantExternalSharingGroupPolicy);
				return false;
			}
			if (sharedObjectInfo.ObjectType == SPSharedObjectType.Item && !SPSharingSettingsManager.IsExternalSharingAllowedByDLP(sharedObjectInfo.SecurableObject as SPListItem))
			{
				SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.ItemDLP);
				return false;
			}
			return true;
		}

		// Token: 0x060139E3 RID: 80355 RVA: 0x0079B268 File Offset: 0x00799468
		private static bool CheckCommonShareByLinkSettings(SPSharedObjectInfo sharedObjectInfo, out SharingSettingValidationResult result)
		{
			result = new SharingSettingValidationResult();
			if (!SPSharingSettingsManager.IsValidSharedObject(sharedObjectInfo))
			{
				ULS.SendTraceTag(22848386U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.CheckCommonShareByLinkSettings: securable object is not valid.");
				throw new ArgumentException("Invalid shared object", "sharedObjectInfo");
			}
			if (!SPSharingSettingsManager.CheckShareyByLinkGroupSettings(sharedObjectInfo.Site.SiteSubscription))
			{
				SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.TenantWhoCanShare);
				return false;
			}
			if (sharedObjectInfo.ObjectType == SPSharedObjectType.Item && !SPSharingSettingsManager.IsExternalSharingAllowedByDLP(sharedObjectInfo.SecurableObject as SPListItem))
			{
				SPSharingSettingsManager.SetFailureResult(result, SharingSettingType.ItemDLP);
				return false;
			}
			return true;
		}

		// Token: 0x060139E4 RID: 80356 RVA: 0x0079B2EC File Offset: 0x007994EC
		private static bool CheckAnonymousLinkTypeSetting(SPSiteSubscription siteSubscription, SPListItem item)
		{
			return siteSubscription == null || item == null || (item.FileSystemObjectType != SPFileSystemObjectType.File && item.FileSystemObjectType != SPFileSystemObjectType.Folder) || SPSharingSettingsManager.CheckAnonymousLinkTypeSetting(siteSubscription, SPShareByLinkHelper.IsFolder(item));
		}

		// Token: 0x060139E5 RID: 80357 RVA: 0x0079B314 File Offset: 0x00799514
		private static bool CheckAnonymousLinkTypeSetting(SPSiteSubscription siteSubscription, bool isFolderSharing)
		{
			if (SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAAnonymousLinkPermissionsSetting) && siteSubscription != null)
			{
				if (isFolderSharing)
				{
					if (siteSubscription.SharingSettings.FolderAnonymousLinkPermission != SharingLinkKind.AnonymousEdit)
					{
						ULS.SendTraceTag(20480655U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.CheckAnonymousLinkTypeSetting: Anonymous edit link not allowed on folder for tenant:{0}.", new object[] { siteSubscription.Id.Id.ToString() });
						return false;
					}
				}
				else if (siteSubscription.SharingSettings.FileAnonymousLinkPermission != SharingLinkKind.AnonymousEdit)
				{
					ULS.SendTraceTag(20480656U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.CheckAnonymousLinkTypeSetting: Anonymous edit link not allowed on file for tenant:{0}.", new object[] { siteSubscription.Id.Id.ToString() });
					return false;
				}
			}
			return true;
		}

		// Token: 0x060139E6 RID: 80358 RVA: 0x0079B3E0 File Offset: 0x007995E0
		private static bool IsAnonymousEditSharingLinkAllowedByTenant(ISPShareableByLinkObject shareableObject)
		{
			SPContext spcontext = SPContext.Current;
			if (spcontext != null && VariantConfiguration.IsExpFeatureToggleEnabled(spcontext, ExpFeatureId.TAAnonymousLinkPermissionsSetting))
			{
				if (shareableObject == null || shareableObject.Item == null || shareableObject.Web == null || shareableObject.Web.Site == null)
				{
					ULS.SendTraceTag(20480657U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.IsAnonymousEditSharingLinkAllowedByTenant : shareableObject or site is null");
					return true;
				}
				if (shareableObject.Item.FileSystemObjectType == SPFileSystemObjectType.File || shareableObject.Item.FileSystemObjectType == SPFileSystemObjectType.Folder)
				{
					SPSiteSubscription siteSubscription = shareableObject.Web.Site.SiteSubscription;
					if (SPShareByLinkHelper.IsFolder(shareableObject.Item))
					{
						SharingLinkKind sharingLinkKind = ((siteSubscription != null) ? siteSubscription.SharingSettings.FolderAnonymousLinkPermission : SPCollaborationTypesHelper.GetTenantFolderAnonymousLinkPermission(shareableObject.Web.Site.SiteSubscription));
						if (SharingLinkKind.AnonymousEdit != sharingLinkKind)
						{
							ULS.SendTraceTag(22848387U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsAnonymousEditSharingLinkAllowedByTenant : Anonymous edit sharing link on item:{0} is not allowed by tenant link permission settings.", new object[] { shareableObject.Item.Url });
							return false;
						}
					}
					else
					{
						SharingLinkKind sharingLinkKind2 = ((siteSubscription != null) ? siteSubscription.SharingSettings.FileAnonymousLinkPermission : SPCollaborationTypesHelper.GetTenantFileAnonymousLinkPermission(shareableObject.Web.Site.SiteSubscription));
						if (SharingLinkKind.AnonymousEdit != sharingLinkKind2)
						{
							ULS.SendTraceTag(22848388U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.IsAnonymousEditSharingLinkAllowedByTenant : Anonymous edit sharing link on item:{0} is not allowed by tenant link permission settings.", new object[] { shareableObject.Item.Url });
							return false;
						}
					}
				}
			}
			return true;
		}

		// Token: 0x060139E7 RID: 80359 RVA: 0x0079B538 File Offset: 0x00799738
		private static void SetFailureResult(SharingSettingValidationResult result, SharingSettingType settingType)
		{
			if (result == null || settingType == SharingSettingType.None)
			{
				return;
			}
			result.Succeed = false;
			result.FailureSetting = settingType;
			result.FailureMessage = SPSharingSettingsManager.GetFailureSettingMessage(settingType);
			ULS.SendTraceTag(20480658U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.Medium, "SPSharingSettingsManager.SetFailureResult: Sharing Setting: {0} validation failed.", new object[] { settingType.ToString() });
		}

		// Token: 0x060139E8 RID: 80360 RVA: 0x0079B594 File Offset: 0x00799794
		private static string GetFailureSettingMessage(SharingSettingType settingType)
		{
			string text = string.Empty;
			switch (settingType)
			{
			case SharingSettingType.None:
				break;
			default:
				text = SPResource.GetString("ExternalSharingDefaultFailureMessage", new object[0]);
				break;
			}
			return text;
		}

		// Token: 0x060139E9 RID: 80361 RVA: 0x0079B5DD File Offset: 0x007997DD
		private static bool IsValidSharedObject(SPSharedObjectInfo sharedObjectInfo)
		{
			return sharedObjectInfo != null && sharedObjectInfo.SecurableObject != null && (sharedObjectInfo.ObjectType == SPSharedObjectType.Item || sharedObjectInfo.ObjectType == SPSharedObjectType.List || sharedObjectInfo.ObjectType == SPSharedObjectType.Web);
		}

		// Token: 0x060139EA RID: 80362 RVA: 0x0079B60C File Offset: 0x0079980C
		internal static bool IsShareByEmailToExistingGuestEnabledOnSite(SPSite site)
		{
			if (site == null)
			{
				throw new ArgumentNullException("site");
			}
			SPCollaborationTypes siteEffectiveCollaborationType = SPSharingSettingsManager.GetSiteEffectiveCollaborationType(site);
			return SPCollaborationTypesHelper.GuestSharingUIEnabledOnFarm() && SPCollaborationTypesHelper.GuestSharingEnabledOnFarm() && (siteEffectiveCollaborationType == SPCollaborationTypes.ExtranetWithExistingShareByEmailUserOnly || siteEffectiveCollaborationType == SPCollaborationTypes.Extranet || siteEffectiveCollaborationType == SPCollaborationTypes.ExtranetWithShareByLink);
		}

		// Token: 0x060139EB RID: 80363 RVA: 0x0079B650 File Offset: 0x00799850
		private static bool ShouldValidateWhoCanShareSetting(SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				ULS.SendTraceTag(22878048U, ULSCat.msoulscat_WSS_DocumentSharing, ULSTraceLevel.High, "SPSharingSettingsManager.ShouldValidateWhoCanShareSetting: siteSubscription is null, no need to validate who can share settings.");
				return false;
			}
			return SPContext.IsCurrentContextInitialized && VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.TAWhoCanShareSetting) && siteSubscription.SharingSettings.CollaborationType == SPCollaborationTypes.ExtranetWithShareByLink;
		}

		// Token: 0x060139EC RID: 80364 RVA: 0x0079B6A4 File Offset: 0x007998A4
		private static SharingCapabilityDisabledReason GetSharingCapabilityDisabledReason(SharingSettingValidationResult result)
		{
			SharingCapabilityDisabledReason sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.None;
			switch (result.FailureSetting)
			{
			case SharingSettingType.None:
				sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.None;
				break;
			case SharingSettingType.CollaborationType:
				sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.Disabled;
				break;
			case SharingSettingType.TenantWhoCanShare:
				sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.BlockedByWhoCanShareSettings;
				break;
			case SharingSettingType.ItemDLP:
				sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.DocumentIsProtectedByDLP;
				break;
			case SharingSettingType.TenantFolderAnonymousLinkPermission:
			case SharingSettingType.TenantFileAnonymousLinkPermission:
				sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.AnonymousEditLinkNotAllowedByTenant;
				break;
			case SharingSettingType.TenantExternalSharingGroupPolicy:
				sharingCapabilityDisabledReason = SharingCapabilityDisabledReason.BlockedByExternalShareSettings;
				break;
			}
			return sharingCapabilityDisabledReason;
		}
	}
}
