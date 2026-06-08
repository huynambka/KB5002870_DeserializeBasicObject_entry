using System;
using System.IO;
using System.ServiceModel.Channels;
using System.Web;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf
{
	// Token: 0x020037A6 RID: 14246
	internal class BdcLocaleSoapHeader : MessageHeader
	{
		// Token: 0x06020FD7 RID: 135127 RVA: 0x00B6F04C File Offset: 0x00B6D24C
		public BdcLocaleSoapHeader(string xmlBlob, string locale)
		{
			if (string.IsNullOrEmpty(xmlBlob))
			{
				throw new ArgumentNullException("xmlBlob");
			}
			if (string.IsNullOrEmpty(locale))
			{
				throw new ArgumentNullException("locale");
			}
			this.xmlBlob = xmlBlob;
			this.localeKeyword = locale;
		}

		// Token: 0x1700A79E RID: 42910
		// (get) Token: 0x06020FD8 RID: 135128 RVA: 0x00B6F088 File Offset: 0x00B6D288
		public override string Name
		{
			get
			{
				return "LocaleHeaderName";
			}
		}

		// Token: 0x1700A79F RID: 42911
		// (get) Token: 0x06020FD9 RID: 135129 RVA: 0x00B6F08F File Offset: 0x00B6D28F
		public override string Namespace
		{
			get
			{
				return "LocaleHeaderNamespace";
			}
		}

		// Token: 0x06020FDA RID: 135130 RVA: 0x00B6F098 File Offset: 0x00B6D298
		protected override void OnWriteStartHeader(XmlDictionaryWriter writer, MessageVersion messageVersion)
		{
			this.Initialize();
			if (this.soapHeaderXmlReader.IsStartElement())
			{
				string prefix = this.soapHeaderXmlReader.Prefix;
				string localName = this.soapHeaderXmlReader.LocalName;
				this.ns = this.soapHeaderXmlReader.NamespaceURI;
				writer.WriteStartElement(prefix, localName, this.ns);
				if (this.soapHeaderXmlReader.HasAttributes)
				{
					writer.WriteAttributes(this.soapHeaderXmlReader, false);
				}
				this.soapHeaderXmlReader.ReadStartElement();
				return;
			}
			ULS.SendTraceTag(1664448888U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Xml format of locale soap header was wrong");
			throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_CustomSoapHeader_InvalidSoapXmlStart"));
		}

		// Token: 0x06020FDB RID: 135131 RVA: 0x00B6F13F File Offset: 0x00B6D33F
		protected override void OnWriteHeaderContents(XmlDictionaryWriter writer, MessageVersion messageVersion)
		{
			writer.WriteNode(this.soapHeaderXmlReader.ReadSubtree(), false);
			this.soapHeaderXmlReader.Close();
		}

		// Token: 0x1700A7A0 RID: 42912
		// (get) Token: 0x06020FDC RID: 135132 RVA: 0x00B6F15E File Offset: 0x00B6D35E
		// (set) Token: 0x06020FDD RID: 135133 RVA: 0x00B6F166 File Offset: 0x00B6D366
		public string Locale
		{
			get
			{
				return this.privateLocale;
			}
			set
			{
				this.privateLocale = value;
			}
		}

		// Token: 0x06020FDE RID: 135134 RVA: 0x00B6F170 File Offset: 0x00B6D370
		private void Initialize()
		{
			BdcLocaleSoapHeader.xmlReaderSettings.IgnoreComments = true;
			BdcLocaleSoapHeader.xmlReaderSettings.IgnoreWhitespace = true;
			ULS.SendTraceTag(1664448889U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting locale for locale soap header");
			string text = this.xmlBlob.Replace(this.localeKeyword, HttpUtility.HtmlEncode(this.Locale));
			using (StringReader stringReader = new StringReader(text))
			{
				this.soapHeaderXmlReader = XmlReader.Create(stringReader, BdcLocaleSoapHeader.xmlReaderSettings);
			}
			ULS.SendTraceTag(1664448890U, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Locale set for locale soap header");
		}

		// Token: 0x0401ABF2 RID: 109554
		private readonly string xmlBlob;

		// Token: 0x0401ABF3 RID: 109555
		private readonly string localeKeyword;

		// Token: 0x0401ABF4 RID: 109556
		private XmlReader soapHeaderXmlReader;

		// Token: 0x0401ABF5 RID: 109557
		private string ns;

		// Token: 0x0401ABF6 RID: 109558
		private string privateLocale;

		// Token: 0x0401ABF7 RID: 109559
		private static XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
	}
}
