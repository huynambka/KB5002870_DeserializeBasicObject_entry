using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.Diagnostics;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Xml;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SignedDataDefinitions : Dictionary<string, SignedDataDefinition>, ISolutionComponent, IBinarySerializable
{
	internal enum ClientPostbackStatus
	{
		PreSign,
		PostSign,
		SignCancel
	}

	private Solution _solution;

	internal Solution Solution => _solution;

	internal SignedDataDefinitions(Solution solution)
	{
		_solution = solution;
	}

	public void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		int num = 0;
		XPathNavigator xPathNavigator = documentClassNode.SelectSingleNode("/xsf:xDocumentClass/xsf:documentSignatures/@signatureLocation", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_solution.ConverterLog.Add(ConverterLogId.ConverterDigitalSignatureFormatNotSupported, ConverterLogLocation.Manifest(xPathNavigator));
			return;
		}
		XPathNodeIterator xPathNodeIterator = documentClassNode.Select("/xsf:xDocumentClass/xsf:documentSignatures/xsf:signedDataBlock", solutionNamespaceManager);
		while (xPathNodeIterator.MoveNext())
		{
			SignedDataDefinition signedDataDefinition = new SignedDataDefinition(xPathNodeIterator.Current);
			signedDataDefinition.Parse(solutionNamespaceManager, Solution);
			Add(signedDataDefinition.Name, signedDataDefinition);
			InfoPathSqm.IncrementOne(SQMDP.DATAID_IPFSNUMOFSIGNEDDATABLOCKS);
			num++;
		}
		InfoPathSqm.AddToAvg(SQMDP.DATAID_IPFSSIGNATURETYPESONFORMS, (num > 0) ? 1u : 0u);
	}

	internal static Signature CreateSignature(Document document, XmlDocument clientSignatureInfo, out bool cancelSign)
	{
		XmlNode xmlNode = clientSignatureInfo.SelectSingleNode("/SignRequest/DataDefinition");
		ClientPostbackStatus clientPostbackStatus;
		if (xmlNode != null)
		{
			clientPostbackStatus = ClientPostbackStatus.PreSign;
		}
		else
		{
			xmlNode = clientSignatureInfo.SelectSingleNode("/SignCancel/DataDefinition");
			if (xmlNode != null)
			{
				clientPostbackStatus = ClientPostbackStatus.SignCancel;
			}
			else
			{
				xmlNode = clientSignatureInfo.SelectSingleNode("/SignValue/DataDefinition");
				clientPostbackStatus = ClientPostbackStatus.PostSign;
			}
		}
		string innerText = xmlNode.InnerText;
		SignedDataDefinition dataDefinition = document.Solution.SignatureDefinitions[innerText];
		cancelSign = clientPostbackStatus == ClientPostbackStatus.SignCancel;
		bool firstPostBack = clientPostbackStatus == ClientPostbackStatus.PreSign;
		return new Signature(document, dataDefinition, clientSignatureInfo, firstPostBack);
	}

	internal void ProcessDocumentSignatures(Document document, bool firstLoad)
	{
		document.Signatures.SignatureItems.Clear();
		if (base.Count <= 0)
		{
			return;
		}
		XmlDocument xmlDocument = new XmlDocument();
		bool flag = true;
		int num = 0;
		xmlDocument.PreserveWhitespace = true;
		XmlTextReader xmlTextReader = new XmlTextReader(new StringReader(document.MainXml.OuterXml));
		xmlTextReader.DtdProcessing = DtdProcessing.Prohibit;
		xmlDocument.Load(xmlTextReader);
		Signature.PopulateDefaultAttributes(document.MainXml.DocumentElement, xmlDocument.DocumentElement, 0);
		document.Signatures.SignatureItems.Clear();
		foreach (SignedDataDefinition value2 in base.Values)
		{
			XmlNode signatureContainerNode = value2.GetSignatureContainerNode(xmlDocument);
			if (signatureContainerNode == null || !signatureContainerNode.HasChildNodes)
			{
				continue;
			}
			foreach (XmlNode childNode in signatureContainerNode.ChildNodes)
			{
				num++;
				Signature signature = new Signature(document, value2, childNode);
				if (signature.Status != SignatureStatus.Valid)
				{
					flag = false;
				}
				if (!document.Signatures.SignatureItems.TryGetValue(value2.Name, out var value))
				{
					value = new List<Signature>();
					document.Signatures.SignatureItems.Add(value2.Name, value);
				}
				value.Add(signature);
			}
			if (!firstLoad)
			{
				continue;
			}
			XPathNodeIterator xPathNodeIterator = document.MainXml.DocumentElement.CreateNavigator().Select(value2.SignedData);
			foreach (XPathNavigator item in xPathNodeIterator)
			{
				Signature.SetSignedMetadata(item, document.MainXml.DocumentElement, signatureContainerNode.ChildNodes.Count);
			}
			XPathNavigator signatureContainerXPath = value2.GetSignatureContainerXPath(document.MainXml);
			XPathNodeIterator xPathNodeIterator2 = signatureContainerXPath.SelectChildren(XPathNodeType.Element);
			if (xPathNodeIterator2.Count <= 0)
			{
				continue;
			}
			List<Signature> list = document.Signatures.SignatureItems[value2.Name];
			int num2 = 0;
			Dictionary<string, string> namedProperties = InfoPathNodeMetadata.GetNamedProperties(signatureContainerXPath, forceCreate: true);
			namedProperties["IsSigned"] = "true";
			namedProperties["CanAddSignature"] = (value2.CanAddSignature(list) ? "true" : "false");
			foreach (XPathNavigator item2 in xPathNodeIterator2)
			{
				Signature signature2 = list[num2++];
				namedProperties = InfoPathNodeMetadata.GetNamedProperties(item2, forceCreate: true);
				namedProperties["IsValidSignature"] = ((signature2.Status == SignatureStatus.Valid) ? "true" : "false");
				namedProperties["SignedBy"] = signature2.SignedBy;
				namedProperties["SignedOn"] = Signature.FormatXmlSignatureDateTime(signature2.SignedDate);
			}
		}
		if (firstLoad && num > 0)
		{
			string message = ((!flag) ? InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormHasInvalidSignatures) : InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.FormHasValidSignatures));
			document.UserMessages.AddAlert(message);
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectMap(this);
	}

	public void Deserialize(EnhancedBinaryReader reader)
	{
		reader.ReadObjectMap(this, delegate(EnhancedBinaryReader innerReader, out SignedDataDefinition signedDataDefinition)
		{
			signedDataDefinition = new SignedDataDefinition(_solution, innerReader);
		});
	}

	bool ISolutionComponent.ViewIsImmutableForFirstRequest()
	{
		return true;
	}
}
