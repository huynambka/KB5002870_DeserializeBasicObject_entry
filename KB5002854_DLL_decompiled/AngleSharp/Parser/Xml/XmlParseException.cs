using System;

namespace AngleSharp.Parser.Xml;

public class XmlParseException : Exception
{
	public TextPosition Position { get; private set; }

	public int Code { get; private set; }

	public XmlParseException(int code, string message, TextPosition position)
		: base(message)
	{
		Code = code;
		Position = position;
	}
}
