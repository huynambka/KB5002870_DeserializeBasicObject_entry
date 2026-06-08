namespace AngleSharp.Parser.Xml;

internal sealed class XmlCDataToken : XmlToken
{
	private readonly string _data;

	public string Data => _data;

	public XmlCDataToken(TextPosition position)
		: this(position, string.Empty)
	{
	}

	public XmlCDataToken(TextPosition position, string data)
		: base(XmlTokenType.CData, position)
	{
		_data = data;
	}
}
