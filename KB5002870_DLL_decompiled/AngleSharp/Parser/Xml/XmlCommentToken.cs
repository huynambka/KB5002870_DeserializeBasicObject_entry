namespace AngleSharp.Parser.Xml;

internal sealed class XmlCommentToken : XmlToken
{
	private readonly string _data;

	public string Data => _data;

	public XmlCommentToken(TextPosition position)
		: this(position, string.Empty)
	{
	}

	public XmlCommentToken(TextPosition position, string data)
		: base(XmlTokenType.Comment, position)
	{
		_data = data;
	}
}
