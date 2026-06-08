using System;
using System.IO;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery;

internal class SPOfficeExtensionManifest : SPOfficeExtensionManifestBase
{
	private const string ManifestSchemaPath = "template\\xml\\WefExtensionManifestSchema.xsd";

	private const string OfficeWebExtensionNamespace = "http://schemas.microsoft.com/office/appforoffice/1.0";

	private const string DefaultLocaleElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}DefaultLocale";

	private const string DefaultSettingsElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}DefaultSettings";

	private const string DescriptionElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Description";

	private const string DisplayNameElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}DisplayName";

	private const string CapabilitiesElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Capabilities";

	private const string DictionaryElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Dictionary";

	private const string TargetLanguagesElementFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}TargetDialects";

	private const string IdElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Id";

	private const string AlternateIdElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}AlternateId";

	private const string ProviderNameElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}ProviderName";

	private const string RequestedHeightElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}RequestedHeight";

	private const string RequestedWidthElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}RequestedWidth";

	private const string ThumbnailElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}IconUrl";

	private const string VersionElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Version";

	private static ISPReaderWriterLock cacheLock = SPReaderWriterLock.Create("SPOfficeExtensionManifestCacheLock", ULSCat.msoulscat_WSS_AppMarketplace, 90000, LockRecursionPolicy.NoRecursion);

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
							pathToXsd = SPUtility.GetVersionedGenericSetupPath("template\\xml\\WefExtensionManifestSchema.xsd", 15);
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
				ULS.SendTraceTag(2097420u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot load the Agave schema from '{0}'. Error: {1}", pathToXsd, ex);
				throw;
			}
			return manifestSchema;
		}
	}

	internal SPOfficeExtensionManifest(Stream stream)
	{
		ULS.SendTraceTag(5017799u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Promoting base version Agave manifest properties");
		using XmlReader xsdReader = XmlReader.Create(new StringReader(ManifestSchema));
		XmlReaderSettings xmlReaderSettings = SPOfficeExtensionManifestBase.GetXmlReaderSettings("http://schemas.microsoft.com/office/appforoffice/1.0", xsdReader);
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
		XElement xElement = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.0}Dictionary");
		base.TargetLanguagesXML = string.Empty;
		if (xElement != null)
		{
			base.Type = "DictionaryApp";
			XElement xElement2 = xElement.Element("{http://schemas.microsoft.com/office/appforoffice/1.0}TargetDialects");
			if (xElement2 != null)
			{
				base.TargetLanguagesXML = xElement2.ToString();
			}
		}
		base.ID = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}Id");
		base.AlternateId = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}AlternateId");
		base.VersionString = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}Version");
		base.ProviderName = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}ProviderName");
		base.DefaultLocale = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}DefaultLocale");
		SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}DisplayName", out title, out titleXml);
		SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}Description", out description, out descriptionXml);
		XElement xElement3 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.0}DefaultSettings");
		if (xElement3 != null)
		{
			base.RequestedHeight = SPOfficeExtensionManifestBase.GetInteger(xElement3, "{http://schemas.microsoft.com/office/appforoffice/1.0}RequestedHeight", 32);
			base.RequestedWidth = SPOfficeExtensionManifestBase.GetInteger(xElement3, "{http://schemas.microsoft.com/office/appforoffice/1.0}RequestedWidth", 32);
		}
		else
		{
			base.RequestedHeight = 32;
			base.RequestedWidth = 32;
		}
		SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}IconUrl", out iconUrl, out iconUrlXml);
		XElement xElement4 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.0}Capabilities");
		base.CapabilitiesXML = ((xElement4 == null) ? string.Empty : xElement4.ToString());
		ULS.SendTraceTag(5017800u, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Base version Agave manifest properties promoted");
	}
}
