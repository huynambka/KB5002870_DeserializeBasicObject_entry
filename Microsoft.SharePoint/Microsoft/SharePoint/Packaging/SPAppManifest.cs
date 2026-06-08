using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.IO;
using System.IO.Packaging;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.ClientSideComponent;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Internal;
using Microsoft.SharePoint.Packaging.Constants;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Packaging
{
	// Token: 0x02001D6E RID: 7534
	internal abstract class SPAppManifest
	{
		// Token: 0x060129CF RID: 76239 RVA: 0x007231E0 File Offset: 0x007213E0
		internal static ReadOnlyCollection<int> ParseSupportedLanguages(XElement supportedLanguagesElement, XElement supportedLocalesElement, out List<string> errors)
		{
			List<int> list = new List<int>();
			errors = new List<string>();
			if (supportedLocalesElement != null && supportedLanguagesElement != null)
			{
				ULS.SendTraceTag(0U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Both SupportedLocales and SupportedLanguages are specified in the app manifest. SupportedLocales will be used");
			}
			if (supportedLocalesElement != null)
			{
				IEnumerable<XElement> enumerable = supportedLocalesElement.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SupportedLocale");
				using (IEnumerator<XElement> enumerator = enumerable.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						XElement xelement = enumerator.Current;
						string text = SPAppManifest.ParseStringAttribute(xelement, "CultureName");
						try
						{
							CultureInfo cultureInfo = CultureInfo.GetCultureInfo(text);
							list.Add(cultureInfo.LCID);
						}
						catch (CultureNotFoundException)
						{
							errors.Add(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageSupportedLanguagesInvalid", new object[0]), new object[] { text }));
						}
					}
					goto IL_016B;
				}
			}
			if (supportedLanguagesElement != null && !string.IsNullOrEmpty(supportedLanguagesElement.Value))
			{
				string[] array = (string.IsNullOrWhiteSpace(supportedLanguagesElement.Value) ? null : supportedLanguagesElement.Value.Split(AppManifestConstants.SupportedLanguageDelimiters, StringSplitOptions.RemoveEmptyEntries));
				if (array != null)
				{
					foreach (string text2 in array)
					{
						try
						{
							CultureInfo cultureInfo2 = CultureInfo.GetCultureInfo(text2);
							list.Add(cultureInfo2.LCID);
						}
						catch (CultureNotFoundException)
						{
							errors.Add(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageSupportedLanguagesInvalid", new object[0]), new object[] { text2 }));
						}
					}
				}
			}
			IL_016B:
			list.RemoveAll((int item) => item == CultureInfo.InvariantCulture.LCID);
			return new ReadOnlyCollection<int>(list);
		}

		// Token: 0x060129D0 RID: 76240 RVA: 0x007233AC File Offset: 0x007215AC
		private static string ParseStringAttribute(XElement element, string attributeName)
		{
			XAttribute xattribute = element.Attribute(attributeName);
			if (xattribute != null)
			{
				return xattribute.Value;
			}
			return null;
		}

		// Token: 0x060129D1 RID: 76241 RVA: 0x007233D1 File Offset: 0x007215D1
		internal static SPAppManifest Create(PackagePart manifestPart)
		{
			if (manifestPart == null)
			{
				throw new ArgumentNullException("manifestPart");
			}
			ULS.SendTraceTag(1648523U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppManifest: Create: Creating an SPPackagePartBackedAppManifest.");
			return new SPPackagePartBackedAppManifest(manifestPart);
		}

		// Token: 0x060129D2 RID: 76242 RVA: 0x007233FD File Offset: 0x007215FD
		internal static SPAppManifest Create(Stream manifestStream)
		{
			if (manifestStream == null)
			{
				throw new ArgumentNullException("manifestStream");
			}
			ULS.SendTraceTag(1648524U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppManifest: Create: Creating an SPStreamBackedAppManifest.");
			return new SPStreamBackedAppManifest(manifestStream);
		}

		// Token: 0x17005A45 RID: 23109
		// (get) Token: 0x060129D3 RID: 76243 RVA: 0x00723429 File Offset: 0x00721629
		// (set) Token: 0x060129D4 RID: 76244 RVA: 0x00723431 File Offset: 0x00721631
		internal XElement AppPermissionRequests { get; private set; }

		// Token: 0x17005A46 RID: 23110
		// (get) Token: 0x060129D5 RID: 76245 RVA: 0x0072343A File Offset: 0x0072163A
		// (set) Token: 0x060129D6 RID: 76246 RVA: 0x00723442 File Offset: 0x00721642
		internal XElement AppPrincipal { get; private set; }

		// Token: 0x17005A47 RID: 23111
		// (get) Token: 0x060129D7 RID: 76247 RVA: 0x0072344B File Offset: 0x0072164B
		// (set) Token: 0x060129D8 RID: 76248 RVA: 0x00723453 File Offset: 0x00721653
		internal XElement AppPrerequisites { get; private set; }

		// Token: 0x17005A48 RID: 23112
		// (get) Token: 0x060129D9 RID: 76249 RVA: 0x0072345C File Offset: 0x0072165C
		internal bool IsAutoDeployedPrincipal
		{
			get
			{
				return this.AppPrincipal != null && this.AppPrincipal.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AutoDeployedWebApplication") != null;
			}
		}

		// Token: 0x17005A49 RID: 23113
		// (get) Token: 0x060129DA RID: 76250 RVA: 0x00723480 File Offset: 0x00721680
		internal ValidationErrorContext ErrorContext
		{
			get
			{
				return this.errorContext;
			}
		}

		// Token: 0x17005A4A RID: 23114
		// (get) Token: 0x060129DB RID: 76251 RVA: 0x00723488 File Offset: 0x00721688
		// (set) Token: 0x060129DC RID: 76252 RVA: 0x00723490 File Offset: 0x00721690
		protected internal string ExtractedFilePath { get; protected set; }

		// Token: 0x17005A4B RID: 23115
		// (get) Token: 0x060129DD RID: 76253 RVA: 0x00723499 File Offset: 0x00721699
		internal bool HasValidationErrors
		{
			get
			{
				return this.ErrorContext != null && this.ErrorContext.ErrorMessageCount > 0;
			}
		}

		// Token: 0x17005A4C RID: 23116
		// (get) Token: 0x060129DE RID: 76254 RVA: 0x007234B6 File Offset: 0x007216B6
		// (set) Token: 0x060129DF RID: 76255 RVA: 0x007234BE File Offset: 0x007216BE
		internal Uri InstalledEventEndpoint { get; private set; }

		// Token: 0x17005A4D RID: 23117
		// (get) Token: 0x060129E0 RID: 76256 RVA: 0x007234C7 File Offset: 0x007216C7
		// (set) Token: 0x060129E1 RID: 76257 RVA: 0x007234CF File Offset: 0x007216CF
		internal Guid ProductID { get; private set; }

		// Token: 0x17005A4E RID: 23118
		// (get) Token: 0x060129E2 RID: 76258 RVA: 0x007234D8 File Offset: 0x007216D8
		// (set) Token: 0x060129E3 RID: 76259 RVA: 0x007234E0 File Offset: 0x007216E0
		internal Guid CreatedID { get; private set; }

		// Token: 0x17005A4F RID: 23119
		// (get) Token: 0x060129E4 RID: 76260 RVA: 0x007234E9 File Offset: 0x007216E9
		// (set) Token: 0x060129E5 RID: 76261 RVA: 0x007234F1 File Offset: 0x007216F1
		internal Guid PublishedID { get; private set; }

		// Token: 0x17005A50 RID: 23120
		// (get) Token: 0x060129E6 RID: 76262 RVA: 0x007234FA File Offset: 0x007216FA
		// (set) Token: 0x060129E7 RID: 76263 RVA: 0x00723502 File Offset: 0x00721702
		internal Version SharePointMinVersion { get; private set; }

		// Token: 0x17005A51 RID: 23121
		// (get) Token: 0x060129E8 RID: 76264 RVA: 0x0072350B File Offset: 0x0072170B
		// (set) Token: 0x060129E9 RID: 76265 RVA: 0x00723513 File Offset: 0x00721713
		internal Version SharePointMaxVersion { get; private set; }

		// Token: 0x17005A52 RID: 23122
		// (get) Token: 0x060129EA RID: 76266 RVA: 0x0072351C File Offset: 0x0072171C
		// (set) Token: 0x060129EB RID: 76267 RVA: 0x00723524 File Offset: 0x00721724
		internal string Name { get; private set; }

		// Token: 0x17005A53 RID: 23123
		// (get) Token: 0x060129EC RID: 76268 RVA: 0x0072352D File Offset: 0x0072172D
		// (set) Token: 0x060129ED RID: 76269 RVA: 0x00723535 File Offset: 0x00721735
		internal Uri StartPageUrl { get; private set; }

		// Token: 0x17005A54 RID: 23124
		// (get) Token: 0x060129EE RID: 76270 RVA: 0x0072353E File Offset: 0x0072173E
		// (set) Token: 0x060129EF RID: 76271 RVA: 0x00723546 File Offset: 0x00721746
		internal ReadOnlyCollection<int> SupportedLanguages { get; private set; }

		// Token: 0x17005A55 RID: 23125
		// (get) Token: 0x060129F0 RID: 76272 RVA: 0x0072354F File Offset: 0x0072174F
		// (set) Token: 0x060129F1 RID: 76273 RVA: 0x00723557 File Offset: 0x00721757
		internal string Title { get; private set; }

		// Token: 0x17005A56 RID: 23126
		// (get) Token: 0x060129F2 RID: 76274 RVA: 0x00723560 File Offset: 0x00721760
		// (set) Token: 0x060129F3 RID: 76275 RVA: 0x00723568 File Offset: 0x00721768
		internal string TitleToken { get; private set; }

		// Token: 0x17005A57 RID: 23127
		// (get) Token: 0x060129F4 RID: 76276 RVA: 0x00723571 File Offset: 0x00721771
		// (set) Token: 0x060129F5 RID: 76277 RVA: 0x00723579 File Offset: 0x00721779
		internal string PackageType { get; private set; }

		// Token: 0x17005A58 RID: 23128
		// (get) Token: 0x060129F6 RID: 76278 RVA: 0x00723582 File Offset: 0x00721782
		// (set) Token: 0x060129F7 RID: 76279 RVA: 0x0072358A File Offset: 0x0072178A
		internal Uri UninstallingEventEndpoint { get; private set; }

		// Token: 0x17005A59 RID: 23129
		// (get) Token: 0x060129F8 RID: 76280 RVA: 0x00723593 File Offset: 0x00721793
		// (set) Token: 0x060129F9 RID: 76281 RVA: 0x0072359B File Offset: 0x0072179B
		internal Uri UpgradedEventEndpoint { get; private set; }

		// Token: 0x17005A5A RID: 23130
		// (get) Token: 0x060129FA RID: 76282 RVA: 0x007235A4 File Offset: 0x007217A4
		// (set) Token: 0x060129FB RID: 76283 RVA: 0x007235AC File Offset: 0x007217AC
		internal Version Version { get; private set; }

		// Token: 0x17005A5B RID: 23131
		// (get) Token: 0x060129FC RID: 76284 RVA: 0x007235B5 File Offset: 0x007217B5
		// (set) Token: 0x060129FD RID: 76285 RVA: 0x007235BD File Offset: 0x007217BD
		internal XElement WebApiPermissionRequests { get; private set; }

		// Token: 0x17005A5C RID: 23132
		// (get) Token: 0x060129FE RID: 76286 RVA: 0x007235C6 File Offset: 0x007217C6
		// (set) Token: 0x060129FF RID: 76287 RVA: 0x007235CE File Offset: 0x007217CE
		internal string WebTemplateId { get; private set; }

		// Token: 0x17005A5D RID: 23133
		// (get) Token: 0x06012A00 RID: 76288 RVA: 0x007235D7 File Offset: 0x007217D7
		// (set) Token: 0x06012A01 RID: 76289 RVA: 0x007235DF File Offset: 0x007217DF
		internal string WebTemplateFeatureId { get; private set; }

		// Token: 0x17005A5E RID: 23134
		// (get) Token: 0x06012A02 RID: 76290 RVA: 0x007235E8 File Offset: 0x007217E8
		// (set) Token: 0x06012A03 RID: 76291 RVA: 0x007235F0 File Offset: 0x007217F0
		internal bool IsClientSideSolution { get; private set; }

		// Token: 0x17005A5F RID: 23135
		// (get) Token: 0x06012A04 RID: 76292 RVA: 0x007235F9 File Offset: 0x007217F9
		// (set) Token: 0x06012A05 RID: 76293 RVA: 0x00723601 File Offset: 0x00721801
		internal bool SkipFeatureDeployment { get; private set; }

		// Token: 0x17005A60 RID: 23136
		// (get) Token: 0x06012A06 RID: 76294 RVA: 0x0072360A File Offset: 0x0072180A
		// (set) Token: 0x06012A07 RID: 76295 RVA: 0x00723612 File Offset: 0x00721812
		internal List<Uri> RemoteEndpoints { get; private set; }

		// Token: 0x17005A61 RID: 23137
		// (get) Token: 0x06012A08 RID: 76296 RVA: 0x0072361B File Offset: 0x0072181B
		internal virtual PackagePart DefaultResources
		{
			get
			{
				return this.manifestResources.DefaultResources;
			}
		}

		// Token: 0x17005A62 RID: 23138
		// (get) Token: 0x06012A09 RID: 76297 RVA: 0x00723628 File Offset: 0x00721828
		internal virtual Dictionary<int, PackagePart> ResourcesFiles
		{
			get
			{
				return this.manifestResources.ResourcesFiles;
			}
		}

		// Token: 0x06012A0A RID: 76298
		internal abstract Stream GetStream();

		// Token: 0x17005A63 RID: 23139
		// (get) Token: 0x06012A0B RID: 76299 RVA: 0x00723635 File Offset: 0x00721835
		// (set) Token: 0x06012A0C RID: 76300 RVA: 0x0072363D File Offset: 0x0072183D
		internal Uri SettingsPageUrl { get; private set; }

		// Token: 0x17005A64 RID: 23140
		// (get) Token: 0x06012A0D RID: 76301 RVA: 0x00723646 File Offset: 0x00721846
		// (set) Token: 0x06012A0E RID: 76302 RVA: 0x0072364E File Offset: 0x0072184E
		internal Uri SupportPageUrl { get; private set; }

		// Token: 0x06012A0F RID: 76303
		internal abstract Uri GetExtractRelativeUri();

		// Token: 0x06012A10 RID: 76304 RVA: 0x00723658 File Offset: 0x00721858
		internal void Extract(string baseExtractDir)
		{
			if (string.IsNullOrEmpty(baseExtractDir))
			{
				throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", new object[] { "baseExtractDir" }));
			}
			ULS.SendTraceTag(1832285554U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Extracting AppManifest {0}.", new object[] { baseExtractDir });
			string text = SPPackageUtility.ExtractPart(this.GetStream(), this.GetExtractRelativeUri(), baseExtractDir);
			this.ExtractedFilePath = text;
			this.isExtracted = true;
			if (this.manifestResources != null && this.manifestResources.ResourcesFilesExist)
			{
				foreach (KeyValuePair<int, PackagePart> keyValuePair in this.manifestResources.ResourcesFiles)
				{
					SPPackageUtility.ExtractPart(keyValuePair.Value, baseExtractDir);
				}
			}
		}

		// Token: 0x06012A11 RID: 76305 RVA: 0x00723740 File Offset: 0x00721940
		internal virtual IEnumerable<AppResourceEntry> GetResourceEntries()
		{
			return this.manifestResources.AppResourceEntries;
		}

		// Token: 0x06012A12 RID: 76306 RVA: 0x00723794 File Offset: 0x00721994
		internal string FindResourceEntry(string token, int lcid)
		{
			string text = (from entry in this.GetResourceEntries()
				where (entry.LanguageCultureId == 0 || entry.LanguageCultureId == lcid) && entry.Name.Equals(token, StringComparison.Ordinal)
				orderby entry.LanguageCultureId descending
				select entry.Value).FirstOrDefault<string>();
			if (string.IsNullOrWhiteSpace(text))
			{
				text = token;
			}
			return text;
		}

		// Token: 0x06012A13 RID: 76307 RVA: 0x00723828 File Offset: 0x00721A28
		internal XElement GetEffectivePermissions()
		{
			XElement xelement = this.AppPermissionRequests;
			if (xelement == null)
			{
				XDocument xdocument = new XDocument();
				XElement xelement2 = new XElement("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
				xdocument.Add(xelement2);
				xelement = xelement2;
			}
			return xelement;
		}

		// Token: 0x06012A14 RID: 76308 RVA: 0x00723860 File Offset: 0x00721A60
		internal XElement GetWebApiPermissionRequests()
		{
			XElement xelement = this.WebApiPermissionRequests;
			if (xelement == null)
			{
				XDocument xdocument = new XDocument();
				XElement xelement2 = new XElement("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}WebApiPermissionRequests");
				xdocument.Add(xelement2);
				xelement = xelement2;
			}
			return xelement;
		}

		// Token: 0x06012A15 RID: 76309 RVA: 0x00723898 File Offset: 0x00721A98
		protected void ParseManifest()
		{
			for (XNode xnode = this.appManifestXDoc.FirstNode; xnode != null; xnode = xnode.NextNode)
			{
				if (xnode.NodeType == XmlNodeType.Comment)
				{
					string value = ((XComment)xnode).Value;
					Guid guid;
					if (value.StartsWith("Created:", StringComparison.OrdinalIgnoreCase) && Guid.TryParse(value.Substring("Created:".Length), out guid))
					{
						this.CreatedID = guid;
					}
					else if (value.StartsWith("Published:", StringComparison.OrdinalIgnoreCase) && Guid.TryParse(value.Substring("Published:".Length), out guid))
					{
						this.PublishedID = guid;
					}
				}
			}
			XElement root = this.appManifestXDoc.Root;
			this.ParseAppElementAttributes(root);
			this.ParseProperties(root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}Properties"));
			this.ParseRemoteEndpoints(root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteEndpoints"));
			this.AppPermissionRequests = root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
			if (!SPKillSwitch.IsActivated(SPAppManifest.WebApiPermissionRequestsValidationKillSwitch, "10/24/17", "Enable WebApiPermissionRequests Package Validation"))
			{
				this.WebApiPermissionRequests = root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}WebApiPermissionRequests");
			}
			this.AppPrincipal = root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrincipal");
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled() && !this.IsClientSideSolution && this.AppPrincipal == null)
			{
				this.AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestMissingPropertiesSection", new object[0]));
			}
			this.AppPrerequisites = root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrerequisites");
			if (this.HasValidationErrors)
			{
				SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, base.GetType(), "AppLifecycleError_AppManifest");
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestValidationErrors", new object[0]), null, this.ErrorContext);
			}
			SPUserEngagement.WriteLog("AppLifeCycleManifestParsed", new Dictionary<string, object> { { "ProductId", this.ProductID } });
			ULS.SendTraceTag(2884427U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppManifest: Parsed manifest has productId {0} version {1} name '{2}'", new object[] { this.ProductID, this.Version, this.Name });
		}

		// Token: 0x06012A16 RID: 76310 RVA: 0x00723AB8 File Offset: 0x00721CB8
		private void ParseAppElementAttributes(XElement root)
		{
			XAttribute xattribute = root.Attribute("SharePointMaxVersion");
			if (xattribute != null)
			{
				Version version = null;
				Version.TryParse(xattribute.Value, out version);
				this.SharePointMaxVersion = version;
			}
			this.Version = this.ParseVersionAttribute(root, "Version");
			this.ProductID = this.ParseGuidAttribute(root, "ProductID");
			this.SharePointMinVersion = this.ParseVersionAttribute(root, "SharePointMinVersion");
			this.Name = SPAppManifest.ParseStringAttribute(root, "Name");
			this.PackageType = this.ParseStringAttributeWithDefault(root, "Type", "Microsoft.SharePoint.Extensions.App.Default");
			if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				bool flag2;
				bool flag = this.TryParseBooleanAttribute(root, "IsClientSideSolution", out flag2);
				if (flag)
				{
					this.IsClientSideSolution = flag2;
				}
				bool flag3;
				if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature") && this.IsClientSideSolution && this.TryParseBooleanAttribute(root, "SkipFeatureDeployment", out flag3))
				{
					this.SkipFeatureDeployment = flag3;
				}
			}
		}

		// Token: 0x06012A17 RID: 76311 RVA: 0x00723BA4 File Offset: 0x00721DA4
		private void ParseProperties(XElement propertiesElement)
		{
			this.ParseTitleElementForTitleOrTitleToken(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}Title"));
			this.ParseSupportedLocales(propertiesElement);
			this.SupportPageUrl = this.ParseNullableUrlElement(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SupportPage"), UriKind.Absolute);
			this.StartPageUrl = this.ParseNullableUrlElement(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}StartPage"), UriKind.RelativeOrAbsolute);
			this.InstalledEventEndpoint = this.ParseEventEndpoint(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}InstalledEventEndpoint"));
			this.UninstallingEventEndpoint = this.ParseEventEndpoint(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}UninstallingEventEndpoint"));
			this.UpgradedEventEndpoint = this.ParseEventEndpoint(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}UpgradedEventEndpoint"));
			this.SettingsPageUrl = this.ParseNullableUrlElement(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SettingsPage"), UriKind.RelativeOrAbsolute);
			string text = null;
			string text2 = null;
			this.ParseWebTemplate(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}WebTemplate"), out text, out text2);
			this.WebTemplateId = text;
			this.WebTemplateFeatureId = text2;
		}

		// Token: 0x06012A18 RID: 76312 RVA: 0x00723CA8 File Offset: 0x00721EA8
		private void ParseSupportedLocales(XElement propertiesElement)
		{
			List<string> list = null;
			this.SupportedLanguages = SPAppManifest.ParseSupportedLanguages(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SupportedLanguages"), propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SupportedLocales"), out list);
			if (list != null)
			{
				foreach (string text in list)
				{
					this.AddMessageToErrorContext(text);
				}
			}
		}

		// Token: 0x06012A19 RID: 76313 RVA: 0x00723D28 File Offset: 0x00721F28
		private void ParseRemoteEndpoints(XElement remoteEndpointsElement)
		{
			if (remoteEndpointsElement != null)
			{
				this.RemoteEndpoints = new List<Uri>();
				IEnumerable<XElement> enumerable = remoteEndpointsElement.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteEndpoint");
				foreach (XElement xelement in enumerable)
				{
					Uri uri = this.ParseUrlAttribute(xelement, UriKind.Absolute, "Url");
					this.RemoteEndpoints.Add(uri);
				}
			}
		}

		// Token: 0x06012A1A RID: 76314 RVA: 0x00723DA4 File Offset: 0x00721FA4
		private string ParseStringAttributeWithDefault(XElement root, string attributeName, string defaultValue)
		{
			string text = SPAppManifest.ParseStringAttribute(root, attributeName);
			if (string.IsNullOrEmpty(text))
			{
				ULS.SendTraceTag(1353357U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppManifest: ParseStringAttributeWithDefault: the attribute '{0}' was not specified, therefore using the default value '{1}'.", new object[] { attributeName, defaultValue });
				return defaultValue;
			}
			ULS.SendTraceTag(1353358U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppManifest: ParseStringAttributeWithDefault: the parsed value for attribute '{0}' is '{1}'.", new object[] { attributeName, text });
			return text;
		}

		// Token: 0x06012A1B RID: 76315 RVA: 0x00723E10 File Offset: 0x00722010
		private Uri ParseEventEndpoint(XElement element)
		{
			if (element == null)
			{
				return null;
			}
			return this.ParseUrlElement(element, UriKind.RelativeOrAbsolute);
		}

		// Token: 0x06012A1C RID: 76316 RVA: 0x00723E20 File Offset: 0x00722020
		private Guid ParseGuidAttribute(XElement element, string attributeName)
		{
			string value = element.Attribute(attributeName).Value;
			Guid guid;
			Guid.TryParse(value, out guid);
			return guid;
		}

		// Token: 0x06012A1D RID: 76317 RVA: 0x00723E4C File Offset: 0x0072204C
		private void ParseTitleElementForTitleOrTitleToken(XElement element)
		{
			string value = element.Value;
			Regex regex = new Regex("^\\$Resources:.+;$", RegexOptions.None);
			Match match = regex.Match(value);
			if (match.Success)
			{
				this.TitleToken = value.Substring(11, value.Length - 12);
				return;
			}
			this.Title = value;
		}

		// Token: 0x06012A1E RID: 76318 RVA: 0x00723E9B File Offset: 0x0072209B
		private Uri ParseNullableUrlElement(XElement urlElement, UriKind urlKind = UriKind.RelativeOrAbsolute)
		{
			if (urlElement == null)
			{
				return null;
			}
			return this.ParseUrlElement(urlElement, urlKind);
		}

		// Token: 0x06012A1F RID: 76319 RVA: 0x00723EAC File Offset: 0x007220AC
		private Uri ParseUrlElement(XElement urlElement, UriKind urlKind = UriKind.RelativeOrAbsolute)
		{
			Uri uri = null;
			string text = urlElement.Value.Trim();
			if (!this.TryParseUrl(text, urlKind, out uri))
			{
				if (!SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUri", new object[]
					{
						text,
						urlKind.ToString()
					}));
				}
				this.AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUri", new object[]
				{
					text,
					urlKind.ToString()
				}));
			}
			return uri;
		}

		// Token: 0x06012A20 RID: 76320 RVA: 0x00723F44 File Offset: 0x00722144
		private Uri ParseNullableUrlAttribute(XElement element, UriKind urlKind, string attributeName)
		{
			if (element == null)
			{
				return null;
			}
			if (element.Attribute(attributeName) == null)
			{
				return null;
			}
			return this.ParseUrlAttribute(element, urlKind, attributeName);
		}

		// Token: 0x06012A21 RID: 76321 RVA: 0x00723F74 File Offset: 0x00722174
		private Uri ParseUrlAttribute(XElement element, UriKind urlKind, string attributeName)
		{
			XAttribute xattribute = element.Attribute(attributeName);
			Uri uri = null;
			if (!this.TryParseUrl(xattribute.Value, urlKind, out uri))
			{
				if (!SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUri", new object[]
					{
						xattribute.Value,
						urlKind.ToString()
					}));
				}
				this.AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUri", new object[]
				{
					xattribute.Value,
					urlKind.ToString()
				}));
			}
			return uri;
		}

		// Token: 0x06012A22 RID: 76322 RVA: 0x0072401C File Offset: 0x0072221C
		private bool TryParseUrl(string urlValue, UriKind urlKind, out Uri parsedUrl)
		{
			bool flag = Uri.TryCreate(urlValue, urlKind, out parsedUrl);
			if (flag && parsedUrl.IsAbsoluteUri && parsedUrl.Scheme != Uri.UriSchemeHttp && parsedUrl.Scheme != Uri.UriSchemeHttps)
			{
				if (!SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
				{
					throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUriScheme", new object[] { urlValue }));
				}
				this.AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUriScheme", new object[] { urlValue }));
			}
			return flag;
		}

		// Token: 0x06012A23 RID: 76323 RVA: 0x007240B0 File Offset: 0x007222B0
		private Version ParseVersionAttribute(XElement element, string attributeName)
		{
			Version version = null;
			XAttribute xattribute = element.Attribute(attributeName);
			Version.TryParse(xattribute.Value, out version);
			return version;
		}

		// Token: 0x06012A24 RID: 76324 RVA: 0x007240DB File Offset: 0x007222DB
		private void ParseWebTemplate(XElement xElement, out string webTemplateId, out string webTemplateFeatureId)
		{
			if (xElement == null)
			{
				webTemplateId = null;
				webTemplateFeatureId = null;
				return;
			}
			webTemplateId = SPAppManifest.ParseStringAttribute(xElement, "Id");
			webTemplateFeatureId = SPAppManifest.ParseStringAttribute(xElement, "FeatureId");
		}

		// Token: 0x06012A25 RID: 76325 RVA: 0x00724104 File Offset: 0x00722304
		private bool TryParseBooleanAttribute(XElement xElement, string attributeName, out bool booleanValue)
		{
			bool flag = false;
			booleanValue = false;
			if (xElement == null)
			{
				return flag;
			}
			XAttribute xattribute = xElement.Attribute(attributeName);
			if (xattribute == null)
			{
				return flag;
			}
			return bool.TryParse(xattribute.Value, out booleanValue);
		}

		// Token: 0x06012A26 RID: 76326 RVA: 0x0072413C File Offset: 0x0072233C
		protected XDocument ValidateAndLoadManifest(Stream manifestStream)
		{
			XmlReaderSettings xmlReaderSettings = this.CreateXmlReaderSettings(SPAppManifest.XsdFilePath);
			ULS.SendTraceTag(787361U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Validating XML with XSD: {0}.", new object[] { SPAppManifest.XsdFilePath });
			XDocument xdocument;
			try
			{
				try
				{
					using (SPAppStreamMonitoringWrapper spappStreamMonitoringWrapper = new SPAppStreamMonitoringWrapper(manifestStream, 131072L))
					{
						xdocument = this.ValidateAndLoadXML(spappStreamMonitoringWrapper, xmlReaderSettings);
					}
				}
				finally
				{
					if (manifestStream != null)
					{
						((IDisposable)manifestStream).Dispose();
					}
				}
			}
			catch (AppPackageSizeExceededException ex)
			{
				ULS.SendTraceTag(1118679U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Caught AppPackageSizeExceededException while loading the app manifest: {0}", new object[] { ex.ToString() });
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestMaxLengthExceeded", new object[] { 131072 }), ex);
			}
			return xdocument;
		}

		// Token: 0x06012A27 RID: 76327 RVA: 0x00724238 File Offset: 0x00722438
		private XDocument ValidateAndLoadXML(Stream xmlFileStream, XmlReaderSettings settings)
		{
			ULS.SendTraceTag(787363U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Validating XML file stream.");
			XDocument xdocument2;
			using (XmlReader xmlReader = XmlReader.Create(xmlFileStream, settings))
			{
				XDocument xdocument = this.LoadXDocument(xmlReader);
				if (this.HasValidationErrors)
				{
					throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestValidationErrors", new object[0]), null, this.ErrorContext);
				}
				xdocument2 = xdocument;
			}
			return xdocument2;
		}

		// Token: 0x06012A28 RID: 76328 RVA: 0x007242B4 File Offset: 0x007224B4
		private XmlReaderSettings CreateXmlReaderSettings(string xsdPath)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/manifest", xsdPath);
			xmlReaderSettings.ValidationEventHandler += this.ValidationHandler;
			xmlReaderSettings.XmlResolver = null;
			xmlReaderSettings.IgnoreComments = false;
			xmlReaderSettings.IgnoreWhitespace = true;
			return xmlReaderSettings;
		}

		// Token: 0x06012A29 RID: 76329 RVA: 0x00724308 File Offset: 0x00722508
		private XDocument LoadXDocument(XmlReader reader)
		{
			XDocument xdocument = null;
			try
			{
				xdocument = XDocument.Load(reader);
			}
			catch (XmlException ex)
			{
				ULS.SendTraceTag(140635U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "App Packaging: XMLException was thrown during Appmanifest validation: {0}", new object[] { ex.ToString() });
				this.AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageManifestXmlException", new object[0]));
			}
			if (xdocument != null)
			{
				if (!string.Equals(xdocument.Root.Name.NamespaceName, "http://schemas.microsoft.com/sharepoint/2012/app/manifest", StringComparison.OrdinalIgnoreCase))
				{
					string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestWrongNamespace", new object[]
					{
						"http://schemas.microsoft.com/sharepoint/2012/app/manifest",
						xdocument.Root.Name.NamespaceName
					});
					ULS.SendTraceTag(140636U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, @string);
					this.AddMessageToErrorContext(@string);
				}
				if (!string.Equals(xdocument.Root.Name.LocalName, "App", StringComparison.OrdinalIgnoreCase))
				{
					string string2 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestWrongRootNodeName", new object[]
					{
						"App",
						xdocument.Root.Name.LocalName
					});
					ULS.SendTraceTag(140637U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, string2);
					this.AddMessageToErrorContext(string2);
				}
			}
			return xdocument;
		}

		// Token: 0x06012A2A RID: 76330 RVA: 0x0072445C File Offset: 0x0072265C
		private void AddMessageToErrorContext(string message)
		{
			if (this.errorContext == null)
			{
				this.errorContext = new ValidationErrorContext();
			}
			this.errorContext.AddErrorMessage(message);
		}

		// Token: 0x06012A2B RID: 76331 RVA: 0x00724480 File Offset: 0x00722680
		private void ValidationHandler(object sender, ValidationEventArgs e)
		{
			XmlSchemaException exception = e.Exception;
			string @string = SPResource.GetString(CultureInfo.CurrentUICulture, "AppXmlValidationError", new object[] { exception.Message, exception.LineNumber, exception.LinePosition });
			ULS.SendTraceTag(140638U, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Appmanifest XML Validation error thrown: {0}", new object[] { @string });
			this.AddMessageToErrorContext(@string);
		}

		// Token: 0x17005A65 RID: 23141
		// (get) Token: 0x06012A2C RID: 76332 RVA: 0x007244FC File Offset: 0x007226FC
		internal static string XsdFilePath
		{
			get
			{
				if (string.IsNullOrEmpty(SPAppManifest.xsdFilePath))
				{
					lock (SPAppManifest.xsdFilePathLock)
					{
						if (string.IsNullOrEmpty(SPAppManifest.xsdFilePath))
						{
							SPAppManifest.xsdFilePath = SPAppFileSystemUtility.ElevateToGetGenericSetupPath();
						}
					}
				}
				return SPAppManifest.xsdFilePath;
			}
		}

		// Token: 0x17005A66 RID: 23142
		// (get) Token: 0x06012A2D RID: 76333 RVA: 0x00724570 File Offset: 0x00722770
		internal static string XsdContent
		{
			get
			{
				if (string.IsNullOrEmpty(SPAppManifest.xsdContent))
				{
					lock (SPAppManifest.xsdContentLock)
					{
						if (string.IsNullOrEmpty(SPAppManifest.xsdContent))
						{
							SecurityContext.RunAsProcess(delegate
							{
								SPAppManifest.xsdContent = File.ReadAllText(SPAppManifest.XsdFilePath);
							});
						}
					}
				}
				return SPAppManifest.xsdContent;
			}
		}

		// Token: 0x0400C4C9 RID: 50377
		protected ValidationErrorContext errorContext;

		// Token: 0x0400C4CA RID: 50378
		protected bool isExtracted;

		// Token: 0x0400C4CB RID: 50379
		protected SPAppResources manifestResources;

		// Token: 0x0400C4CC RID: 50380
		protected XDocument appManifestXDoc;

		// Token: 0x0400C4CD RID: 50381
		private static object xsdFilePathLock = new object();

		// Token: 0x0400C4CE RID: 50382
		private static string xsdFilePath = null;

		// Token: 0x0400C4CF RID: 50383
		private static object xsdContentLock = new object();

		// Token: 0x0400C4D0 RID: 50384
		private static string xsdContent = null;

		// Token: 0x0400C4D1 RID: 50385
		internal static readonly Guid WebApiPermissionRequestsValidationKillSwitch = new Guid("{0C59C346-7E84-49C9-A00A-6D48BA1B96D6}");
	}
}
