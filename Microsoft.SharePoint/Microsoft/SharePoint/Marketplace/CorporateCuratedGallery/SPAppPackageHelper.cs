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

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001C90 RID: 7312
	internal class SPAppPackageHelper : ISPAppPackageHelper
	{
		// Token: 0x170057F1 RID: 22513
		// (get) Token: 0x06012120 RID: 74016 RVA: 0x006F3A68 File Offset: 0x006F1C68
		public SPAppSubtype AppSubtype
		{
			get
			{
				if (this.IsOfficeExtensionApp)
				{
					return SPAppSubtype.Content;
				}
				return SPAppSubtype.SPApp;
			}
		}

		// Token: 0x170057F2 RID: 22514
		// (get) Token: 0x06012121 RID: 74017 RVA: 0x006F3A76 File Offset: 0x006F1C76
		public Guid ProductID
		{
			get
			{
				return this.productID;
			}
		}

		// Token: 0x170057F3 RID: 22515
		// (get) Token: 0x06012122 RID: 74018 RVA: 0x006F3A7E File Offset: 0x006F1C7E
		public bool IsOfficeExtensionApp
		{
			get
			{
				return this.isOfficeExtensionApp;
			}
		}

		// Token: 0x170057F4 RID: 22516
		// (get) Token: 0x06012123 RID: 74019 RVA: 0x006F3A86 File Offset: 0x006F1C86
		public Version Version
		{
			get
			{
				return this.version;
			}
		}

		// Token: 0x170057F5 RID: 22517
		// (get) Token: 0x06012124 RID: 74020 RVA: 0x006F3A8E File Offset: 0x006F1C8E
		public string Title
		{
			get
			{
				return this.title;
			}
		}

		// Token: 0x170057F6 RID: 22518
		// (get) Token: 0x06012125 RID: 74021 RVA: 0x006F3A96 File Offset: 0x006F1C96
		public string Prerequisites
		{
			get
			{
				return this.prerequisites;
			}
		}

		// Token: 0x170057F7 RID: 22519
		// (get) Token: 0x06012126 RID: 74022 RVA: 0x006F3A9E File Offset: 0x006F1C9E
		public string AppPermissionRequests
		{
			get
			{
				return this.appPermissionRequests;
			}
		}

		// Token: 0x170057F8 RID: 22520
		// (get) Token: 0x06012127 RID: 74023 RVA: 0x006F3AA6 File Offset: 0x006F1CA6
		// (set) Token: 0x06012128 RID: 74024 RVA: 0x006F3AAE File Offset: 0x006F1CAE
		public bool IsAutohostedApp { get; private set; }

		// Token: 0x170057F9 RID: 22521
		// (get) Token: 0x06012129 RID: 74025 RVA: 0x006F3AB7 File Offset: 0x006F1CB7
		public SPAppTitleInfo TitleInfo
		{
			get
			{
				return this.titleInfo;
			}
		}

		// Token: 0x170057FA RID: 22522
		// (get) Token: 0x0601212A RID: 74026 RVA: 0x006F3ABF File Offset: 0x006F1CBF
		public ReadOnlyCollection<int> SupportedLocaleIds
		{
			get
			{
				return this.supportedLocaleIds;
			}
		}

		// Token: 0x170057FB RID: 22523
		// (get) Token: 0x0601212B RID: 74027 RVA: 0x006F3AC8 File Offset: 0x006F1CC8
		public List<uint> GlobalLanguages
		{
			get
			{
				if (this.globalLanguages == null)
				{
					this.globalLanguages = new List<uint>();
					foreach (object obj in SPLanguageSettings.GetGlobalLanguages(this.compatibilityLevel))
					{
						SPLanguage splanguage = (SPLanguage)obj;
						this.globalLanguages.Add((uint)splanguage.LCID);
					}
				}
				return this.globalLanguages;
			}
		}

		// Token: 0x170057FC RID: 22524
		// (get) Token: 0x0601212C RID: 74028 RVA: 0x006F3B4C File Offset: 0x006F1D4C
		public List<SPWebApiPermissionRequest> WebApiPermissionRequests
		{
			get
			{
				return this.webApiPermissionRequests;
			}
		}

		// Token: 0x170057FD RID: 22525
		// (get) Token: 0x0601212D RID: 74029 RVA: 0x006F3B54 File Offset: 0x006F1D54
		internal bool IsClientSideSolution
		{
			get
			{
				return this.isClientSolution;
			}
		}

		// Token: 0x170057FE RID: 22526
		// (get) Token: 0x0601212E RID: 74030 RVA: 0x006F3B5C File Offset: 0x006F1D5C
		internal bool PackageDefaultSkipFeatureDeployment
		{
			get
			{
				return this.packageDefaultSkipFeatureDeployment;
			}
		}

		// Token: 0x170057FF RID: 22527
		// (get) Token: 0x0601212F RID: 74031 RVA: 0x006F3B64 File Offset: 0x006F1D64
		internal IEnumerable<IClientSideComponentMetadata> ClientSideComponents
		{
			get
			{
				return this.clientSideComponentMetadata;
			}
		}

		// Token: 0x17005800 RID: 22528
		// (get) Token: 0x06012130 RID: 74032 RVA: 0x006F3B6C File Offset: 0x006F1D6C
		// (set) Token: 0x06012131 RID: 74033 RVA: 0x006F3B74 File Offset: 0x006F1D74
		internal string SupportPageUrl { get; private set; }

		// Token: 0x06012132 RID: 74034 RVA: 0x006F3B7D File Offset: 0x006F1D7D
		internal SPAppPackageHelper(int compatibilityLevel)
		{
			this.compatibilityLevel = compatibilityLevel;
		}

		// Token: 0x06012133 RID: 74035 RVA: 0x006F3B8C File Offset: 0x006F1D8C
		public void LoadPackage(Stream packageStream)
		{
			using (SPAppPackage spappPackage = (SPAppPackage)SPPackageFactory.CreatePackage(packageStream))
			{
				this.productID = spappPackage.AppManifest.ProductID;
				this.version = spappPackage.AppManifest.Version;
				if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					if (spappPackage.AppManifest.SupportPageUrl != null)
					{
						this.SupportPageUrl = spappPackage.AppManifest.SupportPageUrl.ToString();
					}
					this.isClientSolution = spappPackage.AppManifest.IsClientSideSolution;
					this.packageDefaultSkipFeatureDeployment = false;
					if (this.IsClientSideSolution)
					{
						if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature"))
						{
							this.packageDefaultSkipFeatureDeployment = spappPackage.AppManifest.SkipFeatureDeployment;
						}
						IEnumerable<SPAppPart> appParts = spappPackage.GetAppParts("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-feature");
						this.clientSideComponentMetadata = new List<IClientSideComponentMetadata>();
						IClientSideComponentMetadataExtractor clientSideComponentMetadataExtractor;
						if (VariantConfiguration.IsGlobalExpFeatureToggleEnabled(ExpFeatureId.SppplatClientSideFrameworkRacerEnabled))
						{
							clientSideComponentMetadataExtractor = RacerUtility.Instantiate<IClientSideComponentMetadataExtractor>(SPAppPackageHelper.SPClientSideComponentMetadataExtractorClassName, "SPAppPackageHelper.LoadPackage");
						}
						else
						{
							clientSideComponentMetadataExtractor = new SPClientSideComponentMetadataExtractor();
						}
						foreach (SPAppPart spappPart in appParts)
						{
							SPFeatureAppPart spfeatureAppPart = (SPFeatureAppPart)spappPart;
							List<IClientSideComponentMetadata> list = clientSideComponentMetadataExtractor.ExtractComponents(spfeatureAppPart.ElementManifests);
							this.clientSideComponentMetadata.AddRange(list);
						}
					}
				}
				this.isOfficeExtensionApp = spappPackage.ContainsOfficeExtension;
				this.titleToken = spappPackage.AppManifest.TitleToken;
				if (string.IsNullOrWhiteSpace(this.titleToken))
				{
					this.title = spappPackage.AppManifest.Title;
				}
				else
				{
					this.title = spappPackage.AppManifest.FindResourceEntry(this.titleToken, 0);
				}
				this.titleInfo = new SPAppTitleInfo(this.title);
				this.supportedLocaleIds = spappPackage.AppManifest.SupportedLanguages ?? new ReadOnlyCollection<int>(new List<int>());
				foreach (int num in this.supportedLocaleIds)
				{
					uint num2 = 0U;
					bool flag = SPLanguageSettings.TryDetermineLanguage(this.GlobalLanguages.ToArray(), new uint[] { (uint)num }, LanguageDecisionOptions.NoFuzzyMatching, out num2);
					if (flag && !this.titleInfo.Languages.Contains((int)num2))
					{
						string text = spappPackage.AppManifest.FindResourceEntry(this.titleToken, (int)num2);
						this.titleInfo.SetTitle((int)num2, text);
					}
				}
				if (spappPackage.AppManifest.AppPrerequisites != null)
				{
					this.prerequisites = spappPackage.AppManifest.AppPrerequisites.ToString();
				}
				if (spappPackage.AppManifest.AppPermissionRequests != null)
				{
					this.appPermissionRequests = spappPackage.AppManifest.AppPermissionRequests.ToString();
				}
				if (spappPackage.AppManifest.AppPrincipal != null)
				{
					this.appPermissionRequests += spappPackage.AppManifest.AppPrincipal.ToString();
				}
				if (spappPackage.ContainsAppPart("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-dacpac".ToString()) || spappPackage.ContainsAppPart("http://schemas.microsoft.com/sharepoint/2012/app/relationships/manifest-webdeploy".ToString()))
				{
					this.IsAutohostedApp = true;
				}
				if (!SPKillSwitch.IsActivated(SPAppManifest.WebApiPermissionRequestsValidationKillSwitch, "10/24/17", "Enable WebApiPermissionRequests Package Validation"))
				{
					if (spappPackage.AppManifest.WebApiPermissionRequests != null)
					{
						try
						{
							this.webApiPermissionRequests = SPWebApiPermissionRequest.CreateFromXml(spappPackage.AppManifest.WebApiPermissionRequests);
							goto IL_0369;
						}
						catch (Exception ex)
						{
							ULS.SendExceptionTag(25003592U, ULSCat.msoulscat_WSS_General, ex, "Unable to create list of SPWebApiPermissionRequests from XML.", new object[0]);
							throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "SPWebApiPermissionRequestParseFailure", new object[0]), ex);
						}
					}
					this.webApiPermissionRequests = new List<SPWebApiPermissionRequest>();
				}
				IL_0369:;
			}
		}

		// Token: 0x0400BC9C RID: 48284
		private int compatibilityLevel;

		// Token: 0x0400BC9D RID: 48285
		private Guid productID;

		// Token: 0x0400BC9E RID: 48286
		private bool isOfficeExtensionApp;

		// Token: 0x0400BC9F RID: 48287
		private Version version;

		// Token: 0x0400BCA0 RID: 48288
		private string title;

		// Token: 0x0400BCA1 RID: 48289
		private string titleToken;

		// Token: 0x0400BCA2 RID: 48290
		private string prerequisites;

		// Token: 0x0400BCA3 RID: 48291
		private string appPermissionRequests;

		// Token: 0x0400BCA4 RID: 48292
		private SPAppTitleInfo titleInfo;

		// Token: 0x0400BCA5 RID: 48293
		private ReadOnlyCollection<int> supportedLocaleIds;

		// Token: 0x0400BCA6 RID: 48294
		private List<uint> globalLanguages;

		// Token: 0x0400BCA7 RID: 48295
		private bool isClientSolution;

		// Token: 0x0400BCA8 RID: 48296
		private bool packageDefaultSkipFeatureDeployment;

		// Token: 0x0400BCA9 RID: 48297
		private List<IClientSideComponentMetadata> clientSideComponentMetadata;

		// Token: 0x0400BCAA RID: 48298
		private List<SPWebApiPermissionRequest> webApiPermissionRequests;

		// Token: 0x0400BCAB RID: 48299
		private static readonly string SPClientSideComponentMetadataExtractorClassName = "SPClientSideComponentMetadataExtractor";
	}
}
