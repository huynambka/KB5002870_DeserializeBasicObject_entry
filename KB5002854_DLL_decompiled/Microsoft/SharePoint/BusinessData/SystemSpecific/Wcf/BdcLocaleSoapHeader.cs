using System;
using System.IO;
using System.ServiceModel.Channels;
using System.Web;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class BdcLocaleSoapHeader : MessageHeader
{
	private readonly string xmlBlob;

	private readonly string localeKeyword;

	private XmlReader soapHeaderXmlReader;

	private string ns;

	private string privateLocale;

	private static XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();

	public override string Name => "LocaleHeaderName";

	public override string Namespace => "LocaleHeaderNamespace";

	public string Locale
	{
		get
		{
			return privateLocale;
		}
		set
		{
			privateLocale = value;
		}
	}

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
		localeKeyword = locale;
	}

	protected override void OnWriteStartHeader(XmlDictionaryWriter writer, MessageVersion messageVersion)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		Initialize();
		if (soapHeaderXmlReader.IsStartElement())
		{
			string prefix = soapHeaderXmlReader.Prefix;
			string localName = soapHeaderXmlReader.LocalName;
			ns = soapHeaderXmlReader.NamespaceURI;
			writer.WriteStartElement(prefix, localName, ns);
			if (soapHeaderXmlReader.HasAttributes)
			{
				writer.WriteAttributes(soapHeaderXmlReader, defattr: false);
			}
			soapHeaderXmlReader.ReadStartElement();
			return;
		}
		ULS.SendTraceTag(1664448888u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Xml format of locale soap header was wrong");
		throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_CustomSoapHeader_InvalidSoapXmlStart"));
	}

	protected override void OnWriteHeaderContents(XmlDictionaryWriter writer, MessageVersion messageVersion)
	{
		writer.WriteNode(soapHeaderXmlReader.ReadSubtree(), defattr: false);
		soapHeaderXmlReader.Close();
	}

	private void Initialize()
	{
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
		ULS.SendTraceTag(1664448889u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting locale for locale soap header");
		string s = xmlBlob.Replace(localeKeyword, HttpUtility.HtmlEncode(Locale));
		using (StringReader input = new StringReader(s))
		{
			soapHeaderXmlReader = XmlReader.Create(input, xmlReaderSettings);
		}
		ULS.SendTraceTag(1664448890u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Locale set for locale soap header");
	}
}
