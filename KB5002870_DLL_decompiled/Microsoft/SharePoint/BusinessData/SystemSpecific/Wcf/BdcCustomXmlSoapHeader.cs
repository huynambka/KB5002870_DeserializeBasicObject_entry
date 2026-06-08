using System;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.ServiceModel.Channels;
using System.Xml;
using Microsoft.BusinessData;
using Microsoft.BusinessData.MetadataModel;
using Microsoft.BusinessData.SystemSpecific;
using Microsoft.SharePoint.Diagnostics;

namespace Microsoft.SharePoint.BusinessData.SystemSpecific.Wcf;

internal class BdcCustomXmlSoapHeader : MessageHeader, IUsernamePassword
{
	private readonly string xmlBlob;

	private readonly string usernameKeyword;

	private readonly string passwordKeyword;

	private XmlReader soapHeaderXmlReader;

	private string ns;

	private SecureString secureUsername;

	private SecureString securePassword;

	private static XmlReaderSettings xmlReaderSettings;

	public SecureString UserName
	{
		get
		{
			return secureUsername;
		}
		set
		{
			secureUsername = value;
		}
	}

	public SecureString Password
	{
		get
		{
			return securePassword;
		}
		set
		{
			securePassword = value;
		}
	}

	public override string Name => "CustomHeaderName";

	public override string Namespace => "CustomHeaderNamespace";

	static BdcCustomXmlSoapHeader()
	{
		xmlReaderSettings = new XmlReaderSettings();
		xmlReaderSettings.IgnoreComments = true;
		xmlReaderSettings.IgnoreWhitespace = true;
	}

	public BdcCustomXmlSoapHeader(string xmlBlob, string usernameKeyword, string passwordKeyword)
	{
		if (string.IsNullOrEmpty(xmlBlob))
		{
			throw new ArgumentNullException("xmlBlob");
		}
		if (string.IsNullOrEmpty(usernameKeyword))
		{
			throw new ArgumentNullException("usernameKeyword");
		}
		if (string.IsNullOrEmpty(passwordKeyword))
		{
			throw new ArgumentNullException("passwordKeyword");
		}
		this.xmlBlob = xmlBlob;
		this.usernameKeyword = usernameKeyword;
		this.passwordKeyword = passwordKeyword;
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
		ULS.SendTraceTag(1630892849u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Unexpected, "Xml format of custom soap xml header was wrong");
		throw new InvalidMetadataPropertyException(Resources.ResourceManager.GetString("ApplicationRegistry_CustomSoapHeader_InvalidSoapXmlStart"));
	}

	protected override void OnWriteHeaderContents(XmlDictionaryWriter writer, MessageVersion messageVersion)
	{
		writer.WriteNode(soapHeaderXmlReader.ReadSubtree(), defattr: false);
		soapHeaderXmlReader.Close();
	}

	private void Initialize()
	{
		ULS.SendTraceTag(1630892850u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Initializing custom xml soap header");
		string text = xmlBlob;
		IntPtr ptr = (IntPtr)0;
		string str;
		try
		{
			ptr = Marshal.SecureStringToBSTR(secureUsername);
			str = Marshal.PtrToStringBSTR(ptr);
		}
		finally
		{
			Marshal.FreeBSTR(ptr);
			secureUsername.Dispose();
			secureUsername = null;
		}
		string str2;
		try
		{
			ptr = Marshal.SecureStringToBSTR(securePassword);
			str2 = Marshal.PtrToStringBSTR(ptr);
		}
		finally
		{
			Marshal.FreeBSTR(ptr);
			securePassword.Dispose();
			securePassword = null;
		}
		ULS.SendTraceTag(1630892851u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Setting username and password for custom xml soap header");
		text = xmlBlob.Replace(usernameKeyword, SecurityElement.Escape(str));
		text = text.Replace(passwordKeyword, SecurityElement.Escape(str2));
		using (StringReader input = new StringReader(text))
		{
			soapHeaderXmlReader = XmlReader.Create(input, xmlReaderSettings);
		}
		ULS.SendTraceTag(1630892852u, ULSCat.msoulscat_SPS_BusinessData, ULSTraceLevel.Medium, "Username and password set for custom xml soap header");
	}
}
