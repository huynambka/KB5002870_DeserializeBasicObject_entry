using System.IO;
using System.Security;
using System.Xml;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Xml;

internal class SafeXmlDocument : XmlDocument
{
	private SafeXmlSetting _securitySetting;

	private Document _document;

	public override XmlResolver XmlResolver
	{
		set
		{
			ULS.ShipAssertTag(1831955811u, ULSCat.msoulscat_formservices_runtime, value is SafeXmlResolver, "We should never set the XmlResolver since that will bypass our XmlResolver for security settings. Not throwing exception since we are overriding a virtual method and I don't know what System.Xml does with this.");
		}
	}

	internal SafeXmlDocument(SafeXmlSetting securitySetting)
	{
		ULS.ShipAssertTag(1831955768u, ULSCat.msoulscat_formservices_runtime, securitySetting != SafeXmlSetting.DomainTrust, "Please use the overload where you need to pass in the Document.");
		_securitySetting = securitySetting;
	}

	internal SafeXmlDocument(SafeXmlSetting securitySetting, XmlNameTable nameTable)
		: base(nameTable)
	{
		ULS.ShipAssertTag(1831955769u, ULSCat.msoulscat_formservices_runtime, securitySetting != SafeXmlSetting.DomainTrust, "Please use the overload where you need to pass in the Document.");
		_securitySetting = securitySetting;
	}

	internal SafeXmlDocument(SafeXmlSetting securitySetting, Document document)
	{
		ULS.ShipAssertTag(1831955809u, ULSCat.msoulscat_formservices_runtime, securitySetting == SafeXmlSetting.DomainTrust, "Please use the overload where you don't need to pass in the Document since you are not using it.");
		_securitySetting = securitySetting;
		_document = document;
	}

	internal SafeXmlDocument(SafeXmlSetting securitySetting, Document document, XmlNameTable nameTable)
		: base(nameTable)
	{
		ULS.ShipAssertTag(1831955810u, ULSCat.msoulscat_formservices_runtime, securitySetting == SafeXmlSetting.DomainTrust, "Please use the overload where you don't need to pass in the Document since you are not using it.");
		_securitySetting = securitySetting;
		_document = document;
	}

	public void SafeLoad(string filename)
	{
		using XmlReader reader = XmlReader.Create(filename, CreateSafeReaderSettings());
		Load(reader);
	}

	public void SafeLoad(Stream inStream)
	{
		using XmlReader reader = XmlReader.Create(inStream, CreateSafeReaderSettings());
		Load(reader);
	}

	public void SafeLoad(TextReader txtReader)
	{
		using XmlReader reader = XmlReader.Create(txtReader, CreateSafeReaderSettings());
		Load(reader);
	}

	public void SafeLoad(XmlReader reader)
	{
		using XmlReader reader2 = new SafeXmlReader(reader);
		base.Load(reader2);
	}

	public override void Load(string filename)
	{
		SafeLoad(filename);
	}

	public override void Load(Stream inStream)
	{
		SafeLoad(inStream);
	}

	public override void Load(TextReader txtReader)
	{
		SafeLoad(txtReader);
	}

	public override void Load(XmlReader reader)
	{
		SafeLoad(reader);
	}

	public void SafeLoadXml(string xml)
	{
		using StringReader input = new StringReader(xml);
		using XmlReader reader = XmlReader.Create(input, CreateSafeReaderSettings());
		Load(reader);
	}

	public override void LoadXml(string xml)
	{
		SafeLoadXml(xml);
	}

	public override void Save(string filename)
	{
		ULS.ShipAssertTag(1831955812u, ULSCat.msoulscat_formservices_runtime, false, "Saving is unsafe. This class doesn't have security implemented for this yet. If you need save to work safely, please implement this.");
		throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.SecurityAccessDenied);
	}

	private XmlReaderSettings CreateSafeReaderSettings()
	{
		XmlResolver xmlResolver;
		XmlReaderSettings result = CreateSafeReaderSettings(_securitySetting, (_document == null) ? null : _document.Solution, out xmlResolver);
		new NamedPermissionSet("Everything").Assert();
		try
		{
			base.XmlResolver = xmlResolver;
			return result;
		}
		finally
		{
			CodeAccessPermission.RevertAssert();
		}
	}

	internal static XmlReaderSettings CreateSafeReaderSettings(SafeXmlSetting securitySetting)
	{
		ULS.ShipAssertTag(1831955813u, ULSCat.msoulscat_formservices_runtime, securitySetting != SafeXmlSetting.DomainTrust, "Please use the overload with a solution for domain trust");
		XmlResolver xmlResolver;
		return CreateSafeReaderSettings(securitySetting, null, out xmlResolver);
	}

	private static XmlReaderSettings CreateSafeReaderSettings(SafeXmlSetting securitySetting, Solution solution, out XmlResolver xmlResolver)
	{
		XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
		xmlResolver = null;
		switch (securitySetting)
		{
		case SafeXmlSetting.BlockExternalInput:
			xmlResolver = new SafeXmlResolver();
			break;
		case SafeXmlSetting.DomainTrust:
			ULS.ShipAssertTag(1831955814u, ULSCat.msoulscat_formservices_runtime, solution != null, "Can't do domain trust without solution, you will get no External Behavior.");
			xmlResolver = new SafeXmlResolver(solution);
			break;
		default:
			xmlResolver = new SafeXmlResolver();
			break;
		}
		xmlReaderSettings.XmlResolver = xmlResolver;
		xmlReaderSettings.CheckCharacters = true;
		return xmlReaderSettings;
	}
}
