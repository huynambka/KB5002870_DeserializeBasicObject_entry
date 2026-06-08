using System.Collections.Generic;
using System.Xml;
using System.Xml.XPath;
using Microsoft.Office.InfoPath.Server.Converter;
using Microsoft.Office.InfoPath.Server.DocumentLifetime;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.InfoPath.Server.Serialization;
using Microsoft.Office.InfoPath.Server.Util;
using Microsoft.Office.InfoPath.Server.XPath;
using Microsoft.Office.InfoPath.Server.Xml;

namespace Microsoft.Office.InfoPath.Server.SolutionLifetime;

internal sealed class Fragment : IBinarySerializable
{
	private ParsedXPath _parentXPath;

	private ParsedXPath _innerFragmentXPath;

	private ParsedXPath _parentAbsoluteXPath;

	private SchemaNavigator _parentSchemaInfo;

	private XPathNavigator _fragmentXmlNode;

	private Solution _solution;

	private bool _attributeFragment;

	private bool _attributeFragmentUnderRoot;

	internal ParsedXPath InnerFragmentXPath => _innerFragmentXPath;

	internal XPathNavigator InnerFragmentXmlNode
	{
		get
		{
			if (AttributeFragmentUnderRoot)
			{
				XPathNavigator xPathNavigator = _solution.Files.InstantiateTemplateFile().CreateNavigator();
				xPathNavigator.MoveToChild(System.Xml.XPath.XPathNodeType.Element);
				return EditingCollection.TryAttributeUnderRootInsertion(this, xPathNavigator, returnExisting: true);
			}
			return _fragmentXmlNode.SelectSingleNode(InnerFragmentXPath.ExpressionClone);
		}
	}

	internal ParsedXPath ParentXPath => _parentXPath;

	internal ParsedXPath ParentAbsoluteXPath => _parentAbsoluteXPath;

	internal SchemaNavigator ParentSchemaInfo
	{
		get
		{
			if (_parentSchemaInfo != null)
			{
				return (SchemaNavigator)_parentSchemaInfo.Clone();
			}
			return null;
		}
	}

	internal bool AttributeFragment => _attributeFragment;

	internal bool AttributeFragmentUnderRoot => _attributeFragmentUnderRoot;

	internal void Parse(XPathNavigator chooseFragmentNode, Solution solution, XmlToEdit xmlToEdit)
	{
		XmlNamespaceManager namespaceManagerFromNavigator = XPathManager.GetNamespaceManagerFromNavigator(chooseFragmentNode);
		XPathManager xPathManager = solution.XPathManager;
		_solution = solution;
		_fragmentXmlNode = chooseFragmentNode.CreateNavigator();
		string text = chooseFragmentNode.GetAttribute("parent", string.Empty);
		if (string.IsNullOrEmpty(text))
		{
			text = ".";
		}
		_parentXPath = xPathManager.CreateXPath(text, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedViews, ConverterLogLocation.Manifest(chooseFragmentNode));
		string attribute = chooseFragmentNode.GetAttribute("innerFragment", string.Empty);
		if (string.IsNullOrEmpty(attribute))
		{
			XPathNavigator xPathNavigator = _fragmentXmlNode.CreateNavigator();
			xPathNavigator.MoveToFirstChild();
			_innerFragmentXPath = xPathManager.CreateXPath(xPathNavigator.Name, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedViews, ConverterLogLocation.Manifest(xPathNavigator));
		}
		else
		{
			_innerFragmentXPath = xPathManager.CreateXPath(attribute, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedViews, ConverterLogLocation.Manifest(chooseFragmentNode));
		}
		if (xmlToEdit.ItemXPath != null)
		{
			AstNode astNode = XPathParser.ParseXPathExpresion(xmlToEdit.ItemXPath.ExpressionString);
			List<AstNode> xPathSteps = ParsedXPath.GetXPathSteps(astNode, includeFilters: false);
			Axis axis = xPathSteps[0] as Axis;
			_attributeFragment = axis != null && axis.TypeOfAxis == Axis.AxisType.Attribute;
		}
		InitializeAttributeFragmentUnderRoot();
		string xPath = xmlToEdit.ContainerXPath.ExpressionString + "/" + text;
		_parentAbsoluteXPath = xPathManager.CreateXPath(xPath, namespaceManagerFromNavigator, ConverterLogId.ConverterXPathParsingFailedViews, null);
		_parentSchemaInfo = (SchemaNavigator)((IXPathNavigable)solution.SchemaValidation).CreateNavigator().SelectSingleNode(_parentAbsoluteXPath.ExpressionClone);
	}

	internal XPathNavigator GetFragmentXmlNode()
	{
		return _fragmentXmlNode.Clone();
	}

	private void InitializeAttributeFragmentUnderRoot()
	{
		_attributeFragmentUnderRoot = false;
		if (_attributeFragment)
		{
			XPathNavigator xPathNavigator = _fragmentXmlNode.Clone();
			if (xPathNavigator.MoveToChild("attributeData", "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition"))
			{
				_attributeFragmentUnderRoot = true;
			}
		}
	}

	public void Serialize(EnhancedBinaryWriter writer)
	{
		ParsedXPath.SerializationHelper.Serialize(writer, _innerFragmentXPath);
		ParsedXPath.SerializationHelper.Serialize(writer, _parentXPath);
		ParsedXPath.SerializationHelper.Serialize(writer, _parentAbsoluteXPath);
		writer.Write(_attributeFragment);
		writer.Write(_fragmentXmlNode.OuterXml);
	}

	internal void Deserialize(EnhancedBinaryReader reader, Solution solution)
	{
		_solution = solution;
		ParsedXPath.SerializationHelper serializationHelper = new ParsedXPath.SerializationHelper(solution.XPathManager);
		_innerFragmentXPath = serializationHelper.Deserialize(reader);
		_parentXPath = serializationHelper.Deserialize(reader);
		_parentAbsoluteXPath = serializationHelper.Deserialize(reader);
		_attributeFragment = reader.ReadBoolean();
		_parentSchemaInfo = (SchemaNavigator)((IXPathNavigable)solution.SchemaValidation).CreateNavigator().SelectSingleNode(_parentAbsoluteXPath.ExpressionClone);
		string xml = reader.ReadString();
		SafeXmlDocument safeXmlDocument = new SafeXmlDocument(SafeXmlSetting.BlockExternalInput);
		safeXmlDocument.SafeLoadXml(xml);
		_fragmentXmlNode = safeXmlDocument.CreateNavigator();
		if (!_fragmentXmlNode.MoveToChild("chooseFragment", "http://schemas.microsoft.com/office/infopath/2003/solutionDefinition"))
		{
			throw new InfoPathLocalizedException(InfoPathResourceManager.Ids.ServerGenericError);
		}
		InitializeAttributeFragmentUnderRoot();
	}
}
