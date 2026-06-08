using System;
using System.Globalization;
using System.IO;
using System.Threading;
using System.Xml;
using System.Xml.Linq;
using Microsoft.SharePoint.Diagnostics;
using Microsoft.SharePoint.Utilities;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB5 RID: 7349
	internal class SPOfficeExtensionManifest1_1 : SPOfficeExtensionManifestBase
	{
		// Token: 0x17005882 RID: 22658
		// (get) Token: 0x06012355 RID: 74581 RVA: 0x006FFACC File Offset: 0x006FDCCC
		internal static string ManifestSchema
		{
			get
			{
				string pathToXsd = null;
				try
				{
					if (SPOfficeExtensionManifest1_1.manifestSchema == null)
					{
						using (SPOfficeExtensionManifest1_1.cacheLock.AcquireWriterLock())
						{
							if (SPOfficeExtensionManifest1_1.manifestSchema == null)
							{
								pathToXsd = SPUtility.GetVersionedGenericSetupPath("template\\xml\\WefExtensionManifestSchema1_1.xsd", 15);
								string xsdContent = null;
								SecurityContext.RunAsProcess(delegate
								{
									xsdContent = File.ReadAllText(pathToXsd);
								});
								SPOfficeExtensionManifest1_1.manifestSchema = xsdContent;
							}
						}
					}
				}
				catch (Exception ex)
				{
					ULS.SendTraceTag(4485534U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Unexpected, "Cannot load the Agave schema 1.1 from '{0}'. Error: {1}", new object[] { pathToXsd, ex });
					throw;
				}
				return SPOfficeExtensionManifest1_1.manifestSchema;
			}
		}

		// Token: 0x06012356 RID: 74582 RVA: 0x006FFBA4 File Offset: 0x006FDDA4
		internal SPOfficeExtensionManifest1_1(Stream stream)
		{
			ULS.SendTraceTag(5017801U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Promoting version 1.1 Agave manifest properties");
			using (XmlReader xmlReader = XmlReader.Create(new StringReader(SPOfficeExtensionManifest1_1.ManifestSchema)))
			{
				XmlReaderSettings xmlReaderSettings = SPOfficeExtensionManifestBase.GetXmlReaderSettings("http://schemas.microsoft.com/office/appforoffice/1.1", xmlReader);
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
					XElement xelement = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}Dictionary");
					base.TargetLanguagesXML = string.Empty;
					if (xelement != null)
					{
						base.Type = "DictionaryApp";
						XElement xelement2 = xelement.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}TargetDialects");
						if (xelement2 != null)
						{
							base.TargetLanguagesXML = xelement2.ToString();
						}
					}
					base.ID = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}Id");
					base.AlternateId = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}AlternateId");
					base.VersionString = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}Version");
					base.ProviderName = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}ProviderName");
					base.DefaultLocale = SPOfficeExtensionManifestBase.GetString(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}DefaultLocale");
					SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}DisplayName", out this.title, out this.titleXml);
					SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}Description", out this.description, out this.descriptionXml);
					XElement xelement3 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}DefaultSettings");
					if (xelement3 != null)
					{
						base.RequestedHeight = SPOfficeExtensionManifestBase.GetInteger(xelement3, "{http://schemas.microsoft.com/office/appforoffice/1.1}RequestedHeight", 32);
						base.RequestedWidth = SPOfficeExtensionManifestBase.GetInteger(xelement3, "{http://schemas.microsoft.com/office/appforoffice/1.1}RequestedWidth", 32);
					}
					else
					{
						base.RequestedHeight = 32;
						base.RequestedWidth = 32;
					}
					SPOfficeExtensionManifestBase.GetLocaleAwareSettings(root, "{http://schemas.microsoft.com/office/appforoffice/1.1}IconUrl", out this.iconUrl, out this.iconUrlXml);
					XElement xelement4 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}HighResolutionIconUrl");
					XElement xelement5 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}Hosts");
					XElement xelement6 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}Requirements");
					XElement xelement7 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}TaskPaneAppVersionOverrides");
					XElement xelement8 = root.Element("{http://schemas.microsoft.com/office/appforoffice/1.1}ContentAppVersionOverrides");
					base.CapabilitiesXML = string.Format(CultureInfo.InvariantCulture, "<OEC><Capabilities></Capabilities><Version1_1>\r\n            {0}\r\n            {1}\r\n            {2}\r\n            </Version1_1>\r\n            <TaskPaneAppVersionOverrides>\r\n            {3}\r\n            </TaskPaneAppVersionOverrides>\r\n            <ContentAppVersionOverrides>\r\n            {4}\r\n            </ContentAppVersionOverrides>\r\n            </OEC>", new object[]
					{
						(xelement4 == null) ? string.Empty : xelement4.ToString(),
						(xelement5 == null) ? string.Empty : xelement5.ToString(),
						(xelement6 == null) ? string.Empty : xelement6.ToString(),
						(xelement7 == null) ? string.Empty : xelement7.ToString(),
						(xelement8 == null) ? string.Empty : xelement8.ToString()
					});
					ULS.SendTraceTag(5017802U, ULSCat.msoulscat_WSS_AppMarketplace, ULSTraceLevel.Medium, "Version 1.1 Agave manifest properties promoted");
				}
			}
		}

		// Token: 0x06012357 RID: 74583 RVA: 0x006FFEE8 File Offset: 0x006FE0E8
		internal static bool IsOwnVersion(Stream stream)
		{
			string text;
			SPOfficeExtensionManifestBase.GetManifestVersion(stream, out text);
			return text != null && text.Equals("1.1");
		}

		// Token: 0x0400BD53 RID: 48467
		private const string ManifestSchemaPath = "template\\xml\\WefExtensionManifestSchema1_1.xsd";

		// Token: 0x0400BD54 RID: 48468
		private const string OfficeWebExtensionNamespace = "http://schemas.microsoft.com/office/appforoffice/1.1";

		// Token: 0x0400BD55 RID: 48469
		private const string ManifestVersion = "1.1";

		// Token: 0x0400BD56 RID: 48470
		private const string DefaultLocaleElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}DefaultLocale";

		// Token: 0x0400BD57 RID: 48471
		private const string DefaultSettingsElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}DefaultSettings";

		// Token: 0x0400BD58 RID: 48472
		private const string DescriptionElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Description";

		// Token: 0x0400BD59 RID: 48473
		private const string DisplayNameElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}DisplayName";

		// Token: 0x0400BD5A RID: 48474
		private const string CapabilitiesElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Capabilities";

		// Token: 0x0400BD5B RID: 48475
		private const string DictionaryElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Dictionary";

		// Token: 0x0400BD5C RID: 48476
		private const string TargetLanguagesElementFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}TargetDialects";

		// Token: 0x0400BD5D RID: 48477
		private const string IdElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Id";

		// Token: 0x0400BD5E RID: 48478
		private const string AlternateIdElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}AlternateId";

		// Token: 0x0400BD5F RID: 48479
		private const string ProviderNameElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}ProviderName";

		// Token: 0x0400BD60 RID: 48480
		private const string RequestedHeightElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}RequestedHeight";

		// Token: 0x0400BD61 RID: 48481
		private const string RequestedWidthElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}RequestedWidth";

		// Token: 0x0400BD62 RID: 48482
		private const string ThumbnailElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}IconUrl";

		// Token: 0x0400BD63 RID: 48483
		private const string VersionElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Version";

		// Token: 0x0400BD64 RID: 48484
		private const string HighResolutionIconUrlElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}HighResolutionIconUrl";

		// Token: 0x0400BD65 RID: 48485
		private const string HostsElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Hosts";

		// Token: 0x0400BD66 RID: 48486
		private const string RequirementsElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}Requirements";

		// Token: 0x0400BD67 RID: 48487
		private const string TaskPaneAppVersionOverridesElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}TaskPaneAppVersionOverrides";

		// Token: 0x0400BD68 RID: 48488
		private const string ContentAppVersionOverridesElementNameFullQualified = "{http://schemas.microsoft.com/office/appforoffice/1.1}ContentAppVersionOverrides";

		// Token: 0x0400BD69 RID: 48489
		internal const string CapabilitiesFormat = "<OEC><Capabilities></Capabilities><Version1_1>\r\n            {0}\r\n            {1}\r\n            {2}\r\n            </Version1_1>\r\n            <TaskPaneAppVersionOverrides>\r\n            {3}\r\n            </TaskPaneAppVersionOverrides>\r\n            <ContentAppVersionOverrides>\r\n            {4}\r\n            </ContentAppVersionOverrides>\r\n            </OEC>";

		// Token: 0x0400BD6A RID: 48490
		private static ISPReaderWriterLock cacheLock = SPReaderWriterLock.Create("SPOfficeExtensionManifestCacheLock1_1", ULSCat.msoulscat_WSS_AppMarketplace, 90000, LockRecursionPolicy.NoRecursion);

		// Token: 0x0400BD6B RID: 48491
		private static string manifestSchema = null;
	}
}
