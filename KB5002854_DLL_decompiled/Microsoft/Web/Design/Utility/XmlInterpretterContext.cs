using System;
using System.Globalization;
using System.Xml;

namespace Microsoft.Web.Design.Utility;

internal abstract class XmlInterpretterContext
{
	public static readonly string PROP = "P";

	public static readonly string NAME = "N";

	public static readonly string TYPE = "Y";

	public static readonly string FLAGS = "F";

	public static readonly string CONVERT = "C";

	public static readonly string ATTR = "A";

	public static readonly string ARG = "G";

	public static readonly string REF = "R";

	public static readonly string TEXT = "T";

	public static readonly string ENUM = "E";

	public static readonly string PROP2 = "Prop";

	public static readonly string NAME2 = "Name";

	public static readonly string TYPE2 = "Type";

	public static readonly string FLAGS2 = "Flags";

	public static readonly string CONVERT2 = "Convert";

	public static readonly string ATTR2 = "Attr";

	public static readonly string ARG2 = "Grg";

	public static readonly string REF2 = "Ref";

	public static readonly string TEXT2 = "Text";

	public static readonly string ENUM2 = "Enum";

	private XmlInterpretter _interpretter;

	private XmlInterpretterContext _prevContext;

	private string _endElement;

	private string _endElement2;

	protected XmlReader Reader => _interpretter;

	internal XmlInterpretterContext()
	{
	}

	internal XmlInterpretterContext(string endElement)
	{
		_endElement = endElement;
	}

	internal XmlInterpretterContext(string endElement, string endElement2)
	{
		_endElement = endElement;
		_endElement2 = endElement2;
	}

	internal void Initialize(XmlInterpretter interpretter)
	{
		_interpretter = interpretter;
	}

	protected void PushParseContext(XmlInterpretterContext context)
	{
		context._prevContext = this;
		_interpretter.CurrentContext = context;
	}

	protected void PopParseContext()
	{
		_interpretter.CurrentContext = _interpretter.CurrentContext._prevContext;
	}

	protected void ReplaceParseContext(XmlInterpretterContext context)
	{
		context._prevContext = _prevContext;
		_interpretter.CurrentContext = context;
	}

	internal virtual void HandleAttribute(string attributeName, string attributeValue)
	{
	}

	internal virtual void DoneReadingAttributes()
	{
	}

	internal virtual bool HandleText(string text)
	{
		ThrowError(string.Format(CultureInfo.InvariantCulture, "Unexpected text: {0}", new object[1] { text }));
		return false;
	}

	internal virtual bool HandleStartElement(string elementName)
	{
		UnexpectedTag(elementName);
		return false;
	}

	internal virtual bool HandleEndElement(string elementName)
	{
		if ((_endElement != null && elementName == _endElement) || (_endElement2 != null && elementName == _endElement2))
		{
			PopParseContext();
			return true;
		}
		MismatchedTag(elementName);
		return false;
	}

	internal virtual bool HandleException(Exception e)
	{
		if (_prevContext != null)
		{
			PopParseContext();
			return _prevContext.HandleException(e);
		}
		return false;
	}

	protected void UnexpectedTag(string tagName)
	{
		ThrowError(string.Format(CultureInfo.InvariantCulture, "Unexpected tag: {0}", new object[1] { tagName }));
	}

	protected void MismatchedTag(string tagName)
	{
		ThrowError(string.Format(CultureInfo.InvariantCulture, "Mismatched tag: {0}", new object[1] { tagName }));
	}

	protected void ThrowError(string errorMessage)
	{
		throw new Exception(errorMessage);
	}

	protected void SkipElement()
	{
		SkipElement(popContext: true);
	}

	protected void SkipElement(bool popContext)
	{
		switch (_interpretter.NodeType)
		{
		default:
			return;
		case XmlNodeType.Attribute:
			_interpretter.MoveToElement();
			goto case XmlNodeType.Element;
		case XmlNodeType.Element:
			_interpretter.Skip();
			_interpretter.Hold();
			break;
		case XmlNodeType.EndElement:
			break;
		}
		if (popContext)
		{
			PopParseContext();
		}
	}

	protected string SkipElementReturnInnerXml()
	{
		switch (_interpretter.NodeType)
		{
		case XmlNodeType.Attribute:
			_interpretter.MoveToElement();
			break;
		default:
			ThrowError(string.Format(CultureInfo.InvariantCulture, "Can't ReadInnerXml from {0}", new object[1] { _interpretter.NodeType.ToString() }));
			break;
		case XmlNodeType.Element:
			break;
		}
		string result = _interpretter.ReadInnerXml();
		_interpretter.Hold();
		PopParseContext();
		return result;
	}

	protected string SkipElementReturnOuterXml()
	{
		switch (_interpretter.NodeType)
		{
		case XmlNodeType.Attribute:
			_interpretter.MoveToElement();
			break;
		default:
			ThrowError(string.Format(CultureInfo.InvariantCulture, "Can't ReadOuterXml from {0}", new object[1] { _interpretter.NodeType.ToString() }));
			break;
		case XmlNodeType.Element:
			break;
		}
		string result = _interpretter.ReadOuterXml();
		_interpretter.Hold();
		PopParseContext();
		return result;
	}
}
