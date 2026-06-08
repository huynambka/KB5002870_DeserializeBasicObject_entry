using System;
using System.Collections.Generic;
using System.Globalization;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.SolutionLifetime;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.DocumentLifetime;

internal sealed class Signatures : IBinarySerializable
{
	private const int SerializationVersion = 1;

	private Document _document;

	private Dictionary<string, List<Signature>> _documentSignatures;

	internal Dictionary<string, List<Signature>> SignatureItems => _documentSignatures;

	internal Signatures(Document document)
	{
		_document = document;
		_documentSignatures = new Dictionary<string, List<Signature>>(StringComparer.Ordinal);
	}

	public Signatures(EnhancedBinaryReader reader)
	{
		_documentSignatures = new Dictionary<string, List<Signature>>(StringComparer.Ordinal);
		if (reader.VersionTable[VersionTableEntryId.Signatures] != 1)
		{
			reader.VersionTable.FailDueToUnexpectedVersion(VersionTableEntryId.Signatures);
		}
		int num = reader.ReadInt32();
		for (int i = 0; i < num; i++)
		{
			string key = reader.ReadStringOrNull();
			int num2 = reader.ReadInt32();
			List<Signature> list = new List<Signature>();
			for (int j = 0; j < num2; j++)
			{
				Signature item = new Signature(reader);
				list.Add(item);
			}
			_documentSignatures.Add(key, list);
		}
	}

	internal void FinishDeserialization(Document document)
	{
		_document = document;
	}

	void IBinarySerializable.Serialize(EnhancedBinaryWriter writer)
	{
		writer.VersionTable[VersionTableEntryId.Signatures] = 1;
		writer.Write(_documentSignatures.Count);
		foreach (KeyValuePair<string, List<Signature>> documentSignature in _documentSignatures)
		{
			writer.WriteStringOrNull(documentSignature.Key);
			writer.Write(documentSignature.Value.Count);
			foreach (Signature item in documentSignature.Value)
			{
				((IBinarySerializable)item).Serialize(writer);
			}
		}
	}

	internal bool RemoveSignature(int signatureIndex, string dataDefinitionName)
	{
		bool result = false;
		if (_document.Signatures.SignatureItems.TryGetValue(dataDefinitionName, out var value) && signatureIndex >= 0 && signatureIndex < value.Count)
		{
			SignedDataDefinition signedDataDefinition = _document.Solution.SignatureDefinitions[dataDefinitionName];
			XPathNavigator signatureContainerXPath = signedDataDefinition.GetSignatureContainerXPath(_document.MainXml);
			XPathNavigator xPathNavigator = signatureContainerXPath.SelectSingleNode(string.Format(CultureInfo.InvariantCulture, "./*[local-name(.)='Signature' and position() = {0}]", new object[1] { signatureIndex + 1 }));
			if (xPathNavigator != null)
			{
				XPathNodeIterator xPathNodeIterator = _document.MainXml.DocumentElement.CreateNavigator().Select(signedDataDefinition.SignedData);
				foreach (XPathNavigator item in xPathNodeIterator)
				{
					Signature.SetSignedMetadata(item, _document.MainXml.DocumentElement, addSignature: false);
				}
				if (value.Count == 1)
				{
					Dictionary<string, string> namedProperties = InfoPathNodeMetadata.GetNamedProperties(signatureContainerXPath, forceCreate: true);
					namedProperties["IsSigned"] = "false";
				}
				xPathNavigator.DeleteSelf();
				value.RemoveAt(signatureIndex);
				result = true;
			}
		}
		return result;
	}

	internal bool RemoveLastSignature(string dataDefinitionName)
	{
		List<Signature> list = _document.Signatures.SignatureItems[dataDefinitionName];
		if (list.Count > 0)
		{
			return RemoveSignature(list.Count - 1, dataDefinitionName);
		}
		return false;
	}
}
