using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPOfficeExtensionManifest1_1 : SPOfficeExtensionManifestBase
{
	private const string ManifestSchemaPath = "template\\xml\\WefExtensionManifestSchema1_1.xsd";

	private const string OfficeWebExtensionNamespace = "http://schemas.microsoft.com/office/appforoffice/1.1";

	private const string ManifestVersion = "1.1";

	private const string DefaultLocaleElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}DefaultLocale";

	private const string DefaultSettingsElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}DefaultSettings";

	private const string DescriptionElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Description";

	private const string DisplayNameElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}DisplayName";

	private const string CapabilitiesElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Capabilities";

	private const string DictionaryElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Dictionary";

	private const string TargetLanguagesElementFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}TargetDialects";

	private const string IdElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Id";

	private const string AlternateIdElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}AlternateId";

	private const string ProviderNameElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}ProviderName";

	private const string RequestedHeightElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}RequestedHeight";

	private const string RequestedWidthElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}RequestedWidth";

	private const string ThumbnailElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}IconUrl";

	private const string VersionElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Version";

	private const string HighResolutionIconUrlElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}HighResolutionIconUrl";

	private const string HostsElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Hosts";

	private const string RequirementsElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Requirements";

	private const string TaskPaneAppVersionOverridesElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}TaskPaneAppVersionOverrides";

	private const string ContentAppVersionOverridesElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}ContentAppVersionOverrides";

	internal const string CapabilitiesFormat = "<OEC><Capabilities></Capabilities><Version1_1>\r\n            {0}\r\n            {1}\r\n            {2}\r\n            </Version1_1>\r\n            <TaskPaneAppVersionOverrides>\r\n            {3}\r\n            </TaskPaneAppVersionOverrides>\r\n            <ContentAppVersionOverrides>\r\n            {4}\r\n            </ContentAppVersionOverrides>\r\n            </OEC>";

	private static ISPReaderWriterLock cacheLock = SPReaderWriterLock.Create("SPOfficeExtensionManifestCacheLock1_1", ULSCat.msoulscat_WSS_AppMarketplace, 90000, LockRecursionPolicy.NoRecursion);

	private static string manifestSchema = null;

	internal static string ManifestSchema
	{
		get
		{
			string pathToXsd = null;
			try
			{
				if (manifestSchema == null)
				{
					using (cacheLock.AcquireWriterLock())
					{
						if (manifestSchema == null)
						{
							pathToXsd = SPUtility.GetVersionedGenericSetupPath("template\\xml\\WefExtensionManifestSchema1_1.xsd", 15);
							string xsdContent = null;
							SecurityContext.RunAsProcess(delegate
							{
								xsdContent = File.ReadAllText(pathToXsd);
							});
							manifestSchema = xsdContent;
						}
					}
				}
			}
			catch (Exception ex)
			{
				ULS.SendTraceTag(4485534u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot load the Agave schema 1.1 from '{0}'. Error: {1}", pathToXsd, ex);
				throw;
			}
			return manifestSchema;
		}
	}

	internal SPOfficeExtensionManifest1_1(Stream stream)
	{
		ULS.SendTraceTag(5017801u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Promoting version 1.1 Agave manifest properties");
		using XmlReader xsdReader = XmlReader.Create(new StringReader(ManifestSchema));
		XmlReaderSettings xmlReaderSettings = SPOfficeExtensionManifestBase.GetXmlReaderSettings("http://schemas.microsoft.com/office/appforoffice/1.1", xsdReader);
		using XmlReader reader = XmlReader.Create(stream, xmlReaderSettings);
		XDocument xDocument = XDocument.Load(reader);
		XElement root = xDocument.Root;
		XAttribute xAttribute = root.Attribute("{http://www.w3.org/2001/XMLSchema-instance}type");
		base.Type = ((xAttribute == null) ? string.Empty : xAttribute.Value);
		int num = base.Type.LastIndexOf(':');
		if (num > 0)
		{
			base.Type = base.Type.Substring(num + 1);
		}
		XElement xElement = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}Dictionary");
		base.TargetLanguagesXML = string.Empty;
		if (xElement != null)
		{
			base.Type = "DictionaryApp";
			XElement xElement2 = xElement.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}TargetDialects");
			if (xElement2 != null)
			{
				base.TargetLanguagesXML = xElement2.ToString();
			}
		}
		base.ID = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}Id");
		base.AlternateId = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}AlternateId");
		base.VersionString = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}Version");
		base.ProviderName = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}ProviderName");
		base.DefaultLocale = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}DefaultLocale");
		SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}DisplayName", out title, out titleXml);
		SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}Description", out description, out descriptionXml);
		XElement xElement3 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}DefaultSettings");
		if (xElement3 != null)
		{
			base.RequestedHeight = SPOfficeExtensionManifestBase.GetInteger(xElement3, "{http://schemas.microsoft.com/office/appforoffice/1.1}RequestedHeight", 32);
			base.RequestedWidth = SPOfficeExtensionManifestBase.GetInteger(xElement3, "{http://schemas.microsoft.com/office/appforoffice/1.1}RequestedWidth", 32);
		}
		else
		{
			base.RequestedHeight = 32;
			base.RequestedWidth = 32;
		}
		SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}IconUrl", out iconUrl, out iconUrlXml);
		XElement xElement4 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}HighResolutionIconUrl");
		XElement xElement5 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}Hosts");
		XElement xElement6 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}Requirements");
		XElement xElement7 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}TaskPaneAppVersionOverrides");
		XElement xElement8 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}ContentAppVersionOverrides");
		base.CapabilitiesXML = string.Format(CultureInfo.InvariantCulture, "<OEC><Capabilities></Capabilities><Version1_1>\r\n            {0}\r\n            {1}\r\n            {2}\r\n            </Version1_1>\r\n            <TaskPaneAppVersionOverrides>\r\n            {3}\r\n            </TaskPaneAppVersionOverrides>\r\n            <ContentAppVersionOverrides>\r\n            {4}\r\n            </ContentAppVersionOverrides>\r\n            </OEC>", (xElement4 == null) ? string.Empty : xElement4.ToString(), (xElement5 == null) ? string.Empty : xElement5.ToString(), (xElement6 == null) ? string.Empty : xElement6.ToString(), (xElement7 == null) ? string.Empty : xElement7.ToString(), (xElement8 == null) ? string.Empty : xElement8.ToString());
		ULS.SendTraceTag(5017802u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Version 1.1 Agave manifest properties promoted");
	}

	internal static bool IsOwnVersion(Stream stream)
	{
		SPOfficeExtensionManifestBase.GetManifestVersion(stream, out var manifestVersion);
		if (manifestVersion != null && manifestVersion.Equals("1.1"))
		{
			return true;
		}
		return false;
	}
}
