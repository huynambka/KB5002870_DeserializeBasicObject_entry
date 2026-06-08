namespace AngleSharp.Parser.Xml;

internal abstract class XmlToken
{
	private readonly XmlTokenType _type;

	private readonly TextPosition _position;

	public virtual bool IsIgnorable => false;

	public XmlTokenType Type => _type;

	public TextPosition Position => _position;

	public XmlToken(XmlTokenType type, TextPosition position)
	{
		_type = type;
		_position = position;
	}
}
