using System;
using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Serialization;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

[Serializable]
internal class WebPartPromotedFields : ISolutionComponent, IBinarySerializable
{
	private enum ParameterType
	{
		Input,
		Output,
		InputOutput
	}

	private Dictionary<string, WebPartPromotedField> _inputWebPartPromotedFields;

	private Dictionary<string, WebPartPromotedField> _outputWebPartPromotedFields;

	public Dictionary<string, WebPartPromotedField> InputFields => _inputWebPartPromotedFields;

	public Dictionary<string, WebPartPromotedField> OutputFields => _outputWebPartPromotedFields;

	public void Parse(XPathNavigator documentClassNode, XmlNamespaceManager solutionNamespaceManager, ConversionContext context)
	{
		_inputWebPartPromotedFields = new Dictionary<string, WebPartPromotedField>(StringComparer.Ordinal);
		_outputWebPartPromotedFields = new Dictionary<string, WebPartPromotedField>(StringComparer.Ordinal);
		XPathNodeIterator xPathNodeIterator = documentClassNode.Select("xsf:extensions/xsf:extension[@name='SolutionDefinitionExtensions']/xsf3:solutionDefinition/xsf3:webPartProperties/xsf3:webPartFields/xsf3:webPartField", solutionNamespaceManager);
		foreach (XPathNavigator item in xPathNodeIterator)
		{
			WebPartPromotedField webPartPromotedField = new WebPartPromotedField();
			webPartPromotedField.Name = item.GetAttribute("name", string.Empty);
			webPartPromotedField.Node = item.GetAttribute("node", string.Empty);
			ParameterType typeToAdd;
			switch (item.GetAttribute("parameterType", string.Empty))
			{
			case "input":
				typeToAdd = ParameterType.Input;
				break;
			case "output":
				typeToAdd = ParameterType.Output;
				break;
			case "inputOutput":
				typeToAdd = ParameterType.InputOutput;
				break;
			default:
				continue;
			}
			AddEntry(webPartPromotedField, typeToAdd);
		}
	}

	private void AddEntry(WebPartPromotedField promotedField, ParameterType typeToAdd)
	{
		Dictionary<string, WebPartPromotedField> dictionary;
		switch (typeToAdd)
		{
		case ParameterType.InputOutput:
			AddEntry(promotedField, ParameterType.Input);
			AddEntry(promotedField, ParameterType.Output);
			return;
		case ParameterType.Input:
			dictionary = _inputWebPartPromotedFields;
			break;
		default:
			dictionary = _outputWebPartPromotedFields;
			break;
		}
		if (!dictionary.ContainsKey(promotedField.Name))
		{
			dictionary.Add(promotedField.Name, promotedField);
		}
	}

	public virtual void Serialize(EnhancedBinaryWriter writer)
	{
		writer.WriteObjectMap(_inputWebPartPromotedFields, delegate(EnhancedBinaryWriter innerWriter, string item)
		{
			innerWriter.WriteStringOrNull(item);
		}, delegate(EnhancedBinaryWriter innerWriter, WebPartPromotedField item)
		{
			innerWriter.WriteStringOrNull(item.Name);
			innerWriter.WriteStringOrNull(item.Node);
		});
		writer.WriteObjectMap(_outputWebPartPromotedFields, delegate(EnhancedBinaryWriter innerWriter, string item)
		{
			innerWriter.WriteStringOrNull(item);
		}, delegate(EnhancedBinaryWriter innerWriter, WebPartPromotedField item)
		{
			innerWriter.WriteStringOrNull(item.Name);
			innerWriter.WriteStringOrNull(item.Node);
		});
	}

	public virtual void Deserialize(EnhancedBinaryReader reader)
	{
		_inputWebPartPromotedFields = new Dictionary<string, WebPartPromotedField>(StringComparer.Ordinal);
		_outputWebPartPromotedFields = new Dictionary<string, WebPartPromotedField>(StringComparer.Ordinal);
		reader.ReadObjectMap(_inputWebPartPromotedFields, delegate(EnhancedBinaryReader innerReader, out string item)
		{
			item = innerReader.ReadStringOrNull();
		}, delegate(EnhancedBinaryReader innerReader, out WebPartPromotedField item)
		{
			item = new WebPartPromotedField();
			item.Name = innerReader.ReadStringOrNull();
			item.Node = innerReader.ReadStringOrNull();
		});
		reader.ReadObjectMap(_outputWebPartPromotedFields, delegate(EnhancedBinaryReader innerReader, out string item)
		{
			item = innerReader.ReadStringOrNull();
		}, delegate(EnhancedBinaryReader innerReader, out WebPartPromotedField item)
		{
			item = new WebPartPromotedField();
			item.Name = innerReader.ReadStringOrNull();
			item.Node = innerReader.ReadStringOrNull();
		});
	}

	public bool ViewIsImmutableForFirstRequest()
	{
		return true;
	}
}
