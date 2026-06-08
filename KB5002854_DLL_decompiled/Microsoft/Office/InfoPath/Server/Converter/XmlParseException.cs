using System;
using System.Xml;
using Microsoft.Office.InfoPath.Server.Util;

namespace Microsoft.Office.InfoPath.Server.Converter;

[Serializable]
internal sealed class XmlParseException : InfoPathException
{
	private XmlReader _Reader;

	internal XmlReader Reader => _Reader;

	internal XmlParseException()
	{
	}

	internal XmlParseException(string message)
		: base(message)
	{
	}

	internal XmlParseException(string message, Exception innerException)
		: base(message, innerException)
	{
	}

	internal XmlParseException(XmlReader Reader)
		: this()
	{
		_Reader = Reader;
	}

	internal XmlParseException(string message, XmlReader reader)
		: base(message)
	{
		_Reader = reader;
	}

	internal XmlParseException(string message, Exception innerException, XmlReader reader)
		: base(message, innerException)
	{
		_Reader = reader;
	}
}
