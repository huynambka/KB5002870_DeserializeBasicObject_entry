using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Web;
using System.Xml;
using System.Xml.Linq;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Utilities;
using Microsoft.SharePoint.Administration;
using Microsoft.SharePoint.Publishing.Design;
using Microsoft.SharePoint.Publishing.Internal;
using Microsoft.SharePoint.Publishing.Internal.Packaging;

namespace Microsoft.SharePoint.Publishing;

[AspNetHostingPermission(SecurityAction.InheritanceDemand, Level = AspNetHostingPermissionLevel.Minimal)]
[AspNetHostingPermission(SecurityAction.LinkDemand, Level = AspNetHostingPermissionLevel.Minimal)]
internal static class DesignPackageUtilities
{
	private const string AppliedDesignGuidKey = "AppliedDesignGuid";

	private const string AppliedDesignMinorVersionKey = "AppliedDesignMinorVersion";

	internal const string MappingsBackupFileName = "__BackupMobileChannelMappings.aspx";

	internal const string DesignOverrideThemesLocationKey = "__OverrideThemesLocation";

	internal const string DesignNewThemesLocationKey = "__NewThemesLocation";

	internal const string PackageFileExtension = ".wsp";

	internal const string SiteRelativeStyleLibraryUrl = "~sitecollection/Style Library";

	private const string FileNameTemplate = "{0}-{1}.{2}.wsp";

	private const string CreatedDesignNameKey = "CreatedDesignName";

	private const string CreatedDesignMinorVersionKey = "CreatedDesignMinorVersion";

	private const string CreatedDesignGuidKey = "CreatedDesignGuid";

	private const string DontSaveInTemplateKey = "DontSaveInTemplate";

	private const string DontSaveInTemplateValue = "true";

	internal static readonly XNamespace SharePointXNamespace = "http://schemas.microsoft.com/sharepoint/";

	internal static SPFolder GetMasterPageGalleryInstallFolder(SPWeb rootWeb)
	{
		SPList catalog = rootWeb.GetCatalog((SPListTemplateType)116);
		return catalog.RootFolder.SubFolders["Installed Designs"];
	}

	internal static SPFolder GetOrCreateInstalledDesignFolder(SPList list)
	{
		return SPFolderHierarchy.GetSubFolder(list.RootFolder, "Installed Designs", fEnsure: true);
	}

	internal static SPFolder GetMasterPageGalleryPackageFolder(SPWeb rootWeb, DesignPackageInfo info)
	{
		SPFolder masterPageGalleryInstallFolder = GetMasterPageGalleryInstallFolder(rootWeb);
		SPFolder val = masterPageGalleryInstallFolder.SubFolders[GetPackageFolderName(info)];
		return val.SubFolders[GetPackageVersionFolderName(info)];
	}

	internal static string GetPackageFolderName(DesignPackageInfo info)
	{
		return info.PackageGuid.ToString("D");
	}

	internal static string GetPackageVersionFolderName(DesignPackageInfo info)
	{
		return "v" + info.MajorVersion + "." + info.MinorVersion;
	}

	internal static string GetPackageSolutionFileName(DesignPackageInfo info)
	{
		if (info.PackageFileName == null)
		{
			return (string.IsNullOrEmpty(info.PackageName) ? GetPackageFolderName(info) : info.PackageName) + "-" + GetPackageVersionFolderName(info) + ".wsp";
		}
		return info.PackageFileName;
	}

	internal static void SetCurrentlyAppliedPackage(SPSite site, DesignPackageInfo info)
	{
		SetAppliedPackageGuid(site, info.PackageGuid);
		SetAppliedPackageMinorVersion(site, info.MinorVersion);
		site.RootWeb.Update();
	}

	internal static DesignPackageInfo GetCurrentlyAppliedPackage(SPSite site)
	{
		DesignPackageInfo designPackageInfo = new DesignPackageInfo();
		designPackageInfo.PackageGuid = CurrentlyAppliedPackageGuid(site);
		designPackageInfo.MinorVersion = CurrentlyAppliedPackageMinorVersion(site);
		designPackageInfo.MajorVersion = 1;
		return designPackageInfo;
	}

	internal static bool IsAssetPartOfCurrentPackageOrSharepointPackage(string assetUrl, string currentlyAppliedPackageUrl)
	{
		if (!IsAssetPartOfCurrentlyAppliedPackage(assetUrl, currentlyAppliedPackageUrl))
		{
			return !IsAssetPartOfInstalledDesigns(assetUrl);
		}
		return true;
	}

	internal static bool IsAssetPartOfInstalledDesigns(string assetUrl)
	{
		return assetUrl.IndexOf("Installed Designs", StringComparison.OrdinalIgnoreCase) != -1;
	}

	internal static bool IsAssetPartOfCurrentlyAppliedPackage(string assetUrl, string currentlyAppliedPackageUrl)
	{
		return assetUrl.IndexOf(currentlyAppliedPackageUrl, StringComparison.OrdinalIgnoreCase) != -1;
	}

	private static int CurrentlyAppliedPackageMinorVersion(SPSite site)
	{
		object itemFromPropertyBag = GetItemFromPropertyBag(site, "AppliedDesignMinorVersion");
		if (itemFromPropertyBag != null)
		{
			return (int)itemFromPropertyBag;
		}
		return 0;
	}

	private static Guid CurrentlyAppliedPackageGuid(SPSite site)
	{
		object itemFromPropertyBag = GetItemFromPropertyBag(site, "AppliedDesignGuid");
		if (itemFromPropertyBag != null)
		{
			return new Guid((string)itemFromPropertyBag);
		}
		return Guid.Empty;
	}

	internal static object GetItemFromPropertyBag(SPSite site, string key)
	{
		object obj = site.RootWeb.AllProperties[key];
		if (obj == null)
		{
			return null;
		}
		return obj;
	}

	private static void SetAppliedPackageMinorVersion(SPSite site, int minorVersion)
	{
		SetItemFromPropertyBag(site, "AppliedDesignMinorVersion", minorVersion);
	}

	private static void SetAppliedPackageGuid(SPSite site, Guid packageGuid)
	{
		SetItemFromPropertyBag(site, "AppliedDesignGuid", packageGuid.ToString());
	}

	internal static object SetItemFromPropertyBag(SPSite site, string key, object value)
	{
		site.RootWeb.AllProperties[key] = value;
		return value;
	}

	internal static void CheckDesignRights(SPWeb rootWeb)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		if (!((SPSecurableObject)rootWeb).DoesUserHavePermissions(CommonUtilities.DesignerRequiredRightsMask))
		{
			throw new UnauthorizedAccessException();
		}
	}

	internal static void ActivateOrDeactivateFeaturesFromSolution(SPSite site, DesignPackageInfo info, Guid solutionId, bool activate = true)
	{
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		ULS.SendTraceTag(1356299u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Start Activation of Features for Package: {0}", info);
		try
		{
			DesignUtilities.DisableDesignLocker();
			foreach (SPFeatureDefinition item in (SPPersistedObjectCollection<SPFeatureDefinition>)(object)site.FeatureDefinitions)
			{
				if (item.SolutionId == solutionId && (int)item.Scope == 2)
				{
					if (activate)
					{
						ULS.SendTraceTag(1356300u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Start Activating Feature: {1} for Package: {0}", info, item.Id);
						site.Features.Add(item.Id, true, (SPFeatureDefinitionScope)2);
						ULS.SendTraceTag(1356301u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Activated Feature: {1} for Package: {0}", info, item.Id);
					}
					else
					{
						ULS.SendTraceTag(1356302u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Start Deactivating Feature: {1} for Package: {0}", info, item.Id);
						site.Features.Remove(item.Id, true);
						ULS.SendTraceTag(1356303u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Deactivated Feature: {1} for Package: {0}", info, item.Id);
					}
				}
			}
		}
		finally
		{
			DesignUtilities.EnableDesignLocker();
		}
		ULS.SendTraceTag(1356304u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "Activated Features for Package: {0}", info);
	}

	internal static SPFolder GetStyleLibPackageFolder(SPWeb rootWeb, DesignPackageInfo info)
	{
		SPFolder styleLibraryInstallFolder = GetStyleLibraryInstallFolder(rootWeb);
		SPFolder packageFolder = GetPackageFolder(info, styleLibraryInstallFolder);
		return GetVersionFolder(info, packageFolder);
	}

	internal static SPFolder GetThemeGalleryPackageFolder(SPWeb rootWeb, DesignPackageInfo info)
	{
		SPFolder themeGalleryInstallFolder = GetThemeGalleryInstallFolder(rootWeb);
		SPFolder packageFolder = GetPackageFolder(info, themeGalleryInstallFolder);
		return GetVersionFolder(info, packageFolder);
	}

	internal static SPFolder GetInternalThemePackageFolder(SPWeb rootWeb, DesignPackageInfo info)
	{
		SPFolder internalThemeInstallFolder = GetInternalThemeInstallFolder(rootWeb);
		SPFolder packageFolder = GetPackageFolder(info, internalThemeInstallFolder);
		return GetVersionFolder(info, packageFolder);
	}

	internal static SPFolder GetStyleLibraryInstallFolder(SPWeb rootWeb)
	{
		if (CommonUtilities.TryGetListByUrl(rootWeb, "Style Library", out var list))
		{
			return GetInstalledDesignsFolder(list);
		}
		return null;
	}

	internal static SPFolder GetThemeGalleryInstallFolder(SPWeb rootWeb)
	{
		SPList catalog = rootWeb.GetCatalog((SPListTemplateType)123);
		return GetInstalledDesignsFolder(catalog);
	}

	internal static SPFolder GetInternalThemeInstallFolder(SPWeb rootWeb)
	{
		SPFolder subFolder = SPFolderHierarchy.GetSubFolder(rootWeb.RootFolder, "_themes", fEnsure: false);
		if (subFolder == null)
		{
			return null;
		}
		return SPFolderHierarchy.GetSubFolder(subFolder, "Installed Designs", fEnsure: false);
	}

	internal static SPFolder GetInstalledDesignsFolder(SPList list)
	{
		return SPFolderHierarchy.GetSubFolder(list.RootFolder, "Installed Designs", fEnsure: false);
	}

	internal static SPFolder GetPackageFolder(DesignPackageInfo info, SPFolder installDesignFolder)
	{
		if (installDesignFolder == null)
		{
			return null;
		}
		return SPFolderHierarchy.GetSubFolder(installDesignFolder, GetPackageFolderName(info), fEnsure: false);
	}

	internal static SPFolder GetVersionFolder(DesignPackageInfo info, SPFolder packageFolder)
	{
		if (packageFolder == null)
		{
			return null;
		}
		return SPFolderHierarchy.GetSubFolder(packageFolder, GetPackageVersionFolderName(info), fEnsure: false);
	}

	internal static string UpdateNodeForSmallBusinessWebsiteExport(string packageUrl, DesignPackageInfo info, DesignPackageContext context)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected O, but got Unknown
		if (packageUrl.IndexOf("/Installed Designs/", StringComparison.OrdinalIgnoreCase) != -1)
		{
			return packageUrl;
		}
		SPFieldUrlValue val = new SPFieldUrlValue(packageUrl);
		packageUrl = val.Url;
		bool flag = !val.Url.Equals(val.Description, StringComparison.OrdinalIgnoreCase);
		string text = context.Site.RootWeb.Url;
		if (!context.Site.RootWeb.Url.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			text += "/";
		}
		string text2 = ((packageUrl.StartsWith(text, StringComparison.OrdinalIgnoreCase) && packageUrl.Length > text.Length) ? packageUrl.Substring(text.Length) : packageUrl);
		bool flag2 = false;
		if (text2.Length == packageUrl.Length)
		{
			flag2 = true;
		}
		List<string> librariesToExportList = PackagingContextData.LibrariesToExportList;
		foreach (string item in librariesToExportList)
		{
			if (text2.IndexOf(item, StringComparison.OrdinalIgnoreCase) == 0)
			{
				text2 = FormatModuleForSmallBusinessWebsite(item, info) + ((item.Length == text2.Length) ? string.Empty : text2.Substring(item.Length));
				break;
			}
		}
		val.Url = (flag2 ? text2 : (text + text2));
		if (!flag)
		{
			return val.Url;
		}
		return ((object)val).ToString();
	}

	internal static bool ShouldComposedLookItemBeIncludedInPackage(XElement element)
	{
		return GetFieldFromRowElement(element, "IncludeInPackage")?.Value.Equals("TRUE", StringComparison.OrdinalIgnoreCase) ?? false;
	}

	internal static bool ShouldComposedLookItemUrlBeUpdated(string elementValue, DesignPackageContext context)
	{
		string composedLookItemUrlFromFieldValue = GetComposedLookItemUrlFromFieldValue(elementValue, context);
		GhostedFileState ghostedFileState = GetGhostedFileState(context, composedLookItemUrlFromFieldValue);
		ULS.SendTraceTag(2152603u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "[Design Package Export] - ComposedLookItemUrl '{0}' GhostedFileState: {1}", composedLookItemUrlFromFieldValue, ghostedFileState);
		return ghostedFileState == GhostedFileState.UnghostedFile;
	}

	private static string GetComposedLookItemUrlFromFieldValue(string elementValue, DesignPackageContext context)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected O, but got Unknown
		SPFieldUrlValue val = new SPFieldUrlValue(elementValue);
		return GetSiteRelativePath(val.Url, context.Site.RootWeb.Url);
	}

	private static string GetSiteRelativePath(string path, string siteUrl)
	{
		if (!siteUrl.EndsWith("/", StringComparison.OrdinalIgnoreCase))
		{
			siteUrl += "/";
		}
		if (path.StartsWith(siteUrl, StringComparison.OrdinalIgnoreCase))
		{
			return path.Substring(siteUrl.Length);
		}
		return path;
	}

	internal static XElement GetFieldFromRowElement(XElement element, string fieldName)
	{
		return (from field in element.Elements(XName.Get("Field", SharePointXNamespace.ToString()))
			where field.Attribute("Name") != null && field.Attribute("Name").Value.Equals(fieldName, StringComparison.OrdinalIgnoreCase)
			select field).FirstOrDefault();
	}

	internal static void AddFieldToRowElement(XElement element, string fieldName, string fieldValue)
	{
		element.Add(new XElement(SharePointXNamespace + "Field", fieldValue, new XAttribute("Name", fieldName)));
	}

	internal static bool IsElementPartOfDesignGalleryList(XElement element)
	{
		XElement xElement = element.Ancestors(XName.Get("ListInstance", SharePointXNamespace.ToString())).FirstOrDefault();
		return xElement.Attribute("Url")?.Value.Equals("_catalogs/design", StringComparison.OrdinalIgnoreCase) ?? false;
	}

	internal static void DeletePackageFolder(SPFolder packageFolder)
	{
		CommonUtilities.ConfirmNotNull(packageFolder, "packageFolder");
		SPFolder parentFolder = packageFolder.ParentFolder;
		if (packageFolder.Exists)
		{
			packageFolder.Delete();
			if (parentFolder != null && ((SPBaseCollection)parentFolder.SubFolders).Count == 0)
			{
				parentFolder.Delete();
			}
		}
	}

	internal static string FormatModuleForSmallBusinessWebsite(string catalogUrl, DesignPackageInfo info)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}/{1}/{2}/{3}", catalogUrl, "Installed Designs", GetPackageFolderName(info), GetPackageVersionFolderName(info));
	}

	internal static string GetCreatedPackageFileName(DesignPackageInfo packageInfo)
	{
		return string.Format(CultureInfo.InvariantCulture, "{0}-{1}.{2}.wsp", new object[3] { packageInfo.PackageName, packageInfo.MajorVersion, packageInfo.MinorVersion });
	}

	internal static int DeterminePackageNameMaxLength(DesignPackageInfo packageInfo)
	{
		DesignPackageInfo packageInfo2 = new DesignPackageInfo(string.Empty, packageInfo.PackageGuid, packageInfo.MajorVersion, packageInfo.MinorVersion);
		return checked(128 - GetCreatedPackageFileName(packageInfo2).Length);
	}

	internal static DesignPackageInfo DetermineNewPackageInfo(SPWeb web, string packageName)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		Guid createdDesignId = GetCreatedDesignId(web);
		int majorVersion = 1;
		int createdDesignMinorVersion = GetCreatedDesignMinorVersion(web);
		string createdDesignName = GetCreatedDesignName(web, createdDesignId, packageName, majorVersion, createdDesignMinorVersion);
		DesignPackageInfo designPackageInfo = new DesignPackageInfo(createdDesignName, createdDesignId, majorVersion, createdDesignMinorVersion);
		ULS.SendTraceTag(1411207u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "New package info is loaded; '{0}'", designPackageInfo.ToString());
		return designPackageInfo;
	}

	private static Guid GetCreatedDesignId(SPWeb web)
	{
		string webProperty = GetWebProperty(web, "CreatedDesignGuid");
		Guid result = Guid.Empty;
		if (web.Site.IsSmallBusinessWebsite() && !Guid.TryParse(webProperty, out result))
		{
			result = Guid.NewGuid();
		}
		return result;
	}

	private static string GetCreatedDesignName(SPWeb web, Guid id, string requestedName, int majorVersion, int minorVersion)
	{
		if (!string.IsNullOrEmpty(requestedName))
		{
			return requestedName;
		}
		string text = GetWebProperty(web, "CreatedDesignName");
		if (string.IsNullOrEmpty(text))
		{
			text = GetDefaultName(web, id, majorVersion, minorVersion);
		}
		return text;
	}

	private static int GetCreatedDesignMinorVersion(SPWeb web)
	{
		string webProperty = GetWebProperty(web, "CreatedDesignMinorVersion");
		if (int.TryParse(webProperty, out var result))
		{
			return checked(result + 1);
		}
		return 0;
	}

	private static string GetWebProperty(SPWeb web, string propertyName)
	{
		return CommonUtilities.GetStringProperty(web.AllProperties, propertyName, string.Empty);
	}

	private static string GetDefaultName(SPWeb web, Guid id, int majorVersion, int minorVersion)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		int num = DeterminePackageNameMaxLength(new DesignPackageInfo(string.Empty, Guid.Empty, majorVersion, minorVersion));
		if (!string.IsNullOrEmpty(web.Title) && web.Title.Length <= num)
		{
			return web.Title;
		}
		return Resources.GetFormattedString("HtmlDesignDesignPackageDefaultName", id);
	}

	internal static void SavePackageInfo(SPWeb web, DesignPackageInfo packageInfo)
	{
		CommonUtilities.ConfirmNotNull(web, "web");
		CommonUtilities.ConfirmNotNull(packageInfo, "packageInfo");
		CommonUtilities.ConfirmNotNullOrEmpty(packageInfo.PackageName, "packageName");
		Hashtable allProperties = web.AllProperties;
		CommonUtilities.SetStringProperty(allProperties, "CreatedDesignName", packageInfo.PackageName);
		CommonUtilities.SetIntProperty(allProperties, "CreatedDesignMinorVersion", packageInfo.MinorVersion);
		CommonUtilities.SetStringProperty(allProperties, "CreatedDesignGuid", packageInfo.PackageGuid.ToString());
		web.Update();
		ULS.SendTraceTag(1411208u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Package info is saved; '{0}'", packageInfo.ToString());
	}

	internal static void RunFileSystemOrXmlActionAndLogKnownExceptions(string actionName, string path, Action action)
	{
		//IL_0123: Unknown result type (might be due to invalid IL or missing references)
		Exception ex = null;
		string text = null;
		try
		{
			action();
		}
		catch (ArgumentNullException ex2)
		{
			ex = ex2;
			text = Resources.GetString("HtmlDesignDesignPackageErrorInternalException");
		}
		catch (ArgumentException ex3)
		{
			ex = ex3;
			text = Resources.GetString("HtmlDesignDesignPackageErrorInternalException");
		}
		catch (NotSupportedException ex4)
		{
			ex = ex4;
			text = Resources.GetString("HtmlDesignDesignPackageErrorInternalException");
		}
		catch (DirectoryNotFoundException ex5)
		{
			ex = ex5;
			text = Resources.GetString("HtmlDesignDesignPackageErrorInternalException");
		}
		catch (FileNotFoundException ex6)
		{
			ex = ex6;
			text = Resources.GetString("HtmlDesignDesignPackageErrorInternalException");
		}
		catch (XmlException ex7)
		{
			ex = ex7;
			text = Resources.GetString("HtmlDesignDesignPackageErrorInternalException");
		}
		catch (UnauthorizedAccessException ex8)
		{
			ex = ex8;
			text = Resources.GetString("HtmlDesignDesignPackageErrorInternalException");
		}
		catch (SecurityException ex9)
		{
			ex = ex9;
			text = Resources.GetString("HtmlDesignDesignPackageErrorInternalException");
		}
		catch (PathTooLongException ex10)
		{
			ex = ex10;
			text = Resources.GetFormattedString("HtmlDesignDesignPackageErrorPathTooLong", path);
		}
		catch (IOException ex11)
		{
			ex = ex11;
			text = Resources.GetString("HtmlDesignDesignPackageErrorInternalException");
		}
		if (ex != null)
		{
			string output = string.Format(CultureInfo.InvariantCulture, "[Design Package Export] {0} is thrown while processing file. IO Operation: '{1}', File/Directory: '{2}'.", new object[3]
			{
				ex.GetType().ToString(),
				actionName,
				path
			});
			ULS.SendTraceTag(1411209u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, output);
			throw new SPException(text, ex);
		}
	}

	internal static XElement LoadAsXElement(string filePath)
	{
		CommonUtilities.ConfirmNotNull(filePath, "filePath");
		XElement rootElement = null;
		RunFileSystemOrXmlActionAndLogKnownExceptions("Load Xml", filePath, delegate
		{
			rootElement = XElement.Load(filePath);
		});
		ULS.SendTraceTag(1411210u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.Verbose, "Xml file '{0}' is parsed and loaded.", filePath);
		return rootElement;
	}

	internal static void SaveXElementToFile(string filePath, XElement element)
	{
		CommonUtilities.ConfirmNotNull(filePath, "filePath");
		CommonUtilities.ConfirmNotNull(element, "element");
		RunFileSystemOrXmlActionAndLogKnownExceptions("Save Xml", filePath, delegate
		{
			XmlWriterSettings settings = new XmlWriterSettings
			{
				Indent = true,
				OmitXmlDeclaration = true
			};
			using XmlWriter writer = XmlWriter.Create(filePath, settings);
			element.Save(writer);
		});
	}

	internal static string GetLocalNameInUpperCase(XElement element)
	{
		return element.Name.LocalName.ToUpperInvariant();
	}

	internal static bool HasLocalName(XElement element, string localName)
	{
		return element.Name.LocalName.Equals(localName, StringComparison.OrdinalIgnoreCase);
	}

	internal static bool HasLocalName(XElement element, string[] possibleValues)
	{
		string localName = element.Name.LocalName;
		bool result = false;
		foreach (string strB in possibleValues)
		{
			if (string.Compare(localName, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal static string GetAttributeValue(XElement element, XName firstAttributeName, XName secondAttributeName = null)
	{
		return GetAttribute(element, firstAttributeName, secondAttributeName)?.Value;
	}

	internal static bool GetBoolAttribute(XElement element, string childXName, string attributeXName, bool defaultValue)
	{
		bool result = defaultValue;
		XElement xElement = element.Element(childXName);
		if (xElement != null)
		{
			string attributeValue = GetAttributeValue(xElement, attributeXName);
			if (attributeValue != null && !bool.TryParse(attributeValue, out result))
			{
				result = defaultValue;
			}
		}
		return result;
	}

	internal static void RemoveAttributeIfExists(XElement element, XName attributeName)
	{
		GetAttributeByMatchingNameCaseInsensitively(element, attributeName)?.Remove();
	}

	internal static bool HasAttributeValue(XElement element, XName attributeName, string value)
	{
		string attributeValue = GetAttributeValue(element, attributeName);
		if (attributeValue == null)
		{
			return false;
		}
		return string.Compare(attributeValue, value, StringComparison.OrdinalIgnoreCase) == 0;
	}

	internal static bool HasAttributeValue(XElement element, XName attributeName, string[] possibleValues)
	{
		string attributeValue = GetAttributeValue(element, attributeName);
		if (attributeValue == null)
		{
			return false;
		}
		bool result = false;
		foreach (string strB in possibleValues)
		{
			if (string.Compare(attributeValue, strB, StringComparison.OrdinalIgnoreCase) == 0)
			{
				result = true;
				break;
			}
		}
		return result;
	}

	internal static bool AttributeValueStartsWith(XElement element, XName attributeName, string[] possiblePrefixes)
	{
		string attributeValue = GetAttributeValue(element, attributeName);
		if (attributeValue == null)
		{
			return false;
		}
		bool result = false;
		foreach (string value in possiblePrefixes)
		{
			if (attributeValue.StartsWith(value, StringComparison.OrdinalIgnoreCase))
			{
				result = true;
				break;
			}
		}
		return result;
	}

	private static XAttribute GetAttributeByMatchingNameCaseInsensitively(XElement element, XName attributeName)
	{
		string attributeNameString = attributeName.ToString();
		return (from a in element.Attributes()
			where a.Name.LocalName.Equals(attributeNameString, StringComparison.OrdinalIgnoreCase)
			select a).FirstOrDefault();
	}

	internal static XAttribute GetAttribute(XElement element, XName firstAttributeName, XName secondAttributeName = null)
	{
		XAttribute attributeByMatchingNameCaseInsensitively = GetAttributeByMatchingNameCaseInsensitively(element, firstAttributeName);
		if (attributeByMatchingNameCaseInsensitively == null && secondAttributeName != null)
		{
			attributeByMatchingNameCaseInsensitively = GetAttributeByMatchingNameCaseInsensitively(element, secondAttributeName);
		}
		return attributeByMatchingNameCaseInsensitively;
	}

	internal static void SetAttributeValue(XElement element, XName attributeName, string value)
	{
		XAttribute attribute = GetAttribute(element, attributeName);
		CommonUtility.ConfirmNotNull(attribute, attributeName.ToString());
		attribute.Value = value;
	}

	internal static void DeleteEmptyFoldersEvenIfContainsGuidFiles(string folderPath)
	{
		string[] directories = Directory.GetDirectories(folderPath);
		string[] array = directories;
		foreach (string folderPath2 in array)
		{
			DeleteEmptyFoldersEvenIfContainsGuidFiles(folderPath2);
		}
		if (Directory.GetDirectories(folderPath).Length == 0 && Directory.GetFiles(folderPath).Length == 0)
		{
			Directory.Delete(folderPath);
		}
	}

	internal static string GetLibraryUrl(DesignPackageContext context, string url)
	{
		return context.LibrariesToExport.Where((string libraryUrl) => IsUrlInVirtualDirectory(url, libraryUrl)).FirstOrDefault();
	}

	internal static bool IsUrlInVirtualDirectory(string url, IEnumerable<string> possibleBaseUrls)
	{
		return possibleBaseUrls.Where((string baseUrl) => IsUrlInVirtualDirectory(url, baseUrl)).Any();
	}

	internal static bool IsUrlInVirtualDirectory(string url, string baseUrl)
	{
		if (!url.Equals(baseUrl, StringComparison.OrdinalIgnoreCase))
		{
			return url.StartsWith(CommonUtilities.ConcatUrls(baseUrl, string.Empty), StringComparison.OrdinalIgnoreCase);
		}
		return true;
	}

	internal static bool FileSystemPathStartsWith(string path, string basePath)
	{
		return path.StartsWith(CommonUtilities.ConcatFileSystemPaths(basePath, string.Empty), StringComparison.OrdinalIgnoreCase);
	}

	internal static GhostedFileState GetGhostedFileState(DesignPackageContext context, string url)
	{
		if (url == null || !context.GhostedFileStates.TryGetValue(url.ToUpperInvariant(), out var value))
		{
			return GhostedFileState.FileDoesNotExist;
		}
		return value;
	}

	internal static string ConvertToStringForULS(XElement element)
	{
		string[] array = new string[4] { "Location", "Url", "Name", "ID" };
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("<");
		stringBuilder.Append(element.Name.LocalName);
		string[] array2 = array;
		foreach (string text in array2)
		{
			XAttribute attributeByMatchingNameCaseInsensitively = GetAttributeByMatchingNameCaseInsensitively(element, text);
			if (attributeByMatchingNameCaseInsensitively != null)
			{
				stringBuilder.Append(" ");
				stringBuilder.Append(text);
				stringBuilder.Append("='");
				stringBuilder.Append(attributeByMatchingNameCaseInsensitively.Value);
				stringBuilder.Append("'");
				break;
			}
		}
		stringBuilder.Append(" />");
		return stringBuilder.ToString();
	}

	internal static XElement CreateFeatureProperty(string key, string value)
	{
		return new XElement(SharePointXNamespace + "Property", new XAttribute("Key", key), new XAttribute("Value", value));
	}

	internal static void DeleteFileOnTheLocalFileSystem(string filePath)
	{
		CommonUtilities.ConfirmNotNull(filePath, "filePath");
		RunFileSystemOrXmlActionAndLogKnownExceptions("Delete File", filePath, delegate
		{
			if (File.Exists(filePath))
			{
				File.Delete(filePath);
			}
		});
	}

	internal static void DeleteDirectoryAndItsChildrenOnTheLocalFileSystem(string directoryPath)
	{
		CommonUtilities.ConfirmNotNull(directoryPath, "directoryPath");
		RunFileSystemOrXmlActionAndLogKnownExceptions("Delete Directory", directoryPath, delegate
		{
			Directory.Delete(directoryPath, recursive: true);
		});
	}

	internal static void CreateDirectory(string directoryPath)
	{
		CommonUtilities.ConfirmNotNull(directoryPath, "directoryPath");
		RunFileSystemOrXmlActionAndLogKnownExceptions("Create Directory", directoryPath, delegate
		{
			Directory.CreateDirectory(directoryPath);
		});
	}

	internal static void MoveDirectory(string sourcePath, string targetPath)
	{
		CommonUtilities.ConfirmNotNull(sourcePath, "sourcePath");
		CommonUtilities.ConfirmNotNull(targetPath, "targetPath");
		RunFileSystemOrXmlActionAndLogKnownExceptions("Move Directory", sourcePath, delegate
		{
			Directory.Move(sourcePath, targetPath);
		});
	}

	internal static string ReadAllTextFromFile(string filePath, Encoding encoding)
	{
		CommonUtilities.ConfirmNotNull(filePath, "filePath");
		CommonUtilities.ConfirmNotNull(encoding, "encoding");
		string fileContent = null;
		RunFileSystemOrXmlActionAndLogKnownExceptions("Read All Text From File", filePath, delegate
		{
			fileContent = File.ReadAllText(filePath, encoding);
		});
		return fileContent;
	}

	internal static void WriteAllTextToFile(string filePath, string fileContent, Encoding encoding)
	{
		CommonUtilities.ConfirmNotNull(filePath, "filePath");
		CommonUtilities.ConfirmNotNull(fileContent, "fileContent");
		CommonUtilities.ConfirmNotNull(encoding, "encoding");
		RunFileSystemOrXmlActionAndLogKnownExceptions("Write All Text To File", filePath, delegate
		{
			File.WriteAllText(filePath, fileContent, encoding);
		});
	}

	internal static void AddOrRemoveDontSaveInTemplate(SPFolder folder, bool isAddOperation)
	{
		//IL_018c: Expected O, but got Unknown
		CommonUtilities.ConfirmNotNull(folder, "folder");
		string text = (isAddOperation ? "add" : "remove");
		try
		{
			if (folder.Exists)
			{
				string text2 = null;
				if (folder.Properties["DontSaveInTemplate"] != null)
				{
					text2 = folder.Properties["DontSaveInTemplate"].ToString();
				}
				if (isAddOperation)
				{
					if (text2 == null || !text2.Equals("true", StringComparison.OrdinalIgnoreCase))
					{
						folder.Properties["DontSaveInTemplate"] = "true";
						folder.Update();
						ULS.SendTraceTag(2208663u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "AddOrRemoveDontSaveInTemplate(): Add operation is successfully completed on folder '{0}'.", folder.ServerRelativeUrl);
					}
					else
					{
						ULS.SendTraceTag(2208664u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "AddOrRemoveDontSaveInTemplate(): DontSaveInTemplate property already set in folder '{0}'. Skipping add operation.", folder.ServerRelativeUrl);
					}
				}
				else if (text2 != null)
				{
					folder.Properties.Remove("DontSaveInTemplate");
					folder.Update();
					ULS.SendTraceTag(2208665u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "AddOrRemoveDontSaveInTemplate(): Remove operation is successfully completed on folder '{0}'.", folder.ServerRelativeUrl);
				}
				else
				{
					ULS.SendTraceTag(2208666u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.VerboseEx, "AddOrRemoveDontSaveInTemplate(): DontSaveInTemplate property is not found in folder '{0}'. Skipping remove operation.", folder.ServerRelativeUrl);
				}
			}
			else
			{
				ULS.SendTraceTag(2208667u, ULSCat.msoulscat_CMS_Publishing, ULSTraceLevel.High, "AddOrRemoveDontSaveInTemplate(): Folder '{0}' does not exist. Skipping {1} operation.", folder.ServerRelativeUrl, text);
			}
		}
		catch (SPException ex)
		{
			SPException ex2 = ex;
			ULS.SendExceptionTag(2208668u, ULSCat.msoulscat_CMS_Publishing, (Exception)(object)ex2, "AddOrRemoveDontSaveInTemplate(): an exception is thrown while applying {0} operation on folder '{1}'.", text, folder.ServerRelativeUrl);
		}
	}

	internal static string GetAppliedThemeFolderWebRelativeUrl(SPWeb web)
	{
		string text = web.ThemedCssFolderUrl;
		if (!string.IsNullOrEmpty(text))
		{
			text = text.Substring(web.ServerRelativeUrl.Length);
			text = text.TrimStart('/');
		}
		return text;
	}
}
