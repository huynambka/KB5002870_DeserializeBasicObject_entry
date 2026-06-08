using System.Collections.Generic;
using System.Xml;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal class XslOutput : XslInstruction
{
	internal const string ElementName = "output";

	private string _method;

	private string _version;

	private string _encoding;

	private bool _omitXmlDeclaration;

	private bool _standAlone;

	private string _docTypePublic;

	private string _docTypeSystem;

	private List<XmlQualifiedName> _cdataSectionElements;

	private bool _indent;

	private string _mediaType;

	internal override XslInstructionType InstructionType => XslInstructionType.Output;

	internal string Method => _method;

	internal string Version => _version;

	internal string Encoding => _encoding;

	internal bool OmitXmlDeclaration => _omitXmlDeclaration;

	internal bool StandAlone => _standAlone;

	internal string DocTypePublic => _docTypePublic;

	internal string DocTypeSystem => _docTypeSystem;

	internal List<XmlQualifiedName> CdataSectionElements => _cdataSectionElements;

	internal bool Indent => _indent;

	internal string MediaType => _mediaType;

	internal XslOutput(XmlParsable parentNode)
		: base(ParseChildFilter.NoChildNodes, parentNode)
	{
		_cdataSectionElements = new List<XmlQualifiedName>();
	}

	internal override bool CanParseElement(string name, string namespaceUri)
	{
		if (namespaceUri == "http://www.w3.org/1999/XSL/Transform")
		{
			return name == "output";
		}
		return false;
	}

	internal override void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI.Length == 0)
		{
			switch (reader.LocalName)
			{
			case "method":
				_method = reader.Value;
				break;
			case "version":
				_version = reader.Value;
				break;
			case "endoding":
				_encoding = reader.Value;
				break;
			case "omit-xml-declaration":
				_omitXmlDeclaration = XslParser.ParseYesNo(reader, this, defaultValue: false);
				break;
			case "standalone":
				_standAlone = XslParser.ParseYesNo(reader, this, defaultValue: false);
				break;
			case "doctype-public":
				_docTypePublic = reader.Value;
				break;
			case "doctype-system":
				_docTypeSystem = reader.Value;
				break;
			case "cdata-section-elements":
			{
				string[] array = reader.Value.Split(' ', '\n', '\t');
				foreach (string qualifiedName in array)
				{
					_cdataSectionElements.Add(XslParser.ParseQualifiedName(reader, this, qualifiedName));
				}
				break;
			}
			case "indent":
				_indent = XslParser.ParseYesNo(reader, this, defaultValue: false);
				break;
			case "media-type":
				_mediaType = reader.Value;
				break;
			default:
				base.ParseAttribute(reader);
				break;
			}
		}
		else
		{
			base.ParseAttribute(reader);
		}
	}
}
