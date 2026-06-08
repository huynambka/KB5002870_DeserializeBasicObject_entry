using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint
{
	// Token: 0x02001755 RID: 5973
	public static class SPTenantAdmin
	{
		// Token: 0x0600F77B RID: 63355 RVA: 0x00609554 File Offset: 0x00607754
		internal static void IsTenantAdminSite(string rootWebUrl, out bool result)
		{
			result = false;
			using (SPSite spsite = new SPSite(rootWebUrl))
			{
				if (spsite != null)
				{
					result = SPAdministrationSiteType.TenantAdministration == spsite.AdministrationSiteType;
				}
			}
		}

		// Token: 0x0600F77C RID: 63356 RVA: 0x00609598 File Offset: 0x00607798
		public static bool IsCurrentUserTenantAdministrator()
		{
			if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
			{
				ULS.SendTraceTag(5894496U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: SPContext.Current and SPContext.Current.SiteSubscription are both not null.");
				return SPTenantAdmin.IsCurrentUserTenantAdministrator(SPContext.Current.SiteSubscription);
			}
			ULS.SendTraceTag(17385216U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: One or both of SPContext.Current and SPContext.Current.SiteSubscription is/are null. Returning false");
			return false;
		}

		// Token: 0x0600F77D RID: 63357 RVA: 0x006095F8 File Offset: 0x006077F8
		public static bool IsCurrentUserTenantAdministrator(SPSiteSubscription siteSubscription)
		{
			ULS.SendTraceTag(5894495U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPTenantAdmin.IsCurrentUserTenantAdministrator: Entered this method.");
			if (siteSubscription != null)
			{
				using (new SPSecurity.SuppressAccessDeniedRedirectInScope())
				{
					ULS.SendTraceTag(5894497U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPTenantAdmin.IsCurrentUserTenantAdministrator: Inside using SPSecurity.SuppressAccessDeniedRedirectInScope().");
					try
					{
						Guid guid;
						if (SPTenantAdmin.TryGetTenantAdministrationSiteGuid(siteSubscription, out guid))
						{
							ULS.SendTraceTag(5894498U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: TryGetTenantAdministrationSiteGuid was success. tenantAdministrationSiteId={0}", new object[] { guid });
							using (SPSite spsite = new SPSite(guid))
							{
								ULS.SendTraceTag(5894528U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: SiteSubscription.Id={0}, tenantAdministrationSite.SiteSubscription.Id={1}, tenantAdministrationSite.AdministrationSiteType={2}, SPAdministrationSiteType.TenantAdministration={3}", new object[]
								{
									siteSubscription.Id,
									spsite.SiteSubscription.Id,
									spsite.AdministrationSiteType.ToString(),
									SPAdministrationSiteType.TenantAdministration.ToString()
								});
								if (siteSubscription.Id == spsite.SiteSubscription.Id && spsite.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration)
								{
									ULS.SendTraceTag(6121028U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: tenantAdministrationSite.RootWeb.EffectiveBasePermissions={0}", new object[] { spsite.RootWeb.EffectiveBasePermissions });
									if (spsite.RootWeb.DoesUserHavePermissions(SPBasePermissions.EditListItems))
									{
										ULS.SendTraceTag(5894530U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: tenantAdministrationSite.RootWeb.DoesUserHavePermissions(SPBasePermissions.EditListItems) is true.");
										return true;
									}
									ULS.SendTraceTag(5894531U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: tenantAdministrationSite.RootWeb.DoesUserHavePermissions(SPBasePermissions.EditListItems) is false.");
								}
								else
								{
									ULS.SendTraceTag(5894532U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: SPContext.Current.SiteSubscription.Id == tenantAdministrationSite.SiteSubscription.Id && tenantAdministrationSite.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration is false.");
								}
								goto IL_01B0;
							}
							goto IL_0191;
							IL_01B0:
							goto IL_01E1;
						}
						IL_0191:
						ULS.SendTraceTag(5894533U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: TryGetTenantAdministrationSiteGuid was not success.");
						return SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup(siteSubscription);
					}
					catch (UnauthorizedAccessException ex)
					{
						ULS.SendTraceTag(2450442U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: UnauthorizedAccessException in IsCurrentUserTenantAdministrator(). Exception={0}", new object[] { ex.ToString() });
						return false;
					}
					IL_01E1:
					goto IL_0205;
				}
			}
			ULS.SendTraceTag(5894534U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: SiteSubscription is null");
			IL_0205:
			ULS.SendTraceTag(5894535U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserTenantAdministrator: Returning false.");
			return false;
		}

		// Token: 0x0600F77E RID: 63358 RVA: 0x00609870 File Offset: 0x00607A70
		internal static bool IsCurrentUserMemberOfTenantAdminsGroup()
		{
			if (!SPContext.IsCurrentContextInitialized)
			{
				ULS.SendTraceTag(7389775U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup: Current SPContext is not initialized");
				return false;
			}
			if (SPContext.Current != null && SPContext.Current.SiteSubscription != null)
			{
				ULS.SendTraceTag(17385217U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup: SPContext.Current and SPContext.Current.SiteSubscription are both not null.");
				return SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup(SPContext.Current.SiteSubscription);
			}
			ULS.SendTraceTag(17385218U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Medium, "SPTenantAdmin.IsCurrentUserMemberOfTenantAdminsGroup: One or both of SPContext.Current and SPContext.Current.SiteSubscription is/are null. Returning false");
			return false;
		}

		// Token: 0x0600F77F RID: 63359 RVA: 0x006098EC File Offset: 0x00607AEC
		internal static bool IsCurrentUserMemberOfTenantAdminsGroup(SPSiteSubscription siteSubscription)
		{
			return false;
		}

		// Token: 0x0600F780 RID: 63360 RVA: 0x006098F0 File Offset: 0x00607AF0
		public static bool TryGetTenantAdministrationSiteGuid(SPSiteSubscription siteSubscription, out Guid tenantAdministrationSiteId)
		{
			if (siteSubscription == null)
			{
				tenantAdministrationSiteId = Guid.Empty;
				return false;
			}
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			if (!settings.TryGetAdminProperty("TenantAdministrationSiteId", out tenantAdministrationSiteId))
			{
				tenantAdministrationSiteId = Guid.Empty;
				return false;
			}
			return true;
		}

		// Token: 0x0600F781 RID: 63361 RVA: 0x00609930 File Offset: 0x00607B30
		internal static void SetTenantAdministrationSiteId(SPSiteSubscription siteSubscription, Guid tenantAdministrationSiteId)
		{
			if (siteSubscription == null)
			{
				throw new ArgumentNullException("siteSubscription");
			}
			if (tenantAdministrationSiteId == Guid.Empty)
			{
				throw new ArgumentOutOfRangeException("tenantAdministrationSiteId");
			}
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			if (local != null)
			{
				ULS.SendTraceTag(2396706U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.High, "SPTenantAdmin:SetTenantAdministrationSiteId - Setting tenant administration site Id to {0} on subscription {1}.", new object[]
				{
					tenantAdministrationSiteId.ToString(),
					siteSubscription.Id.Id.ToString()
				});
				SPSiteSubscriptionPropertyCollection adminProperties = local.GetAdminProperties(siteSubscription);
				adminProperties.SetValue("TenantAdministrationSiteId", tenantAdministrationSiteId);
				adminProperties.Update();
			}
		}

		// Token: 0x0600F782 RID: 63362 RVA: 0x006099D0 File Offset: 0x00607BD0
		internal static void RemoveTenantAdministrationSiteId(SPSiteSubscription siteSubscription)
		{
			if (siteSubscription == null)
			{
				return;
			}
			SPSiteSubscriptionSettingsManager local = SPSiteSubscriptionSettingsManager.Local;
			if (local != null)
			{
				ULS.SendTraceTag(2396707U, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Verbose, "SPTenantAdmin:RemoveTenantAdministrationSiteId - Removing tenant administration site Id from subscription {0}.", new object[] { siteSubscription.Id.Id.ToString() });
				SPSiteSubscriptionPropertyCollection adminProperties = local.GetAdminProperties(siteSubscription);
				adminProperties.Remove("TenantAdministrationSiteId");
				adminProperties.Update();
			}
		}

		// Token: 0x0600F783 RID: 63363 RVA: 0x00609A40 File Offset: 0x00607C40
		public static bool CheckTenantLicenses(SPSiteSubscription siteSubscription, bool useCache, params string[] licenses)
		{
			SPTenantAdmin.VerifyTenantLicenses(licenses);
			string text = "";
			SPSiteSubscriptionSettings spsiteSubscriptionSettings;
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.AuthZenUseSssCache))
			{
				if (useCache)
				{
					spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, true);
				}
				else
				{
					spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription, false);
				}
			}
			else
			{
				spsiteSubscriptionSettings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			}
			spsiteSubscriptionSettings.TryGetAdminProperty("TenantLicenses", out text);
			bool flag = true;
			if (string.IsNullOrEmpty(text))
			{
				flag = false;
			}
			else
			{
				HashSet<string> hashSet = new HashSet<string>(text.Split(new char[] { ',' }), StringComparer.OrdinalIgnoreCase);
				foreach (string text2 in licenses)
				{
					if (!hashSet.Contains(text2))
					{
						flag = false;
						break;
					}
				}
			}
			return flag;
		}

		// Token: 0x0600F784 RID: 63364 RVA: 0x00609AEC File Offset: 0x00607CEC
		public static bool CheckTenantLicenses(SPSiteSubscription siteSubscription, params string[] licenses)
		{
			return SPTenantAdmin.CheckTenantLicenses(siteSubscription, false, licenses);
		}

		// Token: 0x0600F785 RID: 63365 RVA: 0x00609AF8 File Offset: 0x00607CF8
		private static void VerifyTenantLicenses(string[] licenses)
		{
			if (licenses == null || licenses.Length == 0)
			{
				throw new ArgumentException(SPResource.GetString("SPTenantLicenseInvalidParamNoLicense", new object[0]));
			}
			foreach (string text in licenses)
			{
				if (text.IndexOf(',') > -1 || string.IsNullOrEmpty(text))
				{
					throw new ArgumentException(SPResource.GetString("SPTenantLicenseInvalidLicenseName", new object[] { ',' }));
				}
			}
		}

		// Token: 0x0600F786 RID: 63366 RVA: 0x00609B6C File Offset: 0x00607D6C
		private static void ValidateIsTenantAdmin()
		{
			if (SPContext.Current != null && SPContext.Current.Site != null && SPContext.Current.Site.AdministrationSiteType == SPAdministrationSiteType.TenantAdministration)
			{
				return;
			}
			throw new UnauthorizedAccessException();
		}

		// Token: 0x0600F787 RID: 63367 RVA: 0x00609B9C File Offset: 0x00607D9C
		private static void SetCompatibilityRange(SPSiteSubscription siteSubscription, bool setAdminProperty, SPCompatibilityRange compatibilityRange)
		{
			SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
			SPSiteSubscriptionPropertyCollection spsiteSubscriptionPropertyCollection = (setAdminProperty ? localOrThrow.GetAdminProperties(siteSubscription) : localOrThrow.GetProperties(siteSubscription));
			if (compatibilityRange != null)
			{
				if (SPUtility.Block14ModeSite() && !SPCompatibilityRange.NewVersion.Equals(compatibilityRange))
				{
					throw new ArgumentOutOfRangeException("compatibilityRange");
				}
				spsiteSubscriptionPropertyCollection.SetValue("CompatRangeKey", compatibilityRange.Serialize());
			}
			else
			{
				spsiteSubscriptionPropertyCollection.Remove("CompatRangeKey");
			}
			spsiteSubscriptionPropertyCollection.Update();
		}

		// Token: 0x0600F788 RID: 63368 RVA: 0x00609C0C File Offset: 0x00607E0C
		internal static SPCompatibilityRange GetCompatibilityRange(SPSiteSubscriptionSettings settings, bool getAdminProperty)
		{
			string text = null;
			bool flag = (getAdminProperty ? settings.TryGetAdminProperty("CompatRangeKey", out text) : settings.TryGetProperty("CompatRangeKey", out text));
			SPCompatibilityRange spcompatibilityRange = null;
			if (flag)
			{
				spcompatibilityRange = new SPCompatibilityRange(text);
			}
			return spcompatibilityRange;
		}

		// Token: 0x0600F789 RID: 63369 RVA: 0x00609C48 File Offset: 0x00607E48
		public static SPCompatibilityRange GetEffectiveCompatibilityRange(SPWebApplication webapp, SPSiteSubscription siteSubscription)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			SPCompatibilityRange compatibilityRange = SPTenantAdmin.GetCompatibilityRange(settings, false);
			SPCompatibilityRange spcompatibilityRange = SPTenantAdmin.GetCompatibilityRange(settings, true);
			if (spcompatibilityRange == null)
			{
				spcompatibilityRange = webapp.CompatibilityRange;
			}
			if (compatibilityRange != null)
			{
				return spcompatibilityRange.ImposeOnRange(compatibilityRange);
			}
			return spcompatibilityRange;
		}

		// Token: 0x0600F78A RID: 63370 RVA: 0x00609C84 File Offset: 0x00607E84
		public static SPCompatibilityRange GetAdminCompatibilityRange(SPWebApplication webapp, SPSiteSubscription siteSubscription)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			SPCompatibilityRange spcompatibilityRange = SPTenantAdmin.GetCompatibilityRange(settings, true);
			if (spcompatibilityRange == null)
			{
				spcompatibilityRange = webapp.CompatibilityRange;
			}
			return spcompatibilityRange;
		}

		// Token: 0x0600F78B RID: 63371 RVA: 0x00609CAC File Offset: 0x00607EAC
		public static SPCompatibilityRange GetPreferredCompatibilityRange(SPWebApplication webapp, SPSiteSubscription siteSubscription)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			return SPTenantAdmin.GetCompatibilityRange(settings, false);
		}

		// Token: 0x0600F78C RID: 63372 RVA: 0x00609CC9 File Offset: 0x00607EC9
		public static void SetAdminCompatibilityRange(SPSiteSubscription siteSubscription, SPCompatibilityRange compatibilityRange)
		{
			SPTenantAdmin.SetCompatibilityRange(siteSubscription, true, compatibilityRange);
		}

		// Token: 0x0600F78D RID: 63373 RVA: 0x00609CD3 File Offset: 0x00607ED3
		public static void SetPreferredCompatibilityRange(SPWebApplication webapp, SPSiteSubscription siteSubscription, SPCompatibilityRange compatibilityRange)
		{
			if (!webapp.Farm.CurrentUserIsAdministrator())
			{
				throw new UnauthorizedAccessException();
			}
			SPTenantAdmin.SetCompatibilityRange(siteSubscription, false, compatibilityRange);
		}

		// Token: 0x0600F78E RID: 63374 RVA: 0x00609CF0 File Offset: 0x00607EF0
		public static void SetPreferredCompatibilityRange(SPSiteSubscription siteSubscription, SPCompatibilityRange compatibilityRange)
		{
			SPTenantAdmin.ValidateIsTenantAdmin();
			SPTenantAdmin.SetCompatibilityRange(siteSubscription, false, compatibilityRange);
		}

		// Token: 0x0600F78F RID: 63375 RVA: 0x00609D00 File Offset: 0x00607F00
		public static bool CheckTenantPreviewFeaturesEnabled(SPSiteSubscription siteSubscription)
		{
			bool flag;
			if (SPTenantAdmin.CheckAutoDisablePreviewFeatures(siteSubscription))
			{
				flag = false;
			}
			else
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
				if (!settings.TryGetProperty("TenantPreview", out flag))
				{
					flag = true;
				}
			}
			return flag;
		}

		// Token: 0x0600F790 RID: 63376 RVA: 0x00609D34 File Offset: 0x00607F34
		public static void SetTenantPreviewFeaturesEnabled(SPSiteSubscription siteSubscription, bool previewMode)
		{
			SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
			SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(siteSubscription);
			properties.SetValue("TenantPreview", previewMode);
			properties.Update();
		}

		// Token: 0x0600F791 RID: 63377 RVA: 0x00609D64 File Offset: 0x00607F64
		public static bool CheckLegacyWorkflowEnabled(SPSite site)
		{
			bool flag = true;
			if (DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.LegacyWorkflowDeprecated, null) && site.SiteSubscription != null)
			{
				SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(site.SiteSubscription);
				bool flag2 = settings.TryGetProperty("LegacyWorkflow", out flag);
				SPContentDatabase contentDatabase = site.ContentDatabase;
				if (!flag2)
				{
					if (contentDatabase.StoredProceduresSchemaVersion >= new Version("16.0.23.0"))
					{
						ULS.SendTraceTag(5261518U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Running legacy workflow deprecation for the first time. Checking DB for workflow associations.");
						SqlParameter sqlParameter;
						using (SPSqlCommand spsqlCommand = SPStoredProceduresContent.proc_GetTenantWorkflowCount(new Guid?(site.ID), out sqlParameter))
						{
							site.SqlSession.ExecuteNonQuery(spsqlCommand);
							int num = 1;
							if (!DBNull.Value.Equals(sqlParameter.Value))
							{
								num = (int)sqlParameter.Value;
							}
							ULS.SendTraceTag(5261519U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "{0} associations found for tenant with site {1}.", new object[]
							{
								num,
								site.Url.Replace('/', '|')
							});
							flag = num != 0;
							SPTenantAdmin.SetTenantLegacyWorkflow(site, flag);
							goto IL_011A;
						}
					}
					flag = true;
				}
			}
			IL_011A:
			ULS.SendTraceTag(5261520U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Legacy workflow is enabled in tenant = {0} on site {1}", new object[]
			{
				flag,
				site.Url.Replace('/', '|')
			});
			return flag;
		}

		// Token: 0x0600F792 RID: 63378 RVA: 0x00609EDC File Offset: 0x006080DC
		public static void SetTenantLegacyWorkflow(SPSite site, bool enabled)
		{
			SPSiteSubscription siteSubscription = site.SiteSubscription;
			if (siteSubscription != null)
			{
				SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
				SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(siteSubscription);
				properties.SetValue("LegacyWorkflow", enabled);
				properties.Update();
				ULS.SendTraceTag(5261521U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Legacy workflow enabled for tenant set to {0} from site {1}", new object[]
				{
					enabled,
					site.Url.Replace('/', '|')
				});
				return;
			}
			ULS.SendTraceTag(5261522U, ULSCat.msoulscat_WSS_Workflow, ULSTraceLevel.Medium, "Site subscription settings not found on site {0}.", new object[] { site.Url.Replace('/', '|') });
		}

		// Token: 0x0600F793 RID: 63379 RVA: 0x00609F80 File Offset: 0x00608180
		public static bool CheckTenantIsAccessOn(SPSiteSubscription siteSubscription)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			bool flag;
			if (SPTenantAdmin.CheckAutoDisablePreviewFeatures(siteSubscription))
			{
				flag = DarkDeploymentUtility.IsFeatureEnabled(ExpFeatureId.AccessForGov, null) && settings.TryGetProperty("TenantIsAccessOn", out flag) && flag;
			}
			else
			{
				flag = !settings.TryGetProperty("TenantIsAccessOn", out flag) || flag;
			}
			return flag;
		}

		// Token: 0x0600F794 RID: 63380 RVA: 0x00609FD8 File Offset: 0x006081D8
		public static void SetTenantIsAccessOn(SPSiteSubscription siteSubscription, bool isAccessOn)
		{
			SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
			SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(siteSubscription);
			properties.SetValue("TenantIsAccessOn", isAccessOn);
			properties.Update();
		}

		// Token: 0x0600F795 RID: 63381 RVA: 0x0060A008 File Offset: 0x00608208
		public static bool CheckCreateAccessAppEnabled(SPSiteSubscription siteSubscription)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			bool flag = settings.TryGetProperty("TenantAccessAllowNewApp", out flag) && flag;
			return flag;
		}

		// Token: 0x0600F796 RID: 63382 RVA: 0x0060A034 File Offset: 0x00608234
		public static void SetCreateAccessAppEnabled(SPSiteSubscription siteSubscription, bool allowNewAccessApp)
		{
			SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
			SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(siteSubscription);
			properties.SetValue("TenantAccessAllowNewApp", allowNewAccessApp);
			properties.Update();
		}

		// Token: 0x0600F797 RID: 63383 RVA: 0x0060A064 File Offset: 0x00608264
		public static bool CheckTenantIsAccessExtended(SPSiteSubscription siteSubscription)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			bool flag = settings.TryGetProperty("TenantIsAccessExtended", out flag) && flag;
			return flag;
		}

		// Token: 0x0600F798 RID: 63384 RVA: 0x0060A090 File Offset: 0x00608290
		public static void SetTenantIsAccessExtended(SPSiteSubscription siteSubscription, bool isAccessExtended)
		{
			SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
			SPSiteSubscriptionPropertyCollection properties = localOrThrow.GetProperties(siteSubscription);
			properties.SetValue("TenantIsAccessExtended", isAccessExtended);
			properties.Update();
		}

		// Token: 0x0600F799 RID: 63385 RVA: 0x0060A0C0 File Offset: 0x006082C0
		public static bool CheckAutoDisablePreviewFeatures(SPSiteSubscription siteSubscription)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			bool flag;
			if (!settings.TryGetProperty("AutoDisablePreviewFeatures", out flag))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600F79A RID: 63386 RVA: 0x0060A0E8 File Offset: 0x006082E8
		public static DateTime GetUpgradeDate(SPSiteSubscription siteSubscription)
		{
			SPSiteSubscriptionSettings settings = SPSiteSubscriptionSettings.GetSettings(siteSubscription);
			DateTime dateTime = default(DateTime);
			settings.TryGetAdminProperty("UpgradeDateKey", out dateTime);
			return dateTime;
		}

		// Token: 0x0600F79B RID: 63387 RVA: 0x0060A114 File Offset: 0x00608314
		public static void SetUpgradeDate(SPSiteSubscription siteSubscription, DateTime upgradeDate)
		{
			SPSiteSubscriptionSettingsManager localOrThrow = SPSiteSubscriptionSettingsManager.LocalOrThrow;
			SPSiteSubscriptionPropertyCollection adminProperties = localOrThrow.GetAdminProperties(siteSubscription);
			adminProperties.SetValue("UpgradeDateKey", upgradeDate);
			adminProperties.Update();
		}

		// Token: 0x0600F79C RID: 63388 RVA: 0x0060A144 File Offset: 0x00608344
		public static SPTenantAdmin.ReleaseTrack GetReleaseTrack(SPTenantStore tenantStore)
		{
			if (tenantStore == null)
			{
				ULS.SendTraceTag(6654178U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "No release track value is retrieved because SP tenant store is null");
				return SPTenantAdmin.ReleaseTrack.Default;
			}
			string property = tenantStore.GetProperty("ReleaseTrack");
			if (string.IsNullOrWhiteSpace(property))
			{
				ULS.SendTraceTag(6398741U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "Release track retrieved from SP tenant store (subscription id: {0}) is null or empty", new object[] { tenantStore.SiteSubscriptionId });
				return SPTenantAdmin.ReleaseTrack.Default;
			}
			SPTenantAdmin.ReleaseTrack releaseTrack = SPTenantAdmin.ReleaseTrack.Default;
			if (!Enum.TryParse<SPTenantAdmin.ReleaseTrack>(property, true, out releaseTrack))
			{
				ULS.SendTraceTag(6398742U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Unexpected, "Release track retrieved from SP tenant store (subscription id: {0}) is invalid: '{1}'", new object[] { tenantStore.SiteSubscriptionId, property });
				return SPTenantAdmin.ReleaseTrack.Default;
			}
			ULS.SendTraceTag(6398743U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "Release track retrieved from SP tenant store (subscription id: {0}) is '{1}'", new object[]
			{
				tenantStore.SiteSubscriptionId,
				releaseTrack.ToString()
			});
			return releaseTrack;
		}

		// Token: 0x0600F79D RID: 63389 RVA: 0x0060A22C File Offset: 0x0060842C
		public static bool IsAutoStorageLimitEnabled(SPTenantStore tenantStore)
		{
			if (tenantStore == null)
			{
				ULS.SendTraceTag(6840320U, ULSCat.msoulscat_WSS_Flighting, ULSTraceLevel.Medium, "No Auto Storage Limit value is retrieved from SP tenant store due to a missing fundamental site.");
				return false;
			}
			bool flag;
			if (!bool.TryParse(tenantStore.GetProperty("AutoQuotaEnabled"), out flag))
			{
				flag = false;
			}
			return flag;
		}

		// Token: 0x0600F79E RID: 63390 RVA: 0x0060A26C File Offset: 0x0060846C
		public static void SetReleaseTrack(SPSiteSubscription siteSubscription, SPTenantAdmin.ReleaseTrack releaseTrack)
		{
			using (SPTenantStore sptenantStore = SPTenantStore.LoadFromSiteSubscriptionId(siteSubscription.Id.Id, false))
			{
				sptenantStore.AddOrUpdateProperty("ReleaseTrack", releaseTrack.ToString());
			}
		}

		// Token: 0x040099CF RID: 39375
		private const char TenantLicenseDelimiter = ',';

		// Token: 0x040099D0 RID: 39376
		private const string TraceSetTenantAdministrationSiteGuid = "SPTenantAdmin:SetTenantAdministrationSiteId - Setting tenant administration site Id to {0} on subscription {1}.";

		// Token: 0x040099D1 RID: 39377
		private const string TraceRemoveTenantAdministrationSiteGuid = "SPTenantAdmin:RemoveTenantAdministrationSiteId - Removing tenant administration site Id from subscription {0}.";

		// Token: 0x040099D2 RID: 39378
		internal static Guid TenantAdminSettingsCacheKillSwitch = new Guid("9b732430-62ab-4579-a81b-d17ee41c54b9");

		// Token: 0x040099D3 RID: 39379
		internal static string TenantAdminSettingsCacheKillSwitchLastModified = "8/9/2016";

		// Token: 0x040099D4 RID: 39380
		internal static string TenantAdminSettingsCacheKillSwitchDescription = "UseCachedValues for GetSettings in TenantAdmin";

		// Token: 0x02001756 RID: 5974
		public enum ReleaseTrack
		{
			// Token: 0x040099D6 RID: 39382
			Default,
			// Token: 0x040099D7 RID: 39383
			FirstRelease
		}
	}
}
