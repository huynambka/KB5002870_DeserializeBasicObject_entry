using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.Security;
using System.Xml.Linq;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.AppManagement;
using Microsoft.SharePoint.Client;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Marketplace.OfficeProxy;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C9D RID: 7325
	[ClientCallableType(ServerTypeId = "EF80960B-B867-4A71-B55E-FB0179608E09", Name = "CorporateCatalogAppMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal class SPCorporateCatalogAppMetadata : SPAppMetadata
	{
		// Token: 0x060121F5 RID: 74229 RVA: 0x006F6D2C File Offset: 0x006F4F2C
		internal SPCorporateCatalogAppMetadata(SPListItem listItem, SPWeb clientWeb)
			: base(new Dictionary<string, object>())
		{
			SPCorporateCatalogAppMetadata.CheckContentType(listItem);
			base.Catalog = SPAppMetadataCatalogType.Corporate;
			base.AssetId = listItem[GuidConstants.AssetIDFieldID] as string;
			base.ID = listItem.UniqueId.ToString();
			base.Title = listItem[GuidConstants.TitleFieldID] as string;
			base.ShortDescription = listItem[GuidConstants.ShortDescriptionFieldID] as string;
			base.Publisher = listItem[GuidConstants.PublisherFieldID] as string;
			base.CategoryID = listItem[GuidConstants.SPAppCategoryFieldID] as string;
			base.PreRequisites = listItem[GuidConstants.PrerequisitesFieldID] as string;
			base.Language = listItem[GuidConstants.MetadataLocaleFieldID] as string;
			base.Version = listItem[GuidConstants.VersionFieldID] as string;
			base.PermissionsXML = listItem[GuidConstants.AppPermissionXMLFieldID] as string;
			base.IsDefaultLanguage = (bool)listItem[GuidConstants.IsDefaultMetadataLocaleFieldID];
			this.Description = listItem[GuidConstants.DescriptionFieldID] as string;
			string text = listItem[GuidConstants.AppSupportedLocalesFieldID] as string;
			SPFieldMultiChoiceValue spfieldMultiChoiceValue = new SPFieldMultiChoiceValue(text);
			List<int> list = new List<int>();
			for (int i = 0; i < spfieldMultiChoiceValue.Count; i++)
			{
				string text2 = spfieldMultiChoiceValue[i];
				try
				{
					list.Add(int.Parse(text2, CultureInfo.InvariantCulture));
				}
				catch (ArgumentNullException ex)
				{
					ULS.SendTraceTag(2486918U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "SPAppLanguagePrerequisite: RunLanguagePreRequisiteChecks: Could not parse locale {0}. Exception: {1}", new object[]
					{
						text2,
						ex.ToString()
					});
				}
				catch (FormatException ex2)
				{
					ULS.SendTraceTag(2486919U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "SPAppLanguagePrerequisite: RunLanguagePreRequisiteChecks: Could not parse locale {0}. Exception: {1}", new object[]
					{
						text2,
						ex2.ToString()
					});
				}
				catch (OverflowException ex3)
				{
					ULS.SendTraceTag(2486920U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "SPAppLanguagePrerequisite: RunLanguagePreRequisiteChecks: Could not parse locale {0}. Exception: {1}", new object[]
					{
						text2,
						ex3.ToString()
					});
				}
			}
			base.SupportedLocales = new ReadOnlyCollection<int>(list);
			base.License = new OfficeLicense();
			object obj = listItem[SPBuiltInFieldId.Created_x0020_Date];
			base.License.AppearanceDate = (DateTime)SPFieldDateTime.GetDateTimeFromObject(listItem.ParentList.ParentWeb, SPDateFormat.DateTime, obj, false);
			Uri uri = new Uri(listItem.Web.Url, UriKind.Absolute);
			string leftPart = uri.GetLeftPart(UriPartial.Authority);
			base.ThumbnailUrl = SPCorporateCuratedGalleryHelper.GetImageUrl(listItem, clientWeb, GuidConstants.ThumbnailUrlFieldID, leftPart);
			Guid guid;
			if (!SPCorporateCuratedGalleryHelper.TryReadGuidFromField(listItem, GuidConstants.ProductIDFieldID, out guid))
			{
				string text3 = listItem[GuidConstants.ProductIDFieldID] as string;
				ULS.SendTraceTag(1710280U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid Product ID {0}", new object[] { text3 });
				throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidProductID", new object[] { text3 }));
			}
			base.ProductId = guid;
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled(listItem.Web.Site.SiteSubscription, listItem.Web))
			{
				bool? flag = listItem[GuidConstants.IsClientSideSolutionFieldID] as bool?;
				base.IsClientSideSolution = flag != null && flag.Value;
				if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
				{
					bool? flag2 = listItem[GuidConstants.PackageDefaultSkipFeatureDeploymentFieldID] as bool?;
					base.PackageDefaultSkipFeatureDeployment = flag2 != null && flag2.Value;
				}
				if (!SPKillSwitch.IsActivated(SPCorporateCatalogAppMetadata.AlmRestKillSwitch, "8/23/2017", "Kill switch for the changes for ALM via REST"))
				{
					this.currentListItem = listItem;
				}
			}
		}

		// Token: 0x1700582F RID: 22575
		// (get) Token: 0x060121F6 RID: 74230 RVA: 0x006F711C File Offset: 0x006F531C
		// (set) Token: 0x060121F7 RID: 74231 RVA: 0x006F7124 File Offset: 0x006F5324
		internal string Description { get; private set; }

		// Token: 0x060121F8 RID: 74232 RVA: 0x006F712D File Offset: 0x006F532D
		private static void CheckContentType(SPListItem listItem)
		{
			if (!SPCorporateCuratedGalleryHelper.CheckContentType(listItem, "0x01010C"))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_InvalidContentType", new object[0]));
			}
		}

		// Token: 0x060121F9 RID: 74233 RVA: 0x006F7158 File Offset: 0x006F5358
		[ClientCallableMethod(Name = "Deploy", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal void Deploy(bool skipFeatureDeployment)
		{
			if (base.IsClientSideSolution)
			{
				this.EnsureListItemFromCurrentContextWeb();
				if (skipFeatureDeployment)
				{
					if (!this.IsPackageDefaultSkipFeatureDeployment)
					{
						throw new ArgumentException("Package does not have SkipFeatureDeployment set to true");
					}
					this.SkipFeatureDeployment = true;
				}
				else
				{
					this.SkipFeatureDeployment = false;
				}
				this.Deployed = true;
				if (!SPKillSwitch.IsActivated(SPCorporateCatalogAppMetadata.DeployCurrentVersionKillSwitch, "11/14/2017", "Kill switch for the ALM deploy fix"))
				{
					this.CurrentVersionDeployed = true;
				}
				this.Update();
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060121FA RID: 74234 RVA: 0x006F71C9 File Offset: 0x006F53C9
		[ClientCallableMethod(Name = "Retract", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal void Retract()
		{
			if (base.IsClientSideSolution)
			{
				this.EnsureListItemFromCurrentContextWeb();
				this.SkipFeatureDeployment = false;
				this.Deployed = false;
				this.CurrentVersionDeployed = false;
				this.Update();
				return;
			}
			throw new InvalidOperationException();
		}

		// Token: 0x060121FB RID: 74235 RVA: 0x006F71FC File Offset: 0x006F53FC
		[ClientCallableMethod(Name = "Install", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal void Install()
		{
			if (!SPKillSwitch.IsActivated(SPCorporateCatalogAppMetadata.InstallAppWithoutContextKillSwitch, "2/8/2018", "InstallAppWithoutContext"))
			{
				this.Install(SPContext.Current.Web, true);
				return;
			}
			string text2;
			if (base.IsClientSideSolution)
			{
				string text = Guid.NewGuid().ToString("D");
				SPInternalAppPrincipalCreationParameters spinternalAppPrincipalCreationParameters = new SPInternalAppPrincipalCreationParameters(text, base.Title);
				SPAppPrincipal spappPrincipal = SPAppPrincipalManager.GetManager(SPContext.Current.Web).CreateAppPrincipal(spinternalAppPrincipalCreationParameters);
				text2 = spappPrincipal.AppPrincipalInfo.Name;
			}
			else
			{
				AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(SPContext.Current.Web);
				string text3;
				AppPrincipalDefinition appInfoFromAppMetadataDetail = AppPrincipalHelper.GetAppInfoFromAppMetadataDetail(base.Title, base.PermissionsXML, out text3);
				SPAppPrincipal spappPrincipal2 = null;
				if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps) || appInfoFromAppMetadataDetail.InternalApp)
				{
					SPAppPrincipalInfo appPrincipalInfo = AppPrincipalHelper.GetAppPrincipalInfo(appInfoFromAppMetadataDetail, SPContext.Current.Web, appRegistrationAdmin, true);
					text2 = appPrincipalInfo.Name;
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
					{
						spappPrincipal2 = appPrincipalInfo.ToAppPrincipal(SPServiceContext.Current);
					}
				}
				else
				{
					text2 = appInfoFromAppMetadataDetail.AppId;
					SPAppPrincipalIdentifier spappPrincipalIdentifier = SPAppPrincipalIdentifier.Create(appInfoFromAppMetadataDetail.AppId, SPAppPrincipalIdentityProvider.External, SPServiceContext.Current);
					spappPrincipal2 = SPMarketplaceAppPrincipalManager.GetManager(SPContext.Current.Web).LookupAppPrincipalOrCreateUsingMarketplaceData(spappPrincipalIdentifier);
					if (spappPrincipal2 == null)
					{
						ULS.SendTraceTag(34412436U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "appPrincipal is null");
						throw new InvalidOperationException("AppPrincipal not found or created");
					}
					SPAppPrincipalInfo appPrincipalInfo2 = spappPrincipal2.AppPrincipalInfo;
					if (appInfoFromAppMetadataDetail.AllowAppOnlyPolicy && appPrincipalInfo2 != null)
					{
						AppPrincipalHelper.UpdateAppOnlyPolicy(appPrincipalInfo2, SPContext.Current.Web, base.ProductId, text3);
					}
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
				{
					this.GrantAppPermissionsToProviders(text3, text2, spappPrincipal2, appRegistrationAdmin);
				}
			}
			MarketplaceUtilities.TriggerAppInstall(SPContext.Current.Web, base.ID, base.Catalog, text2, false, CultureInfo.InvariantCulture);
		}

		// Token: 0x060121FC RID: 74236 RVA: 0x006F73DC File Offset: 0x006F55DC
		internal void Install(SPWeb web, bool allowLegacyApps)
		{
			string text2;
			if (base.IsClientSideSolution)
			{
				string text = Guid.NewGuid().ToString("D");
				SPInternalAppPrincipalCreationParameters spinternalAppPrincipalCreationParameters = new SPInternalAppPrincipalCreationParameters(text, base.Title);
				SPAppPrincipal spappPrincipal = SPAppPrincipalManager.GetManager(web).CreateAppPrincipal(spinternalAppPrincipalCreationParameters);
				text2 = spappPrincipal.AppPrincipalInfo.Name;
			}
			else
			{
				if (!allowLegacyApps)
				{
					throw new InvalidOperationException();
				}
				AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(web);
				string text3;
				AppPrincipalDefinition appInfoFromAppMetadataDetail = AppPrincipalHelper.GetAppInfoFromAppMetadataDetail(base.Title, base.PermissionsXML, out text3);
				SPAppPrincipal spappPrincipal2 = null;
				if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps) || appInfoFromAppMetadataDetail.InternalApp)
				{
					SPAppPrincipalInfo appPrincipalInfo = AppPrincipalHelper.GetAppPrincipalInfo(appInfoFromAppMetadataDetail, web, appRegistrationAdmin, true);
					text2 = appPrincipalInfo.Name;
					if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
					{
						spappPrincipal2 = appPrincipalInfo.ToAppPrincipal(SPServiceContext.Current);
					}
				}
				else
				{
					text2 = appInfoFromAppMetadataDetail.AppId;
					SPAppPrincipalIdentifier spappPrincipalIdentifier = SPAppPrincipalIdentifier.Create(appInfoFromAppMetadataDetail.AppId, SPAppPrincipalIdentityProvider.External, SPServiceContext.Current);
					spappPrincipal2 = SPMarketplaceAppPrincipalManager.GetManager(web).LookupAppPrincipalOrCreateUsingMarketplaceData(spappPrincipalIdentifier);
					if (spappPrincipal2 == null)
					{
						ULS.SendTraceTag(36230559U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "appPrincipal is null");
						throw new InvalidOperationException("AppPrincipal not found or created");
					}
					SPAppPrincipalInfo appPrincipalInfo2 = spappPrincipal2.AppPrincipalInfo;
					if (appInfoFromAppMetadataDetail.AllowAppOnlyPolicy && appPrincipalInfo2 != null)
					{
						AppPrincipalHelper.UpdateAppOnlyPolicy(appPrincipalInfo2, web, base.ProductId, text3);
					}
				}
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
				{
					this.GrantAppPermissionsToProviders(text3, text2, spappPrincipal2, appRegistrationAdmin);
				}
			}
			MarketplaceUtilities.TriggerAppInstall(web, base.ID, base.Catalog, text2, false, CultureInfo.InvariantCulture);
		}

		// Token: 0x060121FD RID: 74237 RVA: 0x006F7564 File Offset: 0x006F5764
		private void GrantAppPermissionsToProviders(string permissionXml, string appId, SPAppPrincipal appPrincipal, AppRegistrationAdmin appReg)
		{
			if (string.IsNullOrEmpty(permissionXml))
			{
				ULS.SendTraceTag(36227025U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "No permissions are being added");
				return;
			}
			if (string.IsNullOrEmpty(appId))
			{
				ULS.SendTraceTag(36227026U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "appId is null or empty, cannot add permissions");
				throw new InvalidOperationException("AppPrincipal not found or created");
			}
			if (appPrincipal == null)
			{
				ULS.SendTraceTag(36227027U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "appPrincipal is null, cannot addd permissions");
				throw new InvalidOperationException("AppPrincipal not found or created");
			}
			XElement xelement;
			ReadOnlyCollection<SPAppPermissionProvider> readOnlyCollection = AppPrincipalHelper.CreateProviders(appId, permissionXml, true, out xelement);
			AppPrincipalHelper.GrantPermissionToProviders(readOnlyCollection, appPrincipal, appReg, false);
		}

		// Token: 0x060121FE RID: 74238 RVA: 0x006F75F4 File Offset: 0x006F57F4
		private static SPAppPrincipalInfo CreateAppPrincipal(SPWeb web, AppPrincipalDefinition appPrincipalDefinition)
		{
			SecureString secureString = null;
			if (!string.IsNullOrEmpty(appPrincipalDefinition.AppSecret))
			{
				secureString = SPSecureString.FromString(appPrincipalDefinition.AppSecret);
			}
			return SPAppPrincipalPermissionsManager.CreateAppPrincipal(web, appPrincipalDefinition.AppId, appPrincipalDefinition.Title, SPAppPrincipalInfo.ParseCommaSeparatedEndpointAuthorities(appPrincipalDefinition.AppRealm), appPrincipalDefinition.AppRedirectUrl, appPrincipalDefinition.InternalApp, secureString, appPrincipalDefinition.AutoDeployedApp);
		}

		// Token: 0x060121FF RID: 74239 RVA: 0x006F7658 File Offset: 0x006F5858
		private void UpdateAppOnlyPolicy(SPAppPrincipalInfo appPrincipalInfo, string fullPermissionXml)
		{
			SPAppPrincipalPermissionsManager spappPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(SPContext.Current.Web);
			bool flag = false;
			if (SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current))
			{
				flag = SPAppApprovalUtility.IsAppTenantRightRequestApproved(base.ProductId, fullPermissionXml, SPContext.Current.Web);
				ULS.SendTraceTag(24511105U, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Tenant rights request auto approved in GrantAppAccess(): {0}", new object[] { flag });
			}
			spappPrincipalPermissionsManager.UpdateAppOnlyPolicyCore(appPrincipalInfo, true, flag);
		}

		// Token: 0x06012200 RID: 74240 RVA: 0x006F76CC File Offset: 0x006F58CC
		[ClientCallableMethod(Name = "Uninstall", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal void Uninstall()
		{
			IList<SPAppInstance> appInstancesByProductId = SPContext.Current.Web.GetAppInstancesByProductId(base.ProductId);
			foreach (SPAppInstance spappInstance in appInstancesByProductId)
			{
				spappInstance.Uninstall();
			}
		}

		// Token: 0x06012201 RID: 74241 RVA: 0x006F772C File Offset: 0x006F592C
		[ClientCallableMethod(Name = "Upgrade", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal void Upgrade()
		{
			IList<SPAppInstance> appInstancesByProductId = SPContext.Current.Web.GetAppInstancesByProductId(base.ProductId);
			foreach (SPAppInstance spappInstance in appInstancesByProductId)
			{
				if (spappInstance.Status == SPAppInstanceStatus.Installed && spappInstance.App.Version < base.VersionObject)
				{
					MarketplaceUtilities.TriggerAppInstall(SPContext.Current.Web, base.ID, SPAppMetadataCatalogType.Corporate, spappInstance.AppPrincipalId, true, CultureInfo.InvariantCulture);
				}
			}
		}

		// Token: 0x06012202 RID: 74242 RVA: 0x006F77C8 File Offset: 0x006F59C8
		[ClientCallableMethod(Name = "Remove", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal void Remove()
		{
			if (this.currentListItem != null)
			{
				this.EnsureListItemFromCurrentContextWeb();
				this.currentListItem.Delete();
				return;
			}
			throw new FileNotFoundException();
		}

		// Token: 0x17005830 RID: 22576
		// (get) Token: 0x06012203 RID: 74243 RVA: 0x006F77E9 File Offset: 0x006F59E9
		[ClientCallableProperty(Name = "AppCatalogVersion", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal string AppCatalogVersion
		{
			get
			{
				if (base.VersionObject == null)
				{
					return string.Empty;
				}
				return base.VersionObject.ToString();
			}
		}

		// Token: 0x17005831 RID: 22577
		// (get) Token: 0x06012204 RID: 74244 RVA: 0x006F780C File Offset: 0x006F5A0C
		private Version InstalledVersionObject
		{
			get
			{
				if (!this.installedVersionSearched)
				{
					IList<SPAppInstance> appInstancesByProductId = SPContext.Current.Web.GetAppInstancesByProductId(base.ProductId);
					foreach (SPAppInstance spappInstance in appInstancesByProductId)
					{
						if (spappInstance.Status == SPAppInstanceStatus.Installed)
						{
							this.installedVersion = spappInstance.App.Version;
							this.installedVersionSearched = true;
							break;
						}
					}
				}
				return this.installedVersion;
			}
		}

		// Token: 0x17005832 RID: 22578
		// (get) Token: 0x06012205 RID: 74245 RVA: 0x006F7894 File Offset: 0x006F5A94
		[ClientCallableProperty(Name = "CanUpgrade", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal bool CanUpgrade
		{
			get
			{
				return !(this.InstalledVersionObject == null) && !(base.VersionObject == null) && this.InstalledVersionObject < base.VersionObject;
			}
		}

		// Token: 0x17005833 RID: 22579
		// (get) Token: 0x06012206 RID: 74246 RVA: 0x006F78C5 File Offset: 0x006F5AC5
		[ClientCallableProperty(Name = "InstalledVersion", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal string InstalledVersion
		{
			get
			{
				if (this.installedVersion == null)
				{
					return string.Empty;
				}
				return this.installedVersion.ToString();
			}
		}

		// Token: 0x17005834 RID: 22580
		// (get) Token: 0x06012207 RID: 74247 RVA: 0x006F78E6 File Offset: 0x006F5AE6
		[ClientCallableProperty(Name = "ID", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal string ID_Client
		{
			get
			{
				return base.ID;
			}
		}

		// Token: 0x17005835 RID: 22581
		// (get) Token: 0x06012208 RID: 74248 RVA: 0x006F78EE File Offset: 0x006F5AEE
		[ClientCallableProperty(Name = "Title", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal string Title_Client
		{
			get
			{
				return base.Title;
			}
		}

		// Token: 0x17005836 RID: 22582
		// (get) Token: 0x06012209 RID: 74249 RVA: 0x006F78F6 File Offset: 0x006F5AF6
		[ClientCallableProperty(Name = "IsClientSideSolution", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal bool IsClientSideSolution_Client
		{
			get
			{
				return base.IsClientSideSolution;
			}
		}

		// Token: 0x17005837 RID: 22583
		// (get) Token: 0x0601220A RID: 74250 RVA: 0x006F78FE File Offset: 0x006F5AFE
		[ClientCallableProperty(Name = "Deployed", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal bool Deployed_Client
		{
			get
			{
				return this.Deployed;
			}
		}

		// Token: 0x17005838 RID: 22584
		// (get) Token: 0x0601220B RID: 74251 RVA: 0x006F7906 File Offset: 0x006F5B06
		[ClientCallableProperty(Name = "CurrentVersionDeployed", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
		internal bool CurrentVersionDeployed_Client
		{
			get
			{
				return this.CurrentVersionDeployed;
			}
		}

		// Token: 0x17005839 RID: 22585
		// (get) Token: 0x0601220C RID: 74252 RVA: 0x006F7910 File Offset: 0x006F5B10
		// (set) Token: 0x0601220D RID: 74253 RVA: 0x006F795C File Offset: 0x006F5B5C
		private bool CurrentVersionDeployed
		{
			get
			{
				bool flag = false;
				if (this.currentListItem != null)
				{
					if (base.IsClientSideSolution)
					{
						if (this.currentListItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] != null)
						{
							flag = (bool)this.currentListItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID];
						}
					}
					else
					{
						flag = true;
					}
				}
				return flag;
			}
			set
			{
				if (this.currentListItem != null && base.IsClientSideSolution)
				{
					this.currentListItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] = value;
				}
			}
		}

		// Token: 0x1700583A RID: 22586
		// (get) Token: 0x0601220E RID: 74254 RVA: 0x006F7984 File Offset: 0x006F5B84
		// (set) Token: 0x0601220F RID: 74255 RVA: 0x006F79D0 File Offset: 0x006F5BD0
		private bool Deployed
		{
			get
			{
				bool flag = false;
				if (this.currentListItem != null)
				{
					if (base.IsClientSideSolution)
					{
						if (this.currentListItem[GuidConstants.IsClientSideSolutionDeployedFieldID] != null)
						{
							flag = (bool)this.currentListItem[GuidConstants.IsClientSideSolutionDeployedFieldID];
						}
					}
					else
					{
						flag = true;
					}
				}
				return flag;
			}
			set
			{
				if (this.currentListItem != null && base.IsClientSideSolution)
				{
					this.currentListItem[GuidConstants.IsClientSideSolutionDeployedFieldID] = value;
				}
			}
		}

		// Token: 0x1700583B RID: 22587
		// (get) Token: 0x06012210 RID: 74256 RVA: 0x006F79F8 File Offset: 0x006F5BF8
		// (set) Token: 0x06012211 RID: 74257 RVA: 0x006F7A2E File Offset: 0x006F5C2E
		private bool SkipFeatureDeployment
		{
			get
			{
				bool flag = false;
				if (this.currentListItem != null && base.IsClientSideSolution)
				{
					flag = (bool)this.currentListItem[GuidConstants.SkipFeatureDeploymentFieldID];
				}
				return flag;
			}
			set
			{
				if (this.currentListItem != null && base.IsClientSideSolution)
				{
					this.currentListItem[GuidConstants.SkipFeatureDeploymentFieldID] = value;
				}
			}
		}

		// Token: 0x1700583C RID: 22588
		// (get) Token: 0x06012212 RID: 74258 RVA: 0x006F7A58 File Offset: 0x006F5C58
		private bool IsPackageDefaultSkipFeatureDeployment
		{
			get
			{
				bool flag = false;
				if (this.currentListItem != null && base.IsClientSideSolution)
				{
					flag = (bool)this.currentListItem[GuidConstants.PackageDefaultSkipFeatureDeploymentFieldID];
				}
				return flag;
			}
		}

		// Token: 0x06012213 RID: 74259 RVA: 0x006F7A90 File Offset: 0x006F5C90
		private void EnsureListItemFromCurrentContextWeb()
		{
			if (this.currentListItem == null || SPContext.Current.Web.ID != this.currentListItem.Web.ID || SPContext.Current.Web.Site.ID != this.currentListItem.Web.Site.ID)
			{
				throw new UnauthorizedAccessException("Deployment can only be done in the context of an app catalog web");
			}
		}

		// Token: 0x06012214 RID: 74260 RVA: 0x006F7B06 File Offset: 0x006F5D06
		private void Update()
		{
			if (this.currentListItem != null)
			{
				this.currentListItem.Update();
			}
		}

		// Token: 0x0400BCE8 RID: 48360
		internal static Guid DeployCurrentVersionKillSwitch = new Guid("{4F7CEF57-74D2-4821-B433-B6F140BD4B02}");

		// Token: 0x0400BCE9 RID: 48361
		internal static readonly Guid[] FieldIdsLegacy = new Guid[]
		{
			SPBuiltInFieldId.UniqueId,
			GuidConstants.ContentTypeIDFieldID,
			GuidConstants.AssetIDFieldID,
			GuidConstants.TitleFieldID,
			GuidConstants.DescriptionFieldID,
			GuidConstants.ShortDescriptionFieldID,
			GuidConstants.PublisherFieldID,
			GuidConstants.SPAppCategoryFieldID,
			GuidConstants.PrerequisitesFieldID,
			GuidConstants.MetadataLocaleFieldID,
			GuidConstants.VersionFieldID,
			GuidConstants.AppPermissionXMLFieldID,
			GuidConstants.IsDefaultMetadataLocaleFieldID,
			SPBuiltInFieldId.Created_x0020_Date,
			GuidConstants.ThumbnailUrlFieldID,
			GuidConstants.ProductIDFieldID,
			GuidConstants.AppSupportedLocalesFieldID,
			GuidConstants.IsClientSideSolutionFieldID,
			GuidConstants.IsClientSideSolutionDeployedFieldID
		};

		// Token: 0x0400BCEA RID: 48362
		internal static readonly Guid[] FieldIdsLegacyBeforeDeployCurrentVersion = new Guid[]
		{
			SPBuiltInFieldId.UniqueId,
			GuidConstants.ContentTypeIDFieldID,
			GuidConstants.AssetIDFieldID,
			GuidConstants.TitleFieldID,
			GuidConstants.DescriptionFieldID,
			GuidConstants.ShortDescriptionFieldID,
			GuidConstants.PublisherFieldID,
			GuidConstants.SPAppCategoryFieldID,
			GuidConstants.PrerequisitesFieldID,
			GuidConstants.MetadataLocaleFieldID,
			GuidConstants.VersionFieldID,
			GuidConstants.AppPermissionXMLFieldID,
			GuidConstants.IsDefaultMetadataLocaleFieldID,
			SPBuiltInFieldId.Created_x0020_Date,
			GuidConstants.ThumbnailUrlFieldID,
			GuidConstants.ProductIDFieldID,
			GuidConstants.AppSupportedLocalesFieldID,
			GuidConstants.IsClientSideSolutionFieldID,
			GuidConstants.IsClientSideSolutionDeployedFieldID,
			GuidConstants.SkipFeatureDeploymentFieldID,
			GuidConstants.PackageDefaultSkipFeatureDeploymentFieldID
		};

		// Token: 0x0400BCEB RID: 48363
		internal static readonly Guid[] FieldIds = new Guid[]
		{
			SPBuiltInFieldId.UniqueId,
			GuidConstants.ContentTypeIDFieldID,
			GuidConstants.AssetIDFieldID,
			GuidConstants.TitleFieldID,
			GuidConstants.DescriptionFieldID,
			GuidConstants.ShortDescriptionFieldID,
			GuidConstants.PublisherFieldID,
			GuidConstants.SPAppCategoryFieldID,
			GuidConstants.PrerequisitesFieldID,
			GuidConstants.MetadataLocaleFieldID,
			GuidConstants.VersionFieldID,
			GuidConstants.AppPermissionXMLFieldID,
			GuidConstants.IsDefaultMetadataLocaleFieldID,
			SPBuiltInFieldId.Created_x0020_Date,
			GuidConstants.ThumbnailUrlFieldID,
			GuidConstants.ProductIDFieldID,
			GuidConstants.AppSupportedLocalesFieldID,
			GuidConstants.IsClientSideSolutionFieldID,
			GuidConstants.IsClientSideSolutionDeployedFieldID,
			GuidConstants.SkipFeatureDeploymentFieldID,
			GuidConstants.PackageDefaultSkipFeatureDeploymentFieldID,
			GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID
		};

		// Token: 0x0400BCEC RID: 48364
		private SPListItem currentListItem;

		// Token: 0x0400BCED RID: 48365
		private static readonly Guid AlmRestKillSwitch = new Guid("60D9BB20-E18F-4276-9CBC-37776CDE26C1");

		// Token: 0x0400BCEE RID: 48366
		private static readonly Guid InstallAppWithoutContextKillSwitch = new Guid("0bb58f7f-636d-4337-960f-22022301f62e");

		// Token: 0x0400BCEF RID: 48367
		private Version installedVersion;

		// Token: 0x0400BCF0 RID: 48368
		private bool installedVersionSearched;
	}
}
