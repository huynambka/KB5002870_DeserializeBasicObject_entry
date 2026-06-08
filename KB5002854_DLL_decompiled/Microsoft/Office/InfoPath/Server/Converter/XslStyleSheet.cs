using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal sealed class XslStyleSheet : XmlParsable
{
	internal const string ElementName = "stylesheet";

	internal const string AlternativeElementName = "transform";

	private double _version;

	private string _id;

	private List<string> _excludeResultPrefixes;

	private List<string> _extensionElementPrefixes;

	private List<XslStripSpace> _stripSpaces;

	private List<XslPreserveSpace> _preserveSpaces;

	private List<XslImport> _imports;

	private bool _seenElementsOtherThanImport;

	private List<XslInclude> _includes;

	private List<XslOutput> _outputs;

	private List<XslKey> _keys;

	private List<XslDecimalFormat> _decimalFormats;

	private List<XslAttributeSet> _attributeSets;

	private List<XslVariable> _variables;

	private List<XslParam> _parameters;

	private List<XslNamespaceAlias> _namespaceAliases;

	private List<XslTemplate> _templates;

	private XslTemplate _rootTemplate;

	private CssStyleSheet _cssStyleSheet;

	private XmlNamespaceManager _namespaceManager;

	internal double Version => _version;

	internal string Id => _id;

	internal List<string> ExcludeResultPrefixes => _excludeResultPrefixes;

	internal List<string> ExtensionElementPrefixes => _extensionElementPrefixes;

	internal List<XslStripSpace> StripSpaces => _stripSpaces;

	internal List<XslPreserveSpace> PreserveSpaces => _preserveSpaces;

	internal List<XslImport> Imports => _imports;

	internal List<XslInclude> Includes => _includes;

	internal List<XslOutput> Outputs => _outputs;

	internal List<XslKey> Keys => _keys;

	internal List<XslDecimalFormat> DecimalFormats => _decimalFormats;

	internal List<XslAttributeSet> AttributeSets => _attributeSets;

	internal List<XslVariable> Variables => _variables;

	internal List<XslParam> Parameters => _parameters;

	internal List<XslNamespaceAlias> NamespaceAliases => _namespaceAliases;

	internal List<XslTemplate> Templates => _templates;

	internal XslTemplate RootTemplate
	{
		get
		{
			return _rootTemplate;
		}
		set
		{
			_rootTemplate = value;
		}
	}

	internal CssStyleSheet CssStyleSheet => _cssStyleSheet;

	internal XmlNamespaceManager NamespaceManager => _namespaceManager;

	internal XslStyleSheet(string fileName, ConverterLog converterLog, string variablePrefix)
		: base(ParseChildFilter.HandleElements, converterLog)
	{
		_templates = new List<XslTemplate>();
		_version = 1.0;
		_cssStyleSheet = new CssStyleSheet(variablePrefix);
		_excludeResultPrefixes = new List<string>();
		_extensionElementPrefixes = new List<string>();
		_stripSpaces = new List<XslStripSpace>();
		_preserveSpaces = new List<XslPreserveSpace>();
		_imports = new List<XslImport>();
		_includes = new List<XslInclude>();
		_outputs = new List<XslOutput>();
		_keys = new List<XslKey>();
		_decimalFormats = new List<XslDecimalFormat>();
		_attributeSets = new List<XslAttributeSet>();
		_variables = new List<XslVariable>();
		_parameters = new List<XslParam>();
		_namespaceAliases = new List<XslNamespaceAlias>();
		base.LogLocation.FileName = fileName;
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			if (!(name == "stylesheet"))
			{
				return name == "transform";
			}
			return true;
		}
		return false;
	}

	internal override void Parse(XmlReader reader)
	{
		while (reader.Read())
		{
			if (reader.NodeType != XmlNodeType.Element)
			{
				continue;
			}
			_namespaceManager = new XmlNamespaceManager(reader.NameTable);
			IXmlNamespaceResolver xmlNamespaceResolver = (IXmlNamespaceResolver)reader;
			foreach (KeyValuePair<string, string> item in xmlNamespaceResolver.GetNamespacesInScope(XmlNamespaceScope.All))
			{
				if (item.Key != "xmlns" && item.Key != "xml")
				{
					_namespaceManager.AddNamespace(item.Key, item.Value);
				}
			}
			base.Parse(reader);
			break;
		}
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0)
		{
			switch (reader.LocalName)
			{
			case "version":
				if (reader.Value != "1.0")
				{
					base.Log.Add(ConverterLogId.ConverterXslParseUnexpectedStyleSheetVersion, ConverterLogLocation.Create(base.LogLocation.FileName, reader));
					_version = 1.0;
				}
				break;
			case "extension-element-prefixes":
			{
				string[] array2 = reader.Value.Split(' ', '\n', '\t');
				foreach (string item2 in array2)
				{
					_extensionElementPrefixes.Add(item2);
				}
				break;
			}
			case "exclude-result-prefixes":
			{
				string[] array = reader.Value.Split(' ', '\n', '\t');
				foreach (string item in array)
				{
					_excludeResultPrefixes.Add(item);
				}
				break;
			}
			case "id":
				_id = reader.Value;
				break;
			}
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}

	internal override void ParseChild(XmlReader reader)
	{
		if (reader.NamespaceURI == "http://www.w3.org/1999/XSL/Transform")
		{
			if (reader.LocalName == "import")
			{
				if (_seenElementsOtherThanImport)
				{
					base.Log.Add(ConverterLogId.ConverterXslParseImportNotAtTop, ConverterLogLocation.Create(base.LogLocation.FileName, reader));
					reader.Skip();
				}
				else
				{
					XslImport xslImport = new XslImport(this);
					xslImport.Parse(reader);
					_imports.Add(xslImport);
				}
				return;
			}
			_seenElementsOtherThanImport = true;
			switch (reader.LocalName)
			{
			case "template":
			{
				XslTemplate xslTemplate = new XslTemplate(this);
				xslTemplate.Parse(reader);
				_templates.Add(xslTemplate);
				break;
			}
			case "include":
			{
				XslInclude xslInclude = new XslInclude(this);
				xslInclude.Parse(reader);
				_includes.Add(xslInclude);
				break;
			}
			case "strip-space":
			{
				XslStripSpace xslStripSpace = new XslStripSpace(this);
				xslStripSpace.Parse(reader);
				_stripSpaces.Add(xslStripSpace);
				break;
			}
			case "preserve-space":
			{
				XslPreserveSpace xslPreserveSpace = new XslPreserveSpace(this);
				xslPreserveSpace.Parse(reader);
				_preserveSpaces.Add(xslPreserveSpace);
				break;
			}
			case "output":
			{
				XslOutput xslOutput = new XslOutput(this);
				xslOutput.Parse(reader);
				_outputs.Add(xslOutput);
				break;
			}
			case "key":
			{
				XslKey xslKey = new XslKey(this);
				xslKey.Parse(reader);
				_keys.Add(xslKey);
				break;
			}
			case "decimal-format":
			{
				XslDecimalFormat xslDecimalFormat = new XslDecimalFormat(this);
				xslDecimalFormat.Parse(reader);
				_decimalFormats.Add(xslDecimalFormat);
				break;
			}
			case "attribute-set":
			{
				XslAttributeSet xslAttributeSet = new XslAttributeSet(this);
				xslAttributeSet.Parse(reader);
				_attributeSets.Add(xslAttributeSet);
				break;
			}
			case "variable":
			{
				XslVariable xslVariable = new XslVariable(this);
				xslVariable.Parse(reader);
				_variables.Add(xslVariable);
				break;
			}
			case "param":
			{
				XslParam xslParam = new XslParam(this);
				xslParam.Parse(reader);
				_parameters.Add(xslParam);
				break;
			}
			case "namespace-alias":
			{
				XslNamespaceAlias xslNamespaceAlias = new XslNamespaceAlias(this);
				xslNamespaceAlias.Parse(reader);
				_namespaceAliases.Add(xslNamespaceAlias);
				break;
			}
			default:
				base.ParseChild(reader);
				break;
			}
		}
		else
		{
			base.ParseChild(reader);
		}
	}

	internal override void ValidateOnClose(XmlReader reader)
	{
	}
}
