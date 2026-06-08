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

namespace Microsoft.SharePoint.Packaging;

internal abstract class SPAppManifest
{
	protected ValidationErrorContext errorContext;

	protected bool isExtracted;

	protected SPAppResources manifestResources;

	protected XDocument appManifestXDoc;

	private static object xsdFilePathLock = new object();

	private static string xsdFilePath = null;

	private static object xsdContentLock = new object();

	private static string xsdContent = null;

	internal static readonly Guid WebApiPermissionRequestsValidationKillSwitch = new Guid("{0C59C346-7E84-49C9-A00A-6D48BA1B96D6}");

	internal XElement AppPermissionRequests { get; private set; }

	internal XElement AppPrincipal { get; private set; }

	internal XElement AppPrerequisites { get; private set; }

	internal bool IsAutoDeployedPrincipal
	{
		get
		{
			if (AppPrincipal != null && AppPrincipal.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AutoDeployedWebApplication") != null)
			{
				return true;
			}
			return false;
		}
	}

	internal ValidationErrorContext ErrorContext => errorContext;

	protected internal string ExtractedFilePath { get; protected set; }

	internal bool HasValidationErrors
	{
		get
		{
			if (ErrorContext == null)
			{
				return false;
			}
			if (ErrorContext.ErrorMessageCount > 0)
			{
				return true;
			}
			return false;
		}
	}

	internal Uri InstalledEventEndpoint { get; private set; }

	internal Guid ProductID { get; private set; }

	internal Guid CreatedID { get; private set; }

	internal Guid PublishedID { get; private set; }

	internal Version SharePointMinVersion { get; private set; }

	internal Version SharePointMaxVersion { get; private set; }

	internal string Name { get; private set; }

	internal Uri StartPageUrl { get; private set; }

	internal ReadOnlyCollection<int> SupportedLanguages { get; private set; }

	internal string Title { get; private set; }

	internal string TitleToken { get; private set; }

	internal string PackageType { get; private set; }

	internal Uri UninstallingEventEndpoint { get; private set; }

	internal Uri UpgradedEventEndpoint { get; private set; }

	internal Version Version { get; private set; }

	internal XElement WebApiPermissionRequests { get; private set; }

	internal string WebTemplateId { get; private set; }

	internal string WebTemplateFeatureId { get; private set; }

	internal bool IsClientSideSolution { get; private set; }

	internal bool SkipFeatureDeployment { get; private set; }

	internal List<Uri> RemoteEndpoints { get; private set; }

	internal virtual PackagePart DefaultResources => manifestResources.DefaultResources;

	internal virtual Dictionary<int, PackagePart> ResourcesFiles => manifestResources.ResourcesFiles;

	internal Uri SettingsPageUrl { get; private set; }

	internal Uri SupportPageUrl { get; private set; }

	internal static string XsdFilePath
	{
		get
		{
			if (string.IsNullOrEmpty(xsdFilePath))
			{
				lock (xsdFilePathLock)
				{
					if (string.IsNullOrEmpty(xsdFilePath))
					{
						xsdFilePath = SPAppFileSystemUtility.ElevateToGetGenericSetupPath();
					}
				}
			}
			return xsdFilePath;
		}
	}

	internal static string XsdContent
	{
		get
		{
			if (string.IsNullOrEmpty(xsdContent))
			{
				lock (xsdContentLock)
				{
					if (string.IsNullOrEmpty(xsdContent))
					{
						SecurityContext.RunAsProcess(delegate
						{
							xsdContent = File.ReadAllText(XsdFilePath);
						});
					}
				}
			}
			return xsdContent;
		}
	}

	internal static ReadOnlyCollection<int> ParseSupportedLanguages(XElement supportedLanguagesElement, XElement supportedLocalesElement, out List<string> errors)
	{
		List<int> list = new List<int>();
		errors = new List<string>();
		if (supportedLocalesElement != null && supportedLanguagesElement != null)
		{
			ULS.SendTraceTag(0u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "Both SupportedLocales and SupportedLanguages are specified in the app manifest. SupportedLocales will be used");
		}
		if (supportedLocalesElement != null)
		{
			IEnumerable<XElement> enumerable = supportedLocalesElement.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SupportedLocale");
			foreach (XElement item in enumerable)
			{
				string text = ParseStringAttribute(item, "CultureName");
				try
				{
					CultureInfo cultureInfo = CultureInfo.GetCultureInfo(text);
					list.Add(cultureInfo.LCID);
				}
				catch (CultureNotFoundException)
				{
					errors.Add(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageSupportedLanguagesInvalid"), new object[1] { text }));
				}
			}
		}
		else if (supportedLanguagesElement != null && !string.IsNullOrEmpty(supportedLanguagesElement.Value))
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
						errors.Add(string.Format(CultureInfo.CurrentUICulture, SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageSupportedLanguagesInvalid"), new object[1] { text2 }));
					}
				}
			}
		}
		list.RemoveAll((int item) => item == CultureInfo.InvariantCulture.LCID);
		return new ReadOnlyCollection<int>(list);
	}

	private static string ParseStringAttribute(XElement element, string attributeName)
	{
		return element.Attribute(attributeName)?.Value;
	}

	internal static SPAppManifest Create(PackagePart manifestPart)
	{
		if (manifestPart == null)
		{
			throw new ArgumentNullException("manifestPart");
		}
		ULS.SendTraceTag(1648523u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppManifest: Create: Creating an SPPackagePartBackedAppManifest.");
		return new SPPackagePartBackedAppManifest(manifestPart);
	}

	internal static SPAppManifest Create(Stream manifestStream)
	{
		if (manifestStream == null)
		{
			throw new ArgumentNullException("manifestStream");
		}
		ULS.SendTraceTag(1648524u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppManifest: Create: Creating an SPStreamBackedAppManifest.");
		return new SPStreamBackedAppManifest(manifestStream);
	}

	internal abstract Stream GetStream();

	internal abstract Uri GetExtractRelativeUri();

	internal void Extract(string baseExtractDir)
	{
		if (string.IsNullOrEmpty(baseExtractDir))
		{
			throw new ArgumentException(SPResource.GetString(CultureInfo.CurrentUICulture, "StringNullOrEmptyMessage", "baseExtractDir"));
		}
		ULS.SendTraceTag(1832285554u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Extracting AppManifest {0}.", baseExtractDir);
		string extractedFilePath = SPPackageUtility.ExtractPart(GetStream(), GetExtractRelativeUri(), baseExtractDir);
		ExtractedFilePath = extractedFilePath;
		isExtracted = true;
		if (manifestResources == null || !manifestResources.ResourcesFilesExist)
		{
			return;
		}
		foreach (KeyValuePair<int, PackagePart> resourcesFile in manifestResources.ResourcesFiles)
		{
			SPPackageUtility.ExtractPart(resourcesFile.Value, baseExtractDir);
		}
	}

	internal virtual IEnumerable<AppResourceEntry> GetResourceEntries()
	{
		return manifestResources.AppResourceEntries;
	}

	internal string FindResourceEntry(string token, int lcid)
	{
		string text = (from entry in GetResourceEntries()
			where (entry.LanguageCultureId == 0 || entry.LanguageCultureId == lcid) && entry.Name.Equals(token, StringComparison.Ordinal)
			orderby entry.LanguageCultureId descending
			select entry.Value).FirstOrDefault();
		if (string.IsNullOrWhiteSpace(text))
		{
			text = token;
		}
		return text;
	}

	internal XElement GetEffectivePermissions()
	{
		XElement xElement = AppPermissionRequests;
		if (xElement == null)
		{
			XDocument xDocument = new XDocument();
			XElement xElement2 = new XElement("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
			xDocument.Add(xElement2);
			xElement = xElement2;
		}
		return xElement;
	}

	internal XElement GetWebApiPermissionRequests()
	{
		XElement xElement = WebApiPermissionRequests;
		if (xElement == null)
		{
			XDocument xDocument = new XDocument();
			XElement xElement2 = new XElement("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}WebApiPermissionRequests");
			xDocument.Add(xElement2);
			xElement = xElement2;
		}
		return xElement;
	}

	protected void ParseManifest()
	{
		for (XNode xNode = appManifestXDoc.FirstNode; xNode != null; xNode = xNode.NextNode)
		{
			if (xNode.NodeType == XmlNodeType.Comment)
			{
				string value = ((XComment)xNode).Value;
				if (value.StartsWith("Created:", StringComparison.OrdinalIgnoreCase) && Guid.TryParse(value.Substring("Created:".Length), out var result))
				{
					CreatedID = result;
				}
				else if (value.StartsWith("Published:", StringComparison.OrdinalIgnoreCase) && Guid.TryParse(value.Substring("Published:".Length), out result))
				{
					PublishedID = result;
				}
			}
		}
		XElement root = appManifestXDoc.Root;
		ParseAppElementAttributes(root);
		ParseProperties(root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}Properties"));
		ParseRemoteEndpoints(root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteEndpoints"));
		AppPermissionRequests = root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPermissionRequests");
		if (!SPKillSwitch.IsActivated(WebApiPermissionRequestsValidationKillSwitch, "10/24/17", "Enable WebApiPermissionRequests Package Validation"))
		{
			WebApiPermissionRequests = root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}WebApiPermissionRequests");
		}
		AppPrincipal = root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrincipal");
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled() && !IsClientSideSolution && AppPrincipal == null)
		{
			AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestMissingPropertiesSection"));
		}
		AppPrerequisites = root.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}AppPrerequisites");
		if (HasValidationErrors)
		{
			SPAppInstanceErrorTracker.PushErrorContext(SPAppInstanceErrorType.App, GetType(), "AppLifecycleError_AppManifest");
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestValidationErrors"), null, ErrorContext);
		}
		SPUserEngagement.WriteLog("AppLifeCycleManifestParsed", new Dictionary<string, object> { { "ProductId", ProductID } });
		ULS.SendTraceTag(2884427u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Medium, "SPAppManifest: Parsed manifest has productId {0} version {1} name '{2}'", ProductID, Version, Name);
	}

	private void ParseAppElementAttributes(XElement root)
	{
		XAttribute xAttribute = root.Attribute("SharePointMaxVersion");
		if (xAttribute != null)
		{
			Version result = null;
			Version.TryParse(xAttribute.Value, out result);
			SharePointMaxVersion = result;
		}
		Version = ParseVersionAttribute(root, "Version");
		ProductID = ParseGuidAttribute(root, "ProductID");
		SharePointMinVersion = ParseVersionAttribute(root, "SharePointMinVersion");
		Name = ParseStringAttribute(root, "Name");
		PackageType = ParseStringAttributeWithDefault(root, "Type", "Microsoft.SharePoint.Extensions.App.Default");
		if (SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
		{
			if (TryParseBooleanAttribute(root, "IsClientSideSolution", out var booleanValue))
			{
				IsClientSideSolution = booleanValue;
			}
			if (!SPKillSwitch.IsActivated(SPClientSideFrameworkFlights.DeployEverywhereKillSwitch, "6/15/2017", "Kill switch for the turn on everywhere feature") && IsClientSideSolution && TryParseBooleanAttribute(root, "SkipFeatureDeployment", out var booleanValue2))
			{
				SkipFeatureDeployment = booleanValue2;
			}
		}
	}

	private void ParseProperties(XElement propertiesElement)
	{
		ParseTitleElementForTitleOrTitleToken(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}Title"));
		ParseSupportedLocales(propertiesElement);
		SupportPageUrl = ParseNullableUrlElement(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SupportPage"), UriKind.Absolute);
		StartPageUrl = ParseNullableUrlElement(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}StartPage"));
		InstalledEventEndpoint = ParseEventEndpoint(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}InstalledEventEndpoint"));
		UninstallingEventEndpoint = ParseEventEndpoint(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}UninstallingEventEndpoint"));
		UpgradedEventEndpoint = ParseEventEndpoint(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}UpgradedEventEndpoint"));
		SettingsPageUrl = ParseNullableUrlElement(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SettingsPage"));
		string webTemplateId = null;
		string webTemplateFeatureId = null;
		ParseWebTemplate(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}WebTemplate"), out webTemplateId, out webTemplateFeatureId);
		WebTemplateId = webTemplateId;
		WebTemplateFeatureId = webTemplateFeatureId;
	}

	private void ParseSupportedLocales(XElement propertiesElement)
	{
		List<string> errors = null;
		SupportedLanguages = ParseSupportedLanguages(propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SupportedLanguages"), propertiesElement.Element("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}SupportedLocales"), out errors);
		if (errors == null)
		{
			return;
		}
		foreach (string item in errors)
		{
			AddMessageToErrorContext(item);
		}
	}

	private void ParseRemoteEndpoints(XElement remoteEndpointsElement)
	{
		if (remoteEndpointsElement == null)
		{
			return;
		}
		RemoteEndpoints = new List<Uri>();
		IEnumerable<XElement> enumerable = remoteEndpointsElement.Elements("{http://schemas.microsoft.com/sharepoint/2012/app/manifest}RemoteEndpoint");
		foreach (XElement item2 in enumerable)
		{
			Uri item = ParseUrlAttribute(item2, UriKind.Absolute, "Url");
			RemoteEndpoints.Add(item);
		}
	}

	private string ParseStringAttributeWithDefault(XElement root, string attributeName, string defaultValue)
	{
		string text = ParseStringAttribute(root, attributeName);
		if (string.IsNullOrEmpty(text))
		{
			ULS.SendTraceTag(1353357u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppManifest: ParseStringAttributeWithDefault: the attribute '{0}' was not specified, therefore using the default value '{1}'.", attributeName, defaultValue);
			return defaultValue;
		}
		ULS.SendTraceTag(1353358u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "SPAppManifest: ParseStringAttributeWithDefault: the parsed value for attribute '{0}' is '{1}'.", attributeName, text);
		return text;
	}

	private Uri ParseEventEndpoint(XElement element)
	{
		if (element == null)
		{
			return null;
		}
		return ParseUrlElement(element);
	}

	private Guid ParseGuidAttribute(XElement element, string attributeName)
	{
		string value = element.Attribute(attributeName).Value;
		Guid.TryParse(value, out var result);
		return result;
	}

	private void ParseTitleElementForTitleOrTitleToken(XElement element)
	{
		string value = element.Value;
		Regex regex = new Regex("^\\$Resources:.+;$", RegexOptions.None);
		Match match = regex.Match(value);
		if (match.Success)
		{
			TitleToken = value.Substring(11, value.Length - 12);
		}
		else
		{
			Title = value;
		}
	}

	private Uri ParseNullableUrlElement(XElement urlElement, UriKind urlKind = UriKind.RelativeOrAbsolute)
	{
		if (urlElement == null)
		{
			return null;
		}
		return ParseUrlElement(urlElement, urlKind);
	}

	private Uri ParseUrlElement(XElement urlElement, UriKind urlKind = UriKind.RelativeOrAbsolute)
	{
		Uri parsedUrl = null;
		string text = urlElement.Value.Trim();
		if (!TryParseUrl(text, urlKind, out parsedUrl))
		{
			if (!SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUri", text, urlKind.ToString()));
			}
			AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUri", text, urlKind.ToString()));
		}
		return parsedUrl;
	}

	private Uri ParseNullableUrlAttribute(XElement element, UriKind urlKind, string attributeName)
	{
		if (element == null)
		{
			return null;
		}
		XAttribute xAttribute = element.Attribute(attributeName);
		if (xAttribute == null)
		{
			return null;
		}
		return ParseUrlAttribute(element, urlKind, attributeName);
	}

	private Uri ParseUrlAttribute(XElement element, UriKind urlKind, string attributeName)
	{
		XAttribute xAttribute = element.Attribute(attributeName);
		Uri parsedUrl = null;
		if (!TryParseUrl(xAttribute.Value, urlKind, out parsedUrl))
		{
			if (!SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUri", xAttribute.Value, urlKind.ToString()));
			}
			AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUri", xAttribute.Value, urlKind.ToString()));
		}
		return parsedUrl;
	}

	private bool TryParseUrl(string urlValue, UriKind urlKind, out Uri parsedUrl)
	{
		bool flag = Uri.TryCreate(urlValue, urlKind, out parsedUrl);
		if (flag && parsedUrl.IsAbsoluteUri && parsedUrl.Scheme != Uri.UriSchemeHttp && parsedUrl.Scheme != Uri.UriSchemeHttps)
		{
			if (!SPClientSideFrameworkFlights.IsClientSideThirdPartyPackageDeploymentEnabled())
			{
				throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUriScheme", urlValue));
			}
			AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "BadAppManifestUriScheme", urlValue));
		}
		return flag;
	}

	private Version ParseVersionAttribute(XElement element, string attributeName)
	{
		Version result = null;
		XAttribute xAttribute = element.Attribute(attributeName);
		Version.TryParse(xAttribute.Value, out result);
		return result;
	}

	private void ParseWebTemplate(XElement xElement, out string webTemplateId, out string webTemplateFeatureId)
	{
		if (xElement == null)
		{
			webTemplateId = null;
			webTemplateFeatureId = null;
		}
		else
		{
			webTemplateId = ParseStringAttribute(xElement, "Id");
			webTemplateFeatureId = ParseStringAttribute(xElement, "FeatureId");
		}
	}

	private bool TryParseBooleanAttribute(XElement xElement, string attributeName, out bool booleanValue)
	{
		bool result = false;
		booleanValue = false;
		if (xElement == null)
		{
			return result;
		}
		XAttribute xAttribute = xElement.Attribute(attributeName);
		if (xAttribute == null)
		{
			return result;
		}
		return bool.TryParse(xAttribute.Value, out booleanValue);
	}

	protected XDocument ValidateAndLoadManifest(Stream manifestStream)
	{
		XmlReaderSettings settings = CreateXmlReaderSettings(XsdFilePath);
		ULS.SendTraceTag(787361u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Validating XML with XSD: {0}.", XsdFilePath);
		try
		{
			using (manifestStream)
			{
				using SPAppStreamMonitoringWrapper xmlFileStream = new SPAppStreamMonitoringWrapper(manifestStream, 131072L);
				return ValidateAndLoadXML(xmlFileStream, settings);
			}
		}
		catch (AppPackageSizeExceededException ex)
		{
			ULS.SendTraceTag(1118679u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "Caught AppPackageSizeExceededException while loading the app manifest: {0}", ex.ToString());
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestMaxLengthExceeded", 131072), ex);
		}
	}

	private XDocument ValidateAndLoadXML(Stream xmlFileStream, XmlReaderSettings settings)
	{
		ULS.SendTraceTag(787363u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Validating XML file stream.");
		using XmlReader reader = XmlReader.Create(xmlFileStream, settings);
		XDocument result = LoadXDocument(reader);
		if (HasValidationErrors)
		{
			throw new AppPackageValidationException(SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestValidationErrors"), null, ErrorContext);
		}
		return result;
	}

	private XmlReaderSettings CreateXmlReaderSettings(string xsdPath)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.ValidationType = ValidationType.Schema;
		xmlReaderSettings.Schemas.Add("http://schemas.microsoft.com/sharepoint/2012/app/manifest", xsdPath);
		xmlReaderSettings.ValidationEventHandler += ValidationHandler;
		xmlReaderSettings.XmlResolver = null;
		xmlReaderSettings.IgnoreComments = false;
		xmlReaderSettings.IgnoreWhitespace = true;
		return xmlReaderSettings;
	}

	private XDocument LoadXDocument(XmlReader reader)
	{
		XDocument xDocument = null;
		try
		{
			xDocument = XDocument.Load(reader);
		}
		catch (XmlException ex)
		{
			ULS.SendTraceTag(140635u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.High, "App Packaging: XMLException was thrown during Appmanifest validation: {0}", ex.ToString());
			AddMessageToErrorContext(SPResource.GetString(CultureInfo.CurrentUICulture, "AppPackageManifestXmlException"));
		}
		if (xDocument != null)
		{
			if (!string.Equals(xDocument.Root.Name.NamespaceName, "http://schemas.microsoft.com/sharepoint/2012/app/manifest", StringComparison.OrdinalIgnoreCase))
			{
				string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestWrongNamespace", "http://schemas.microsoft.com/sharepoint/2012/app/manifest", xDocument.Root.Name.NamespaceName);
				ULS.SendTraceTag(140636u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, text);
				AddMessageToErrorContext(text);
			}
			if (!string.Equals(xDocument.Root.Name.LocalName, "App", StringComparison.OrdinalIgnoreCase))
			{
				string text2 = SPResource.GetString(CultureInfo.CurrentUICulture, "AppManifestWrongRootNodeName", "App", xDocument.Root.Name.LocalName);
				ULS.SendTraceTag(140637u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, text2);
				AddMessageToErrorContext(text2);
			}
		}
		return xDocument;
	}

	private void AddMessageToErrorContext(string message)
	{
		if (errorContext == null)
		{
			errorContext = new ValidationErrorContext();
		}
		errorContext.AddErrorMessage(message);
	}

	private void ValidationHandler(object sender, ValidationEventArgs e)
	{
		XmlSchemaException exception = e.Exception;
		string text = SPResource.GetString(CultureInfo.CurrentUICulture, "AppXmlValidationError", exception.Message, exception.LineNumber, exception.LinePosition);
		ULS.SendTraceTag(140638u, ULSCat.msoulscat_WSS_AppDeployment, ULSTraceLevel.Verbose, "App Packaging: Appmanifest XML Validation error thrown: {0}", text);
		AddMessageToErrorContext(text);
	}
}
