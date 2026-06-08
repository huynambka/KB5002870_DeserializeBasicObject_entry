using System.Xml;
using Microsoft.Office.InfoPath.Server.Resources;
using Microsoft.Office.Server.Diagnostics;

namespace Microsoft.Office.InfoPath.Server.Converter;

internal abstract class XmlParsable : IConverterLogProvider
{
	internal const string DebugCategory = "Dbg: Xml Parser";

	private ParseChildFilter _parseChildFilter;

	private XmlParsable _parentNode;

	private ConverterLogLocation _logLocation;

	private ConverterLog _log;

	internal XmlParsable ParentNode
	{
		get
		{
			return _parentNode;
		}
		set
		{
			_parentNode = value;
		}
	}

	public ConverterLogLocation LogLocation
	{
		get
		{
			if (_logLocation == null)
			{
				return ConverterLogLocation.NoInformation();
			}
			return _logLocation;
		}
		set
		{
			_logLocation = value;
		}
	}

	public ConverterLog Log
	{
		get
		{
			if (_log != null)
			{
				return _log;
			}
			ULS.ShipAssertTag(1831887976u, ULSCat.msoulscat_formservices_deployment, _log != null, "Tried to log a converter error when no log was available, log data will be lost");
			return new ConverterLog();
		}
		set
		{
			_log = value;
		}
	}

	internal XmlParsable(XmlParsable parentNode)
		: this(ParseChildFilter.HandleAll, parentNode)
	{
	}

	internal XmlParsable(ParseChildFilter parseChildFilter, XmlParsable parentNode)
	{
		if (parentNode != null)
		{
			_logLocation = parentNode.LogLocation.Clone();
			_log = parentNode.Log;
			_parentNode = parentNode;
		}
		_parseChildFilter = parseChildFilter;
	}

	internal XmlParsable(ParseChildFilter parseChildFilter, ConverterLog converterLog)
	{
		_log = converterLog;
		_logLocation = ConverterLogLocation.NoInformation();
		_parseChildFilter = parseChildFilter;
	}

	internal abstract bool CanParseElement(string name, string namespaceUri);

	internal virtual void Parse(XmlReader reader)
	{
		if (reader is IXmlLineInfo xmlLineInfo && xmlLineInfo.HasLineInfo())
		{
			_logLocation.LineNumber = xmlLineInfo.LineNumber;
			_logLocation.LinePosition = xmlLineInfo.LinePosition;
		}
		if (!CanParseElement(reader.LocalName, reader.NamespaceURI))
		{
			throw new XmlParseException(InfoPathResourceManager.GetString(InfoPathResourceManager.Ids.ConverterUnexpectedXml), reader);
		}
		if (reader.HasAttributes)
		{
			ParseAttributes(reader);
		}
		bool isEmptyElement = reader.IsEmptyElement;
		reader.ReadStartElement();
		if (!isEmptyElement)
		{
			ParseContents(reader);
			reader.ReadEndElement();
		}
		ValidateOnClose(reader);
	}

	internal void ParseAttributes(XmlReader reader)
	{
		if (reader.HasAttributes)
		{
			for (int i = 0; i < reader.AttributeCount; i++)
			{
				reader.MoveToAttribute(i);
				ParseAttribute(reader);
			}
			reader.MoveToElement();
		}
	}

	internal virtual void ParseAttribute(XmlReader reader)
	{
		if (reader.NamespaceURI != "http://www.w3.org/2000/xmlns/" && Log != null)
		{
			Log.Add(ConverterLogId.ConverterXslParseUnexpectedAttribute, ConverterLogLocation.Create(LogLocation.FileName, reader), reader.NamespaceURI, reader.LocalName);
		}
	}

	internal virtual void ParseContents(XmlReader reader)
	{
		while (reader.NodeType != XmlNodeType.EndElement)
		{
			switch (reader.NodeType)
			{
			case XmlNodeType.Element:
				if ((_parseChildFilter & ParseChildFilter.HandleElements) != 0)
				{
					ParseChild(reader);
					break;
				}
				if (Log != null)
				{
					Log.Add(ConverterLogId.ConverterXslParseUnexpectedElement, ConverterLogLocation.Create(LogLocation.FileName, reader), reader.NamespaceURI, reader.LocalName);
				}
				reader.Skip();
				break;
			case XmlNodeType.Text:
			case XmlNodeType.CDATA:
				if ((_parseChildFilter & ParseChildFilter.HandleAllText) != 0)
				{
					ParseChild(reader);
					break;
				}
				if (Log != null)
				{
					Log.Add(ConverterLogId.ConverterXslParseUnexpectedText, ConverterLogLocation.Create(LogLocation.FileName, reader));
				}
				reader.Skip();
				break;
			case XmlNodeType.Comment:
				if ((_parseChildFilter & ParseChildFilter.HandleComments) != 0)
				{
					ParseChild(reader);
				}
				else
				{
					reader.Skip();
				}
				break;
			case XmlNodeType.ProcessingInstruction:
				if ((_parseChildFilter & ParseChildFilter.HandleProcessingInstructions) != 0)
				{
					ParseChild(reader);
				}
				else
				{
					reader.Skip();
				}
				break;
			case XmlNodeType.Whitespace:
			case XmlNodeType.SignificantWhitespace:
				if ((_parseChildFilter & ParseChildFilter.HandleAllWhitespace) != 0)
				{
					ParseChild(reader);
				}
				else
				{
					reader.Skip();
				}
				break;
			case XmlNodeType.EntityReference:
				if (Log != null)
				{
					Log.Add(ConverterLogId.ConverterXslParseUnsupportedEntityRef, ConverterLogLocation.Create(LogLocation.FileName, reader));
				}
				reader.Skip();
				break;
			default:
				if (Log != null)
				{
					Log.Add(ConverterLogId.ConverterXslParseUnexpectedNodeType, ConverterLogLocation.Create(LogLocation.FileName, reader), reader.NodeType.ToString());
				}
				reader.Skip();
				break;
			}
		}
	}

	internal virtual void ParseChild(XmlReader reader)
	{
		if (reader.NodeType == XmlNodeType.Element)
		{
			if (Log != null)
			{
				Log.Add(ConverterLogId.ConverterXslParseUnexpectedElement, ConverterLogLocation.Create(LogLocation.FileName, reader), reader.NamespaceURI, reader.LocalName);
			}
		}
		else if (Log != null)
		{
			Log.Add(ConverterLogId.ConverterXslParseUnexpectedNode, ConverterLogLocation.Create(LogLocation.FileName, reader));
		}
		reader.Skip();
	}

	internal virtual void ValidateOnClose(XmlReader reader)
	{
	}
}
