using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Flighting;
using Microsoft.SharePoint.Flighting.Runtime;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Packaging;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPAppPackageHelper : ISPAppPackageHelper
{
	private int compatibilityLevel;

	private Guid productID;

	private bool isOfficeExtensionApp;

	private Version version;

	private string title;

	private string titleToken;

	private string prerequisites;

	private string appPermissionRequests;

	private SPAppTitleInfo titleInfo;

	private ReadOnlyCollection<int> supportedLocaleIds;

	private List<uint> globalLanguages;

	private bool isClientSolution;

	private bool packageDefaultSkipFeatureDeployment;

	private List<IClientSideComponentMetadata> clientSideComponentMetadata;

	private List<SPWebApiPermissionRequest> webApiPermissionRequests;

	private static readonly string SPClientSideComponentMetadataExtractorClassName = "SPClientSideComponentMetadataExtractor";

	public SPAppSubtype AppSubtype
	{
		get
		{
			if (IsOfficeExtensionApp)
			{
				return SPAppSubtype.Content;
			}
			return SPAppSubtype.SPApp;
		}
	}

	public Guid ProductID => productID;

	public bool IsOfficeExtensionApp => isOfficeExtensionApp;

	public Version Version => version;

	public string Title => title;

	public string Prerequisites => prerequisites;

	public string AppPermissionRequests => appPermissionRequests;

	public bool IsAutohostedApp { get; private set; }

	public SPAppTitleInfo TitleInfo => titleInfo;

	public ReadOnlyCollection<int> SupportedLocaleIds => supportedLocaleIds;

	public List<uint> GlobalLanguages
	{
		get
		{
			if (globalLanguages == null)
			{
				globalLanguages = new List<uint>();
				foreach (SPLanguage globalLanguage in SPLanguageSettings.GetGlobalLanguages(compatibilityLevel))
				{
					globalLanguages.Add((uint)globalLanguage.LCID);
				}
			}
			return globalLanguages;
		}
	}

	public List<SPWebApiPermissionRequest> WebApiPermissionRequests => webApiPermissionRequests;

	internal bool IsClientSideSolution => isClientSolution;

	internal bool PackageDefaultSkipFeatureDeployment => packageDefaultSkipFeatureDeployment;

	internal IEnumerable<IClientSideComponentMetadata> ClientSideComponents => clientSideComponentMetadata;

	internal string SupportPageUrl { get; private set; }

	internal SPAppPackageHelper(int compatibilityLevel)
	{
		this.compatibilityLevel = compatibilityLevel;
	}

	public void LoadPackage(Stream packageStream)
	{
		using SPAppPackage sPAppPackage = (SPAppPackage)SPPackageFactory.CreatePackage(packageStream);
		productID = sPAppPackage.AppManifest.ProductID;
		version = sPAppPackage.AppManifest.Version;
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
		{
			if (sPAppPackage.AppManifest.SupportPageUrl != null)
			{
				SupportPageUrl = sPAppPackage.AppManifest.SupportPageUrl.ToString();
			}
			isClientSolution = sPAppPackage.AppManifest.IsClientSideSolution;
			packageDefaultSkipFeatureDeployment = false;
			if (IsClientSideSolution)
			{
				if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
				{
					packageDefaultSkipFeatureDeployment = sPAppPackage.AppManifest.SkipFeatureDeployment;
				}
				IEnumerable<SPAppPart> appParts = sPAppPackage.GetAppParts("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature");
				clientSideComponentMetadata = new List<IClientSideComponentMetadata>();
				IClientSideComponentMetadataExtractor clientSideComponentMetadataExtractor = null;
				clientSideComponentMetadataExtractor = ((!VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled)) ? new SPClientSideComponentMetadataExtractor() : RacerUtility.Instantiate<IClientSideComponentMetadataExtractor>(SPClientSideComponentMetadataExtractorClassName, "SPAppPackageHelper.LoadPackage"));
				foreach (SPFeatureAppPart item in appParts)
				{
					List<IClientSideComponentMetadata> collection = clientSideComponentMetadataExtractor.ExtractComponents(item.ElementManifests);
					clientSideComponentMetadata.AddRange(collection);
				}
			}
		}
		isOfficeExtensionApp = sPAppPackage.ContainsOfficeExtension;
		titleToken = sPAppPackage.AppManifest.TitleToken;
		if (string.IsNullOrWhiteSpace(titleToken))
		{
			title = sPAppPackage.AppManifest.Title;
		}
		else
		{
			title = sPAppPackage.AppManifest.FindResourceEntry(titleToken, 0);
		}
		titleInfo = new SPAppTitleInfo(title);
		supportedLocaleIds = sPAppPackage.AppManifest.SupportedLanguages ?? new ReadOnlyCollection<int>(new List<int>());
		foreach (int supportedLocaleId in supportedLocaleIds)
		{
			uint bestMatchedLcid = 0u;
			if (SPLanguageSettings.TryDetermineLanguage(GlobalLanguages.ToArray(), new uint[1] { (uint)supportedLocaleId }, LanguageDecisionOptions.NoFuzzyMatching, out bestMatchedLcid) && !titleInfo.Languages.Contains((int)bestMatchedLcid))
			{
				string text = sPAppPackage.AppManifest.FindResourceEntry(titleToken, (int)bestMatchedLcid);
				titleInfo.SetTitle((int)bestMatchedLcid, text);
			}
		}
		if (sPAppPackage.AppManifest.AppPrerequisites != null)
		{
			prerequisites = sPAppPackage.AppManifest.AppPrerequisites.ToString();
		}
		if (sPAppPackage.AppManifest.AppPermissionRequests != null)
		{
			appPermissionRequests = sPAppPackage.AppManifest.AppPermissionRequests.ToString();
		}
		if (sPAppPackage.AppManifest.AppPrincipal != null)
		{
			appPermissionRequests += sPAppPackage.AppManifest.AppPrincipal.ToString();
		}
		if (sPAppPackage.ContainsAppPart("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac".ToString()) || sPAppPackage.ContainsAppPart("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy".ToString()))
		{
			IsAutohostedApp = true;
		}
		if (SPKillSwitch.IsActivated(SPAppManifest.WebApiPermissionRequestsValidationKillSwitch, "10/24/17", "Enable WebApiPermissionRequests Package Validation"))
		{
			return;
		}
		if (sPAppPackage.AppManifest.WebApiPermissionRequests != null)
		{
			try
			{
				webApiPermissionRequests = SPWebApiPermissionRequest.CreateFromXml(sPAppPackage.AppManifest.WebApiPermissionRequests);
				return;
			}
			catch (Exception ex)
			{
				ULS.SendExceptionTag(25003592u, ULSCat.msoulscat_WSS_General, ex, "Unable to create list of SPWebApiPermissionRequests from XML.");
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPWebApiPermissionRequestParseFailure"), ex);
			}
		}
		webApiPermissionRequests = new List<SPWebApiPermissionRequest>();
	}
}
