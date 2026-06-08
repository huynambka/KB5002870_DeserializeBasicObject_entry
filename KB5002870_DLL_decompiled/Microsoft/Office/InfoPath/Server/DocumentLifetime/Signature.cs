using System;
using System.Collections.Generic;
using System.Globalization;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Administration;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Runtime;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;
using Microsoft.Office.Server.Infrastructure;
using Microsoft.Office.Server.Security;
using Microsoft.SharePoint.Administration;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal class Signature : IBinarySerializable
{
	private const int SerializationVersion = 1;

	private const int MaxRecursiveDepth = 100;

	private const int ReferenceNodeCount = 2;

	private const int XadesReferenceNodeCount = 3;

	private Document _document;

	private SignedDataDefinition _dataDefinition;

	private bool _signatureValueAvailable;

	private string _comment;

	private string _osVersion;

	private string _clientTime;

	private string _signatureValue;

	private string _certificate;

	private string _pngDump;

	private string _browserInfo;

	private string _controlVersion;

	private string _monitors;

	private string _screenWidth;

	private string _screenHeight;

	private string _screenDepth;

	private string _signedBy = string.Empty;

	private X509Certificate2 _x509certificate;

	private string _signedDate = string.Empty;

	private SignatureStatus _status;

	internal string Comment
	{
		get
		{
			return _comment;
		}
		set
		{
			_comment = value;
		}
	}

	internal string PNGDump
	{
		get
		{
			return _pngDump;
		}
		set
		{
			_pngDump = value;
		}
	}

	internal string ClientTime
	{
		get
		{
			return _clientTime;
		}
		set
		{
			_clientTime = value;
		}
	}

	internal string ClientOSVersion
	{
		get
		{
			return _osVersion;
		}
		set
		{
			_osVersion = value;
		}
	}

	internal string BrowserInfo
	{
		get
		{
			return _browserInfo;
		}
		set
		{
			_browserInfo = value;
		}
	}

	internal string ControlVersion
	{
		get
		{
			return _controlVersion;
		}
		set
		{
			_controlVersion = value;
		}
	}

	internal SignedDataDefinition DataDefinition => _dataDefinition;

	internal Document Document => _document;

	internal bool SignatureValueAvailable
	{
		get
		{
			return _signatureValueAvailable;
		}
		set
		{
			_signatureValueAvailable = value;
		}
	}

	internal string SignatureValue
	{
		get
		{
			return _signatureValue;
		}
		set
		{
			_signatureValue = value;
		}
	}

	internal string Certificate
	{
		get
		{
			return _certificate;
		}
		set
		{
			_certificate = value;
		}
	}

	internal string Monitors
	{
		get
		{
			return _monitors;
		}
		set
		{
			_monitors = value;
		}
	}

	internal string ScreenWidth
	{
		get
		{
			return _screenWidth;
		}
		set
		{
			_screenWidth = value;
		}
	}

	internal string ScreenHeight
	{
		get
		{
			return _screenHeight;
		}
		set
		{
			_screenHeight = value;
		}
	}

	internal string ScreenDepth
	{
		get
		{
			return _screenDepth;
		}
		set
		{
			_screenDepth = value;
		}
	}

	internal X509Certificate2 X509Certificate => _x509certificate;

	internal string SignedBy
	{
		get
		{
			if (string.IsNullOrEmpty(_signedBy) && _x509certificate != null)
			{
				string nameInfo = _x509certificate.GetNameInfo(X509NameType.SimpleName, forIssuer: false);
				if (!string.IsNullOrEmpty(nameInfo))
				{
					_signedBy = nameInfo;
					return _signedBy;
				}
				string subject = _x509certificate.Subject;
				ULS.ShipAssertTag(1831888182u, ULSCat.msoulscat_formservices_runtime, !string.IsNullOrEmpty(nameInfo), "GetNameInfo failed on a certificate, falling back to O2007 code. Cert Subject is {0}", string.IsNullOrEmpty(subject) ? "also empty" : "not empty");
				int num = subject.IndexOf("CN=", StringComparison.Ordinal) + "CN=".Length;
				int num2 = subject.IndexOf(',', num);
				if (num2 == -1)
				{
					num2 = subject.Length;
				}
				_signedBy = subject.Substring(num, num2 - num);
			}
			return _signedBy;
		}
	}

	internal string SignedDate => _signedDate;

	internal SignatureStatus Status => _status;

	internal Signature(Document document, SignedDataDefinition dataDefinition, XmlDocument clientSignatureInfo, bool firstPostBack)
	{
		_document = document;
		_dataDefinition = dataDefinition;
		_signatureValueAvailable = !firstPostBack;
		ParseClientData(clientSignatureInfo);
	}

	internal Signature(Document document, SignedDataDefinition dataDefinition, XmlNode signatureNode)
	{
		_document = document;
		_dataDefinition = dataDefinition;
		_signatureValueAvailable = true;
		ParseCertificate(signatureNode);
	}

	internal Signature(EnhancedBinaryReader reader)
	{
		if (reader.VersionTable[VersionTableEntryId.Signature] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.Signature);
		}
		_signedDate = reader.ReadStringOrNull();
		_status = (SignatureStatus)reader.ReadInt32();
		byte[] array = reader.ReadByteArray();
		if (array != null && array.Length > 0)
		{
			try
			{
				_x509certificate = new X509Certificate2(array);
				return;
			}
			catch (ArgumentException ex)
			{
				ULS.ShipAssertTag(1831887992u, ULSCat.msoulscat_formservices_runtime, true, "Failed to build a certificate when deserializing a signature marked as valid: {0}", ex.Message);
				return;
			}
		}
		_status = SignatureStatus.Invalid;
		ULS.ShipAssertTag(1831887993u, ULSCat.msoulscat_formservices_runtime, true, "Unexpected empty certificate blob for a signature marked as valid");
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.Signature] = 1;
		writer.WriteStringOrNull(SignedDate);
		writer.Write((int)_status);
		writer.WriteArray(_x509certificate.RawData, _x509certificate.RawData.Length);
	}

	internal byte[] PreSign()
	{
		if (!CanAddSignaturesOnContainer())
		{
			throw new SignatureException(string.Empty);
		}
		using (SecurityContext.RevertToSelf())
		{
			try
			{
				XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.DomainTrust, Document, Document.MainXml.NameTable);
				xmlDocument.PreserveWhitespace = true;
				using (XmlReader reader = new XmlNodeReader(Document.MainXml))
				{
					xmlDocument.Load(reader);
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1831887994u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Entering populating default signature attributes. FormTemplate: {0}", (Document != null && Document.Solution != null) ? Document.Solution.Information.Name.ToString() : string.Empty);
				}
				try
				{
					PopulateDefaultAttributes(Document.MainXml.DocumentElement, xmlDocument.DocumentElement, 0);
				}
				finally
				{
					if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
					{
						ULS.SendTraceTag(1831888176u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Recursion: Leaving populating default signature attributes. FormTemplate: {0}", (Document != null && Document.Solution != null) ? Document.Solution.Information.Name.ToString() : string.Empty);
					}
				}
				XmlNamespaceManager nsmgr = CreateNamespaceManagerForSignatureTemplate(Document);
				XmlNode signatureContainerNode = DataDefinition.GetSignatureContainerNode(xmlDocument);
				int counterForNewSignature = GetCounterForNewSignature(signatureContainerNode);
				XmlElement node = ConstructSignatureTemplate(signatureContainerNode, nsmgr, counterForNewSignature);
				SignedXml signedXml = new SignedXml(xmlDocument);
				signedXml.Resolver = null;
				XmlNode newChild = xmlDocument.ImportNode(node, deep: true);
				signatureContainerNode.AppendChild(newChild);
				signedXml.LoadXml(signatureContainerNode.LastChild as XmlElement);
				CspParameters cspParameters = new CspParameters();
				cspParameters.Flags = CspProviderFlags.CreateEphemeralKey;
				using RSACryptoServiceProvider rSACryptoServiceProvider = new RSACryptoServiceProvider(2048, cspParameters);
				signedXml.SigningKey = rSACryptoServiceProvider;
				KeyInfo keyInfo = new KeyInfo();
				keyInfo.AddClause(new KeyInfoX509Data());
				signedXml.KeyInfo = keyInfo;
				signedXml.Signature.Id = "MySignature_" + DataDefinition.Name + "_" + string.Format(CultureInfo.InvariantCulture, "{0:d3}", new object[1] { counterForNewSignature });
				signedXml.ComputeSignature();
				SignatureHashHelper signatureHashHelper = new SignatureHashHelper();
				byte[] result = signatureHashHelper.ComputeHash(xmlDocument, signedXml);
				XmlElement xml = signedXml.GetXml();
				XmlNode newChild2 = xmlDocument.ImportNode(xml, deep: true);
				signatureContainerNode.ReplaceChild(newChild2, signatureContainerNode.LastChild);
				signatureContainerNode.SelectSingleNode("(sig:Signature/sig:SignatureValue)[last()]", nsmgr).InnerText = string.Empty;
				SetMainDocumentFromSignature(xmlDocument);
				rSACryptoServiceProvider.Clear();
				return result;
			}
			catch
			{
				throw;
			}
		}
	}

	internal void CancelPreSign()
	{
		XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.DomainTrust, Document, Document.MainXml.NameTable);
		xmlDocument.PreserveWhitespace = true;
		using (XmlReader reader = new XmlNodeReader(Document.MainXml))
		{
			xmlDocument.Load(reader);
		}
		PopulateDefaultAttributes(Document.MainXml.DocumentElement, xmlDocument.DocumentElement, 0);
		XmlNode signatureContainerNode = DataDefinition.GetSignatureContainerNode(xmlDocument);
		if (signatureContainerNode.HasChildNodes)
		{
			signatureContainerNode.RemoveChild(signatureContainerNode.LastChild);
			SetMainDocumentFromSignature(xmlDocument);
		}
	}

	internal void PostSign()
	{
		XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.DomainTrust, Document, Document.MainXml.NameTable);
		xmlDocument.PreserveWhitespace = true;
		using (XmlReader reader = new XmlNodeReader(Document.MainXml))
		{
			xmlDocument.Load(reader);
		}
		XmlNamespaceManager nsmgr = CreateNamespaceManagerForSignatureTemplate(Document);
		PopulateDefaultAttributes(Document.MainXml.DocumentElement, xmlDocument.DocumentElement, 0);
		XmlNode signatureContainerNode = DataDefinition.GetSignatureContainerNode(xmlDocument);
		signatureContainerNode.SelectSingleNode("(sig:Signature/sig:SignatureValue)[last()]", nsmgr).InnerText = SignatureValue;
		XmlElement xmlElement = xmlDocument.CreateElement("X509Certificate", "http://www.w3.org/2000/09/xmldsig#");
		xmlElement.InnerText = Certificate;
		signatureContainerNode.SelectSingleNode("(sig:Signature/sig:KeyInfo/sig:X509Data)[last()]", nsmgr).AppendChild(xmlElement);
		SetMainDocumentFromSignature(xmlDocument);
		Signature signature = new Signature(Document, DataDefinition, signatureContainerNode.LastChild);
		if (signature.Status != SignatureStatus.Valid)
		{
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSSIGTRUSTAFTERBEINGADDED);
		}
		if (!Document.Signatures.SignatureItems.TryGetValue(DataDefinition.Name, out var value))
		{
			value = new List<Signature>();
			Document.Signatures.SignatureItems.Add(DataDefinition.Name, value);
		}
		value.Add(signature);
		XPathNodeIterator xPathNodeIterator = Document.MainXml.DocumentElement.CreateNavigator().Select(DataDefinition.SignedData);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			SetSignedMetadata(item, Document.MainXml.DocumentElement, addSignature: true);
		}
		XPathNavigator signatureContainerXPath = DataDefinition.GetSignatureContainerXPath(Document.MainXml);
		Dictionary<string, string> namedProperties = InfoPathNodeMetadata.GetNamedProperties(signatureContainerXPath, forceCreate: true);
		namedProperties["IsSigned"] = "true";
		namedProperties["CanAddSignature"] = (DataDefinition.CanAddSignature(value) ? "true" : "false");
		XPathNavigator xPathNavigator = signatureContainerXPath.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "./*[local-name(.)='Signature' and position() = {0}]", new object[1] { Document.Signatures.SignatureItems[DataDefinition.Name].Count }));
		namedProperties = InfoPathNodeMetadata.GetNamedProperties(xPathNavigator, forceCreate: true);
		namedProperties["IsValidSignature"] = ((signature.Status == SignatureStatus.Valid) ? "true" : "false");
		namedProperties["SignedBy"] = signature.SignedBy;
		namedProperties["SignedOn"] = FormatXmlSignatureDateTime(signature.SignedDate);
		if (InfoPathNodeMetadata.GetIsSigned(xPathNavigator) && DataDefinition.Mode == SignedDataDefinition.SignatureMode.CoSign && Document.Signatures.SignatureItems[DataDefinition.Name].Count > 0)
		{
			int signaturesToAdd = Document.Signatures.SignatureItems[DataDefinition.Name].Count - 1;
			SetNodeSignatureMetadata(xPathNavigator, signaturesToAdd);
			XPathNodeIterator xPathNodeIterator2 = xPathNavigator.Select(".//*|.//@*");
			foreach (XPathNavigator item2 in xPathNodeIterator2)
			{
				SetNodeSignatureMetadata(item2, signaturesToAdd);
			}
		}
		Document.SignatureInProgress = false;
		Document.Dirty = true;
	}

	private XmlElement ConstructSignatureTemplate(XmlNode signatureContainer, XmlNamespaceManager nsmgr, int countId)
	{
		List<XmlAttribute> list = new List<XmlAttribute>();
		bool flag = false;
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.PreserveWhitespace = false;
		if (DataDefinition.Mode == SignedDataDefinition.SignatureMode.CounterSign && Document.Signatures.SignatureItems.ContainsKey(DataDefinition.Name))
		{
			flag = true;
			safeXmlDocument.SafeLoadXml("<Signature xmlns='http://www.w3.org/2000/09/xmldsig#' Id=''><SignedInfo><CanonicalizationMethod Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'/><SignatureMethod Algorithm='http://www.w3.org/2000/09/xmldsig#rsa-sha1'/><Reference URI=''><Transforms><Transform Algorithm='http://www.w3.org/2000/09/xmldsig#enveloped-signature'/><Transform Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'><stylesheet xmlns='http://www.w3.org/1999/XSL/Transform' version='1.0'><template match='/'><copy-of select='' /></template></stylesheet></Transform><Transform Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'/></Transforms><DigestMethod Algorithm='http://www.w3.org/2000/09/xmldsig#sha1'/><DigestValue/></Reference><Reference URI='' Type='http://www.w3.org/2000/09/xmldsig#SignatureProperties'><DigestMethod Algorithm='http://www.w3.org/2000/09/xmldsig#sha1'/><DigestValue/></Reference></SignedInfo><SignatureValue/><KeyInfo/><Object><SignatureProperties><SignatureProperty Id='' Target=''><Comment xmlns='http://schemas.microsoft.com/office/infopath/2003/SignatureProperties'></Comment><sp:NonRepudiation xmlns:sp=\"http://schemas.microsoft.com/office/infopath/2003/SignatureProperties\"><sp:UntrustedSystemDateTime></sp:UntrustedSystemDateTime><sp:SystemInformation><sp:OperatingSystem></sp:OperatingSystem><sp:Office></sp:Office><sp:InfoPath></sp:InfoPath><sp:ServerVersion></sp:ServerVersion><sp:Browser></sp:Browser><sp:SigningControl></sp:SigningControl></sp:SystemInformation><sp:ScreenInformation><sp:NrOfMonitors></sp:NrOfMonitors><sp:PrimaryMonitor><sp:Width Unit=\"px\"></sp:Width><sp:Height Unit=\"px\"></sp:Height><sp:ColorDepth Unit=\"bpp\"></sp:ColorDepth></sp:PrimaryMonitor></sp:ScreenInformation><sp:SolutionInformation><sp:SolutionFingerprint></sp:SolutionFingerprint><sp:CurrentView></sp:CurrentView></sp:SolutionInformation><sp:ScreenDumpPNG></sp:ScreenDumpPNG></sp:NonRepudiation></SignatureProperty></SignatureProperties></Object></Signature>");
		}
		else
		{
			safeXmlDocument.SafeLoadXml("<Signature xmlns='http://www.w3.org/2000/09/xmldsig#' Id=''><SignedInfo><CanonicalizationMethod Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'/><SignatureMethod Algorithm='http://www.w3.org/2000/09/xmldsig#rsa-sha1'/><Reference URI=''><Transforms><Transform Algorithm='http://www.w3.org/2000/09/xmldsig#enveloped-signature'/><Transform Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'><stylesheet xmlns='http://www.w3.org/1999/XSL/Transform' version='1.0'><template match='/'><element name='SignedData' namespace='http://schemas.microsoft.com/office/infopath/2003/SignatureProperties'><apply-templates select='.' mode='skip' /></element></template><template match='@*|node()' priority='100' mode='skip' ><apply-templates select='@*|node()' mode='skip' /></template><template match='' priority='200' mode='skip'><apply-templates select='.' mode='copy' /></template><template match='@*|node()' priority='100' mode='copy'><copy><apply-templates select='@*|node()' mode='copy'/></copy></template><template match='' priority='200' mode='copy' /></stylesheet></Transform><Transform Algorithm='http://www.w3.org/TR/2001/REC-xml-c14n-20010315'/></Transforms><DigestMethod Algorithm='http://www.w3.org/2000/09/xmldsig#sha1'/><DigestValue/></Reference><Reference URI='' Type='http://www.w3.org/2000/09/xmldsig#SignatureProperties'><DigestMethod Algorithm='http://www.w3.org/2000/09/xmldsig#sha1'/><DigestValue/></Reference></SignedInfo><SignatureValue/><KeyInfo/><Object><SignatureProperties><SignatureProperty Id='' Target=''><Comment xmlns='http://schemas.microsoft.com/office/infopath/2003/SignatureProperties'></Comment><sp:NonRepudiation xmlns:sp=\"http://schemas.microsoft.com/office/infopath/2003/SignatureProperties\"><sp:UntrustedSystemDateTime></sp:UntrustedSystemDateTime><sp:SystemInformation><sp:OperatingSystem></sp:OperatingSystem><sp:Office></sp:Office><sp:InfoPath></sp:InfoPath><sp:ServerVersion></sp:ServerVersion><sp:Browser></sp:Browser><sp:SigningControl></sp:SigningControl></sp:SystemInformation><sp:ScreenInformation><sp:NrOfMonitors></sp:NrOfMonitors><sp:PrimaryMonitor><sp:Width Unit=\"px\"></sp:Width><sp:Height Unit=\"px\"></sp:Height><sp:ColorDepth Unit=\"bpp\"></sp:ColorDepth></sp:PrimaryMonitor></sp:ScreenInformation><sp:SolutionInformation><sp:SolutionFingerprint></sp:SolutionFingerprint><sp:CurrentView></sp:CurrentView></sp:SolutionInformation><sp:ScreenDumpPNG></sp:ScreenDumpPNG></sp:NonRepudiation></SignatureProperty></SignatureProperties></Object></Signature>");
		}
		foreach (KeyValuePair<string, string> item in DataDefinition.SignatureNamespacesInScope)
		{
			XmlAttribute xmlAttribute = safeXmlDocument.CreateAttribute("xmlns", item.Key, "http://www.w3.org/2000/xmlns/");
			xmlAttribute.Value = item.Value;
			list.Add(xmlAttribute);
		}
		if (flag)
		{
			string idForSignatureToCounterSign = GetIdForSignatureToCounterSign(signatureContainer);
			safeXmlDocument.SelectSingleNode("/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template/xsl:copy-of/@select", nsmgr).Value = DataDefinition.SignatureLocation.Expression + "/node()[@Id='MySignature_" + DataDefinition.Name + idForSignatureToCounterSign + "']";
			XmlElement xmlElement = (XmlElement)safeXmlDocument.SelectSingleNode("/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template/xsl:copy-of", nsmgr);
			FixNamespaceAttributtes(xmlElement, list);
			foreach (XmlAttribute item2 in list)
			{
				xmlElement.SetAttributeNode(item2);
			}
		}
		else
		{
			safeXmlDocument.SelectSingleNode("/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template[3]/@match", nsmgr).Value = DataDefinition.SignedData.Expression;
			safeXmlDocument.SelectSingleNode("/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template[5]/@match", nsmgr).Value = DataDefinition.SignatureLocation.Expression + "/node()";
			XmlElement xmlElement = (XmlElement)safeXmlDocument.SelectSingleNode("/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template[3]", nsmgr);
			FixNamespaceAttributtes(xmlElement, list);
			xmlElement = (XmlElement)safeXmlDocument.SelectSingleNode("/sig:Signature/sig:SignedInfo/sig:Reference[@URI=\"\"]/sig:Transforms/sig:Transform[2]/xsl:stylesheet/xsl:template[5]", nsmgr);
			FixNamespaceAttributtes(xmlElement, list);
		}
		string text = string.Format(CultureInfo.InvariantCulture, "{0:d3}", new object[1] { countId });
		safeXmlDocument.SelectSingleNode("/sig:Signature/@Id", nsmgr).Value = "MySignature_" + DataDefinition.Name + "_" + text;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:SignedInfo/sig:Reference[2]/@URI", nsmgr).Value = "#MyComment_" + DataDefinition.Name + "_" + text;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/@Id", nsmgr).Value = "MyComment_" + DataDefinition.Name + "_" + text;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/@Target", nsmgr).Value = "#MySignature_" + DataDefinition.Name + "_" + text;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:Comment", nsmgr).InnerText = Comment;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:OperatingSystem", nsmgr).InnerText = ClientOSVersion;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:Browser", nsmgr).InnerText = BrowserInfo;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:SigningControl", nsmgr).InnerText = ControlVersion;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:Office", nsmgr).InnerText = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NotAvailable);
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:InfoPath", nsmgr).InnerText = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.NotAvailable);
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SystemInformation/sp:ServerVersion", nsmgr).InnerText = string.Format(CultureInfo.InvariantCulture, "{0}", new object[1] { FormServer.GetVersion().Major });
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenDumpPNG", nsmgr).InnerText = PNGDump;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:UntrustedSystemDateTime", nsmgr).InnerText = ClientTime;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:NrOfMonitors", nsmgr).InnerText = Monitors;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:Width", nsmgr).InnerText = ScreenWidth;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:Height", nsmgr).InnerText = ScreenHeight;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:ScreenInformation/sp:PrimaryMonitor/sp:ColorDepth", nsmgr).InnerText = ScreenDepth;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SolutionInformation/sp:CurrentView", nsmgr).InnerText = Document.CurrentView.Name;
		safeXmlDocument.SelectSingleNode("/sig:Signature/sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:SolutionInformation/sp:SolutionFingerprint", nsmgr).InnerText = Document.Solution.TemplateFingerprint;
		return safeXmlDocument.DocumentElement;
	}

	private void ParseClientData(XmlDocument clientSignatureInfo)
	{
		string localName = clientSignatureInfo.DocumentElement.LocalName;
		if (_signatureValueAvailable && localName.Equals("SignValue", StringComparison.OrdinalIgnoreCase))
		{
			SignatureValue = clientSignatureInfo.SelectSingleNode("/SignValue/Value").InnerText;
			Certificate = clientSignatureInfo.SelectSingleNode("/SignValue/Key").InnerText;
		}
		else if (localName.Equals("SignRequest", StringComparison.OrdinalIgnoreCase))
		{
			PNGDump = clientSignatureInfo.SelectSingleNode("/SignRequest/PNG").InnerText;
			Comment = clientSignatureInfo.SelectSingleNode("/SignRequest/Comment").InnerText;
			ClientOSVersion = clientSignatureInfo.SelectSingleNode("/SignRequest/OS").InnerText;
			BrowserInfo = clientSignatureInfo.SelectSingleNode("/SignRequest/Browser").InnerText;
			ControlVersion = clientSignatureInfo.SelectSingleNode("/SignRequest/Version").InnerText;
			ClientTime = clientSignatureInfo.SelectSingleNode("/SignRequest/Time").InnerText;
			Monitors = clientSignatureInfo.SelectSingleNode("/SignRequest/Monitors").InnerText;
			ScreenWidth = clientSignatureInfo.SelectSingleNode("/SignRequest/Width").InnerText;
			ScreenHeight = clientSignatureInfo.SelectSingleNode("/SignRequest/Height").InnerText;
			ScreenDepth = clientSignatureInfo.SelectSingleNode("/SignRequest/Colors").InnerText;
		}
	}

	internal static string FormatXmlSignatureDateTime(string datetime)
	{
		string result = string.Empty;
		if (DateTime.TryParse(datetime, CultureInfo.InvariantCulture.DateTimeFormat, DateTimeStyles.None, out var result2))
		{
			CultureInfo cultureInfo = new CultureInfo(CultureInfo.CurrentCulture.LCID, useUserOverride: true);
			result = result2.ToString(cultureInfo.DateTimeFormat.FullDateTimePattern, cultureInfo);
		}
		return result;
	}

	internal static int GetCounterForNewSignature(XmlNode signatureContainer)
	{
		int num = -1;
		XmlNodeList xmlNodeList = signatureContainer.SelectNodes("./*[local-name(.)='Signature' and namespace-uri(.)='http://www.w3.org/2000/09/xmldsig#']/@Id");
		foreach (XmlNode item in xmlNodeList)
		{
			string value = item.Value;
			if (!string.IsNullOrEmpty(value))
			{
				int num2 = value.LastIndexOf('_');
				if (num2 != -1 && int.TryParse(value.Substring(num2 + 1), out var result) && result > num)
				{
					num = result;
				}
			}
		}
		return num + 1;
	}

	private static string GetIdForSignatureToCounterSign(XmlNode signatureContainer)
	{
		string value = signatureContainer.SelectSingleNode("(./*[local-name(.)='Signature' and namespace-uri(.)='http://www.w3.org/2000/09/xmldsig#'])[last()]/@Id").Value;
		int num = value.LastIndexOf('_');
		if (num > 1)
		{
			return value.Substring(num);
		}
		return null;
	}

	private string GetIdFromSignatureNode(XmlNode signatureNode)
	{
		string text = string.Empty;
		XmlAttributeCollection attributes = signatureNode.Attributes;
		XmlNode namedItem = attributes.GetNamedItem("Id");
		if (namedItem == null)
		{
			return string.Empty;
		}
		int result = -1;
		string value = namedItem.Value;
		if (!string.IsNullOrEmpty(value))
		{
			int num = value.LastIndexOf('_');
			if (num != -1 && string.Compare(value.Substring(0, num), "MySignature_" + DataDefinition.Name, StringComparison.Ordinal) == 0 && int.TryParse(value.Substring(num + 1), NumberStyles.Any, CultureInfo.InvariantCulture, out result) && result >= 0)
			{
				text = DataDefinition.Name + string.Format(CultureInfo.InvariantCulture, "_{0:d3}", new object[1] { result });
				if (!value.EndsWith(text, StringComparison.Ordinal))
				{
					text = string.Empty;
				}
			}
		}
		return text;
	}

	private void SetMainDocumentFromSignature(XmlDocument xmlDocument)
	{
		InfoPathXmlDocument infoPathXmlDocument = new InfoPathXmlDocument(Document.MainXml.NameTable);
		infoPathXmlDocument.PreserveWhitespace = true;
		using (XmlReader reader = new XmlNodeReader(xmlDocument))
		{
			infoPathXmlDocument.Load(reader);
		}
		XPathNavigator xPathNavigator = Document.MainXml.CreateNavigator();
		XPathNavigator xPathNavigator2 = infoPathXmlDocument.CreateNavigator();
		while (xPathNavigator.MoveToFollowing(XPathNodeType.Element))
		{
			xPathNavigator2.MoveToFollowing(XPathNodeType.Element);
			InfoPathNodeMetadata metadata = ((IInfoPathNodeMetadata)xPathNavigator).Metadata;
			if (metadata != null && metadata.NeedsSerialization())
			{
				((IInfoPathNodeMetadata)xPathNavigator2).Metadata.Update(metadata);
			}
			if (!xPathNavigator.MoveToFirstAttribute())
			{
				continue;
			}
			xPathNavigator2.MoveToFirstAttribute();
			do
			{
				metadata = ((IInfoPathNodeMetadata)xPathNavigator).Metadata;
				if (metadata != null && metadata.NeedsSerialization())
				{
					((IInfoPathNodeMetadata)xPathNavigator2).Metadata.Update(metadata);
				}
			}
			while (xPathNavigator.MoveToNextAttribute() && xPathNavigator2.MoveToNextAttribute());
			xPathNavigator.MoveToParent();
			xPathNavigator2.MoveToParent();
		}
		Document.DataObjects.SetMainXml(infoPathXmlDocument);
	}

	private static void FixNamespaceAttributtes(XmlElement elementToFix, List<XmlAttribute> namespaceAttributes)
	{
		IDictionary<string, string> namespacesInScope = elementToFix.CreateNavigator().GetNamespacesInScope(XmlNamespaceScope.All);
		foreach (XmlAttribute namespaceAttribute in namespaceAttributes)
		{
			if (!namespacesInScope.TryGetValue(namespaceAttribute.LocalName, out var value) || !(namespaceAttribute.Value == value))
			{
				elementToFix.SetAttributeNode((XmlAttribute)namespaceAttribute.Clone());
			}
		}
	}

	private void ParseCertificate(XmlNode signatureNode)
	{
		XmlNamespaceManager nsmgr = CreateNamespaceManagerForSignatureTemplate(Document);
		XmlElement xmlElement = (XmlElement)signatureNode.SelectSingleNode("sig:KeyInfo/sig:X509Data/sig:X509Certificate", nsmgr);
		if (xmlElement != null)
		{
			string innerText = xmlElement.InnerText;
			try
			{
				byte[] rawData = Convert.FromBase64String(innerText);
				_x509certificate = new X509Certificate2(rawData);
			}
			catch (FormatException ex)
			{
				ULS.ShipAssertTag(1831888184u, ULSCat.msoulscat_formservices_runtime, false, "Parsing certificate from base64 failed: {0}", ex.Message);
			}
			catch (ArgumentException ex2)
			{
				ULS.ShipAssertTag(1831888185u, ULSCat.msoulscat_formservices_runtime, false, "Parsing certificate from base64 failed: {0}", ex2.Message);
			}
			if (_x509certificate != null)
			{
				_signedDate = signatureNode.SelectSingleNode("sig:Object/sig:SignatureProperties/sig:SignatureProperty/sp:NonRepudiation/sp:UntrustedSystemDateTime", nsmgr).InnerText;
				_status = VerifySignature(signatureNode);
			}
		}
	}

	internal static void SetSignedMetadata(XPathNavigator signedData, XmlElement documentElement, int signaturesToAdd)
	{
		XPathNavigator other = documentElement.CreateNavigator();
		if (signedData == null)
		{
			return;
		}
		XPathNodeIterator xPathNodeIterator = signedData.SelectAncestors(XPathNodeType.Element, matchSelf: false);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			if (!item.IsSamePosition(other))
			{
				SetNodeSignatureMetadata(item, signaturesToAdd);
			}
		}
		SetNodeSignatureMetadata(signedData, signaturesToAdd);
		xPathNodeIterator = signedData.Select(".//*|.//@*");
		foreach (XPathNavigator item2 in xPathNodeIterator)
		{
			SetNodeSignatureMetadata(item2, signaturesToAdd);
		}
	}

	internal static void SetSignedMetadata(XPathNavigator signedData, XmlElement documentElement, bool addSignature)
	{
		SetSignedMetadata(signedData, documentElement, addSignature ? 1 : (-1));
	}

	internal static void GetSignatureDisplayData(Signature signature, bool details, out string imageUrl, out string imageAltText, out string displayMessage)
	{
		if (signature.Status == SignatureStatus.Valid)
		{
			displayMessage = string.Format(CultureInfo.InvariantCulture, InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureValid), new object[1] { signature.SignedBy });
			imageUrl = UrlManager.GetFilePath(ServerFile.SignatureValidImage);
			imageAltText = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureVerifySuccessTitle);
			return;
		}
		if (!details)
		{
			displayMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FailedVerification);
			imageUrl = UrlManager.GetFilePath(ServerFile.SignatureInvalidImage);
			imageAltText = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureVerifyFailedTitle);
			return;
		}
		imageAltText = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureVerifyFailedTitle);
		switch (signature.Status)
		{
		case SignatureStatus.Invalid:
			displayMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureInvalid);
			imageUrl = UrlManager.GetFilePath(ServerFile.SignatureInvalidImage);
			break;
		case SignatureStatus.Error:
			displayMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureError);
			imageUrl = UrlManager.GetFilePath(ServerFile.SignatureErrorImage);
			break;
		case SignatureStatus.Revoked:
			displayMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureRevoked);
			imageUrl = UrlManager.GetFilePath(ServerFile.SignatureRevokedImage);
			break;
		case SignatureStatus.NotTrusted:
			displayMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureNotTrusted);
			imageUrl = UrlManager.GetFilePath(ServerFile.SignatureExpiredImage);
			break;
		case SignatureStatus.Expired:
			displayMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.SignatureExpired);
			imageUrl = UrlManager.GetFilePath(ServerFile.SignatureExpiredImage);
			break;
		case SignatureStatus.RevocationNotVerified:
			displayMessage = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.RevocationNotVerified);
			imageUrl = UrlManager.GetFilePath(ServerFile.SignatureExpiredImage);
			break;
		default:
			imageUrl = string.Empty;
			displayMessage = string.Empty;
			break;
		}
	}

	internal static bool SetNodeSignatureMetadata(XPathNavigator navigator, int signaturesToAdd)
	{
		bool result = true;
		IInfoPathNodeMetadata infoPathNodeMetadata = (IInfoPathNodeMetadata)navigator;
		if (infoPathNodeMetadata != null)
		{
			if (signaturesToAdd > 0)
			{
				infoPathNodeMetadata.Metadata.SigCounter += (uint)signaturesToAdd;
			}
			else
			{
				uint num = (uint)Math.Abs(signaturesToAdd);
				infoPathNodeMetadata.Metadata.SigCounter = ((infoPathNodeMetadata.Metadata.SigCounter >= num) ? (infoPathNodeMetadata.Metadata.SigCounter - num) : 0u);
			}
		}
		else
		{
			result = false;
		}
		return result;
	}

	private SignatureStatus VerifySignature(XmlNode signatureNode)
	{
		SignatureStatus status = SignatureStatus.Invalid;
		XmlElement signatureElement = signatureNode as XmlElement;
		if (signatureElement != null)
		{
			if (!VerifySignatureNode(signatureNode))
			{
				return SignatureStatus.Error;
			}
			SecurityContext.RunAsProcess(delegate
			{
				try
				{
					SignedXml signedXml = new SignedXml(signatureNode.OwnerDocument);
					signedXml.LoadXml(signatureElement);
					if (signedXml.CheckSignature(_x509certificate, verifySignatureOnly: false))
					{
						status = SignatureStatus.Valid;
					}
					if (status != SignatureStatus.Valid)
					{
						status = VerifyChainElements(status);
					}
				}
				catch (SystemException ex)
				{
					bool flag = false;
					status = SignatureStatus.Error;
					XmlNamespaceManager nsmgr = CreateNamespaceManagerForSignatureTemplate(Document);
					string[] allSignValidateCNGAlgo = SignatureStrings.AllSignValidateCNGAlgo;
					foreach (string xpath in allSignValidateCNGAlgo)
					{
						if (signatureNode.SelectSingleNode(xpath, nsmgr) != null)
						{
							flag = true;
							if (NativeDigitalSignatureWrapper.XmlDSigVerify(signatureNode))
							{
								status = VerifyChainElements(SignatureStatus.Valid);
							}
							else
							{
								status = SignatureStatus.Invalid;
							}
							break;
						}
					}
					if (!flag && status != SignatureStatus.Valid)
					{
						ULS.ShipAssertTag(1831888228u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected error in verifying signature: {0}", ex.Message);
					}
				}
			});
		}
		return status;
	}

	private bool GetIgnoreRevocationFailure()
	{
		bool result = false;
		FormsService local = FormsService.GetLocal();
		if ((SPPersistedObject)(object)local != (SPPersistedObject)null)
		{
			if (local.IgnoreRevocationFailure)
			{
				result = true;
			}
			else
			{
				string keyCert = _x509certificate.Thumbprint.ToUpperInvariant();
				if (local.GetDisabledCertificateById(keyCert))
				{
					result = true;
				}
			}
		}
		return result;
	}

	private bool GetIgnoreExpirationFailure()
	{
		FormsService value = ((SPPersistedObjectCollection<SPService>)(object)SPFarm.Local.Services).GetValue<FormsService>("");
		if ((SPPersistedObject)(object)value != (SPPersistedObject)null)
		{
			return value.IgnoreExpirationFailure;
		}
		return false;
	}

	private SignatureStatus VerifyChainElements(SignatureStatus currentVerifiedStatus)
	{
		bool foundStatus = false;
		SignatureStatus signatureStatus = currentVerifiedStatus;
		try
		{
			X509Chain x509Chain = new X509Chain();
			x509Chain.Build(_x509certificate);
			signatureStatus = VerifyChainStatus(currentVerifiedStatus, x509Chain.ChainStatus, out foundStatus);
			if (!foundStatus)
			{
				X509ChainElementEnumerator enumerator = x509Chain.ChainElements.GetEnumerator();
				while (enumerator.MoveNext())
				{
					X509ChainElement current = enumerator.Current;
					if (!foundStatus)
					{
						if (!current.Certificate.Verify())
						{
							signatureStatus = ((current.ChainElementStatus.Length != 0) ? VerifyChainStatus(signatureStatus, current.ChainElementStatus, out foundStatus) : SignatureStatus.Error);
						}
						continue;
					}
					break;
				}
			}
		}
		catch (CryptographicException ex)
		{
			signatureStatus = SignatureStatus.Invalid;
			ULS.ShipAssertTag(1831888230u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected error building certificate chain: {0}", ex.Message);
		}
		catch (ArgumentException ex2)
		{
			signatureStatus = SignatureStatus.Invalid;
			ULS.ShipAssertTag(1831888231u, ULSCat.msoulscat_formservices_runtime, false, "Unexpected error building certificate chain: {0}", ex2.Message);
		}
		return signatureStatus;
	}

	private SignatureStatus VerifyChainStatus(SignatureStatus currentStatus, X509ChainStatus[] chainStatus, out bool foundStatus)
	{
		SignatureStatus result = currentStatus;
		foundStatus = false;
		for (int i = 0; i < chainStatus.Length; i++)
		{
			if (foundStatus)
			{
				break;
			}
			X509ChainStatusFlags status = chainStatus[i].Status;
			switch (status)
			{
			case X509ChainStatusFlags.NotSignatureValid:
				result = SignatureStatus.Invalid;
				foundStatus = true;
				break;
			case X509ChainStatusFlags.Revoked:
				result = SignatureStatus.Revoked;
				foundStatus = true;
				break;
			case X509ChainStatusFlags.UntrustedRoot:
			case X509ChainStatusFlags.PartialChain:
				result = SignatureStatus.NotTrusted;
				foundStatus = true;
				break;
			case X509ChainStatusFlags.NotTimeValid:
				if (GetIgnoreExpirationFailure())
				{
					result = SignatureStatus.Valid;
					break;
				}
				result = SignatureStatus.Expired;
				foundStatus = true;
				break;
			case X509ChainStatusFlags.RevocationStatusUnknown:
			case X509ChainStatusFlags.OfflineRevocation:
				if (!GetIgnoreRevocationFailure())
				{
					result = SignatureStatus.RevocationNotVerified;
					foundStatus = true;
				}
				if (ULS.ShouldTrace(ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose))
				{
					ULS.SendTraceTag(1831888232u, ULSCat.msoulscat_formservices_runtime, ULSTraceLevel.Verbose, "Certificate revocation status could not be verified for the certificate : %s, in the form template: %s - %s. X509ChainStatusFlags: %s.", _x509certificate.Subject.ToString(), (Document != null && Document.Solution != null && Document.Solution.Information.Caption != null) ? Document.Solution.Information.Caption.ToString() : string.Empty, (Document != null && Document.XmlFormHost != null) ? ((XmlForm)Document.XmlFormHost).Uri : string.Empty, status);
				}
				break;
			default:
				result = SignatureStatus.Error;
				break;
			case X509ChainStatusFlags.NoError:
				break;
			}
		}
		return result;
	}

	private bool VerifySignatureNode(XmlNode originalSignatureNode)
	{
		try
		{
			XmlNamespaceManager nsmgr = CreateNamespaceManagerForSignatureTemplate(Document);
			XmlDocument xmlDocument = new SafeXmlDocument(SafeXmlSetting.DomainTrust, Document, Document.MainXml.NameTable);
			xmlDocument.PreserveWhitespace = false;
			using (XmlReader reader = new XmlNodeReader(originalSignatureNode))
			{
				xmlDocument.Load(reader);
			}
			XmlNode documentElement = xmlDocument.DocumentElement;
			string idFromSignatureNode = GetIdFromSignatureNode(documentElement);
			if (string.IsNullOrEmpty(idFromSignatureNode))
			{
				return false;
			}
			IDictionary<string, string> namespacesInScope = documentElement.CreateNavigator().GetNamespacesInScope(XmlNamespaceScope.ExcludeXml);
			foreach (KeyValuePair<string, string> item in namespacesInScope)
			{
				if (DataDefinition.SignatureNamespacesInScope.TryGetValue(item.Key, out var value) && string.Compare(value, item.Value, StringComparison.Ordinal) != 0)
				{
					return false;
				}
			}
			string[] allSignValidateXPaths = SignatureStrings.AllSignValidateXPaths;
			foreach (string xpath in allSignValidateXPaths)
			{
				if (documentElement.SelectSingleNode(xpath, nsmgr) == null)
				{
					return false;
				}
			}
			switch (documentElement.SelectNodes("self::sig:Signature/sig:SignedInfo/sig:Reference", nsmgr).Count)
			{
			case 3:
			{
				string[] allSignValidateXPathsThirdReference = SignatureStrings.AllSignValidateXPathsThirdReference;
				foreach (string format in allSignValidateXPathsThirdReference)
				{
					if (documentElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, format, new object[1] { idFromSignatureNode }), nsmgr) == null)
					{
						return false;
					}
				}
				break;
			}
			default:
				return false;
			case 2:
				break;
			}
			string[] allSignValidateXPathsWithIdParam = SignatureStrings.AllSignValidateXPathsWithIdParam;
			foreach (string format2 in allSignValidateXPathsWithIdParam)
			{
				if (documentElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, format2, new object[1] { idFromSignatureNode }), nsmgr) == null)
				{
					return false;
				}
			}
			if (_dataDefinition.Mode == SignedDataDefinition.SignatureMode.Single || _dataDefinition.Mode == SignedDataDefinition.SignatureMode.CoSign || (_dataDefinition.Mode == SignedDataDefinition.SignatureMode.CounterSign && originalSignatureNode.PreviousSibling == null))
			{
				string[] coSignValidateXPaths = SignatureStrings.CoSignValidateXPaths;
				foreach (string xpath2 in coSignValidateXPaths)
				{
					if (documentElement.SelectSingleNode(xpath2, nsmgr) == null)
					{
						return false;
					}
				}
				if (documentElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0']/xsl:template[3][@priority='200'][@mode='skip'][@match=\"{0}\"][count(*|text()) = 1][count(@*) = 3]/xsl:apply-templates[@select='.'][@mode='copy'][count(*|text()) = 0][count(@*) = 2]", new object[1] { _dataDefinition.SignedData.Expression }), nsmgr) == null || documentElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0']/xsl:template[5][@priority='200'][@mode='copy'][@match=\"{0}\"][count(*|text()) = 0][count(@*) = 3]", new object[1] { _dataDefinition.SignatureLocation.Expression + "/node()" }), nsmgr) == null)
				{
					return false;
				}
			}
			else if (_dataDefinition.Mode == SignedDataDefinition.SignatureMode.CounterSign)
			{
				XmlNode previousSibling = originalSignatureNode.PreviousSibling;
				if (previousSibling == null)
				{
					return false;
				}
				string idFromSignatureNode2 = GetIdFromSignatureNode(previousSibling);
				string text = DataDefinition.SignatureLocation.Expression + "/node()[@Id='MySignature_" + idFromSignatureNode2 + "']";
				if (string.IsNullOrEmpty(idFromSignatureNode2) || documentElement.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "self::sig:Signature/sig:SignedInfo/sig:Reference[1][@URI='']/sig:Transforms/sig:Transform[2][@Algorithm='http://www.w3.org/TR/1999/REC-xslt-19991116'][count(*|text()) = 1][count(@*) = 1]/xsl:stylesheet[@version='1.0'][count(*|text()) = 1][count(@*) = 1]/xsl:template[@match='/'][count(*|text()) = 1][count(@*) = 1]/xsl:copy-of[@select=\"{0}\"][count(*|text()) = 0][count(@*) = 1]", new object[1] { text }), nsmgr) == null)
				{
					return false;
				}
			}
		}
		catch (XmlException ex)
		{
			ULS.ShipAssertTag(1831888233u, ULSCat.msoulscat_formservices_runtime, false, "Signature verification failure: {0}", ex.Message);
			return false;
		}
		catch (XPathException ex2)
		{
			ULS.ShipAssertTag(1831888234u, ULSCat.msoulscat_formservices_runtime, false, "Signature verification failure: {0}", ex2.Message);
			return false;
		}
		return true;
	}

	private bool CanAddSignaturesOnContainer()
	{
		XPathNavigator signatureContainerXPath = DataDefinition.GetSignatureContainerXPath(Document.MainXml);
		foreach (SignedDataDefinition value in Document.Solution.SignatureDefinitions.Values)
		{
			if (!(value.Name != DataDefinition.Name) || !Document.Signatures.SignatureItems.ContainsKey(value.Name))
			{
				continue;
			}
			XPathNodeIterator xPathNodeIterator = Document.MainXml.DocumentElement.CreateNavigator().Select(value.SignedData);
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				if (item.IsDescendant(signatureContainerXPath) || item.IsSamePosition(signatureContainerXPath))
				{
					return false;
				}
			}
		}
		return true;
	}

	internal static XmlNamespaceManager CreateNamespaceManagerForSignatureTemplate(Document document)
	{
		XmlNamespaceManager xmlNamespaceManager = new XmlNamespaceManager(document.MainXml.NameTable);
		xmlNamespaceManager.AddNamespace("sig", "http://www.w3.org/2000/09/xmldsig#");
		xmlNamespaceManager.AddNamespace("sp", "http://schemas.microsoft.com/office/infopath/2003/SignatureProperties");
		xmlNamespaceManager.AddNamespace("xsl", "http://www.w3.org/1999/XSL/Transform");
		return xmlNamespaceManager;
	}

	internal static void PopulateDefaultAttributes(XmlElement origElem, XmlElement copyElem, int recursiveDepth)
	{
		if (recursiveDepth > 100)
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.XmlDSigsStackOverflow);
		}
		while (origElem != null && copyElem != null)
		{
			foreach (XmlAttribute attribute in origElem.Attributes)
			{
				if (!(attribute.GetType().Name == "XmlUnspecifiedAttribute"))
				{
					continue;
				}
				using (new InfoPathXmlDocument.InternalBehaviorPermitted((InfoPathXmlDocument)origElem.OwnerDocument, permitInternalBehavior: true))
				{
					if (!InfoPathXmlDocument.XmlUnspecifiedAttributeIsSpecified(attribute.CreateNavigator()))
					{
						copyElem.SetAttribute(attribute.LocalName, attribute.NamespaceURI, attribute.Value);
					}
				}
			}
			XmlNode xmlNode = origElem.FirstChild;
			while (xmlNode != null && xmlNode.NodeType != XmlNodeType.Element)
			{
				xmlNode = xmlNode.NextSibling;
			}
			XmlNode xmlNode2 = copyElem.FirstChild;
			while (xmlNode2 != null && xmlNode2.NodeType != XmlNodeType.Element)
			{
				xmlNode2 = xmlNode2.NextSibling;
			}
			PopulateDefaultAttributes((XmlElement)xmlNode, (XmlElement)xmlNode2, recursiveDepth + 1);
			XmlNode xmlNode3 = origElem;
			do
			{
				xmlNode3 = xmlNode3.NextSibling;
			}
			while (xmlNode3 != null && xmlNode3.NodeType != XmlNodeType.Element);
			origElem = (XmlElement)xmlNode3;
			XmlNode xmlNode4 = copyElem;
			do
			{
				xmlNode4 = xmlNode4.NextSibling;
			}
			while (xmlNode4 != null && xmlNode4.NodeType != XmlNodeType.Element);
			copyElem = (XmlElement)xmlNode4;
		}
	}
}
