using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class SignedDataDefinition : IBinarySerializable
{
	internal enum SignatureMode
	{
		Single = 1,
		CoSign,
		CounterSign
	}

	private const string XsfName = "@name";

	private const string XsfSignedData = "@data";

	private const string XsfSignatureLocation = "@signatureLocation";

	private const string XsfMessage = "xsf:message";

	private const string XsfSignatureMode = "@mode";

	private const string XsfSignatureSingle = "single";

	private const string XsfSignatureCosign = "cosign";

	private const string XsfSignatureCounterSign = "countersign";

	private XPathNavigator _xsfElement;

	private string _name;

	private ParsedXPath _signedData;

	private ParsedXPath _signatureLocation;

	private string _message;

	private SignatureMode _mode;

	private Dictionary<string, string> _namespaces;

	internal Dictionary<string, string> SignatureNamespacesInScope => _namespaces;

	internal string Name
	{
		get
		{
			return _name;
		}
		set
		{
			_name = value;
		}
	}

	internal XPathExpression SignedData => _signedData.ExpressionClone;

	internal XPathExpression SignatureLocation => _signatureLocation.ExpressionClone;

	internal string Message
	{
		get
		{
			return _message;
		}
		set
		{
			_message = value;
		}
	}

	internal SignatureMode Mode
	{
		get
		{
			return _mode;
		}
		set
		{
			_mode = value;
		}
	}

	internal SignedDataDefinition(Solution solution, EnhancedBinaryReader reader)
	{
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Expected O, but got Unknown
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(solution.XPathManager);
		_name = reader.ReadString();
		_signedData = serializationHelper.Deserialize(reader);
		_signatureLocation = serializationHelper.Deserialize(reader);
		_message = reader.ReadStringOrNull();
		_mode = (SignatureMode)reader.ReadInt32();
		_namespaces = new Dictionary<string, string>(StringComparer.Ordinal);
		reader.ReadMap(_namespaces);
		solution.DataObjects[string.Empty].InternalXmlEventsManagerBefore[_signedData.Token].ChangingInternal += new XmlChangedEventHandler(BeforeChangingEventHandler);
	}

	internal SignedDataDefinition(XPathNavigator xsfElement)
	{
		_xsfElement = xsfElement;
	}

	internal void Parse(XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Expected O, but got Unknown
		GetName(solutionNamespaceManager, solution);
		GetSignedData(solutionNamespaceManager, solution);
		GetSignatureLocation(solutionNamespaceManager, solution);
		GetSignatureMessage(solutionNamespaceManager);
		GetSignatureMode(solutionNamespaceManager, solution);
		GetNamespacesInScope();
		solution.DataObjects[string.Empty].InternalXmlEventsManagerBefore[_signedData.Token].ChangingInternal += new XmlChangedEventHandler(BeforeChangingEventHandler);
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.Write(_name);
		ParsedXPath.SerializationHelper.Serialize(writer, _signedData);
		ParsedXPath.SerializationHelper.Serialize(writer, _signatureLocation);
		writer.WriteStringOrNull(_message);
		writer.Write((int)_mode);
		writer.WriteMap(_namespaces);
	}

	internal bool CanAddSignature(List<Signature> groupSignatures)
	{
		bool result;
		switch (Mode)
		{
		case SignatureMode.Single:
			result = groupSignatures.Count == 0;
			break;
		case SignatureMode.CounterSign:
			result = true;
			foreach (Signature groupSignature in groupSignatures)
			{
				if (groupSignature.Status != SignatureStatus.Valid)
				{
					result = false;
					break;
				}
			}
			break;
		case SignatureMode.CoSign:
			result = true;
			break;
		default:
			result = false;
			break;
		}
		return result;
	}

	internal XPathNavigator GetSignatureContainerXPath(XmlDocument xmlDoc)
	{
		XPathNodeIterator xPathNodeIterator = xmlDoc.CreateNavigator().Select(SignatureLocation);
		if (xPathNodeIterator.Count != 1)
		{
			throw new InfoPathException("Unexpected number of signature containers");
		}
		xPathNodeIterator.MoveNext();
		XPathNavigator current = xPathNodeIterator.Current;
		if (current.NodeType != System.Xml.XPath.XPathNodeType.Element)
		{
			throw new InfoPathException("Signature container should be an element");
		}
		if (current.HasChildren)
		{
			XPathNavigator xPathNavigator = current.Clone();
			if (xPathNavigator.MoveToFirstChild())
			{
				do
				{
					if (xPathNavigator.NodeType != System.Xml.XPath.XPathNodeType.Element && xPathNavigator.NodeType != System.Xml.XPath.XPathNodeType.Whitespace)
					{
						throw new InfoPathException("Signature container should contain only elements and whitespaces");
					}
				}
				while (xPathNavigator.MoveToNext());
			}
		}
		return current;
	}

	internal XmlNode GetSignatureContainerNode(XmlDocument xmlDocument)
	{
		XmlNodeList xmlNodeList = xmlDocument.SelectNodes(SignatureLocation.Expression, _signatureLocation.NamespaceManager);
		if (xmlNodeList.Count > 1)
		{
			throw new InfoPathException("Unexpected number of signature containers");
		}
		XmlNode xmlNode = null;
		if (xmlNodeList.Count > 0)
		{
			xmlNode = xmlNodeList[0];
			if (xmlNode.NodeType != XmlNodeType.Element)
			{
				throw new InfoPathException("Signature container should be an element");
			}
			if (xmlNode.HasChildNodes)
			{
				XPathNavigator xPathNavigator = xmlNode.CreateNavigator();
				if (xPathNavigator.MoveToFirstChild())
				{
					do
					{
						if (xPathNavigator.NodeType != System.Xml.XPath.XPathNodeType.Element && xPathNavigator.NodeType != System.Xml.XPath.XPathNodeType.Whitespace)
						{
							throw new InfoPathException("Signature container should contain only elements and whitespaces");
						}
					}
					while (xPathNavigator.MoveToNext());
				}
			}
		}
		return xmlNode;
	}

	private void GetName(XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		XPathNavigator xPathNavigator = _xsfElement.SelectSingleNode("@name", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			Name = xPathNavigator.Value;
		}
		else
		{
			solution.ConverterLog.Add(ConverterLogId.XsfParseEmptyDataBlockName, ConverterLogLocation.Manifest(_xsfElement));
		}
	}

	private void GetSignedData(XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		XPathNavigator xPathNavigator = _xsfElement.SelectSingleNode("@data", solutionNamespaceManager);
		if (xPathNavigator != null && !string.IsNullOrEmpty(xPathNavigator.Value))
		{
			_signedData = solution.XPathManager.CreateXPath(xPathNavigator.Value, XPathManager.GetNamespaceManagerFromNavigator(xPathNavigator), ConverterLogId.ConverterXPathParsingFailedDigitalSignatures, ConverterLogLocation.Manifest(xPathNavigator));
			return;
		}
		solution.ConverterLog.Add(ConverterLogId.XsfParseNullNodeOrAttributeSignedData, ConverterLogLocation.Manifest(_xsfElement), Name);
	}

	private void GetSignatureLocation(XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		XPathNavigator xPathNavigator = _xsfElement.SelectSingleNode("@signatureLocation", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			_signatureLocation = solution.XPathManager.CreateXPath(xPathNavigator.Value, XPathManager.GetNamespaceManagerFromNavigator(xPathNavigator), ConverterLogId.ConverterXPathParsingFailedDigitalSignatures, ConverterLogLocation.Manifest(xPathNavigator));
			if (!_signatureLocation.IsValidSignatureXPath)
			{
				solution.ConverterLog.Add(ConverterLogId.XsfParseUnsupportedSignatureXPath, ConverterLogLocation.Manifest(xPathNavigator), Name);
			}
		}
		else
		{
			solution.ConverterLog.Add(ConverterLogId.XsfParseNullNodeOrAttributeSignatureLocation, ConverterLogLocation.Manifest(_xsfElement), Name);
		}
	}

	private void GetSignatureMessage(XmlNamespaceManager solutionNamespaceManager)
	{
		XPathNavigator xPathNavigator = _xsfElement.SelectSingleNode("xsf:message", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			Message = Regex.Replace(xPathNavigator.Value, "[\n\r]", " ");
		}
		else
		{
			Message = string.Empty;
		}
	}

	private void GetSignatureMode(XmlNamespaceManager solutionNamespaceManager, Solution solution)
	{
		XPathNavigator xPathNavigator = _xsfElement.SelectSingleNode("@mode", solutionNamespaceManager);
		if (xPathNavigator != null)
		{
			switch (xPathNavigator.Value)
			{
			case "single":
				Mode = SignatureMode.Single;
				break;
			case "cosign":
				Mode = SignatureMode.CoSign;
				break;
			case "countersign":
				Mode = SignatureMode.CounterSign;
				break;
			default:
				solution.ConverterLog.Add(ConverterLogId.XsfParseNullNodeOrAttributeSignatureModeUnsupportedValue, ConverterLogLocation.Manifest(xPathNavigator));
				break;
			}
		}
		else
		{
			solution.ConverterLog.Add(ConverterLogId.XsfParseNullNodeOrAttributeSignatureMode, ConverterLogLocation.Manifest(_xsfElement), Name);
		}
	}

	private void GetNamespacesInScope()
	{
		_namespaces = new Dictionary<string, string>(StringComparer.Ordinal);
		foreach (KeyValuePair<string, string> item in _xsfElement.GetNamespacesInScope(XmlNamespaceScope.ExcludeXml))
		{
			_namespaces.Add(item.Key, item.Value);
		}
	}

	internal void BeforeChangingEventHandler(object sender, XmlEventArgs xmlEventArgs)
	{
		Document document = null;
		if (xmlEventArgs is IXmlEventArgsInternal { Document: { } document2 } && document2.Signatures.SignatureItems.ContainsKey(Name))
		{
			XPathNavigator xPathNavigator = sender as XPathNavigator;
			XPathNavigator signatureContainerXPath = GetSignatureContainerXPath(document2.MainXml);
			if (xPathNavigator != null && !signatureContainerXPath.IsDescendant(xPathNavigator))
			{
				string message = InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.CannotChangeSignedNode);
				throw new SignatureException(message);
			}
		}
	}
}
