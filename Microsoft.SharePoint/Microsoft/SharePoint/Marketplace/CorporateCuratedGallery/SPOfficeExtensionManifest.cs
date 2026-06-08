using System;
using System.IO;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB4 RID: 7348
	internal class SPOfficeExtensionManifest : SPOfficeExtensionManifestBase
	{
		// Token: 0x17005881 RID: 22657
		// (get) Token: 0x06012352 RID: 74578 RVA: 0x006FF724 File Offset: 0x006FD924
		internal static string ManifestSchema
		{
			get
			{
				string pathToXsd = null;
				try
				{
					if (SPOfficeExtensionManifest.manifestSchema == null)
					{
						using (SPOfficeExtensionManifest.cacheLock.AcquireWriterLock())
						{
							if (SPOfficeExtensionManifest.manifestSchema == null)
							{
								pathToXsd = SPUtility.GetVersionedGenericSetupPath("template\\xml\\WefExtensionManifestSchema.xsd", 15);
								string xsdContent = null;
								SecurityContext.RunAsProcess(delegate
								{
									xsdContent = File.ReadAllText(pathToXsd);
								});
								SPOfficeExtensionManifest.manifestSchema = xsdContent;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(2097420U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot load the Agave schema from '{0}'. Error: {1}", new object[] { pathToXsd, ex });
					throw;
				}
				return SPOfficeExtensionManifest.manifestSchema;
			}
		}

		// Token: 0x06012353 RID: 74579 RVA: 0x006FF7FC File Offset: 0x006FD9FC
		internal SPOfficeExtensionManifest(Stream stream)
		{
			ULS.SendTraceTag(5017799U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Promoting base version Agave manifest properties");
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(SPOfficeExtensionManifest.ManifestSchema)))
			{
				XmlReaderSettings xmlReaderSettings = SPOfficeExtensionManifestBase.GetXmlReaderSettings("http://schemas.microsoft.com/office/appforoffice/1.0", xmlReader);
				using (XmlReader xmlReader2 = XmlReader.Create(stream, xmlReaderSettings))
				{
					XDocument xdocument = XDocument.Load(xmlReader2);
					XElement root = xdocument.Root;
					XAttribute xattribute = root.Attribute("{http://www.w3.org/2001/XMLSchema-instance}type");
					base.Type = ((xattribute == null) ? string.Empty : xattribute.Value);
					int num = base.Type.LastIndexOf(':');
					if (num > 0)
					{
						base.Type = base.Type.Substring(num + 1);
					}
					XElement xelement = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.0}Dictionary");
					base.TargetLanguagesXML = string.Empty;
					if (xelement != null)
					{
						base.Type = "DictionaryApp";
						XElement xelement2 = xelement.Element("{http://schemas.microsoft.com/office/appforoffice/1.0}TargetDialects");
						if (xelement2 != null)
						{
							base.TargetLanguagesXML = xelement2.ToString();
						}
					}
					base.ID = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}Id");
					base.AlternateId = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}AlternateId");
					base.VersionString = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}Version");
					base.ProviderName = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}ProviderName");
					base.DefaultLocale = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}DefaultLocale");
					SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}DisplayName", out this.title, out this.titleXml);
					SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}Description", out this.description, out this.descriptionXml);
					XElement xelement3 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.0}DefaultSettings");
					if (xelement3 != null)
					{
						base.RequestedHeight = SPOfficeExtensionManifestBase.GetInteger(xelement3, "{http://schemas.microsoft.com/office/appforoffice/1.0}RequestedHeight", 32);
						base.RequestedWidth = SPOfficeExtensionManifestBase.GetInteger(xelement3, "{http://schemas.microsoft.com/office/appforoffice/1.0}RequestedWidth", 32);
					}
					else
					{
						base.RequestedHeight = 32;
						base.RequestedWidth = 32;
					}
					SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.0}IconUrl", out this.iconUrl, out this.iconUrlXml);
					XElement xelement4 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.0}Capabilities");
					base.CapabilitiesXML = ((xelement4 == null) ? string.Empty : xelement4.ToString());
					ULS.SendTraceTag(5017800U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Base version Agave manifest properties promoted");
				}
			}
		}

		// Token: 0x0400BD41 RID: 48449
		private const string ManifestSchemaPath = "template\\xml\\WefExtensionManifestSchema.xsd";

		// Token: 0x0400BD42 RID: 48450
		private const string OfficeWebExtensionNamespace = "http://schemas.microsoft.com/office/appforoffice/1.0";

		// Token: 0x0400BD43 RID: 48451
		private const string DefaultLocaleElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}DefaultLocale";

		// Token: 0x0400BD44 RID: 48452
		private const string DefaultSettingsElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}DefaultSettings";

		// Token: 0x0400BD45 RID: 48453
		private const string DescriptionElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Description";

		// Token: 0x0400BD46 RID: 48454
		private const string DisplayNameElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}DisplayName";

		// Token: 0x0400BD47 RID: 48455
		private const string CapabilitiesElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Capabilities";

		// Token: 0x0400BD48 RID: 48456
		private const string DictionaryElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Dictionary";

		// Token: 0x0400BD49 RID: 48457
		private const string TargetLanguagesElementFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}TargetDialects";

		// Token: 0x0400BD4A RID: 48458
		private const string IdElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Id";

		// Token: 0x0400BD4B RID: 48459
		private const string AlternateIdElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}AlternateId";

		// Token: 0x0400BD4C RID: 48460
		private const string ProviderNameElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}ProviderName";

		// Token: 0x0400BD4D RID: 48461
		private const string RequestedHeightElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}RequestedHeight";

		// Token: 0x0400BD4E RID: 48462
		private const string RequestedWidthElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}RequestedWidth";

		// Token: 0x0400BD4F RID: 48463
		private const string ThumbnailElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}IconUrl";

		// Token: 0x0400BD50 RID: 48464
		private const string VersionElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.0}Version";

		// Token: 0x0400BD51 RID: 48465
		private static ISPReaderWriterLock cacheLock = SPReaderWriterLock.Create("SPOfficeExtensionManifestCacheLock", ULSCat.msoulscat_WSS_AppMarketplace, 90000, LockRecursionPolicy.NoRecursion);

		// Token: 0x0400BD52 RID: 48466
		private static string manifestSchema = null;
	}
}
