namespace AngleSharp.Parser.Xml;

internal sealed class XmlDoctypeToken : XmlToken
{
	private string _name;

	private string _publicIdentifier;

	private string _systemIdentifier;

	public bool IsNameMissing => _name == null;

	public bool IsPublicIdentifierMissing => _publicIdentifier == null;

	public bool IsSystemIdentifierMissing => _systemIdentifier == null;

	public string Name
	{
		get
		{
			return _name ?? string.Empty;
		}
		set
		{
			_name = value;
		}
	}

	public string PublicIdentifier
	{
		get
		{
			return _publicIdentifier ?? string.Empty;
		}
		set
		{
			_publicIdentifier = value;
		}
	}

	public string SystemIdentifier
	{
		get
		{
			return _systemIdentifier ?? string.Empty;
		}
		set
		{
			_systemIdentifier = value;
		}
	}

	public string InternalSubset { get; set; }

	public XmlDoctypeToken(TextPosition position)
		: base(XmlTokenType.Doctype, position)
	{
		_name = null;
		_publicIdentifier = null;
		_systemIdentifier = null;
	}
}
