using System;
using System.Globalization;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Xml;
using System.Xml.Linq;

namespace Microsoft.SharePoint.Marketplace.CorporateCuratedGallery
{
	// Token: 0x02001CB3 RID: 7347
	internal class SPOfficeExtensionManifestBase
	{
		// Token: 0x17005871 RID: 22641
		// (get) Token: 0x06012331 RID: 74545 RVA: 0x006FF3E9 File Offset: 0x006FD5E9
		// (set) Token: 0x06012332 RID: 74546 RVA: 0x006FF3F1 File Offset: 0x006FD5F1
		internal string Type { get; set; }

		// Token: 0x17005872 RID: 22642
		// (get) Token: 0x06012333 RID: 74547 RVA: 0x006FF3FA File Offset: 0x006FD5FA
		// (set) Token: 0x06012334 RID: 74548 RVA: 0x006FF402 File Offset: 0x006FD602
		internal string ID { get; set; }

		// Token: 0x17005873 RID: 22643
		// (get) Token: 0x06012335 RID: 74549 RVA: 0x006FF40B File Offset: 0x006FD60B
		// (set) Token: 0x06012336 RID: 74550 RVA: 0x006FF413 File Offset: 0x006FD613
		internal string VersionString { get; set; }

		// Token: 0x17005874 RID: 22644
		// (get) Token: 0x06012337 RID: 74551 RVA: 0x006FF41C File Offset: 0x006FD61C
		// (set) Token: 0x06012338 RID: 74552 RVA: 0x006FF424 File Offset: 0x006FD624
		internal string AlternateId { get; set; }

		// Token: 0x17005875 RID: 22645
		// (get) Token: 0x06012339 RID: 74553 RVA: 0x006FF42D File Offset: 0x006FD62D
		// (set) Token: 0x0601233A RID: 74554 RVA: 0x006FF435 File Offset: 0x006FD635
		internal string DefaultLocale { get; set; }

		// Token: 0x17005876 RID: 22646
		// (get) Token: 0x0601233B RID: 74555 RVA: 0x006FF43E File Offset: 0x006FD63E
		internal string Title
		{
			get
			{
				return this.title;
			}
		}

		// Token: 0x17005877 RID: 22647
		// (get) Token: 0x0601233C RID: 74556 RVA: 0x006FF446 File Offset: 0x006FD646
		internal string TitleXML
		{
			get
			{
				return this.titleXml;
			}
		}

		// Token: 0x17005878 RID: 22648
		// (get) Token: 0x0601233D RID: 74557 RVA: 0x006FF44E File Offset: 0x006FD64E
		internal string Description
		{
			get
			{
				return this.description;
			}
		}

		// Token: 0x17005879 RID: 22649
		// (get) Token: 0x0601233E RID: 74558 RVA: 0x006FF456 File Offset: 0x006FD656
		internal string DescriptionXML
		{
			get
			{
				return this.descriptionXml;
			}
		}

		// Token: 0x1700587A RID: 22650
		// (get) Token: 0x0601233F RID: 74559 RVA: 0x006FF45E File Offset: 0x006FD65E
		// (set) Token: 0x06012340 RID: 74560 RVA: 0x006FF466 File Offset: 0x006FD666
		internal string ProviderName { get; set; }

		// Token: 0x1700587B RID: 22651
		// (get) Token: 0x06012341 RID: 74561 RVA: 0x006FF46F File Offset: 0x006FD66F
		// (set) Token: 0x06012342 RID: 74562 RVA: 0x006FF477 File Offset: 0x006FD677
		internal int RequestedHeight { get; set; }

		// Token: 0x1700587C RID: 22652
		// (get) Token: 0x06012343 RID: 74563 RVA: 0x006FF480 File Offset: 0x006FD680
		// (set) Token: 0x06012344 RID: 74564 RVA: 0x006FF488 File Offset: 0x006FD688
		internal int RequestedWidth { get; set; }

		// Token: 0x1700587D RID: 22653
		// (get) Token: 0x06012345 RID: 74565 RVA: 0x006FF491 File Offset: 0x006FD691
		internal string IconURL
		{
			get
			{
				return this.iconUrl;
			}
		}

		// Token: 0x1700587E RID: 22654
		// (get) Token: 0x06012346 RID: 74566 RVA: 0x006FF499 File Offset: 0x006FD699
		internal string IconURLXML
		{
			get
			{
				return this.iconUrlXml;
			}
		}

		// Token: 0x1700587F RID: 22655
		// (get) Token: 0x06012347 RID: 74567 RVA: 0x006FF4A1 File Offset: 0x006FD6A1
		// (set) Token: 0x06012348 RID: 74568 RVA: 0x006FF4A9 File Offset: 0x006FD6A9
		internal string CapabilitiesXML { get; set; }

		// Token: 0x17005880 RID: 22656
		// (get) Token: 0x06012349 RID: 74569 RVA: 0x006FF4B2 File Offset: 0x006FD6B2
		// (set) Token: 0x0601234A RID: 74570 RVA: 0x006FF4BA File Offset: 0x006FD6BA
		internal string TargetLanguagesXML { get; set; }

		// Token: 0x0601234B RID: 74571 RVA: 0x006FF4C4 File Offset: 0x006FD6C4
		protected static void GetLocaleAwareSettings(XElement parentElement, string elementName, out string defaultValue, out string outXml)
		{
			XElement xelement = parentElement.Element(elementName);
			if (xelement == null)
			{
				defaultValue = string.Empty;
				outXml = string.Empty;
				return;
			}
			outXml = xelement.ToString();
			XAttribute xattribute = xelement.Attribute("DefaultValue");
			defaultValue = ((xattribute == null) ? string.Empty : xattribute.Value);
		}

		// Token: 0x0601234C RID: 74572 RVA: 0x006FF51C File Offset: 0x006FD71C
		protected static int GetInteger(XElement rootElement, string elementName, int defaultValue)
		{
			string @string = SPOfficeExtensionManifestBase.GetString(rootElement, elementName);
			int num;
			if (!int.TryParse(@string, NumberStyles.Integer, CultureInfo.InvariantCulture, out num))
			{
				num = defaultValue;
			}
			return num;
		}

		// Token: 0x0601234D RID: 74573 RVA: 0x006FF544 File Offset: 0x006FD744
		protected static string GetString(XElement parentElement, string elementName)
		{
			XElement xelement = parentElement.Element(elementName);
			if (xelement != null)
			{
				return xelement.Value;
			}
			return string.Empty;
		}

		// Token: 0x0601234E RID: 74574 RVA: 0x006FF570 File Offset: 0x006FD770
		protected static XmlReaderSettings GetXmlReaderSettings()
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.None;
			XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
			xmlReaderSettings.XmlResolver = xmlSecureResolver;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			return xmlReaderSettings;
		}

		// Token: 0x0601234F RID: 74575 RVA: 0x006FF5B4 File Offset: 0x006FD7B4
		protected static XmlReaderSettings GetXmlReaderSettings(string nameSpace, XmlReader xsdReader)
		{
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.ValidationType = ValidationType.Schema;
			xmlReaderSettings.Schemas.Add(nameSpace, xsdReader);
			XmlSecureResolver xmlSecureResolver = new XmlSecureResolver(new XmlUrlResolver(), new PermissionSet(PermissionState.None));
			xmlReaderSettings.XmlResolver = xmlSecureResolver;
			xmlReaderSettings.IgnoreComments = true;
			xmlReaderSettings.IgnoreWhitespace = true;
			return xmlReaderSettings;
		}

		// Token: 0x06012350 RID: 74576 RVA: 0x006FF604 File Offset: 0x006FD804
		protected static void GetManifestVersion(Stream stream, out string manifestVersion)
		{
			manifestVersion = string.Empty;
			XmlReaderSettings xmlReaderSettings = SPOfficeExtensionManifestBase.GetXmlReaderSettings();
			using (XmlReader xmlReader = XmlReader.Create(stream, xmlReaderSettings))
			{
				XDocument xdocument = XDocument.Load(xmlReader);
				XElement root = xdocument.Root;
				XAttribute xattribute = root.Attribute("xmlns");
				if (xattribute != null)
				{
					string value = xattribute.Value;
					int num = value.LastIndexOf('/');
					if (num != -1 && num != value.Length - 1)
					{
						manifestVersion = value.Substring(num + 1);
					}
				}
			}
			stream.Seek(0L, SeekOrigin.Begin);
		}

		// Token: 0x0400BD2C RID: 48428
		internal const int DefaultHeightWidth = 32;

		// Token: 0x0400BD2D RID: 48429
		protected const string XsiNamespace = "http://www.w3.org/2001/XMLSchema-instance";

		// Token: 0x0400BD2E RID: 48430
		protected const string DefaultValueAttributeName = "DefaultValue";

		// Token: 0x0400BD2F RID: 48431
		protected const string TypeAttributeNameFullQualified = "{http://www.w3.org/2001/XMLSchema-instance}type";

		// Token: 0x0400BD30 RID: 48432
		protected const string XmlnsAttributeNameFullQualified = "xmlns";

		// Token: 0x0400BD31 RID: 48433
		protected string title = string.Empty;

		// Token: 0x0400BD32 RID: 48434
		protected string titleXml = string.Empty;

		// Token: 0x0400BD33 RID: 48435
		protected string description = string.Empty;

		// Token: 0x0400BD34 RID: 48436
		protected string descriptionXml = string.Empty;

		// Token: 0x0400BD35 RID: 48437
		protected string iconUrl = string.Empty;

		// Token: 0x0400BD36 RID: 48438
		protected string iconUrlXml = string.Empty;
	}
}
