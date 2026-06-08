using System.Xml.Linq;

namespace Microsoft.Office.Access.Services.Design;

internal class AppManifestConstants
{
	private const string AppPackageRootName = "App";

	private const string PropertiesElement = "Properties";

	private const string StartPageElement = "StartPage";

	private const string TitleElement = "Title";

	private const string WebTemplateElement = "WebTemplate";

	private const string SupportedLanguagesElement = "SupportedLanguages";

	private const string SupportedLocalesElement = "SupportedLocales";

	private const string SupportedLocaleElement = "SupportedLocale";

	private const string AppPermissionRequestsElement = "AppPermissionRequests";

	private const string AppPrerequisitesElement = "AppPrerequisites";

	private const string AppPrerequisiteElement = "AppPrerequisite";

	private const string AppPrincipalElement = "AppPrincipal";

	private const string InternalElement = "Internal";

	internal static readonly XNamespace AppManifestNamespace = "http://schemas.microsoft.com/sharepoint/2012/app/manifest";

	internal static readonly XName ProductIDAttribute = "ProductID";

	internal static readonly XName TypeAttribute = "Type";

	internal static readonly XName VersionAttribute = "Version";

	internal static readonly XName SharePointMinVersionAttribute = "SharePointMinVersion";

	internal static readonly XName NameAttribute = "Name";

	internal static readonly XName IdAttribute = "Id";

	internal static readonly XName AppPrerequisiteIdAttribute = "ID";

	internal static readonly XName AppPrerequisiteTypeAttribute = "Type";

	internal static readonly XName RedirectUrlAttribute = "RedirectUrl";

	internal static readonly XName CultureNameAttribute = "CultureName";

	internal static readonly XName AppElementFullyQualified = AppManifestNamespace + "App";

	internal static readonly XName PropertiesElementFullyQualified = AppManifestNamespace + "Properties";

	internal static readonly XName StartPageElementFullyQualified = AppManifestNamespace + "StartPage";

	internal static readonly XName TitleElementFullyQualified = AppManifestNamespace + "Title";

	internal static readonly XName WebTemplateElementFullyQualified = AppManifestNamespace + "WebTemplate";

	internal static readonly XName SupportedLanguagesElementFullyQualified = AppManifestNamespace + "SupportedLanguages";

	internal static readonly XName SupportedLocalesElementFullyQualified = AppManifestNamespace + "SupportedLocales";

	internal static readonly XName SupportedLocaleElementFullyQualified = AppManifestNamespace + "SupportedLocale";

	internal static readonly XName AppPermissionRequestsElementFullyQualified = AppManifestNamespace + "AppPermissionRequests";

	internal static readonly XName AppPrerequisitesElementFullyQualified = AppManifestNamespace + "AppPrerequisites";

	internal static readonly XName AppPrerequisiteElementFullyQualified = AppManifestNamespace + "AppPrerequisite";

	internal static readonly XName AppPrincipalElementFullyQualified = AppManifestNamespace + "AppPrincipal";

	internal static readonly XName InternalElementFullyQualified = AppManifestNamespace + "Internal";

	internal static readonly char[] SupportedLanguageDelimiters = new char[1] { ';' };
}
