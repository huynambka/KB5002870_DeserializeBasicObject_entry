using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Security.Permissions;
using System.Text;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Security;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

[SharePointPermission(SecurityAction.LinkDemand, ObjectModel = true)]
internal sealed class SPCorporateCatalogEventReceiver : SPItemEventReceiver
{
	private static readonly Guid AcquireCorrectAppCatalogKillSwitch = new Guid("{CC5107E3-2CA4-4941-B947-3A0F410135A8}");

	private static readonly Guid ShowTrustDialogOnVersionUpgradeKillSwitch = new Guid("{C251AF88-F025-4B85-A4AF-1A5371C7DB98}");

	private static readonly Guid flightExtensionsKillSwitch = new Guid("{BC3F84E2-A761-4BED-9965-5AF9E7CBEC32}");

	private static readonly Guid UseComponentMetadataRacerInterfaceKillSwitch = new Guid("66F8F1F4-1EFF-4596-9827-6370EAFC78F7");

	private static readonly Guid revertDeployIfWritingComponentsFails = new Guid("{67A83D40-7649-4D71-A546-6319230FC414}");

	private static readonly Guid killAppParsingForSecurity = new Guid("{7EB6F453-4EB0-453F-A98C-748E6A7E8FC4}");

	private static readonly string ClientSideComponentManifestDeserializerClassName = "SPClientSideComponentManifestDeserializer";

	private static readonly string SPSiteCollectionAppCatalogProviderClassName = "SPSiteCollectionAppCatalogProvider";

	private static readonly string SPTenantAppCatalogProviderClassName = "SPTenantAppCatalogProvider";

	internal static readonly string WebApiPermissionRequestsListUrl = "Lists/WebApiPermissionRequests";

	public override void ItemAdded(SPItemEventProperties properties)
	{
		base.ItemAdded(properties);
		HandleItemAddedOrUpdated(properties.ListItem, categoryChanged: true, addingPackage: true, isDeploying: false, beforeIsDeployed: false, beforeIsCurrentVersionDeployed: false);
	}

	private void CancelEventReceiver(SPItemEventProperties properties)
	{
		properties.Status = SPEventReceiverStatus.CancelWithError;
		properties.ErrorMessage = string.Empty;
		ULS.SendTraceTag(35689094u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Killing the app event receiver for security issue ICM:59114656");
	}

	public override void ItemAdding(SPItemEventProperties properties)
	{
		if (SPKillSwitch.IsActivated(killAppParsingForSecurity, "02/04/2018", "Kill package parsing because of security issue"))
		{
			CancelEventReceiver(properties);
			return;
		}
		base.ItemAdding(properties);
		if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && IsSiteCollectionAppCatalog(properties.Web))
		{
			EnsureSiteCollectionCatalogEnabledForSite(properties);
			EnsureUserHasManagePermissionsRights(properties);
		}
	}

	private static void EnsureSiteCollectionCatalogEnabledForSite(SPItemEventProperties properties)
	{
		SPTenantCorporateCatalogAccessor sPTenantCorporateCatalogAccessor = new SPTenantCorporateCatalogAccessor(properties.Web);
		if (!sPTenantCorporateCatalogAccessor.IsSiteCollectionAppCatalogApproved(disableCache: false, properties.Site.ID))
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogNotApprovedError");
			ULS.SendTraceTag(25207510u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Action failed because the site collection app catalog is not enabled for this site");
		}
	}

	private static void EnsureUserHasManagePermissionsRights(SPItemEventProperties properties)
	{
		if (!properties.Web.DoesUserHavePermissions(SPBasePermissions.ManageWeb))
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString("ClientSideApplication_SiteCollectionAppCatalogWebManagePermissionRequired");
			ULS.SendTraceTag(25207511u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Unexpected, "Action failed because the user requires manage web permissions to upload to the site collection app catalog");
		}
	}

	public override void ItemUpdating(SPItemEventProperties properties)
	{
		if (SPKillSwitch.IsActivated(killAppParsingForSecurity, "02/04/2018", "Kill package parsing because of security issue"))
		{
			CancelEventReceiver(properties);
			return;
		}
		base.ItemUpdating(properties);
		if (!SPKillSwitch.IsActivated(SPCorporateCatalogAccessorBase.SiteCollectionCatalogKillSwitch, "10/31/2016", "Enable site collection app catalog") && IsSiteCollectionAppCatalog(properties.Web))
		{
			EnsureSiteCollectionCatalogEnabledForSite(properties);
			EnsureUserHasManagePermissionsRights(properties);
			if (properties.Status == SPEventReceiverStatus.CancelWithError)
			{
				return;
			}
		}
		if (string.Compare(properties.AfterProperties["IsAutoHostedApp"].ToString(), properties.BeforeProperties["IsAutoHostedApp"].ToString(), StringComparison.CurrentCulture) != 0)
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentCulture, "CorpCuratedGalleryException_InvalidOperationToUpdateIsAutohostedApp");
			return;
		}
		string a = properties.BeforeProperties["AppVersion"] as string;
		string text = properties.AfterProperties["AppVersion"] as string;
		if (!string.Equals(a, text, StringComparison.Ordinal) && !IsValidVersionFormat(text))
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidVersion", text);
			return;
		}
		string value = properties.BeforeProperties["vti_title"] as string;
		string text2 = properties.AfterProperties["vti_title"] as string;
		if (!string.IsNullOrWhiteSpace(value) && string.IsNullOrWhiteSpace(text2))
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidTitle", text2);
			return;
		}
		string value2 = properties.BeforeProperties["AppMetadataLocale"] as string;
		string text3 = properties.AfterProperties["AppMetadataLocale"] as string;
		if (!string.IsNullOrEmpty(value2) && string.IsNullOrEmpty(text3))
		{
			properties.Status = SPEventReceiverStatus.CancelWithError;
			properties.ErrorMessage = SPResource.GetString(CultureInfo.CurrentUICulture, "CorpCuratedGalleryException_InvalidAppMetadataLocale", text3);
		}
	}

	public override void ItemUpdated(SPItemEventProperties properties)
	{
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AppUpdateEvent", TaggingUtilities.ReserveTag(19199839u), TaggingUtilities.ReserveTag(19199840u), TaggingUtilities.ReserveTag(19199841u));
		try
		{
			base.ItemUpdated(properties);
			string a = properties.BeforeProperties["SharePointAppCategory"] as string;
			string b = properties.AfterProperties["SharePointAppCategory"] as string;
			SPListItem listItem = properties.ListItem;
			bool isDeploying = false;
			bool result = false;
			bool result2 = false;
			if (!SPKillSwitch.IsActivated(revertDeployIfWritingComponentsFails, "1/19/2018", "When a failure occurs while deploying revert the deploy"))
			{
				if (!bool.TryParse(properties.BeforeProperties["IsClientSideSolutionDeployed"] as string, out result))
				{
					result = false;
				}
				if (!bool.TryParse(properties.AfterProperties["IsClientSideSolutionDeployed"] as string, out var result3))
				{
					result3 = false;
				}
				if (!bool.TryParse(properties.BeforeProperties["IsClientSideSolutionCurrentVersionDeployed"] as string, out result2))
				{
					result2 = false;
				}
				if (!bool.TryParse(properties.AfterProperties["IsClientSideSolutionCurrentVersionDeployed"] as string, out var result4))
				{
					result4 = false;
				}
				isDeploying = result != result3 || result2 != result4;
			}
			HandleItemAddedOrUpdated(listItem, !string.Equals(a, b, StringComparison.OrdinalIgnoreCase), addingPackage: false, isDeploying, result, result2);
			if (IsThirdPartyFlightEnabled(properties) && bool.TryParse(properties.AfterProperties["IsClientSideSolution"].ToString(), out var result5) && result5 && properties.BeforeProperties["IsAppPackageEnabled"] != null && bool.TryParse(properties.BeforeProperties["IsAppPackageEnabled"].ToString(), out var result6) && properties.AfterProperties["IsAppPackageEnabled"] != null && bool.TryParse(properties.AfterProperties["IsAppPackageEnabled"].ToString(), out var result7) && result6 != result7)
			{
				if (!Guid.TryParse(properties.AfterProperties["AppProductID"].ToString(), out var result8))
				{
					sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(19199842u), "Solution ID not available", new Dictionary<string, object> { { "SolutionId", result8 } });
					ULS.SendTraceTag(19199843u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "Unable to parse valid GUID from list item solution ID {0}", result8);
					return;
				}
				SPUserEngagement.WriteLog("EnableDisablePackage", new Dictionary<string, object>
				{
					{ "SolutionId", result8 },
					{ "Enable", result7 }
				});
				IClientSideThirdPartyComponentProvider appCatalog = GetAppCatalog(properties.Web);
				if (result7)
				{
					appCatalog.EnableSolutionComponents(result8);
				}
				else
				{
					appCatalog.DisableSolutionComponents(result8);
				}
			}
			sPReliabilityMonitor.Success();
		}
		catch (Exception ex)
		{
			sPReliabilityMonitor.UnexpectedFailure(TaggingUtilities.ReserveTag(19199872u), ex);
			throw;
		}
	}

	private bool DoesNewerDeployedSolutionExist(SPList list, SPListItem solutionItem, string solutionId)
	{
		SPQuery query = BuildProductIdQuery(solutionId);
		SPListItemCollection items = list.GetItems(query);
		foreach (SPListItem item in items)
		{
			if ((DateTime)item[SPBuiltInFieldId.Created] > (DateTime)solutionItem[SPBuiltInFieldId.Created] && item[GuidConstants.IsClientSideSolutionDeployedFieldID] != null && (bool)item[GuidConstants.IsClientSideSolutionDeployedFieldID])
			{
				return true;
			}
		}
		return false;
	}

	public override void ItemDeleting(SPItemEventProperties properties)
	{
		string text = properties.ListItem["AppProductID"] as string;
		SPUserEngagement.WriteLog("DeletePackage", new Dictionary<string, object> { { "ProductId", text } });
		if (!IsThirdPartyFlightEnabled(properties))
		{
			return;
		}
		base.ItemDeleting(properties);
		bool flag = SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.EnforceUniquePackagesKillSwitch, "6/29/2017", "Ensure that packages can only be uploaded once for client side solutions") || (properties.ListItem[GuidConstants.IsClientSideSolutionFieldID] != null && (bool)properties.ListItem[GuidConstants.IsClientSideSolutionFieldID] && properties.ListItem[GuidConstants.IsClientSideSolutionDeployedFieldID] != null && (bool)properties.ListItem[GuidConstants.IsClientSideSolutionDeployedFieldID]);
		if (flag && !SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.EnforceUniquePackagesKillSwitch, "6/29/2017", "Ensure that packages can only be uploaded once for client side solutions") && properties.ListItem[GuidConstants.UniqueSolutionIdFieldID] == null && DoesNewerDeployedSolutionExist(properties.List, properties.ListItem, text))
		{
			flag = false;
		}
		if (SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.ClientSideAssetUploadKillSwitch, "9/8/2017", "Kill switch for the turn on the client side asset upload to app catalog."))
		{
			if (flag)
			{
				string convertedSolutionId = Guid.Parse(text).ToString("D");
				IClientSideThirdPartyComponentProvider appCatalog = GetAppCatalog(properties.Web);
				appCatalog.RemoveTenantClientComponents(convertedSolutionId);
			}
			else
			{
				ULS.SendTraceTag(23951063u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Not deleting components for solutionId {0}", text);
			}
			return;
		}
		IClientSideThirdPartyComponentProvider appCatalog2 = GetAppCatalog(properties.Web);
		string text2 = Guid.Parse(text).ToString("D");
		if (flag)
		{
			appCatalog2.RemoveTenantClientComponents(text2);
		}
		else
		{
			ULS.SendTraceTag(24920085u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Not deleting components for solutionId {0}", text);
		}
		appCatalog2.DeleteSolutionAssetFolder(properties.Web, text2);
	}

	internal static void PromoteProperties(SPListItem listItem, Stream packageStream, bool addingPackage)
	{
		ULS.SendTraceTag(2097411u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Promoting properties from App package.");
		SPAppPackageHelper sPAppPackageHelper = new SPAppPackageHelper(listItem.Web.Site.CompatibilityLevel);
		try
		{
			sPAppPackageHelper.LoadPackage(packageStream);
			if (!IsThirdPartyFlightEnabled(listItem) && sPAppPackageHelper.IsClientSideSolution)
			{
				ULS.SendTraceTag(19732568u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Client side app packages not available");
				throw new AppPackageValidationException();
			}
			if (!SPClientSideFrameworkFlights.IsWebApiPermissionRequestsFlightEnabled(listItem.Web.Site) && sPAppPackageHelper.WebApiPermissionRequests.Count > 0)
			{
				ULS.SendTraceTag(25216649u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Web Api Permission Requests are disabled");
				throw new AppPackageValidationException();
			}
			if (!SPKillSwitch.IsActivated(flightExtensionsKillSwitch, "5/12/2017", "Flight SPFX extensions") && sPAppPackageHelper.IsClientSideSolution)
			{
				if (!SPClientSideFrameworkFlights.IsClientSideExtensionsEnabled(listItem.Web))
				{
					if (!SPKillSwitch.IsActivated(UseComponentMetadataRacerInterfaceKillSwitch, "06/07/2017", "Use IClientSideComponentMetadata interface."))
					{
						foreach (IClientSideComponentMetadata clientSideComponent in sPAppPackageHelper.ClientSideComponents)
						{
							if (clientSideComponent.Type == SPClientSideComponentType.Extension)
							{
								throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPExperimentalFeatureExceptionMessage"));
							}
						}
					}
					else
					{
						foreach (SPClientSideComponentMetadata clientSideComponent2 in sPAppPackageHelper.ClientSideComponents)
						{
							if (clientSideComponent2.Type == SPClientSideComponentType.Extension)
							{
								throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPExperimentalFeatureExceptionMessage"));
							}
						}
					}
				}
				if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.EnforceUniquePackagesKillSwitch, "6/29/2017", "Ensure that packages can only be uploaded once for client side solutions"))
				{
					listItem[GuidConstants.UniqueSolutionIdFieldID] = sPAppPackageHelper.ProductID.ToString();
				}
			}
		}
		catch (AppPackageValidationException)
		{
			throw;
		}
		catch (Exception ex2)
		{
			string empty = string.Empty;
			empty = SPResourcePath.GetDecodedUrlOrDefault(listItem.File.Path);
			ULS.SendTraceTag(2421069u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Invalid SharePoint App package {0}. Error: {1}", empty, ex2.Message);
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageInvalidWithErrorMessage", ex2.Message), ex2);
		}
		listItem[GuidConstants.ProductIDFieldID] = sPAppPackageHelper.ProductID;
		listItem[GuidConstants.VersionFieldID] = sPAppPackageHelper.Version.ToString();
		listItem[GuidConstants.AppSubtypeIDFieldID] = (int)sPAppPackageHelper.AppSubtype;
		SPUserEngagement.WriteLog("AddOrUpdatePackage", new Dictionary<string, object>
		{
			{ "Added", addingPackage },
			{ "ProductId", sPAppPackageHelper.ProductID }
		});
		SPAppTitleInfo titleInfo = sPAppPackageHelper.TitleInfo;
		int language = (int)listItem.Web.Language;
		int locale = 0;
		listItem[GuidConstants.TitleInfoFieldID] = titleInfo.ToJson();
		UpdateSupportedLocales(listItem, sPAppPackageHelper.SupportedLocaleIds);
		if (!TryGetAppMetadataLocale(listItem, out locale))
		{
			IList<int> languageSupportedOnServer = GetLanguageSupportedOnServer(listItem.Web.Site, titleInfo.Languages);
			locale = ((!languageSupportedOnServer.Contains(language) && languageSupportedOnServer.Count != 0) ? languageSupportedOnServer[0] : language);
			listItem[GuidConstants.MetadataLocaleFieldID] = locale;
		}
		string title = titleInfo.GetTitle(locale);
		if (!string.IsNullOrWhiteSpace(title))
		{
			listItem[GuidConstants.TitleFieldID] = title;
		}
		else
		{
			ULS.SendTraceTag(2376738u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot find title for in the current language {0}, also default title is absent. Skip updating app title.", locale);
		}
		if (IsThirdPartyFlightEnabled(listItem))
		{
			SPUserEngagement.WriteLog("UploadPackage", new Dictionary<string, object>
			{
				{ "ProductId", sPAppPackageHelper.ProductID },
				{ "PackageType", sPAppPackageHelper.IsClientSideSolution }
			});
			listItem[GuidConstants.SupportUrlFieldID] = sPAppPackageHelper.SupportPageUrl;
			if (sPAppPackageHelper.IsClientSideSolution)
			{
				listItem[GuidConstants.IsClientSideSolutionFieldID] = true;
				listItem[GuidConstants.PackageDefaultSkipFeatureDeploymentFieldID] = sPAppPackageHelper.PackageDefaultSkipFeatureDeployment;
				if (sPAppPackageHelper.ClientSideComponents == null)
				{
					return;
				}
				HashSet<string> hashSet = new HashSet<string>();
				foreach (IClientSideComponentMetadata clientSideComponent3 in sPAppPackageHelper.ClientSideComponents)
				{
					try
					{
						SPClientSideManifestType sPClientSideManifestType = clientSideComponent3.ManifestType;
						uint num = clientSideComponent3.ManifestVersion;
						if (num == 0 && sPClientSideManifestType == SPClientSideManifestType.Unknown)
						{
							num = 2u;
							sPClientSideManifestType = SPClientSideManifestType.Component;
						}
						IClientSideComponentManifestDeserializer clientSideComponentManifestDeserializer = null;
						clientSideComponentManifestDeserializer = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideComponentManifestDeserializer() : RacerUtility.Instantiate<IClientSideComponentManifestDeserializer>(ClientSideComponentManifestDeserializerClassName, "SPCorporateCatalogEventReceiver.PromoteProperties"));
						SPClientSideComponentManifest sPClientSideComponentManifest = clientSideComponentManifestDeserializer.Deserialize(clientSideComponent3.Manifest, clientSideComponent3.Type, sPClientSideManifestType, num);
						foreach (string externalUrlDomain in sPClientSideComponentManifest.ExternalUrlDomains)
						{
							hashSet.Add(externalUrlDomain);
						}
					}
					catch (Exception ex3)
					{
						ULS.SendTraceTag(22062220u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "[SPCorporateCatalogEventReceiver.PromoteProperties] Component with id '{0}' has an invalid manifest. Exception: {1}", clientSideComponent3.Id, ex3);
					}
				}
				StringBuilder stringBuilder = new StringBuilder();
				bool flag = true;
				foreach (string item in hashSet)
				{
					if (flag)
					{
						flag = false;
					}
					else
					{
						stringBuilder.Append(" ; ");
					}
					stringBuilder.Append(item);
				}
				listItem[GuidConstants.ExternalContentDomainsFieldID] = stringBuilder.ToString();
				if (SPClientSideFrameworkFlights.IsWebApiPermissionRequestsFlightEnabled(listItem.Web.Site))
				{
					listItem[GuidConstants.WebApiPermissionRequestsFieldID] = sPAppPackageHelper.WebApiPermissionRequests.Count > 0;
				}
				return;
			}
		}
		listItem[GuidConstants.PrerequisitesFieldID] = sPAppPackageHelper.Prerequisites;
		listItem[GuidConstants.AppPermissionXMLFieldID] = sPAppPackageHelper.AppPermissionRequests;
		listItem[GuidConstants.IsAutoHostedAppFieldID] = sPAppPackageHelper.IsAutohostedApp;
	}

	private static SPQuery BuildProductIdQuery(string productId)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<Where><Eq><FieldRef ID='");
		stringBuilder.Append("{031CD33C-6486-4B08-AF1B-8D2B05EB3854}");
		stringBuilder.Append("' Type='Guid' />");
		stringBuilder.Append("<Value Type='Guid'>");
		stringBuilder.Append(productId.ToString());
		stringBuilder.Append("</Value>");
		stringBuilder.Append("</Eq></Where>");
		SPQuery sPQuery = new SPQuery();
		sPQuery.Query = stringBuilder.ToString();
		return sPQuery;
	}

	private static void UpdateSupportedLocales(SPListItem listItem, ReadOnlyCollection<int> supportedLocaleIds)
	{
		if (listItem == null)
		{
			throw new ArgumentNullException("listItem");
		}
		SPFieldMultiChoiceValue sPFieldMultiChoiceValue = new SPFieldMultiChoiceValue();
		if (supportedLocaleIds != null)
		{
			foreach (int supportedLocaleId in supportedLocaleIds)
			{
				sPFieldMultiChoiceValue.Add(supportedLocaleId.ToString(CultureInfo.InvariantCulture));
			}
		}
		listItem[GuidConstants.AppSupportedLocalesFieldID] = sPFieldMultiChoiceValue;
		ULS.SendTraceTag(2480130u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Verbose, "Supported locales: {0}", sPFieldMultiChoiceValue.ToString());
	}

	private static IList<int> GetLanguageSupportedOnServer(SPSite site, IList<int> languageIds)
	{
		SPLanguageCollection globalInstalledLanguages = SPLanguageSettings.GetGlobalInstalledLanguages(site.CompatibilityLevel);
		IList<int> list = new List<int>();
		foreach (SPLanguage item in globalInstalledLanguages)
		{
			if (languageIds.Contains(item.LCID))
			{
				list.Add(item.LCID);
			}
		}
		return list;
	}

	private static bool TryGetAppMetadataLocale(SPListItem listItem, out int locale)
	{
		locale = 0;
		string text = listItem[GuidConstants.MetadataLocaleFieldID] as string;
		if (!string.IsNullOrWhiteSpace(text) && int.TryParse(text, out locale) && locale >= 0)
		{
			return true;
		}
		return false;
	}

	internal void HandleItemAddedOrUpdated(SPListItem listItem, bool categoryChanged, bool addingPackage, bool isDeploying, bool beforeIsDeployed, bool beforeIsCurrentVersionDeployed)
	{
		if (SPKillSwitch.IsActivated(killAppParsingForSecurity, "02/04/2018", "Kill package parsing because of security issue"))
		{
			ULS.SendTraceTag(35689095u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Killing the app event receiver for security issue ICM:59114656");
			return;
		}
		if (categoryChanged)
		{
			UpdateCategory(listItem);
		}
		bool flag = true;
		bool flag2 = false;
		bool flag3 = false;
		bool eventFiringEnabled = base.EventFiringEnabled;
		using SPReliabilityMonitor sPReliabilityMonitor = new SPReliabilityMonitor("AppPackageUpload", TaggingUtilities.ReserveTag(18903951u), TaggingUtilities.ReserveTag(18903952u), TaggingUtilities.ReserveTag(18903953u), SPLogType.Diagnostic);
		string text = string.Empty;
		try
		{
			text = SPResourcePath.GetDecodedUrlOrDefault(listItem.File.Path);
			using (Stream stream = listItem.File.OpenBinaryStream())
			{
				string text2 = SPCorporateCuratedGalleryHelper.CalculateHash(stream);
				string b = listItem[GuidConstants.AppPackageHashFieldID] as string;
				if (!string.Equals(text2, b, StringComparison.Ordinal))
				{
					ULS.SendTraceTag(2097412u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "App package '{0}' has been changed.", text);
					flag2 = true;
					listItem[GuidConstants.AppPackageHashFieldID] = text2;
					listItem[GuidConstants.IsValidAppPackageFieldID] = true;
					if (IsThirdPartyFlightEnabled(listItem))
					{
						listItem[GuidConstants.AppPackageErrorMessageFieldID] = AppPackageErrorMessageBuilder.BuildNoErrorsMessage();
						if (!SPKillSwitch.IsActivated(ShowTrustDialogOnVersionUpgradeKillSwitch, "5/3/2017", "Show trust dialog on version upgrade kill switch") && listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] != null)
						{
							listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] = false;
						}
					}
					if (stream.CanSeek)
					{
						stream.Seek(0L, SeekOrigin.Begin);
						PromoteProperties(listItem, stream, addingPackage);
					}
					else
					{
						flag3 = true;
					}
				}
				else
				{
					flag = false;
					ULS.SendTraceTag(2097413u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "App package '{0}' has not been changed. Skip property promotion.", text);
					string text3 = listItem[GuidConstants.TitleInfoFieldID] as string;
					if (string.IsNullOrWhiteSpace(text3))
					{
						ULS.SendTraceTag(2421070u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "There is no title info for App package '{0}'.", text);
					}
					else
					{
						SPAppTitleInfo sPAppTitleInfo = SPAppTitleInfo.CreateFromJson(text3);
						int locale = 0;
						if (TryGetAppMetadataLocale(listItem, out locale))
						{
							string title = sPAppTitleInfo.GetTitle(locale);
							string b2 = listItem[GuidConstants.TitleFieldID] as string;
							if (!string.IsNullOrWhiteSpace(title) && !string.Equals(title, b2, StringComparison.CurrentCulture))
							{
								listItem[GuidConstants.TitleFieldID] = title;
								flag2 = true;
							}
						}
						else
						{
							ULS.SendTraceTag(2376739u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "The locale field value of App package '{0}' is invalid.", text);
						}
					}
				}
				HandleWriteComponent(listItem);
			}
			if (flag3)
			{
				using Stream packageStream = listItem.File.OpenBinaryStream();
				PromoteProperties(listItem, packageStream, addingPackage);
			}
			if (flag2)
			{
				base.EventFiringEnabled = false;
				listItem.SystemUpdate();
				ULS.SendTraceTag(2097414u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successfully promoted properties from App package '{0}'.", text);
			}
			sPReliabilityMonitor.Success();
		}
		catch (SPDuplicateValuesFoundException ex)
		{
			ULS.SendTraceTag(23951064u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught a duplicate value exception while updating the properties of SharePoint App package {0}", text);
			_ = Guid.Empty;
			foreach (Guid uniqueFieldsWithDuplicateValue in ex.UniqueFieldsWithDuplicateValues)
			{
				if (uniqueFieldsWithDuplicateValue == GuidConstants.UniqueSolutionIdFieldID)
				{
					listItem[GuidConstants.UniqueSolutionIdFieldID] = null;
					listItem[GuidConstants.IsValidAppPackageFieldID] = false;
					listItem[GuidConstants.AppPackageErrorMessageFieldID] = SPResource.GetString(CultureInfo.CurrentUICulture, "SPDuplicateProductIdExceptionMessage");
					base.EventFiringEnabled = false;
					listItem.SystemUpdate();
					throw;
				}
			}
			ULS.SendTraceTag(23951065u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Duplicate value was not UniqueSolutionIdFieldID.  Was {0}");
			throw;
		}
		catch (AppPackageDuplicateComponentException ex2)
		{
			listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] = false;
			listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] = false;
			listItem[GuidConstants.AppPackageErrorMessageFieldID] = ex2.Message;
			SPUserEngagement.WriteDiagnosticEvent("InvalidAppPackageErrorMessage", new Dictionary<string, object> { { "ErrorMessage", ex2.Message } });
			base.EventFiringEnabled = false;
			listItem.SystemUpdate();
			throw;
		}
		catch (Exception ex3)
		{
			ULS.SendTraceTag(407684u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.High, "Caught an exception while updating the properties of SharePoint App package {0}. Error: {1}", text, ex3);
			bool flag4 = false;
			if (flag)
			{
				listItem[GuidConstants.IsValidAppPackageFieldID] = false;
				sPReliabilityMonitor.ExpectedFailure(TaggingUtilities.ReserveTag(18903954u), ex3);
				if (IsThirdPartyFlightEnabled(listItem))
				{
					string value = AppPackageErrorMessageBuilder.BuildErrorMessage(ex3);
					listItem[GuidConstants.AppPackageErrorMessageFieldID] = value;
					SPUserEngagement.WriteDiagnosticEvent("InvalidAppPackageErrorMessage", new Dictionary<string, object> { { "ErrorMessage", value } });
					flag4 = true;
				}
			}
			if (!SPKillSwitch.IsActivated(revertDeployIfWritingComponentsFails, "1/19/2018", "When a failure occurs while deploying revert the deploy") && isDeploying)
			{
				listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] = beforeIsDeployed;
				listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] = beforeIsCurrentVersionDeployed;
				if (!flag4)
				{
					listItem[GuidConstants.AppPackageErrorMessageFieldID] = SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageDeploymentErrorMessage", ULS.CorrelationGetVisibleID());
					flag4 = true;
				}
				ULS.SendTraceTag(34968910u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Deployment reverted due to exception");
			}
			base.EventFiringEnabled = false;
			listItem.SystemUpdate();
			throw;
		}
		finally
		{
			if (base.EventFiringEnabled != eventFiringEnabled)
			{
				base.EventFiringEnabled = eventFiringEnabled;
			}
		}
	}

	private static void HandleWriteComponent(SPListItem listItem)
	{
		if (!IsThirdPartyFlightEnabled(listItem))
		{
			return;
		}
		if (listItem[GuidConstants.IsClientSideSolutionFieldID] != null && (bool)listItem[GuidConstants.IsClientSideSolutionFieldID])
		{
			if (listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] == null || !(bool)listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] || (!SPKillSwitch.IsActivated(ShowTrustDialogOnVersionUpgradeKillSwitch, "5/3/2017", "Show trust dialog on version upgrade kill switch") && listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID] != null && !(bool)listItem[GuidConstants.IsClientSideSolutionCurrentVersionDeployedFieldID]))
			{
				return;
			}
			IClientSideThirdPartyComponentProvider appCatalog = GetAppCatalog(listItem.Web);
			appCatalog.WriteComponents(listItem);
			if (SPClientSideFrameworkFlights.IsWebApiPermissionRequestsFlightEnabled(listItem.Web.Site))
			{
				using (Stream packageStream = listItem.File.OpenBinaryStream())
				{
					SPAppPackageHelper sPAppPackageHelper = new SPAppPackageHelper(listItem.Web.Site.CompatibilityLevel);
					sPAppPackageHelper.LoadPackage(packageStream);
					AddWebApiPermissionRequestsToList(listItem.Web, sPAppPackageHelper.WebApiPermissionRequests, sPAppPackageHelper.Title, sPAppPackageHelper.Version.ToString());
				}
			}
		}
		else
		{
			listItem[GuidConstants.IsClientSideSolutionDeployedFieldID] = true;
		}
	}

	private static bool IsValidVersionFormat(string versionString)
	{
		if (string.IsNullOrEmpty(versionString) || !Version.TryParse(versionString, out var result))
		{
			result = null;
		}
		if (result == null || result.Build < 0 || result.Revision < 0)
		{
			return false;
		}
		return true;
	}

	private static void UpdateCategory(SPListItem listItem)
	{
		string text = listItem[GuidConstants.SPAppCategoryFieldID] as string;
		SPFieldChoice sPFieldChoice = listItem.ParentList.Fields[GuidConstants.SPAppCategoryFieldID] as SPFieldChoice;
		StringCollection choices = sPFieldChoice.Choices;
		if (!string.IsNullOrEmpty(text) && !choices.Contains(text))
		{
			choices.Add(text);
			sPFieldChoice.Update();
			ULS.SendTraceTag(2097415u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Successfully added new category {0} to the Corporate Catalog.", text);
		}
	}

	private static bool IsThirdPartyFlightEnabled(SPListItem item)
	{
		return SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled(item.Web.Site.SiteSubscription, item.Web);
	}

	private static bool IsThirdPartyFlightEnabled(SPItemEventProperties properties)
	{
		return SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled(properties.Site.SiteSubscription, properties.Web);
	}

	private static IClientSideThirdPartyComponentProvider GetAppCatalog(SPWeb web)
	{
		bool flag = false;
		if (IsSiteCollectionAppCatalog(web))
		{
			flag = true;
		}
		IClientSideThirdPartyComponentProvider clientSideThirdPartyComponentProvider;
		if (flag)
		{
			if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
			{
				clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(SPSiteCollectionAppCatalogProviderClassName, "SPCorporateCatalogEventReceiver.GetAppCatalog");
				clientSideThirdPartyComponentProvider.Initialize(web);
			}
			else
			{
				clientSideThirdPartyComponentProvider = new SPSiteCollectionAppCatalogProvider(web);
			}
		}
		else if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
		{
			clientSideThirdPartyComponentProvider = RacerUtility.Instantiate<IClientSideThirdPartyComponentProvider>(SPTenantAppCatalogProviderClassName, "SPCorporateCatalogEventReceiver.GetAppCatalog");
			clientSideThirdPartyComponentProvider.Initialize(web);
		}
		else
		{
			clientSideThirdPartyComponentProvider = new SPTenantAppCatalogProvider(web);
		}
		return clientSideThirdPartyComponentProvider;
	}

	private static bool IsSiteCollectionAppCatalog(SPWeb web)
	{
		if (!SPKillSwitch.IsActivated(AcquireCorrectAppCatalogKillSwitch, "3/22/2017", "Get the correct app catalog") && web.Features[GuidConstants.CorporateCatalogFeatureID] == null)
		{
			return true;
		}
		return false;
	}

	private static void AddWebApiPermissionRequestsToList(SPWeb web, List<SPWebApiPermissionRequest> permissionRequests, string packageName, string packageVersion)
	{
		bool flag = false;
		using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.Open))
		{
			flag = !SPKillSwitch.IsActivated(AcquireCorrectAppCatalogKillSwitch, "3/22/2017", "Get the correct app catalog") && web.Features[GuidConstants.CorporateCatalogFeatureID] == null;
		}
		if (flag)
		{
			using (new SPSecurity.GrantAdditionalPermissionsInScope(SPBasePermissions.AddListItems | SPBasePermissions.Open))
			{
				SPCorporateCuratedGallerySettingsBase settings = SPCorporateCuratedGallerySettingsFactory.GetSettings(web);
				using SPSite sPSite = new SPSite(settings.HostSiteId);
				string text = SPUrlUtility.CombineUrl(sPSite.ServerRelativeUrl, WebApiPermissionRequestsListUrl);
				SPWeb sPWeb = sPSite.OpenWeb(text, 512);
				SPList webApiPermissionRequestsList = sPWeb.TryGetListByUrl(text);
				AddWebApiPermissionRequestsToTenantAdminList(webApiPermissionRequestsList, permissionRequests, packageName, packageVersion);
				return;
			}
		}
		string url = SPUrlUtility.CombineUrl(web.Site.ServerRelativeUrl, WebApiPermissionRequestsListUrl);
		AddWebApiPermissionRequestsToTenantAdminList(web.TryGetListByUrl(url), permissionRequests, packageName, packageVersion);
	}

	private static void AddWebApiPermissionRequestsToTenantAdminList(SPList webApiPermissionRequestsList, List<SPWebApiPermissionRequest> permissionRequests, string packageName, string packageVersion)
	{
		if (webApiPermissionRequestsList == null)
		{
			ULS.SendTraceTag(25003593u, ULSCat.msoulscat_WSS_General, ULSTraceLevel.Unexpected, "Failed to retrieve the App Catalog Web Api Permission Requests List");
		}
		foreach (SPWebApiPermissionRequest permissionRequest in permissionRequests)
		{
			SPListItem sPListItem = webApiPermissionRequestsList.AddItem();
			sPListItem[WebApiPermissionRequestConstants.ResourceIdFieldId] = permissionRequest.ResourceId;
			sPListItem[WebApiPermissionRequestConstants.ScopeFieldId] = permissionRequest.Scope;
			sPListItem[WebApiPermissionRequestConstants.PackageName] = packageName;
			sPListItem[WebApiPermissionRequestConstants.PackageVersion] = packageVersion;
			sPListItem.Update();
		}
	}
}
