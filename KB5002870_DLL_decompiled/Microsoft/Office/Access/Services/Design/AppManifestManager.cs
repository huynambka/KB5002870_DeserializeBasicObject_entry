using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using System.Xml.Schema;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.Access.Services.Design;

internal class AppManifestManager
{
	private const int MaxNameLength = 64;

	private const string AccessAppManifestSchema = "AccessAppManifest.xsd";

	internal const string AccessAppTypeAccess = "Access";

	internal const string AccessAppTypeAccessLocked = "AccessLocked";

	internal const string AlchemyAppType = "Alchemy";

	internal const string AccessAppVersion = "1.0.0.0";

	internal const string AccessAppSharePointMinVersion = "16.0.0.0";

	internal const string AccessAppStartPage = "~appWebUrl/default.aspx";

	internal const string AlchemyAppStartPage = "~appWebUrl/alchemyviewer.aspx";

	internal const string AccessAppPrerequisiteAutoProvisioningType = "AutoProvisioning";

	internal const string AccessAppPrerequisiteAutoProvisioningId = "Database";

	internal const string AccessAppPrerequisiteCapabilityType = "Capability";

	internal const string AccessAppPrerequisiteCapabilityId = "{7CC11180-92E4-49F4-AF68-A55CA440E761}";

	internal const string AccessAppRedirectUrl = "access:AuthRequestComplete";

	public static bool IsValidAccessAppManifest(Stream appManifestStream)
	{
		return IsValidAccessAppManifest(XElement.Load(appManifestStream));
	}

	private static bool IsValidAccessAppManifest(XElement appElement)
	{
		string text = null;
		string text2 = null;
		string text3 = null;
		string text4 = null;
		try
		{
			ULS.SendTraceTag(2757389u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AppManifestManager.IsValidAccessAppManifest: Validating the manifest for an Access .app package. Manifest: {0}.", appElement.Value);
			XmlUtilities.ValidateAndParse(XmlUtilities.CreateSchemaSet(new string[1] { "AccessAppManifest.xsd" }), appElement.ToString());
			text = appElement.Attribute(AppManifestConstants.TypeAttribute).Value;
			text2 = appElement.Element(AppManifestConstants.PropertiesElementFullyQualified).Element(AppManifestConstants.WebTemplateElementFullyQualified).Attribute(AppManifestConstants.IdAttribute)
				.Value;
			text3 = appElement.Element(AppManifestConstants.AppPrerequisitesElementFullyQualified).Elements(AppManifestConstants.AppPrerequisiteElementFullyQualified).Single((XElement element) => element.Attribute(AppManifestConstants.AppPrerequisiteTypeAttribute).Value.Equals("AutoProvisioning", StringComparison.Ordinal))
				.Attribute(AppManifestConstants.AppPrerequisiteIdAttribute)
				.Value;
			text4 = appElement.Element(AppManifestConstants.AppPrerequisitesElementFullyQualified).Elements(AppManifestConstants.AppPrerequisiteElementFullyQualified).Single((XElement element) => element.Attribute(AppManifestConstants.AppPrerequisiteTypeAttribute).Value.Equals("Capability", StringComparison.Ordinal))
				.Attribute(AppManifestConstants.AppPrerequisiteIdAttribute)
				.Value;
			ULS.SendTraceTag(2887829u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Verbose, "AppManifestManager.IsValidAccessAppManifest: Extracted values: Type={0}; WebTemplate={1}; AutoProvisioning={2}; Capability={3}.", text, text2, text3, text4);
			return IsTypeAccessApp(text) && text2.Equals("ACCSVC#1") && text3.Equals("Database") && text4.Equals("{7CC11180-92E4-49F4-AF68-A55CA440E761}");
		}
		catch (XmlSchemaException ex)
		{
			ULS.SendTraceTag(2757390u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AppManifestManager.IsValidAccessAppManifest: Exception caught while validating the manifest. Exception: {0}.", ex.Message);
			return false;
		}
	}

	public static bool IsTypeAccessApp(string type)
	{
		if (!string.IsNullOrEmpty(type))
		{
			if (!type.Equals("Access", StringComparison.Ordinal) && !type.Equals("AccessLocked", StringComparison.Ordinal))
			{
				return type.Equals("Alchemy", StringComparison.Ordinal);
			}
			return true;
		}
		return false;
	}

	public static bool IsLockedAccessApp(string type)
	{
		if (!string.IsNullOrEmpty(type))
		{
			return type.Equals("AccessLocked", StringComparison.Ordinal);
		}
		return false;
	}

	public static int GetFirstSupportedLCID(Stream appPackageStream)
	{
		return GetSupportedLCIDsFromAppManifest(AccessPackageBuilder.ExtractAppManifest(appPackageStream))[0];
	}

	public static int[] GetSupportedLCIDsFromAppManifest(XElement appElement)
	{
		XElement xElement = appElement.Element(AppManifestConstants.PropertiesElementFullyQualified);
		return ParseSupportedLanguages(xElement.Element(AppManifestConstants.SupportedLanguagesElementFullyQualified), xElement.Element(AppManifestConstants.SupportedLocalesElementFullyQualified)).ToArray();
	}

	private static IEnumerable<int> ParseSupportedLanguages(XElement supportedLanguagesElement, XElement supportedLocalesElement)
	{
		List<int> list = new List<int>();
		if (supportedLocalesElement != null && supportedLanguagesElement != null)
		{
			ULS.SendTraceTag(3686984u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AppManifestManager.ParseSupportedLanguages: Both SupportedLocales and SupportedLanguages are specified in the app manifest. SupportedLocales will be used");
		}
		if (supportedLocalesElement != null)
		{
			ULS.SendTraceTag(3686985u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AppManifestManager.ParseSupportedLanguages: Retrieving LCIDs from <SupportedLocales> element.");
			IEnumerable<XElement> enumerable = supportedLocalesElement.Elements(AppManifestConstants.SupportedLocaleElementFullyQualified);
			foreach (XElement item in enumerable)
			{
				string value = item.Attribute(AppManifestConstants.CultureNameAttribute).Value;
				list.Add(GetLCIDFromCultureName(value));
			}
		}
		else if (supportedLanguagesElement != null && !string.IsNullOrEmpty(supportedLanguagesElement.Value))
		{
			ULS.SendTraceTag(3686986u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AppManifestManager.ParseSupportedLanguages: Retrieving LCIDs from <SupportedLanguages> element.");
			list = (from c in supportedLanguagesElement.Value.Split(AppManifestConstants.SupportedLanguageDelimiters, StringSplitOptions.RemoveEmptyEntries)
				select GetLCIDFromCultureName(c)).ToList();
		}
		if (list.Count == 0)
		{
			list.Add(CultureInfo.InvariantCulture.LCID);
		}
		return list;
	}

	private static int GetLCIDFromCultureName(string cultureName)
	{
		try
		{
			CultureInfo cultureInfo = CultureInfo.GetCultureInfo(cultureName);
			return cultureInfo.LCID;
		}
		catch (Exception ex)
		{
			ULS.SendTraceTag(3686987u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AppManifestManager.GetCultureFromName: Failed to retrieve LCID info for culture name: {0}. Exception: {1}.", cultureName, ex.Message);
			throw;
		}
	}

	public static void WriteSPAppManifest(string title, Stream stream, Guid packageId, string locale, string appVersion, string appType)
	{
		ULS.SendTraceTag(2757393u, ULSCat.msoulscat_ACCSRV_Design, ULSTraceLevel.Medium, "AppManifestManager.WriteSPAppManifest: Writing Access App Manifest to stream.");
		using XmlWriter xmlWriter = XmlWriter.Create(stream, AccessPackageBuilder.GetXmlWriterSettings());
		bool flag = string.Compare(appType, "Alchemy", StringComparison.OrdinalIgnoreCase) == 0;
		XElement xElement = new XElement(AppManifestConstants.AppElementFullyQualified, new XAttribute(AppManifestConstants.ProductIDAttribute, packageId), new XAttribute(AppManifestConstants.TypeAttribute, appType), new XAttribute(AppManifestConstants.VersionAttribute, appVersion), new XAttribute(AppManifestConstants.SharePointMinVersionAttribute, "16.0.0.0"), new XAttribute(AppManifestConstants.NameAttribute, GetNameFromTitle(title)), new XElement(AppManifestConstants.PropertiesElementFullyQualified, new XElement(AppManifestConstants.StartPageElementFullyQualified, flag ? "~appWebUrl/alchemyviewer.aspx" : "~appWebUrl/default.aspx"), new XElement(AppManifestConstants.TitleElementFullyQualified, title), new XElement(AppManifestConstants.WebTemplateElementFullyQualified, new XAttribute(AppManifestConstants.IdAttribute, "ACCSVC#1")), GetSupportedLocalesElement(locale)), new XElement(AppManifestConstants.AppPermissionRequestsElementFullyQualified), new XElement(AppManifestConstants.AppPrerequisitesElementFullyQualified, new XElement(AppManifestConstants.AppPrerequisiteElementFullyQualified, new XAttribute(AppManifestConstants.AppPrerequisiteTypeAttribute, "AutoProvisioning"), new XAttribute(AppManifestConstants.AppPrerequisiteIdAttribute, "Database")), new XElement(AppManifestConstants.AppPrerequisiteElementFullyQualified, new XAttribute(AppManifestConstants.AppPrerequisiteTypeAttribute, "Capability"), new XAttribute(AppManifestConstants.AppPrerequisiteIdAttribute, "{7CC11180-92E4-49F4-AF68-A55CA440E761}"))), new XElement(AppManifestConstants.AppPrincipalElementFullyQualified, new XElement(AppManifestConstants.InternalElementFullyQualified, new XAttribute(AppManifestConstants.RedirectUrlAttribute, "access:AuthRequestComplete"))));
		xElement.WriteTo(xmlWriter);
		xmlWriter.Flush();
	}

	private static XElement GetSupportedLocalesElement(string locales)
	{
		XElement xElement = new XElement(AppManifestConstants.SupportedLocalesElementFullyQualified);
		string[] array = locales.Split(AppManifestConstants.SupportedLanguageDelimiters);
		foreach (string value in array)
		{
			XElement content = new XElement(AppManifestConstants.SupportedLocaleElementFullyQualified, new XAttribute(AppManifestConstants.CultureNameAttribute, value));
			xElement.Add(content);
		}
		return xElement;
	}

	private static string GetNameFromTitle(string title)
	{
		string input = Regex.Replace(title.Trim(), "\\s+", " ");
		input = Regex.Replace(input, "\\.", "_");
		input = Regex.Replace(input, "\\'", "_");
		if (input.Length > 64)
		{
			input = input.Substring(0, 64);
		}
		if (!Regex.IsMatch(input, "^[a-zA-Z0-9][a-zA-Z0-9\\s-_]*$"))
		{
			input = "App";
		}
		return input;
	}
}
