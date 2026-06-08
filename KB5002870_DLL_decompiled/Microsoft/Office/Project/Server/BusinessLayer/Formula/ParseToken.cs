namespace Microsoft.Office.Project.Server.BusinessLayer.Formula;

internal struct ParseToken
{
	private string text;

	private TokenType type;

	public string Text => text;

	public TokenType Type
	{
		get
		{
			return type;
		}
		set
		{
			type = value;
		}
	}

	public ParseToken(string text, TokenType type)
	{
		this.text = text;
		this.type = type;
	}

	public override string ToString()
	{
		return "Text = " + Text + ", Type = " + Type;
	}
}
