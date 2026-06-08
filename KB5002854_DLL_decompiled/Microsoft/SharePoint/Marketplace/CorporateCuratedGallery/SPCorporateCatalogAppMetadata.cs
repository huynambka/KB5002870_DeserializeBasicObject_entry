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

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[ClientCallableType(ServerTypeId = "EF80960B-B867-4A71-B55E-FB0179608E09", Name = "CorporateCatalogAppMetadata", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
internal class SPCorporateCatalogAppMetadata : SPAppMetadata
{
	internal static Guid DeployCurrentVersionKillSwitch = new Guid("{4F7CEF57-74D2-4821-B433-B6F140BD4B02}");

	internal static readonly Guid[] FieldIdsLegacy = new Guid[19]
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

	internal static readonly Guid[] FieldIdsLegacyBeforeDeployCurrentVersion = new Guid[21]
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

	internal static readonly Guid[] FieldIds = new Guid[22]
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

	private SPListItem currentListItem;

	private static readonly Guid AlmRestKillSwitch = new Guid("60D9BB20-E18F-4276-9CBC-37776CDE26C1");

	private static readonly Guid InstallAppWithoutContextKillSwitch = new Guid("0bb58f7f-636d-4337-960f-22022301f62e");

	private Version installedVersion;

	private bool installedVersionSearched;

	internal string Description { get; private set; }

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

	private Version InstalledVersionObject
	{
		get
		{
			if (!installedVersionSearched)
			{
				IList<SPAppInstance> appInstancesByProductId = SPContext.Current.Web.GetAppInstancesByProductId(base.ProductId);
				foreach (SPAppInstance item in appInstancesByProductId)
				{
					if (item.Status == SPAppInstanceStatus.Installed)
					{
						installedVersion = item.App.Version;
						installedVersionSearched = true;
						break;
					}
				}
			}
			return installedVersion;
		}
	}

	[ClientCallableProperty(Name = "CanUpgrade", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool CanUpgrade
	{
		get
		{
			if (InstalledVersionObject == null || base.VersionObject == null)
			{
				return false;
			}
			return InstalledVersionObject < base.VersionObject;
		}
	}

	[ClientCallableProperty(Name = "InstalledVersion", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal string InstalledVersion
	{
		get
		{
			if (installedVersion == null)
			{
				return string.Empty;
			}
			return installedVersion.ToString();
		}
	}

	[ClientCallableProperty(Name = "ID", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal string ID_Client => base.ID;

	[ClientCallableProperty(Name = "Title", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal string Title_Client => base.Title;

	[ClientCallableProperty(Name = "IsClientSideSolution", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool IsClientSideSolution_Client => base.IsClientSideSolution;

	[ClientCallableProperty(Name = "Deployed", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool Deployed_Client => Deployed;

	[ClientCallableProperty(Name = "CurrentVersionDeployed", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal bool CurrentVersionDeployed_Client => CurrentVersionDeployed;

	private bool CurrentVersionDeployed
	{
		get
		{
			bool result = false;
			if (currentListItem != null)
			{
				if (base.IsClientSideSolution)
				{
					if (currentListItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] != null)
					{
						result = (bool)currentListItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID];
					}
				}
				else
				{
					result = true;
				}
			}
			return result;
		}
		set
		{
			if (currentListItem != null && base.IsClientSideSolution)
			{
				currentListItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] = value;
			}
		}
	}

	private bool Deployed
	{
		get
		{
			bool result = false;
			if (currentListItem != null)
			{
				if (base.IsClientSideSolution)
				{
					if (currentListItem[GuidConstants.IsClientSideSolutionDeployedFieldID] != null)
					{
						result = (bool)currentListItem[GuidConstants.IsClientSideSolutionDeployedFieldID];
					}
				}
				else
				{
					result = true;
				}
			}
			return result;
		}
		set
		{
			if (currentListItem != null && base.IsClientSideSolution)
			{
				currentListItem[GuidConstants.IsClientSideSolutionDeployedFieldID] = value;
			}
		}
	}

	private bool SkipFeatureDeployment
	{
		get
		{
			bool result = false;
			if (currentListItem != null && base.IsClientSideSolution)
			{
				result = (bool)currentListItem[GuidConstants.SkipFeatureDeploymentFieldID];
			}
			return result;
		}
		set
		{
			if (currentListItem != null && base.IsClientSideSolution)
			{
				currentListItem[GuidConstants.SkipFeatureDeploymentFieldID] = value;
			}
		}
	}

	private bool IsPackageDefaultSkipFeatureDeployment
	{
		get
		{
			bool result = false;
			if (currentListItem != null && base.IsClientSideSolution)
			{
				result = (bool)currentListItem[GuidConstants.PackageDefaultSkipFeatureDeploymentFieldID];
			}
			return result;
		}
	}

	internal SPCorporateCatalogAppMetadata(SPListItem listItem, SPWeb clientWeb)
		: base(new Dictionary<string, object>())
	{
		CheckContentType(listItem);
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
		Description = listItem[GuidConstants.DescriptionFieldID] as string;
		string fieldValue = listItem[GuidConstants.AppSupportedLocalesFieldID] as string;
		SPFieldMultiChoiceValue sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue(fieldValue);
		List<int> list = new List<int>();
		for (int i = 0; i < sPFieldMultiChoiceValue.Count; i++)
		{
			string text = sPFieldMultiChoiceValue[i];
			try
			{
				list.Add(int.Parse(text, CultureInfo.InvariantCulture));
			}
			catch (ArgumentNullException ex)
			{
				ULS.SendTraceTag(2486918u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "SPAppLanguagePrerequisite: RunLanguagePreRequisiteChecks: Could not parse locale {0}. Exception: {1}", text, ex.ToString());
			}
			catch (FormatException ex2)
			{
				ULS.SendTraceTag(2486919u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "SPAppLanguagePrerequisite: RunLanguagePreRequisiteChecks: Could not parse locale {0}. Exception: {1}", text, ex2.ToString());
			}
			catch (OverflowException ex3)
			{
				ULS.SendTraceTag(2486920u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "SPAppLanguagePrerequisite: RunLanguagePreRequisiteChecks: Could not parse locale {0}. Exception: {1}", text, ex3.ToString());
			}
		}
		base.SupportedLocales = new ReadOnlyCollection<int>(list);
		base.License = new OfficeLicense();
		object objValue = listItem[SPBuiltInFieldId.Created_x0020_Date];
		base.License.AppearanceDate = (DateTime)SPFieldDateTime.GetDateTimeFromObject(listItem.ParentList.ParentWeb, SPDateFormat.DateTime, objValue, bToUtc: false);
		Uri uri = new Uri(listItem.Web.Url, UriKind.Absolute);
		string leftPart = uri.GetLeftPart(UriPartial.Authority);
		base.ThumbnailUrl = SPCorporateCuratedGalleryHelper.GetImageUrl(listItem, clientWeb, GuidConstants.ThumbnailUrlFieldID, leftPart);
		if (!SPCorporateCuratedGalleryHelper.TryReadGuidFromField(listItem, GuidConstants.ProductIDFieldID, out var guid))
		{
			string text2 = listItem[GuidConstants.ProductIDFieldID] as string;
			ULS.SendTraceTag(1710280u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid Product ID {0}", text2);
			throw new SPException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidProductID", text2));
		}
		base.ProductId = guid;
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled(listItem.Web.Site.SiteSubscription, listItem.Web))
		{
			bool? flag = listItem[GuidConstants.IsClientSideSolutionFieldID] as bool?;
			base.IsClientSideSolution = flag.HasValue && flag.Value;
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
			{
				bool? flag2 = listItem[GuidConstants.PackageDefaultSkipFeatureDeploymentFieldID] as bool?;
				base.PackageDefaultSkipFeatureDeployment = flag2.HasValue && flag2.Value;
			}
			if (!SPKillSwitch.IsActivated(AlmRestKillSwitch, "8/23/2017", "Kill switch for the changes for ALM via REST"))
			{
				currentListItem = listItem;
			}
		}
	}

	private static void CheckContentType(SPListItem listItem)
	{
		if (!SPCorporateCuratedGalleryHelper.CheckContentType(listItem, "0x01010C"))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGallery_InvalidContentType"));
		}
	}

	[ClientCallableMethod(Name = "Deploy", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Deploy(bool skipFeatureDeployment)
	{
		if (base.IsClientSideSolution)
		{
			EnsureListItemFromCurrentContextWeb();
			if (skipFeatureDeployment)
			{
				if (!IsPackageDefaultSkipFeatureDeployment)
				{
					throw new ArgumentException("Package does not have SkipFeatureDeployment set to true");
				}
				SkipFeatureDeployment = true;
			}
			else
			{
				SkipFeatureDeployment = false;
			}
			Deployed = true;
			if (!SPKillSwitch.IsActivated(DeployCurrentVersionKillSwitch, "11/14/2017", "Kill switch for the ALM deploy fix"))
			{
				CurrentVersionDeployed = true;
			}
			Update();
			return;
		}
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(Name = "Retract", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Retract()
	{
		if (base.IsClientSideSolution)
		{
			EnsureListItemFromCurrentContextWeb();
			SkipFeatureDeployment = false;
			Deployed = false;
			CurrentVersionDeployed = false;
			Update();
			return;
		}
		throw new InvalidOperationException();
	}

	[ClientCallableMethod(Name = "Install", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Install()
	{
		if (!SPKillSwitch.IsActivated(InstallAppWithoutContextKillSwitch, "2/8/2018", "InstallAppWithoutContext"))
		{
			Install(SPContext.Current.Web, allowLegacyApps: true);
			return;
		}
		string text;
		if (base.IsClientSideSolution)
		{
			string appIdentifier = Guid.NewGuid().ToString("D");
			SPInternalAppPrincipalCreationParameters creationParameters = new SPInternalAppPrincipalCreationParameters(appIdentifier, base.Title);
			SPAppPrincipal sPAppPrincipal = SPAppPrincipalManager.GetManager(SPContext.Current.Web).CreateAppPrincipal(creationParameters);
			text = sPAppPrincipal.AppPrincipalInfo.Name;
		}
		else
		{
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(SPContext.Current.Web);
			string permissionXml;
			AppPrincipalDefinition appInfoFromAppMetadataDetail = AppPrincipalHelper.GetAppInfoFromAppMetadataDetail(base.Title, base.PermissionsXML, out permissionXml);
			SPAppPrincipal sPAppPrincipal2 = null;
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps) || appInfoFromAppMetadataDetail.InternalApp)
			{
				SPAppPrincipalInfo appPrincipalInfo = AppPrincipalHelper.GetAppPrincipalInfo(appInfoFromAppMetadataDetail, SPContext.Current.Web, appRegistrationAdmin, createNewApp: true);
				text = appPrincipalInfo.Name;
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
				{
					sPAppPrincipal2 = appPrincipalInfo.ToAppPrincipal(SPServiceContext.Current);
				}
			}
			else
			{
				text = appInfoFromAppMetadataDetail.AppId;
				SPAppPrincipalIdentifier appPrincipalIdentifier = SPAppPrincipalIdentifier.Create(appInfoFromAppMetadataDetail.AppId, SPAppPrincipalIdentityProvider.External, SPServiceContext.Current);
				sPAppPrincipal2 = SPMarketplaceAppPrincipalManager.GetManager(SPContext.Current.Web).LookupAppPrincipalOrCreateUsingMarketplaceData(appPrincipalIdentifier);
				SPAppPrincipalInfo sPAppPrincipalInfo;
				if (sPAppPrincipal2 == null)
				{
					sPAppPrincipalInfo = null;
					ULS.SendTraceTag(34412436u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "appPrincipal is null");
					throw new InvalidOperationException("AppPrincipal not found or created");
				}
				sPAppPrincipalInfo = sPAppPrincipal2.AppPrincipalInfo;
				if (appInfoFromAppMetadataDetail.AllowAppOnlyPolicy && sPAppPrincipalInfo != null)
				{
					AppPrincipalHelper.UpdateAppOnlyPolicy(sPAppPrincipalInfo, SPContext.Current.Web, base.ProductId, permissionXml);
				}
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
			{
				GrantAppPermissionsToProviders(permissionXml, text, sPAppPrincipal2, appRegistrationAdmin);
			}
		}
		MarketplaceUtilities.TriggerAppInstall(SPContext.Current.Web, base.ID, base.Catalog, text, isUpgrade: false, CultureInfo.InvariantCulture);
	}

	internal void Install(SPWeb web, bool allowLegacyApps)
	{
		string text;
		if (base.IsClientSideSolution)
		{
			string appIdentifier = Guid.NewGuid().ToString("D");
			SPInternalAppPrincipalCreationParameters creationParameters = new SPInternalAppPrincipalCreationParameters(appIdentifier, base.Title);
			SPAppPrincipal sPAppPrincipal = SPAppPrincipalManager.GetManager(web).CreateAppPrincipal(creationParameters);
			text = sPAppPrincipal.AppPrincipalInfo.Name;
		}
		else
		{
			if (!allowLegacyApps)
			{
				throw new InvalidOperationException();
			}
			AppRegistrationAdmin appRegistrationAdmin = new AppRegistrationAdmin(web);
			string permissionXml;
			AppPrincipalDefinition appInfoFromAppMetadataDetail = AppPrincipalHelper.GetAppInfoFromAppMetadataDetail(base.Title, base.PermissionsXML, out permissionXml);
			SPAppPrincipal sPAppPrincipal2 = null;
			if (!VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps) || appInfoFromAppMetadataDetail.InternalApp)
			{
				SPAppPrincipalInfo appPrincipalInfo = AppPrincipalHelper.GetAppPrincipalInfo(appInfoFromAppMetadataDetail, web, appRegistrationAdmin, createNewApp: true);
				text = appPrincipalInfo.Name;
				if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
				{
					sPAppPrincipal2 = appPrincipalInfo.ToAppPrincipal(SPServiceContext.Current);
				}
			}
			else
			{
				text = appInfoFromAppMetadataDetail.AppId;
				SPAppPrincipalIdentifier appPrincipalIdentifier = SPAppPrincipalIdentifier.Create(appInfoFromAppMetadataDetail.AppId, SPAppPrincipalIdentityProvider.External, SPServiceContext.Current);
				sPAppPrincipal2 = SPMarketplaceAppPrincipalManager.GetManager(web).LookupAppPrincipalOrCreateUsingMarketplaceData(appPrincipalIdentifier);
				SPAppPrincipalInfo sPAppPrincipalInfo;
				if (sPAppPrincipal2 == null)
				{
					sPAppPrincipalInfo = null;
					ULS.SendTraceTag(36230559u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "appPrincipal is null");
					throw new InvalidOperationException("AppPrincipal not found or created");
				}
				sPAppPrincipalInfo = sPAppPrincipal2.AppPrincipalInfo;
				if (appInfoFromAppMetadataDetail.AllowAppOnlyPolicy && sPAppPrincipalInfo != null)
				{
					AppPrincipalHelper.UpdateAppOnlyPolicy(sPAppPrincipalInfo, web, base.ProductId, permissionXml);
				}
			}
			if (VariantConfiguration.IsExpFeatureToggleEnabled(SPContext.Current, ExpFeatureId.SppplatALMChangesForLegacyApps))
			{
				GrantAppPermissionsToProviders(permissionXml, text, sPAppPrincipal2, appRegistrationAdmin);
			}
		}
		MarketplaceUtilities.TriggerAppInstall(web, base.ID, base.Catalog, text, isUpgrade: false, CultureInfo.InvariantCulture);
	}

	private void GrantAppPermissionsToProviders(string permissionXml, string appId, SPAppPrincipal appPrincipal, AppRegistrationAdmin appReg)
	{
		if (string.IsNullOrEmpty(permissionXml))
		{
			ULS.SendTraceTag(36227025u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "No permissions are being added");
			return;
		}
		if (string.IsNullOrEmpty(appId))
		{
			ULS.SendTraceTag(36227026u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "appId is null or empty, cannot add permissions");
			throw new InvalidOperationException("AppPrincipal not found or created");
		}
		if (appPrincipal == null)
		{
			ULS.SendTraceTag(36227027u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Unexpected, "appPrincipal is null, cannot addd permissions");
			throw new InvalidOperationException("AppPrincipal not found or created");
		}
		XElement xePermissionRequests;
		ReadOnlyCollection<SPAppPermissionProvider> providers = AppPrincipalHelper.CreateProviders(appId, permissionXml, bindGrantDelegatesWithoutUI: true, out xePermissionRequests);
		AppPrincipalHelper.GrantPermissionToProviders(providers, appPrincipal, appReg, addTenantScopedPermissions: false);
	}

	private static SPAppPrincipalInfo CreateAppPrincipal(SPWeb web, AppPrincipalDefinition appPrincipalDefinition)
	{
		SecureString clientSecret = null;
		if (!string.IsNullOrEmpty(appPrincipalDefinition.AppSecret))
		{
			clientSecret = SPSecureString.FromString(appPrincipalDefinition.AppSecret);
		}
		return SPAppPrincipalPermissionsManager.CreateAppPrincipal(web, appPrincipalDefinition.AppId, appPrincipalDefinition.Title, SPAppPrincipalInfo.ParseCommaSeparatedEndpointAuthorities(appPrincipalDefinition.AppRealm), appPrincipalDefinition.AppRedirectUrl, appPrincipalDefinition.InternalApp, clientSecret, appPrincipalDefinition.AutoDeployedApp);
	}

	private void UpdateAppOnlyPolicy(SPAppPrincipalInfo appPrincipalInfo, string fullPermissionXml)
	{
		SPAppPrincipalPermissionsManager sPAppPrincipalPermissionsManager = new SPAppPrincipalPermissionsManager(SPContext.Current.Web);
		bool flag = false;
		if (SPAppApprovalUtility.IsAppPermissionRequestFlowEnabled(SPContext.Current))
		{
			flag = SPAppApprovalUtility.IsAppTenantRightRequestApproved(base.ProductId, fullPermissionXml, SPContext.Current.Web);
			ULS.SendTraceTag(24511105u, ULSCat.msoulscat_WSS_AppAuth, ULSTraceLevel.Medium, "Tenant rights request auto approved in GrantAppAccess(): {0}", flag);
		}
		sPAppPrincipalPermissionsManager.UpdateAppOnlyPolicyCore(appPrincipalInfo, allowAppOnlyPolicy: true, flag);
	}

	[ClientCallableMethod(Name = "Uninstall", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Uninstall()
	{
		IList<SPAppInstance> appInstancesByProductId = SPContext.Current.Web.GetAppInstancesByProductId(base.ProductId);
		foreach (SPAppInstance item in appInstancesByProductId)
		{
			item.Uninstall();
		}
	}

	[ClientCallableMethod(Name = "Upgrade", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Upgrade()
	{
		IList<SPAppInstance> appInstancesByProductId = SPContext.Current.Web.GetAppInstancesByProductId(base.ProductId);
		foreach (SPAppInstance item in appInstancesByProductId)
		{
			if (item.Status == SPAppInstanceStatus.Installed && item.App.Version < base.VersionObject)
			{
				MarketplaceUtilities.TriggerAppInstall(SPContext.Current.Web, base.ID, SPAppMetadataCatalogType.Corporate, item.AppPrincipalId, isUpgrade: true, CultureInfo.InvariantCulture);
			}
		}
	}

	[ClientCallableMethod(Name = "Remove", ClientLibraryTargets = ClientLibraryTargets.RESTful, IsBeta = true)]
	internal void Remove()
	{
		if (currentListItem != null)
		{
			EnsureListItemFromCurrentContextWeb();
			currentListItem.Delete();
			return;
		}
		throw new FileNotFoundException();
	}

	private void EnsureListItemFromCurrentContextWeb()
	{
		if (currentListItem == null || SPContext.Current.Web.ID != currentListItem.Web.ID || SPContext.Current.Web.Site.ID != currentListItem.Web.Site.ID)
		{
			throw new UnauthorizedAccessException("Deployment can only be done in the context of an app catalog web");
		}
	}

	private void Update()
	{
		if (currentListItem != null)
		{
			currentListItem.Update();
		}
	}
}
